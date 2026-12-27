using System.Diagnostics;
using System.IO;
using OrbisPro.Emulators;
using OrbisPro.Localization;
using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>Everything needed to start and follow a game.</summary>
/// <param name="Folder">Folder of the game or emulator.</param>
/// <param name="MayRestart">The program can close and start again through a game store.</param>
/// <param name="FillScreen">The program starts in a window that OrbisPro puts over the whole screen.</param>
/// <param name="InstallationFolder">The emulator first copies the game into this new folder, which can take minutes.</param>
internal sealed record LaunchPlan(ProcessStartInfo StartInfo, string? Folder, bool MayRestart = false, bool FillScreen = false, string? InstallationFolder = null);

/// <summary>Decides how library entries and files are started.</summary>
internal static class GameLauncher
{
    /// <exception cref="LaunchException">The file or the emulator is missing.</exception>
    public static LaunchPlan Prepare(LibraryItem item)
    {
        var path = item.ExecutablePath;
        if (!File.Exists(path))
            throw new LaunchException(Loc.F("Start.FileMissing", path));

        if (!item.IsGame || item.Platform == GamePlatform.Pc)
        {
            var folder = Path.GetDirectoryName(path);
            return new LaunchPlan(new ProcessStartInfo(path) { WorkingDirectory = folder, UseShellExecute = true }, folder, item.IsGame);
        }

        return PrepareFile(EmulatorCatalog.Choose(item.Platform, path, item.Emulator), path, item.Platform);
    }

    /// <exception cref="LaunchException">The emulator or its BIOS is missing.</exception>
    public static LaunchPlan PrepareFile(Emulator emulator, string file, string platform) =>
        new(emulator.CreateStart(file, platform), emulator.Folder, FillScreen: emulator.NeedsFillScreen, InstallationFolder: emulator.FindInstallationFolder(file));

    /// <exception cref="LaunchException">No installed emulator can read the disc.</exception>
    public static LaunchPlan PrepareDisc(InsertedDisc disc)
    {
        var platform = GamePlatform.FullName(disc.Platform);
        var emulators = EmulatorCatalog.For(disc.Platform);
        var emulator = emulators.FirstOrDefault(emulator => emulator.CanReadDisc(disc.Platform))
                       ?? throw new LaunchException(Loc.F("Disc.NotSupported", platform));
        return new LaunchPlan(emulator.CreateDiscStart(disc.Root, disc.Platform), emulator.Folder, FillScreen: emulator.NeedsFillScreen);
    }

    /// <summary>True when the disc must be copied to the PC first, because no emulator reads it from the drive.</summary>
    public static bool NeedsCopy(InsertedDisc disc) =>
        disc.Platform is GamePlatform.Saturn or GamePlatform.PcEngine or GamePlatform.MegaCd
        && !EmulatorCatalog.For(disc.Platform).Any(emulator => emulator.IsInstalled && emulator.CanReadDisc(disc.Platform));
}
