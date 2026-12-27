using System.IO;
using System.Windows;
using System.Windows.Media;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;
using OrbisPro.Updates;

namespace OrbisPro.Tasks;

/// <summary>Extracts a PS4 or PS5 package into the folders of its emulator and adds the game to the library.</summary>
internal sealed class InstallPackageTask : BackgroundTask
{
    /// <summary>Everything is extracted next to the final folder first, so an error never destroys an installed game.</summary>
    private const string WorkEnding = ".installing";

    private readonly GamePackage _package;

    /// <param name="package">Unlocked package. It is closed when the task ends.</param>
    public InstallPackageTask(GamePackage package, ImageSource? picture) : base(package.Title, picture)
    {
        _package = package;
        Detail = Loc.F("Copy.FromTo", package.FilePath, package.TargetFolder);
    }

    /// <summary>Folder of the finished installation.</summary>
    public string TargetFolder => _package.TargetFolder;

    /// <summary>Undoes installations that a power cut has interrupted, and deletes files that were still in use.</summary>
    public static void CleanUp()
    {
        string[] places = [EmulatorCatalog.ShadPs4.GamesFolder, EmulatorCatalog.SharpEmu.GamesFolder, EmulatorCatalog.ShadPs4.AddOnFolder, EmulatorCatalog.SharpEmu.AddOnsFolder];
        try
        {
            // Add-ons have a folder for each game.
            foreach (var folder in places.Where(Directory.Exists).SelectMany(place => Directory.GetDirectories(place).Append(place)))
            {
                foreach (var unfinished in Directory.GetDirectories(folder, "*" + WorkEnding))
                    CleanUp(unfinished[..^WorkEnding.Length]);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn("The folders of the installed packages could not be read", e);
        }
    }

    private static void CleanUp(string target)
    {
        try
        {
            new UpdateFolder(target, target + WorkEnding).Clear();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"The files of the last installation of {target} could not be deleted", e);
        }
    }

    protected override async Task WorkAsync(CancellationToken stop)
    {
        var target = TargetFolder;
        var folder = new UpdateFolder(target, target + WorkEnding);
        try
        {
            if (!folder.Clear())
                throw new IOException(Loc.F("Pkg.InUse", Title, _package.Emulator.Name));

            DriveSpace.Check(Path.GetDirectoryName(_package.GameFolder)!, _package.Size);
            folder.Create();
            await _package.ExtractAsync(folder.Files, Report, stop);
            stop.ThrowIfCancellationRequested();
            await Task.Run(() => Install(folder), CancellationToken.None);
        }
        finally
        {
            _package.Dispose();
            await Task.Run(() => CleanUp(target), CancellationToken.None);
        }

        if (_package.Kind == PackageKind.Game)
            AddToLibrary(target);
    }

    private void Install(UpdateFolder folder)
    {
        if (!Directory.Exists(TargetFolder))
        {
            UpdateFolder.Do(TargetFolder, () => Directory.Move(folder.Files, TargetFolder));
            return;
        }

        var files = NamesIn(folder.Files);
        var obsolete = _package.ChangesGame ? [] : NamesIn(TargetFolder).Except(files, StringComparer.OrdinalIgnoreCase);
        try
        {
            folder.Install(folder.Files,
            [
                .. files.Select(name => new FileChange(name, File.Exists(Path.Combine(TargetFolder, name)), IsObsolete: false)),
                .. obsolete.Select(name => new FileChange(name, Exists: true, IsObsolete: true))
            ]);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Error($"{Title} could not be installed", e);
            throw new IOException(Loc.F("Pkg.InUse", Title, _package.Emulator.Name), e);
        }

        static string[] NamesIn(string folder) =>
            [.. Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Select(file => Path.GetRelativePath(folder, file))];
    }

    private void AddToLibrary(string folder)
    {
        var program = Path.Combine(folder, "eboot.bin");
        var item = new LibraryItem
        {
            Kind = LibraryKind.Game,
            Name = _package.Title,
            ExecutablePath = program,
            IconPath = GameMetadata.FindIconFile(program) ?? string.Empty,
            BackgroundPath = GameMetadata.FindBackgroundFile(program) ?? string.Empty,
            Platform = _package.Platform
        };
        Application.Current.Dispatcher.Invoke(() => LibraryStore.Current.Add(item));
    }
}
