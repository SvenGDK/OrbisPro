using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.Json;
using OrbisPro.Config;
using OrbisPro.Core;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;

namespace OrbisPro.Emulators;

internal sealed class Dolphin : Emulator
{
    private const string PortableFile = "portable.txt";

    public override string Name => "Dolphin";
    protected override string FolderName => "Dolphin";
    protected override string[] ProgramNames => ["Dolphin.exe"];
    public override string[] Platforms => [GamePlatform.GameCube, GamePlatform.Wii];
    public override string[] Extensions => [".gcm", ".iso", ".tgc", ".wbfs", ".ciso", ".gcz", ".wia", ".rvz", ".dol", ".elf", ".m3u", ".wad"];
    public override string Website => "https://dolphin-emu.org";
    public override EmulatorSource Source { get; } =
        new WebsiteSource("https://dolphin-emu.org/update/latest/beta", @"""shortrev"": ""(?<version>[^""]+)"".*?""(?<file>https://[^""]+-x64\.7z)""");
    protected override bool NeedsVisualCpp => true;
    protected override string[] UserFiles => [PortableFile];

    public string SettingsFolder => Path.Combine(
        File.Exists(Path.Combine(Folder, PortableFile))
            ? Path.Combine(Folder, "User")
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Dolphin Emulator"), "Config");

    public override void PrepareInstallation(bool isNew)
    {
        if (isNew)
            File.WriteAllText(Path.Combine(Folder, PortableFile), string.Empty);
    }

    /// <summary>
    /// At its first start, Dolphin asks for the permission to send statistics. This question would lie over the game, so it is
    /// left out and nothing is sent.
    /// </summary>
    protected override void AddFile(ProcessStartInfo info, string file, string platform) =>
        Add(info, "-b", "-C", "Dolphin.Display.Fullscreen=True", "-C", "Dolphin.Interface.ConfirmStop=False", "-C", "Dolphin.Analytics.PermissionAsked=True", "-e", file);
}

internal sealed class Fusion : Emulator
{
    /// <summary>Settings with the folders of saved games, states, patches and pictures.</summary>
    private static readonly string[] FolderKeys =
        ["SRMFiles", "BRMFiles", "SxMFiles", "StateFiles", "SMSStateFiles", "SCDStateFiles", "PatchFiles", "SMSPatchFiles", "GGPatchFiles", "ScreenshotPath"];

    public override string Name => "Kega Fusion";
    protected override string FolderName => "Fusion";
    protected override string[] ProgramNames => ["Fusion.exe"];
    public override string[] Platforms => [GamePlatform.MegaDrive, GamePlatform.Sega32X, GamePlatform.MegaCd, GamePlatform.MasterSystem, GamePlatform.GameGear];
    public override string[] Extensions => [".bin", ".smd", ".32x", ".gen", ".md", ".sms", ".gg", ".sg", ".sc", ".cue", ".iso"];
    public override string Website => "https://segaretro.org/Kega_Fusion";
    public override EmulatorSource Source { get; } = new FinalSource(new EmulatorRelease("3.64", "3.64", "https://retrocdn.net/images/6/6c/Fusion364.7z", 268324,
        "12a2757c2c16e85631e7950b28354b4dae77a845aa3dc2dd7664077ec3f7f381"));

    public override bool NeedsFillScreen => true;

    public string SettingsFile => Path.Combine(Folder, "Fusion.ini");

    public override bool CanReadDisc(string platform) => platform == GamePlatform.MegaCd;

    protected override void AddWindow(ProcessStartInfo info)
    {
        const int width = 960, height = 720;
        UseWindow(width, height);
    }

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        UseScreen(info);

        // Fusion reads the command line itself and only knows paths in simple quotes.
        var console = platform switch
        {
            GamePlatform.Sega32X => "-32x ",
            GamePlatform.MegaCd => "-scd ",
            GamePlatform.GameGear => "-gg ",
            GamePlatform.MasterSystem => "-sms ",
            GamePlatform.MegaDrive => "-gen ",
            _ => ""
        };
        info.Arguments = $"{console}\"{AnsiPath(file)}\"";
    }

    protected override void AddDisc(ProcessStartInfo info, string root, string platform)
    {
        if (OpticalDrive.ReadAddress(root) is not var (port, target, unit))
            throw new LaunchException(Loc.F("Disc.NotReadable", root));

        var settings = IniDocument.Load(SettingsFile);
        settings.Set("", "DefaultDrive", string.Create(CultureInfo.InvariantCulture, $"{port}:{target}:{unit} CD-ROM"));
        settings.Save();
        UseScreen(info);
        info.Arguments = "-scd";
    }

    /// <summary>Prepares a window with the proportions of the screen. Fusion cannot draw more than 2048 pixels.</summary>
    private void UseScreen(ProcessStartInfo info)
    {
        const double maximum = 1920;
        int width = Native.GetSystemMetrics(0), height = Native.GetSystemMetrics(1);
        var scale = Math.Min(1, maximum / Math.Max(width, height));
        IgnoreDisplayScaling(info);
        UseWindow((int)Math.Round(width * scale), (int)Math.Round(height * scale));
    }

    /// <summary>
    /// The fullscreen mode of Fusion shows an error or a black picture on many PCs with Windows 10 and 11, and its compatible
    /// video mode needs a desktop with 16-bit colors.
    /// </summary>
    private void UseWindow(int width, int height)
    {
        var settings = IniDocument.Load(SettingsFile);
        settings.Set("", "FullScreen", "0");
        settings.Set("", "ForceCompatibleGFX", "0");
        settings.Set("", "DWindowSize", string.Create(CultureInfo.InvariantCulture, $"{height % 256},{height / 256},{width % 256},{width / 256}"));
        RepairFolders(settings);
        settings.Save();
    }

    /// <summary>
    /// Fusion loses every saved game without a message when its folder does not exist, for example after OrbisPro was moved.
    /// The settings in older packages even contained the folder of another PC. Fusion normally saves beside its program, and
    /// "." always means this place.
    /// </summary>
    private void RepairFolders(IniDocument settings)
    {
        foreach (var key in FolderKeys)
        {
            if (settings.Get("", key) is { } folder && (folder.Length == 0 || !Directory.Exists(Path.Combine(Folder, folder))))
                settings.Set("", key, ".");
        }
    }

    public override string? FindProblem(string platform)
    {
        if (platform != GamePlatform.MegaCd)
            return null;

        var settings = IniDocument.Load(SettingsFile);
        return ((string[])["SCDUSABIOS", "SCDJAPBIOS", "SCDEURBIOS"]).Any(key => settings.Get("", key) is { Length: > 0 } file && File.Exists(file))
            ? null
            : Loc.F("Start.MegaCdBiosMissing", Name);
    }
}

/// <summary>Version 0.9 is part of the OrbisPro package. Saturn games need version 1.21 or later.</summary>
internal sealed class Mednafen : Emulator
{
    private const string OldSettingsName = "mednafen-09x.cfg";

    public override string Name => "Mednafen";
    protected override string FolderName => "mednafen";
    protected override string[] ProgramNames => ["mednafen.exe"];

    public override string[] Platforms =>
    [
        GamePlatform.Nes, GamePlatform.Snes, GamePlatform.GameBoy, GamePlatform.GameBoyAdvance, GamePlatform.VirtualBoy, GamePlatform.PcEngine,
        GamePlatform.Saturn, GamePlatform.NeoGeoPocket, GamePlatform.Lynx, GamePlatform.WonderSwan,
        GamePlatform.MegaDrive, GamePlatform.MasterSystem, GamePlatform.GameGear, GamePlatform.Ps1
    ];

    public override string[] Extensions =>
    [
        ".nes", ".fds", ".unf", ".unif", ".smc", ".sfc", ".swc", ".fig", ".gb", ".gbc", ".cgb", ".gba", ".agb", ".vb", ".vboy", ".pce", ".sgx",
        ".ngp", ".ngc", ".lnx", ".ws", ".wsc", ".sms", ".gg", ".md", ".smd", ".bin", ".cue", ".ccd", ".toc", ".m3u"
    ];

    public override string Website => "https://mednafen.github.io";
    public override EmulatorSource Source { get; } =
        new WebsiteSource("https://mednafen.github.io/releases/", @"href=""(?<file>[^""]+/mednafen-(?<version>[\d.]+)-win64\.zip)""");
    public override string? UpdateNote => IsInstalled && IsOld ? "Emulators.NoteMednafen" : null;

    protected override string? WindowProgram => null;

    /// <summary>True for version 0.9, which uses other settings and can read discs directly.</summary>
    public bool IsOld
    {
        get
        {
            // Version 0.9 brings the library SDL 1.2, newer versions use SDL 2. Its files stay when a new version is copied over it.
            if (File.Exists(Path.Combine(Folder, "SDL2.dll")) || File.Exists(Path.Combine(Folder, "mednafen.cfg")))
                return false;

            return File.Exists(Path.Combine(Folder, OldSettingsName)) || File.Exists(Path.Combine(Folder, "SDL.dll"));
        }
    }

    public string SettingsFile => Path.Combine(Folder, IsOld ? OldSettingsName : "mednafen.cfg");

    public string FirmwareFolder
    {
        get
        {
            var folder = MednafenDocument.Load(SettingsFile).Get("", "filesys.path_firmware");
            return Path.Combine(Folder, string.IsNullOrWhiteSpace(folder) ? "firmware" : folder);
        }
    }

    public override bool CanReadDisc(string platform) => IsOld && platform == GamePlatform.PcEngine;

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        CheckBios(platform, Path.GetExtension(file));
        AddOptions(info, platform);
        Add(info, IsOld ? AnsiPath(file) : file);
    }

    protected override void AddDisc(ProcessStartInfo info, string root, string platform)
    {
        CheckBios(platform, ".cue");
        AddOptions(info, platform);
        Add(info, "-physcd", $@"\\.\{root[..2]}");
    }

    public override string? FindProblem(string platform) => FindProblem(platform, "");

    /// <param name="extension">File type of the game, because some consoles only need a BIOS for discs. Empty when it is unknown.</param>
    private string? FindProblem(string platform, string extension)
    {
        if (platform == GamePlatform.Saturn && IsOld)
            return Loc.F("Start.SaturnVersion", Folder, Website);

        (string Key, string File)[] files = platform switch
        {
            GamePlatform.Ps1 => [("psx.bios_jp", "scph5500.bin"), ("psx.bios_na", "scph5501.bin"), ("psx.bios_eu", "scph5502.bin")],
            GamePlatform.Saturn => [("ss.bios_jp", "sega_101.bin"), ("ss.bios_na_eu", "mpr-17933.bin")],
            GamePlatform.PcEngine when extension.ToLowerInvariant() is ".cue" or ".ccd" or ".toc" or ".m3u" => [("pce.cdbios", "syscard3.pce")],
            GamePlatform.Nes when extension.Equals(".fds", StringComparison.OrdinalIgnoreCase) => [("", "disksys.rom")],
            GamePlatform.Lynx => [("", "lynxboot.img")],
            _ => []
        };
        if (files.Length == 0)
            return null;

        // Older versions also looked in the main folder, and Mednafen still does.
        var settings = MednafenDocument.Load(SettingsFile);
        var names = files.Select(entry => entry.Key.Length > 0 && settings.Get("", entry.Key) is { Length: > 0 } name ? name : entry.File);
        return names.Any(name => File.Exists(Path.Combine(FirmwareFolder, name)) || File.Exists(Path.Combine(Folder, name)))
            ? null
            : MissingBios(Name, Loc.List(files.Select(entry => entry.File)), FirmwareFolder);
    }

    /// <summary>Without its BIOS, Mednafen closes at once and does not show a message.</summary>
    private void CheckBios(string platform, string extension)
    {
        if (FindProblem(platform, extension) is { } problem)
            throw new LaunchException(problem);
    }

    private void AddOptions(ProcessStartInfo info, string platform)
    {
        IgnoreDisplayScaling(info);

        // Another program may have set HOME, and Mednafen would then look for its files there.
        info.Environment["MEDNAFEN_HOME"] = Folder;
        Add(info, "-video.fs", "1");
        if (ModuleOf(platform) is { } module)
            Add(info, "-force_module", module);
    }

    private static string? ModuleOf(string platform) => platform switch
    {
        GamePlatform.Nes => "nes",
        GamePlatform.Snes => "snes",
        GamePlatform.GameBoy => "gb",
        GamePlatform.GameBoyAdvance => "gba",
        GamePlatform.VirtualBoy => "vb",
        GamePlatform.PcEngine => "pce",
        GamePlatform.Saturn => "ss",
        GamePlatform.NeoGeoPocket => "ngp",
        GamePlatform.Lynx => "lynx",
        GamePlatform.WonderSwan => "wswan",
        GamePlatform.MegaDrive => "md",
        GamePlatform.MasterSystem => "sms",
        GamePlatform.GameGear => "gg",
        GamePlatform.Ps1 => "psx",
        _ => null
    };
}

/// <summary>Plays games of the first Xbox. It is based on QEMU, which its options show.</summary>
internal sealed class Xemu : Emulator
{
    private const string FilesSection = "sys.files";
    private const string BootRom = "mcpx_1.0.bin", FlashRom = "Complex_4627.bin", HardDisk = "xbox_hdd.qcow2";

    public override string Name => "xemu";
    protected override string FolderName => "xemu";
    protected override string[] ProgramNames => ["xemu.exe"];
    public override string[] Platforms => [GamePlatform.Xbox];
    public override string[] Extensions => [".iso"];
    public override string Website => "https://xemu.app";
    public override EmulatorSource Source { get; } = new GitHubSource("xemu-project/xemu", @"^xemu-[\d.]+-windows-x86_64\.zip$");

    /// <summary>xemu prefers the file beside its program. Without it, it uses the folder of the user.</summary>
    public string SettingsFile
    {
        get
        {
            var own = Path.Combine(Folder, "xemu.toml");
            var user = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "xemu", "xemu", "xemu.toml");
            return File.Exists(own) || !File.Exists(user) ? own : user;
        }
    }

    /// <summary>The console only starts with all three files.</summary>
    public override string? FindProblem(string platform)
    {
        var missing = FindFiles(IniDocument.LoadToml(SettingsFile)).Where(file => file.Name is null).Select(file => file.UsualName).ToArray();
        return missing.Length > 0 ? Loc.F("Start.FilesMissing", Name, Loc.List(missing), Folder) : null;
    }

    protected override void AddWindow(ProcessStartInfo info) => PrepareSettings();

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        PrepareSettings();
        HideHomeButton(info);
        Add(info, "-full-screen", "-dvd_path", DiscOf(file));
    }

    /// <summary>
    /// Describes the disc for QEMU. It has to begin behind the film for DVD players that is part of complete images. In this
    /// form, special characters are written as numbers, because xemu does not understand them in a usual path.
    /// </summary>
    private static string DiscOf(string file) => string.Create(CultureInfo.InvariantCulture,
        $$$"""json:{"driver":"raw","offset":{{{DiscImage.FindXboxFiles(file)}}},"file":{"driver":"file","filename":"{{{JsonEncodedText.Encode(file.Replace('\\', '/'))}}}"}}""");

    /// <summary>Enters the files of the console. The welcome page would hold back every game.</summary>
    private void PrepareSettings()
    {
        var settings = IniDocument.LoadToml(SettingsFile);

        // The window for updates would lie over the game and cannot be closed with a gamepad.
        if (settings.Get("general", "show_welcome") is null)
            settings.Set("general.updates", "check", "false");
        settings.Set("general", "show_welcome", "false");

        // xemu stores this file with its full path, which is wrong after OrbisPro was moved. Without a path it uses the one beside its settings.
        if (settings.Get(FilesSection, "eeprom_path") is { Length: > 0 } eeprom && !File.Exists(Path.Combine(Folder, eeprom)))
            settings.Set(FilesSection, "eeprom_path", string.Empty);

        foreach (var (key, name, _) in FindFiles(settings))
        {
            if (name is not null)
                settings.Set(FilesSection, key, name);
        }

        settings.Save();
    }

    /// <summary>
    /// Finds the start program and the BIOS of the console and its hard disk. Files chosen in xemu stay. The names have no
    /// folder, so they are still correct after OrbisPro was moved.
    /// </summary>
    private IEnumerable<(string Key, string? Name, string UsualName)> FindFiles(IniDocument settings)
    {
        const long bootSize = 512, smallestFlash = 256 * 1024, largestFlash = 1024 * 1024;
        yield return Find("bootrom_path", BootRom, "mcpx*.bin", size => size == bootSize);
        yield return Find("flashrom_path", FlashRom, "*.bin", size => size is >= smallestFlash and <= largestFlash && size % smallestFlash == 0);
        yield return Find("hdd_path", HardDisk, "*.qcow2", size => size > 0);

        (string, string?, string) Find(string key, string usualName, string pattern, Func<long, bool> hasSize)
        {
            var chosen = settings.Get(FilesSection, key);
            if (!string.IsNullOrEmpty(chosen) && File.Exists(Path.Combine(Folder, chosen)))
                return (key, chosen, usualName);

            var found = Directory.Exists(Folder) ? new DirectoryInfo(Folder).EnumerateFiles(pattern).Where(file => hasSize(file.Length)).Select(file => file.Name).ToArray() : [];
            return (key, found.FirstOrDefault(name => name.Equals(usualName, StringComparison.OrdinalIgnoreCase)) ?? found.Order(StringComparer.OrdinalIgnoreCase).FirstOrDefault(), usualName);
        }
    }
}

internal sealed class Xenia : Emulator
{
    public override string Name => "Xenia";
    protected override string FolderName => "Xenia";
    protected override string[] ProgramNames => ["xenia_canary.exe", "xenia.exe"];
    public override string[] Platforms => [GamePlatform.Xbox360];
    public override string[] Extensions => [".iso", ".xex", ".zar", ""];
    public override string Website => "https://xenia.jp";
    public override EmulatorSource Source { get; } = new GitHubSource("xenia-canary/xenia-canary", @"^xenia_canary_windows\.(7z|zip)$", version: null);
    protected override bool NeedsVisualCpp => true;

    private bool IsOriginal => Program?.EndsWith("xenia.exe", StringComparison.OrdinalIgnoreCase) == true;

    public override string? UpdateNote => IsOriginal ? "Emulators.NoteXenia" : null;

    /// <summary>
    /// Xenia Canary keeps everything in its own folder. The original version uses the documents of the user, unless it is
    /// told otherwise. Settings that are there already stay in use.
    /// </summary>
    public string SettingsFile
    {
        get
        {
            var own = Path.Combine(Folder, IsOriginal ? "xenia.config.toml" : "xenia-canary.config.toml");
            var user = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Xenia", "xenia.config.toml");
            return IsOriginal && !File.Exists(own) && File.Exists(user) ? user : own;
        }
    }

    protected override void AddWindow(ProcessStartInfo info)
    {
        if (SettingsFile.StartsWith(Folder, StringComparison.OrdinalIgnoreCase))
            Add(info, "--portable=true");
    }

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        AddWindow(info);
        Add(info, "--fullscreen=true", file);
    }
}

internal sealed class Flycast : Emulator
{
    public override string Name => "Flycast";
    protected override string FolderName => "Flycast";
    protected override string[] ProgramNames => ["flycast.exe"];
    public override string[] Platforms => [GamePlatform.Dreamcast];
    public override string[] Extensions => [".cdi", ".gdi", ".chd", ".cue"];
    public override string Website => "https://github.com/flyinghead/flycast";
    public override EmulatorSource Source { get; } = new GitHubSource("flyinghead/flycast", "^flycast-win64-.*\\.zip$");

    public string SettingsFile => Path.Combine(Folder, "emu.cfg");

    /// <summary>PC drives only read discs in CD format. The outer area of original GD-ROMs, which contains the game, is out of reach.</summary>
    public override bool CanReadDisc(string platform) => platform == GamePlatform.Dreamcast;

    protected override void AddFile(ProcessStartInfo info, string file, string platform) => Add(info, "-config", "window:fullscreen=yes", file);

    protected override void AddDisc(ProcessStartInfo info, string root, string platform) => Add(info, "-config", "window:fullscreen=yes", root[..2]);
}
