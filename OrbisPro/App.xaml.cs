using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using OrbisPro.Core;
using OrbisPro.Localization;
using OrbisPro.Shell;

[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]

namespace OrbisPro;

public partial class App
{
    private const string InstanceName = "OrbisPro.SingleInstance";
    private const int MaximumErrors = 5;

    private Mutex? _instance;
    private EventWaitHandle? _activate;
    private readonly Queue<DateTime> _recentErrors = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Older settings files use the Windows code page.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        _activate = new EventWaitHandle(false, EventResetMode.AutoReset, InstanceName + ".Activate");
        _instance = new Mutex(true, InstanceName, out var isFirst);
        if (!isFirst)
        {
            // OrbisPro runs already. Bring it to the front instead of starting it twice.
            _activate.Set();
            Shutdown();
            return;
        }

        DispatcherUnhandledException += OnInterfaceError;
        AppDomain.CurrentDomain.UnhandledException += (_, args) => Log.Error("OrbisPro stopped because of an error", args.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            Log.Error("Error in a background task", args.Exception);
            args.SetObserved();
        };

        try
        {
            AppPaths.EnsureFolders();
        }
        catch (Exception error) when (error is System.IO.IOException or UnauthorizedAccessException)
        {
            Loc.Apply(Loc.Automatic);
            ShowWindowsMessage(Loc.F("Start.FolderLocked", AppPaths.Root, error.Message));
            Shutdown();
            return;
        }

        // Comes before everything that needs one of the replaced libraries.
        if (Services.UpdateService.RestoreInterrupted())
        {
            Restart();
            return;
        }

        Log.Info($"OrbisPro {typeof(App).Assembly.GetName().Version?.ToString(3)} on {Environment.OSVersion.VersionString}, model \"{DeviceModel.Name}\"");
        Services.UpdateService.CleanUp();
        _ = Task.Run(Tasks.InstallEmulatorTask.CleanUp);
        _ = Task.Run(Tasks.InstallPackageTask.CleanUp);
        Loc.ApplyFromSettings();

        var shell = new ShellWindow();
        MainWindow = shell;
        shell.Show();

        ThreadPool.RegisterWaitForSingleObject(_activate, (_, _) => Dispatcher.BeginInvoke(shell.BringToFront), null, Timeout.Infinite, false);
    }

    /// <summary>Starts the program again, for example after an update.</summary>
    public void Restart()
    {
        // The new copy must not find this one.
        _instance?.ReleaseMutex();
        _instance?.Dispose();
        _instance = null;

        Log.Info("Restarting OrbisPro");
        try
        {
            using var process = Process.Start(new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception e)
        {
            // For example a virus scanner that blocks the new program. The files are complete, so the user can start it later.
            Log.Error("OrbisPro could not be started again", e);
            ShowWindowsMessage($"{Loc.T("Update.NotStarted")}\n\n{e.Message}");
        }

        Shutdown();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Services.SoundService.Release();
        _instance?.Dispose();
        _activate?.Dispose();
        base.OnExit(e);
    }

    /// <summary>Shows an error while OrbisPro has no window of its own.</summary>
    private static void ShowWindowsMessage(string text) =>
        MessageBox.Show(text, "OrbisPro", MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK,
            Loc.IsRightToLeft ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign : MessageBoxOptions.None);

    /// <summary>
    /// Shows a message and continues. Only when errors repeat quickly, OrbisPro closes instead of looping forever.
    /// </summary>
    private void OnInterfaceError(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log.Error("Unexpected error", e.Exception);

        var now = DateTime.UtcNow;
        _recentErrors.Enqueue(now);
        while (_recentErrors.Count > 0 && now - _recentErrors.Peek() > TimeSpan.FromSeconds(10))
            _recentErrors.Dequeue();

        e.Handled = true;
        if (_recentErrors.Count < MaximumErrors && MainWindow is ShellWindow { IsLoaded: true } shell)
        {
            try
            {
                _ = shell.ShowMessageAsync(Loc.T("Error.Title"), Loc.F("Error.Text", e.Exception.Message, Log.CurrentFile));
                return;
            }
            catch (Exception second)
            {
                // The interface itself is damaged, so the message must come from Windows.
                Log.Error("The error could not be shown", second);
            }
        }

        ShowWindowsMessage(Loc.F("Error.Fatal", e.Exception.Message, Log.CurrentFile));
        Shutdown(1);
    }
}
