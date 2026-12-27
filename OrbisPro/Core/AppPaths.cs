using System.IO;

namespace OrbisPro.Core;

/// <summary>All folders and files OrbisPro works with. Everything lives next to OrbisPro.exe.</summary>
internal static class AppPaths
{
    /// <summary>
    /// Folder that contains System, Apps, Games and Assets.
    /// ORBISPRO_DATA lets developers run a fresh build against the data folders of an existing installation.
    /// </summary>
    public static string Root { get; } = ResolveRoot();

    public static string System { get; } = Path.Combine(Root, "System");
    public static string Emulators { get; } = Path.Combine(System, "Emulators");
    public static string Backgrounds { get; } = Path.Combine(System, "Backgrounds");
    public static string DefaultDownloads { get; } = Path.Combine(System, "Downloads");
    public static string Logs { get; } = Path.Combine(System, "Logs");
    public static string Cache { get; } = Path.Combine(System, "Cache");
    public static string WebViewData { get; } = Path.Combine(System, "WebView2");
    public static string Games { get; } = Path.Combine(Root, "Games");
    public static string GameIcons { get; } = Path.Combine(Root, "Assets", "GameIcons");
    public static string GameBackgrounds { get; } = Path.Combine(Root, "Assets", "GameBackgrounds");

    public static string SettingsFile { get; } = Path.Combine(System, "Settings.ini");
    public static string FoldersFile { get; } = Path.Combine(System, "Folders.json");
    public static string AppsFile { get; } = Path.Combine(Root, "Apps", "AppsList.json");
    public static string GamesFile { get; } = Path.Combine(Games, "GamesList.json");

    /// <summary>ROM folders that are created on the first run.</summary>
    public static readonly string[] RomFolders =
    [
        "PS1", "PS2", "PS3", "PS4", "PS5", "PSP", "PSVita", "NES", "SNES", "GameBoy", "GBA", "VirtualBoy", "GameCube", "Wii",
        "SMS", "GameGear", "MegaDrive", "32X", "MegaCD", "Saturn", "Dreamcast", "PCEngine", "NeoGeoPocket", "Lynx", "WonderSwan",
        "Xbox", "Xbox360"
    ];

    public static void EnsureFolders()
    {
        foreach (var folder in (string[])[System, Emulators, Backgrounds, DefaultDownloads, Logs, Cache, Path.GetDirectoryName(AppsFile)!, Games])
            Directory.CreateDirectory(folder);
    }

    public static void EnsureRomFolders()
    {
        foreach (var name in RomFolders)
            Directory.CreateDirectory(Path.Combine(Games, name));
    }

    private static string ResolveRoot()
    {
        var overridden = Environment.GetEnvironmentVariable("ORBISPRO_DATA");
        return Path.TrimEndingDirectorySeparator(
            !string.IsNullOrWhiteSpace(overridden) && Directory.Exists(overridden)
                ? Path.GetFullPath(overridden)
                : AppContext.BaseDirectory);
    }
}
