using System.ComponentModel;
using System.Diagnostics;
using OrbisPro.Updates;

namespace OrbisPro.Updater;

/// <summary>
/// Installs the newest version of OrbisPro. Versions up to 0.4.1 download and start this program for every update. Started
/// by hand, it also repairs an installation with missing files.
/// </summary>
internal static class Program
{
    private static readonly TimeSpan TimeToClose = TimeSpan.FromSeconds(8);

    private static readonly string Folder = Path.GetDirectoryName(Environment.ProcessPath)!;
    private static readonly string LogFile = Path.Combine(Folder, "System", "Logs", "Update.log");
    private static readonly UpdateFolder WorkFolder = new(Folder);
    private static readonly UpdateSource Source = new(CreateClient());

    [STAThread]
    private static int Main()
    {
        using var instance = new Mutex(true, UpdateFolder.UpdaterName, out var isFirst);
        if (!isFirst)
            return 0;

        try
        {
            return Run();
        }
        catch (Exception e)
        {
            // A program without a window would otherwise end without any sign.
            Log($"Unexpected error: {e}");
            TaskDialog.Show(Texts.Failed, e.Message, isError: true, Texts.Close);
            return 1;
        }
    }

    private static int Run()
    {
        Texts.ChooseLanguage(Path.Combine(Folder, "System", "Settings.ini"));

        // Brings the old version back after a power cut. This also has to work without a connection.
        if (WorkFolder.WasInterrupted)
        {
            Log("The last update was interrupted");
            CleanUp();
        }

        for (var again = false;;)
        {
            // A failed attempt can have changed the version.
            if (FindInstalledVersion() is not { } installed)
            {
                TaskDialog.Show(Texts.NotFound, Texts.NotFoundText, isError: true, Texts.Close);
                return 1;
            }

            Version? newest = null;
            try
            {
                TaskDialog.Report(new Progress(Texts.Searching, " "));
                TaskDialog.Run(async stop => newest = await UpdateAsync(installed, again, stop));
            }
            catch (OperationCanceledException)
            {
                Log("Cancelled");
                CleanUp();
                return 0;
            }
            catch (Exception e) when (e is HttpRequestException or IOException or InvalidDataException or UpdateNotReadyException or UpdateIncompleteException or TimeoutException or UnauthorizedAccessException or Win32Exception or InvalidOperationException)
            {
                Log($"Failed: {e}");
                if (TaskDialog.Show(Texts.Failed, Describe(e), isError: true, Texts.TryAgain, Texts.Close) == 0)
                    continue;
                CleanUp();
                return 1;
            }

            if (newest is null)
                return StartOrbisPro();

            if (newest < installed)
            {
                TaskDialog.Show(Texts.UpToDate(installed), " ", isError: false, Texts.Close);
                return 0;
            }

            if (TaskDialog.Show(Texts.UpToDate(installed), Texts.InstallAgainQuestion, isError: false, Texts.Close, Texts.InstallAgain) != 1)
                return 0;
            again = true;
        }
    }

    /// <summary>Version 0.0.0 stands for an installation without its main program.</summary>
    private static Version? FindInstalledVersion() =>
        UpdatePackage.ReadVersion(Folder)
        ?? (File.Exists(Path.Combine(Folder, "OrbisPro.dll")) || File.Exists(Path.Combine(Folder, "System", "Settings.ini")) ? new Version(0, 0, 0) : null);

    /// <param name="again">Also installs the version that is there already.</param>
    /// <returns>Null after an installation, or the newest version when nothing had to be done.</returns>
    private static async Task<Version?> UpdateAsync(Version installed, bool again, CancellationToken stop)
    {
        var newest = await Source.ReadVersionAsync(stop);
        if (newest < installed || newest == installed && !again)
            return newest;

        Log($"Update from {installed} to {newest}");
        var heading = Texts.Updating(newest);
        if (!WorkFolder.Clear())
            throw new IOException(Texts.InUse);
        WorkFolder.Create();
        await Source.DownloadPackageAsync(WorkFolder.Package, new Download(heading, $"OrbisPro {newest}"), stop);

        TaskDialog.Report(new Progress(heading, Texts.Extracting));
        var package = UpdatePackage.Extract(WorkFolder.Package, WorkFolder.Files, newest);
        stop.ThrowIfCancellationRequested();

        if (DotNetRuntime.FindMissing(package.Folder) is { } runtime)
        {
            Log($"The .NET Desktop Runtime {runtime} is missing");
            await Source.DownloadAsync(DotNetRuntime.AddressOf(runtime), WorkFolder.Runtime, new Download(heading, $".NET Desktop Runtime {runtime.ToString(2)}"), stop);
            TaskDialog.Report(new Progress(heading, Texts.InstallingRuntime(runtime), CanCancel: false));
            await DotNetRuntime.InstallAsync(WorkFolder.Runtime, runtime);
        }

        TaskDialog.Report(new Progress(heading, Texts.Closing));
        await WaitForEndAsync(stop);

        TaskDialog.Report(new Progress(heading, Texts.Replacing, CanCancel: false));
        WorkFolder.Install(package);
        Log($"OrbisPro {newest} installed");
        CleanUp();
        return null;
    }

    /// <summary>OrbisPro closes itself after it started the updater. When it was started by hand, it has to be closed first.</summary>
    private static async Task WaitForEndAsync(CancellationToken stop)
    {
        var asked = new HashSet<int>();
        for (var waited = Stopwatch.StartNew();; await Task.Delay(500, stop))
        {
            var isRunning = false;
            foreach (var process in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(UpdatePackage.Program)))
            {
                using (process)
                {
                    if (!IsFromFolder(process))
                        continue;

                    isRunning = true;
                    if (waited.Elapsed < TimeToClose)
                        continue;

                    // OrbisPro can still ask about running copies. Without a window it hangs while closing.
                    if (process.MainWindowHandle == 0)
                        process.Kill();
                    else if (asked.Add(process.Id))
                        process.CloseMainWindow();
                }
            }

            if (!isRunning)
                return;
        }
    }

    private static bool IsFromFolder(Process process)
    {
        try
        {
            return Path.Combine(Folder, UpdatePackage.Program).Equals(process.MainModule?.FileName, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception e) when (e is Win32Exception or InvalidOperationException)
        {
            // The process ended in the meantime.
            return false;
        }
    }

    /// <summary>A virus scanner can block the new program, although the update itself was successful.</summary>
    private static int StartOrbisPro()
    {
        try
        {
            using var program = Process.Start(new ProcessStartInfo(Path.Combine(Folder, UpdatePackage.Program)) { WorkingDirectory = Folder, UseShellExecute = true });
            return 0;
        }
        catch (Win32Exception e)
        {
            Log($"OrbisPro could not be started: {e.Message}");
            TaskDialog.Show(Texts.NotStarted, e.Message, isError: true, Texts.Close);
            return 1;
        }
    }

    private static void CleanUp()
    {
        try
        {
            WorkFolder.Clear();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // OrbisPro deletes the rest at its next start.
            Log($"The downloaded files could not be deleted: {e.Message}");
        }
    }

    private static string Describe(Exception e) => e switch
    {
        HttpRequestException or HttpIOException or TimeoutException => Texts.Offline,
        UpdateNotReadyException => Texts.NotReady,
        UpdateIncompleteException => Texts.Incomplete,
        InvalidDataException => Texts.Damaged,
        Win32Exception error => Texts.RuntimeFailed(error.NativeErrorCode),
        _ => e.Message
    };

    private static void Log(string text)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogFile)!);
            File.AppendAllText(LogFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {text}{Environment.NewLine}");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // The update does not depend on its log.
        }
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient(Connection.CreateHandler()) { Timeout = Timeout.InfiniteTimeSpan };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("OrbisPro");
        return client;
    }

    private sealed class Download(string heading, string name) : IProgress<DownloadState>
    {
        public void Report(DownloadState value) =>
            TaskDialog.Report(new Progress(heading, Texts.Downloading(name, value), value.Total > 0 ? 100.0 * value.Done / value.Total : null));
    }
}
