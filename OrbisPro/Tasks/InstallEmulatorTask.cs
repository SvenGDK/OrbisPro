using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Windows.Media;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Updates;

namespace OrbisPro.Tasks;

/// <summary>
/// Downloads the newest version of an emulator and installs it. Settings, saved games and BIOS files stay, and the old
/// version returns after an error.
/// </summary>
internal sealed class InstallEmulatorTask : BackgroundTask
{
    private const int SearchDepth = 2;

    private readonly string _workFolder;

    public InstallEmulatorTask(Emulator emulator, ImageSource? picture) : base(emulator.Name, picture)
    {
        Emulator = emulator;
        _workFolder = WorkFolderOf(emulator);
        Status = Loc.T("Emulators.Searching");
        Detail = emulator.Website;
    }

    public Emulator Emulator { get; }

    /// <summary>True while a game runs in the emulator.</summary>
    public static bool IsInUse(Emulator emulator) => GameSession.Current.Program is { } program && InstalledPrograms.IsBelow(program, emulator.Folder);

    /// <summary>Undoes installations that a power cut has interrupted, and deletes files that were still in use.</summary>
    public static void CleanUp()
    {
        foreach (var emulator in EmulatorCatalog.All.Where(emulator => Directory.Exists(WorkFolderOf(emulator))))
            CleanUp(emulator);
    }

    private static void CleanUp(Emulator emulator)
    {
        try
        {
            new UpdateFolder(emulator.Folder, WorkFolderOf(emulator)).Clear();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"The files of the last installation of {emulator.Name} could not be deleted", e);
        }
    }

    protected override async Task WorkAsync(CancellationToken stop)
    {
        var folder = new UpdateFolder(Emulator.Folder, _workFolder);
        if (!folder.Clear())
            throw new IOException(Loc.F("Emulators.InUse", Emulator.Name));

        var release = await Emulator.Source.FindAsync(stop);
        folder.Create();
        try
        {
            var archive = Path.Combine(_workFolder, release.FileName);
            StartPart(release.Address);
            await new FileDownload(release.Address, archive, release.Size, Report, () => Status = Loc.T("Task.Reconnecting")).RunAsync(stop);
            await CheckAsync(archive, release.Sha256, stop);

            StartPart(Loc.F("Emulators.Unpacking", release.FileName));
            Archives.Extract(archive, folder.Files, Report, stop);
            stop.ThrowIfCancellationRequested();
            Install(folder, release);
            Detail = Emulator.Website;
        }
        finally
        {
            // Files of a running emulator stay until the next start of OrbisPro.
            CleanUp(Emulator);
        }
    }

    /// <exception cref="InvalidDataException">The download is damaged.</exception>
    private static async Task CheckAsync(string file, string checksum, CancellationToken stop)
    {
        if (checksum.Length == 0)
            return;

        await using var content = File.OpenRead(file);
        if (!Convert.ToHexString(await SHA256.HashDataAsync(content, stop)).Equals(checksum, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(Loc.T("Update.Damaged"));
    }

    private void Install(UpdateFolder folder, EmulatorRelease release)
    {
        var source = FindProgramFolder(folder.Files, SearchDepth) ?? throw new InvalidDataException(Loc.F("Emulators.WrongFile", release.FileName));
        var files = Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories).Select(file => Path.GetRelativePath(source, file)).ToArray();
        var before = EmulatorVersions.Find(Emulator)?.Files ?? [];
        var isNew = !Emulator.IsInstalled;

        // The user can start a game while the download is running.
        if (IsInUse(Emulator))
            throw new IOException(Loc.F("Emulators.InUse", Emulator.Name));

        Directory.CreateDirectory(Emulator.Folder);
        FileChange[] changes =
        [
            .. files.Select(name => new FileChange(name, File.Exists(Path.Combine(Emulator.Folder, name)), IsObsolete: false)).Where(change => !change.Exists || !Emulator.IsUserFile(change.Name)),
            .. before.Except(files, StringComparer.OrdinalIgnoreCase).Where(name => File.Exists(Path.Combine(Emulator.Folder, name)) && !Emulator.IsUserFile(name))
                .Select(name => new FileChange(name, Exists: true, IsObsolete: true))
        ];
        try
        {
            folder.Install(source, changes);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Error($"{Emulator.Name} could not be installed", e);
            throw new IOException(Loc.F("Emulators.InUse", Emulator.Name), e);
        }

        Emulator.PrepareInstallation(isNew);
        EmulatorVersions.Save(Emulator, release, files);
        Log.Info($"Installed {Emulator.Name} {release.Version}");
    }

    /// <summary>Some archives contain a folder with the name of the version.</summary>
    private string? FindProgramFolder(string folder, int depth) =>
        Emulator.HasProgramIn(folder) ? folder
        : depth > 0 ? Directory.EnumerateDirectories(folder).Select(subfolder => FindProgramFolder(subfolder, depth - 1)).FirstOrDefault(found => found is not null)
        : null;

    /// <summary>Lies on the drive of OrbisPro, so the finished files only have to be moved.</summary>
    private static string WorkFolderOf(Emulator emulator) => Path.Combine(AppPaths.Cache, "Emulators", Path.GetFileName(emulator.Folder));
}
