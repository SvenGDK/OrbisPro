using System.IO;
using OrbisPro.Config;
using OrbisPro.Localization;
using OrbisPro.Models;

namespace OrbisPro.Emulators;

/// <summary>All supported emulators.</summary>
internal static class EmulatorCatalog
{
    public static Epsxe Epsxe { get; } = new();
    public static Pcsx2 Pcsx2 { get; } = new();
    public static Rpcs3 Rpcs3 { get; } = new();
    public static ShadPs4 ShadPs4 { get; } = new();
    public static KytyPs5 KytyPs5 { get; } = new();
    public static SharpEmu SharpEmu { get; } = new();
    public static Ppsspp Ppsspp { get; } = new();
    public static Vita3K Vita3K { get; } = new();
    public static Dolphin Dolphin { get; } = new();
    public static Fusion Fusion { get; } = new();
    public static Mednafen Mednafen { get; } = new();
    public static Xemu Xemu { get; } = new();
    public static Xenia Xenia { get; } = new();
    public static Flycast Flycast { get; } = new();

    /// <summary>The first emulator for a console is preferred, unless the user has chosen another one.</summary>
    public static IReadOnlyList<Emulator> All { get; } =
        [Epsxe, Pcsx2, Rpcs3, ShadPs4, SharpEmu, KytyPs5, Ppsspp, Vita3K, Dolphin, Fusion, Mednafen, Flycast, Xemu, Xenia];

    /// <summary>Installed emulators for a console with the preferred one first, or the one to install when there is none.</summary>
    /// <param name="extension">Only emulators that can open this file type, for example ".iso".</param>
    public static IReadOnlyList<Emulator> For(string platform, string? extension = null)
    {
        var preferred = AppSettings.Current.PreferredEmulator(platform);
        var suitable = All.Where(emulator => emulator.Platforms.Contains(platform)).OrderByDescending(emulator => emulator.Name == preferred).ToArray();
        if (extension is not null && suitable.Where(emulator => emulator.Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase)).ToArray() is { Length: > 0 } matching)
            suitable = matching;

        var installed = suitable.Where(emulator => emulator.IsInstalled).ToArray();
        return installed.Length > 0 ? installed : [.. suitable.Take(1)];
    }

    /// <summary>Emulator that starts a file.</summary>
    /// <param name="name">Emulator that the user has chosen for this game, or empty.</param>
    /// <exception cref="LaunchException">No emulator supports the console.</exception>
    public static Emulator Choose(string platform, string file, string name = "") =>
        For(platform, Path.GetExtension(file)).OrderByDescending(emulator => emulator.Name == name).FirstOrDefault()
        ?? throw new LaunchException(Loc.F("Start.UnknownPlatform", GamePlatform.FullName(platform)));
}
