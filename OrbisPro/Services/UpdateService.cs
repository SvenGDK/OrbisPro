using System.IO;
using OrbisPro.Core;
using OrbisPro.Updates;

namespace OrbisPro.Services;

/// <param name="Changes">List of changes in Markdown, or empty.</param>
internal sealed record UpdateInfo(Version Version, string Changes);

/// <summary>Finds and installs new versions from the repository on GitHub.</summary>
internal static class UpdateService
{
    private static readonly UpdateFolder WorkFolder = new(AppContext.BaseDirectory);
    private static readonly CancellationTokenSource StopCleaning = new();
    private static Task _cleaning = Task.CompletedTask;

    public static UpdateSource Source { get; set; } = new(Http.Downloads);

    /// <summary>True while files are replaced. OrbisPro must not close at this moment.</summary>
    public static bool IsInstalling { get; private set; }

    public static Version CurrentVersion { get; } = UpdateSource.Normalize(typeof(UpdateService).Assembly.GetName().Version ?? new Version(0, 0, 0));

    /// <summary>OrbisProUpdate.exe uses the same working folder.</summary>
    public static bool IsUpdaterRunning
    {
        get
        {
            if (!Mutex.TryOpenExisting(UpdateFolder.UpdaterName, out var updater))
                return false;
            updater.Dispose();
            return true;
        }
    }

    /// <summary>Returns null when the installed version is the newest one.</summary>
    /// <exception cref="System.Net.Http.HttpRequestException">GitHub cannot be reached.</exception>
    /// <exception cref="InvalidDataException">The answer is not a version.</exception>
    public static async Task<UpdateInfo?> CheckAsync(CancellationToken stop)
    {
        var version = await Source.ReadVersionAsync(stop);
        if (version <= CurrentVersion)
            return null;

        try
        {
            return new UpdateInfo(version, await Source.ReadChangesAsync(CurrentVersion, version, stop) ?? string.Empty);
        }
        catch (Exception e) when (Http.IsNetworkError(e))
        {
            // The update does not need the list.
            Log.Warn("The list of changes could not be read", e);
            return new UpdateInfo(version, string.Empty);
        }
    }

    /// <summary>Downloads a new version, and the .NET Desktop Runtime when it needs a newer one.</summary>
    /// <param name="download">Receives the progress of each download from 0 to 1.</param>
    /// <param name="runtime">Called with the version before the .NET Desktop Runtime is installed.</param>
    /// <exception cref="InvalidDataException">The download is damaged.</exception>
    /// <exception cref="UpdateNotReadyException">GitHub still offers the old package.</exception>
    public static async Task<UpdatePackage> PrepareAsync(UpdateInfo update, IProgress<double> download, Action<Version> runtime, CancellationToken stop)
    {
        // The rest of the last update may still be waiting for its next attempt.
        await StopCleaning.CancelAsync();
        await _cleaning;

        var progress = new Progress<DownloadState>(state => download.Report(state.Total > 0 ? Math.Min(1, (double)state.Done / state.Total) : 0));
        if (!await Task.Run(WorkFolder.Clear, stop))
            throw new IOException(Localization.Loc.T("Update.InUse"));

        WorkFolder.Create();
        await Source.DownloadPackageAsync(WorkFolder.Package, progress, stop);
        var package = await Task.Run(() => UpdatePackage.Extract(WorkFolder.Package, WorkFolder.Files, update.Version), stop);

        if (DotNetRuntime.FindMissing(package.Folder) is { } missing)
        {
            Log.Info($"OrbisPro {update.Version} needs the .NET Desktop Runtime {missing}");
            runtime(missing);
            await Source.DownloadAsync(DotNetRuntime.AddressOf(missing), WorkFolder.Runtime, progress, stop);
            await DotNetRuntime.InstallAsync(WorkFolder.Runtime, missing);
        }

        return package;
    }

    /// <summary>Replaces the program files. The old ones are still in use and are deleted at the next start.</summary>
    /// <exception cref="UpdateIncompleteException">The update failed, and the old version could not be restored completely.</exception>
    public static void Install(UpdatePackage package)
    {
        IsInstalling = true;
        try
        {
            WorkFolder.Install(package);
            Log.Info("Update installed");
        }
        finally
        {
            IsInstalling = false;
        }
    }

    /// <summary>Returns to the version before an interrupted update, for example after a power cut.</summary>
    /// <returns>True when OrbisPro has to start again, because it already uses files of the other version.</returns>
    public static bool RestoreInterrupted()
    {
        if (!WorkFolder.WasInterrupted || IsUpdaterRunning)
            return false;

        Log.Warn("The last update was interrupted. OrbisPro returns to the version before it.");
        try
        {
            return WorkFolder.Restore();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Error("The version before the update could not be restored", e);
            return false;
        }
    }

    /// <summary>
    /// Deletes what the last update left behind. The old program can still be closing and hold its files, so this tries it
    /// several times.
    /// </summary>
    public static void CleanUp() => _cleaning = CleanUpAsync(StopCleaning.Token);

    private static async Task CleanUpAsync(CancellationToken stop)
    {
        const int maximumAttempts = 5;
        try
        {
            for (var attempt = 1; attempt <= maximumAttempts && !IsUpdaterRunning; attempt++)
            {
                try
                {
                    if (await Task.Run(WorkFolder.Clear, stop))
                        return;
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    Log.Warn("Files of the last update could not be deleted", e);
                }

                await Task.Delay(TimeSpan.FromSeconds(attempt), stop);
            }
        }
        catch (OperationCanceledException)
        {
            // A new update starts and cleans up first.
        }
    }
}
