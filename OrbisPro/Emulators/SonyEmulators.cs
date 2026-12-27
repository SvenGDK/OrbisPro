using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;
using OrbisPro.Config;
using OrbisPro.Core;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;
using OrbisPro.Updates;

namespace OrbisPro.Emulators;

internal sealed class Epsxe : Emulator
{
    private const string RegistryPath = @"Software\epsxe\config";

    public override string Name => "ePSXe";
    protected override string FolderName => "ePSXe";
    protected override string[] ProgramNames => ["ePSXe.exe"];
    public override string[] Platforms => [GamePlatform.Ps1];
    public override string[] Extensions => [".bin", ".iso", ".img", ".cue", ".ccd", ".mds", ".mdf", ".nrg", ".pbp", ".ecm", ".cdi"];
    public override string Website => "https://www.epsxe.com";
    public override EmulatorSource Source { get; } =
        new WebsiteSource("https://www.epsxe.com/download.php", @"<a href=""(?<file>[^""]+/ePSXe\d+\.zip)""><b>ePSXe v(?<version>[\d.]+) Windows");

    public static IConfigDocument Settings => new RegistryDocument(RegistryPath);

    public override bool CanReadDisc(string platform) => platform == GamePlatform.Ps1;

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        AddMissingSettings();
        IgnoreDisplayScaling(info);
        Add(info, "-nogui", "-fullscreen");
        AddBios(info);
        Add(info, "-loadiso", AnsiPath(file));
    }

    /// <summary>Without a file, ePSXe starts the disc in the drive from its settings.</summary>
    protected override void AddDisc(ProcessStartInfo info, string root, string platform)
    {
        AddMissingSettings();
        var settings = Settings;
        settings.Set("", "CdromPlugin", "W2KCDRCORE");
        settings.Set("", "CdromLetter", ((int)char.ToUpperInvariant(root[0])).ToString(CultureInfo.InvariantCulture));
        IgnoreDisplayScaling(info);
        Add(info, "-nogui", "-fullscreen");
        AddBios(info);
    }

    /// <summary>
    /// ePSXe only stores its display settings in an assistant that never appears when a game is started directly.
    /// Without them it divides by zero and closes.
    /// </summary>
    private static void AddMissingSettings()
    {
        const string standardRatio = "1";
        (string Key, string Value)[] defaults =
        [
            ("GPUResX", Native.GetSystemMetrics(0).ToString(CultureInfo.InvariantCulture)),
            ("GPUResY", Native.GetSystemMetrics(1).ToString(CultureInfo.InvariantCulture)),
            ("GPUScreenRatio", standardRatio)
        ];

        var settings = Settings;
        foreach (var (key, value) in defaults)
        {
            if (settings.Get("", key) is null)
                settings.Set("", key, value);
        }
    }

    public override string? FindProblem(string platform) =>
        IsSelectedBiosUsable || FindBios() is not null ? null : MissingBios(Name, "scph1001.bin", BiosFolder);

    private string BiosFolder => Path.Combine(Folder, "bios");

    private bool IsSelectedBiosUsable =>
        (Settings.Get("", "BiosName") ?? @"bios\scph1001.bin") is var selected && (selected == "BiosHLE" || File.Exists(Path.Combine(Folder, selected)));

    /// <summary>Uses any other BIOS in the folder when the selected one does not exist.</summary>
    private void AddBios(ProcessStartInfo info)
    {
        if (!IsSelectedBiosUsable && FindBios() is { } bios)
            Add(info, "-bios", bios);
    }

    private string? FindBios() => Directory.Exists(BiosFolder) ? Directory.EnumerateFiles(BiosFolder, "*.bin").Order().FirstOrDefault() : null;
}

/// <summary>Supports version 1.6 and the newer versions with other file names, switches and settings.</summary>
internal sealed class Pcsx2 : Emulator
{
    /// <summary>The other files of a console, such as ROM1 and EROM, are smaller.</summary>
    private const int BiosSize = 4 * 1024 * 1024;

    private static readonly TimeSpan CreationTimeout = TimeSpan.FromSeconds(15);

    /// <summary>Buttons of the PS2 controller and of the first gamepad. The new version only knows the keyboard at the beginning.</summary>
    private static readonly Dictionary<string, string> GamepadButtons = new()
    {
        ["Up"] = "DPadUp", ["Right"] = "DPadRight", ["Down"] = "DPadDown", ["Left"] = "DPadLeft",
        ["Triangle"] = "FaceNorth", ["Circle"] = "FaceEast", ["Cross"] = "FaceSouth", ["Square"] = "FaceWest", ["Select"] = "Back", ["Start"] = "Start",
        ["L1"] = "LeftShoulder", ["L2"] = "+LeftTrigger", ["L3"] = "LeftStick", ["R1"] = "RightShoulder", ["R2"] = "+RightTrigger", ["R3"] = "RightStick",
        ["LUp"] = "-LeftY", ["LRight"] = "+LeftX", ["LDown"] = "+LeftY", ["LLeft"] = "-LeftX",
        ["RUp"] = "-RightY", ["RRight"] = "+RightX", ["RDown"] = "+RightY", ["RLeft"] = "-RightX"
    };

    public override string Name => "PCSX2";
    protected override string FolderName => "PCSX2";
    protected override string[] ProgramNames => ["pcsx2-qt.exe", "pcsx2-qtx64-avx2.exe", "pcsx2-qtx64.exe", "pcsx2.exe"];
    public override string[] Platforms => [GamePlatform.Ps2];
    public override string[] Extensions => IsNew
        ? [".iso", ".bin", ".img", ".mdf", ".gz", ".cso", ".zso", ".chd", ".elf"]
        : [".iso", ".bin", ".img", ".mdf", ".nrg", ".dump", ".gz", ".cso", ".elf"];
    public override string Website => "https://pcsx2.net";
    public override EmulatorSource Source { get; } = new GitHubSource("PCSX2/pcsx2", "windows-x64-Qt\\.7z$");
    protected override bool NeedsVisualCpp => true;
    public override string? UpdateNote => IsInstalled && !IsNew ? "Emulators.NotePcsx2" : null;

    /// <summary>True for version 1.7 and later.</summary>
    public bool IsNew => Program is { } program && Path.GetFileName(program).StartsWith("pcsx2-qt", StringComparison.OrdinalIgnoreCase);

    /// <summary>Folder of the settings files.</summary>
    public string SettingsFolder =>
        !IsNew || File.Exists(Path.Combine(Folder, "portable.ini")) || File.Exists(Path.Combine(Folder, "portable.txt"))
            ? Path.Combine(Folder, "inis")
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PCSX2", "inis");

    public string SettingsFile => Path.Combine(SettingsFolder, IsNew ? "PCSX2.ini" : "PCSX2_ui.ini");

    public string BiosFolder =>
        IniDocument.Load(SettingsFile).Get("Folders", "Bios") is { Length: > 0 } folder
            ? Path.GetFullPath(Path.Combine(IsNew ? Path.GetDirectoryName(SettingsFolder)! : Folder, folder))
            : Path.Combine(Folder, "bios");

    /// <summary>Version 1.6 always kept its data beside the program, so the BIOS files and memory cards are found again.</summary>
    public override void PrepareInstallation(bool isNew)
    {
        var usesDocuments = File.Exists(SettingsFile) && !SettingsFile.StartsWith(Folder, StringComparison.OrdinalIgnoreCase);
        if (isNew || !usesDocuments || Directory.Exists(Path.Combine(Folder, "memcards")))
            File.WriteAllText(Path.Combine(Folder, "portable.txt"), string.Empty);
        Directory.CreateDirectory(Path.Combine(Folder, "bios"));
    }

    public override bool CanReadDisc(string platform) => platform == GamePlatform.Ps2;

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        PrepareSettings();
        var isProgram = file.EndsWith(".elf", StringComparison.OrdinalIgnoreCase);
        if (IsNew)
        {
            Add(info, "-batch", "-fullscreen");
            if (isProgram)
                Add(info, "-elf", file);
            else
                Add(info, "--", file);
        }
        else if (isProgram)
        {
            Add(info, "--nogui", "--fullscreen", "--portable", $"--elf={file}");
        }
        else
        {
            Add(info, "--nogui", "--fullscreen", "--fullboot", "--portable", file);
        }
    }

    protected override void AddDisc(ProcessStartInfo info, string root, string platform)
    {
        if (IsNew)
        {
            Add(info, "-batch", "-fullscreen", "-disc", root);
            return;
        }

        PrepareSettings();
        var drive = IniDocument.Load(Path.Combine(SettingsFolder, "cdvdGigaherz.ini"));
        drive.Set("", "drive", root);
        drive.Save();
        Add(info, "--nogui", "--fullscreen", "--fullboot", "--portable", "--usecd");
    }

    public override string? FindProblem(string platform) => FindBios() is null ? MissingBios(Name, "SCPH-XXXXX.bin", BiosFolder) : null;

    private string? FindBios() => Directory.Exists(BiosFolder)
        ? new DirectoryInfo(BiosFolder).EnumerateFiles().Where(file => file.Length >= BiosSize).Select(file => file.Name).Order().FirstOrDefault()
        : null;

    /// <summary>Changes the settings without which a game does not start or never ends.</summary>
    private void PrepareSettings()
    {
        if (!File.Exists(SettingsFile) && IsNew)
            CreateSettings();
        if (!File.Exists(SettingsFile))
            return;

        var settings = IniDocument.Load(SettingsFile);

        // PCSX2 would show its assistant when the selected BIOS does not exist.
        var changed = false;
        var bios = settings.Get("Filenames", "BIOS");
        if (string.IsNullOrEmpty(bios) || !File.Exists(Path.Combine(BiosFolder, bios)))
        {
            settings.Set("Filenames", "BIOS", FindBios()!);
            changed = true;
        }

        // The assistant of the new version cannot be used with a gamepad.
        const string assistant = "SetupWizardIncomplete";
        if (IsNew && settings.Get("UI", assistant) == "true")
        {
            settings.Set("UI", assistant, "false");
            changed = true;
        }

        // Otherwise version 1.6 stays open in the background after the game was closed with Esc.
        if (!IsNew && settings.Get("GSWindow", "CloseOnEsc") != "enabled")
        {
            settings.Set("GSWindow", "CloseOnEsc", "enabled");
            changed = true;
        }

        if (changed)
            settings.Save();
    }

    /// <summary>PCSX2 can write its standard settings without a window. They only have to be completed.</summary>
    private void CreateSettings()
    {
        using (var process = Process.Start(new ProcessStartInfo(Program!, "-testconfig") { WorkingDirectory = Folder, UseShellExecute = false, CreateNoWindow = true }))
            process?.WaitForExit(CreationTimeout);
        if (!File.Exists(SettingsFile))
            return;

        // A button can have several lines. The keyboard stays usable.
        const string gamepad = "[Pad1]";
        var lines = new List<string>();
        var section = string.Empty;
        foreach (var line in File.ReadLines(SettingsFile))
        {
            lines.Add(line);
            if (line.StartsWith('['))
                section = line;
            else if (section == gamepad && line.Split('=')[0].Trim() is var button && GamepadButtons.TryGetValue(button, out var input))
                lines.Add($"{button} = SDL-0/{input}");
        }

        AtomicFile.WriteAllText(SettingsFile, string.Join("\r\n", lines) + "\r\n");
    }
}

internal sealed class Rpcs3 : Emulator
{
    public const string FirmwareFile = "PS3UPDAT.PUP";
    private static readonly string[] KeyExtensions = [".dkey", ".key"];

    public override string Name => "RPCS3";
    protected override string FolderName => "rpcs3";
    protected override string[] ProgramNames => ["rpcs3.exe"];
    public override string[] Platforms => [GamePlatform.Ps3];
    public override string[] Extensions => [".iso", ".bin", ".self", ".elf"];
    public override string Website => "https://rpcs3.net";
    public override EmulatorSource Source { get; } = new GitHubSource("RPCS3/rpcs3-binaries-win", "_win64(_msvc)?\\.7z$", @"\d+\.\d+\.\d+-\d+");
    protected override bool NeedsVisualCpp => true;

    /// <summary>RPCS3 stores everything in a folder with the name "portable" when it exists.</summary>
    private string DataFolder => Path.Combine(Folder, "portable") is var portable && Directory.Exists(portable) ? portable : Folder;

    /// <summary>Folder with the keys of original discs and their copies.</summary>
    private string KeyFolder => Path.Combine(DataFolder, "data", "redump");

    public string SettingsFile => Path.Combine(DataFolder, "config", "config.yml");

    public bool HasFirmware => File.Exists(Path.Combine(DataFolder, "dev_flash", "vsh", "module", "vsh.self"));

    public override bool CanReadDisc(string platform) => platform == GamePlatform.Ps3;

    public ProcessStartInfo CreateFirmwareStart(string file)
    {
        var info = CreateWindowStart();
        Add(info, "--installfw", file);
        return info;
    }

    /// <summary>The welcome window lies over the first game and cannot be closed with a gamepad.</summary>
    private void HideWelcome()
    {
        const string section = "main_window", key = "infoBoxEnabledWelcome";
        var settings = IniDocument.Load(Path.Combine(DataFolder, "GuiConfigs", "CurrentSettings.ini"));
        if (settings.Get(section, key) is not null)
            return;

        settings.Set(section, key, "false");
        settings.Save();
    }

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        HideWelcome();
        if (file.EndsWith(".iso", StringComparison.OrdinalIgnoreCase) && DiscImage.NeedsPs3Key(file) && !PrepareKey(file))
            throw new LaunchException(Loc.F("Start.Ps3KeyMissing", Path.GetFileNameWithoutExtension(file), KeyFolder));

        // A disc game starts from the folder that contains PS3_GAME, so RPCS3 also finds its other files.
        var start = GameMetadata.GameFolderOf(file) is { } folder && Directory.Exists(Path.Combine(folder, "PS3_GAME")) ? folder : file;
        Add(info, "--no-gui", "--fullscreen", start);
    }

    /// <summary>RPCS3 tries every key in its folder until one fits to the disc.</summary>
    protected override void AddDisc(ProcessStartInfo info, string root, string platform)
    {
        HideWelcome();
        var hasKeys = Directory.Exists(KeyFolder) && Directory.EnumerateFiles(KeyFolder).Any(file => KeyExtensions.Contains(Path.GetExtension(file).ToLowerInvariant()));
        if (!hasKeys && IsEncrypted(root))
            throw new LaunchException(Loc.F("Start.Ps3DiscKeyMissing", KeyFolder));

        Add(info, "--no-gui", "--fullscreen", root.Replace('\\', '/'));
    }

    public override string? FindProblem(string platform) => HasFirmware ? null : Loc.F("Start.FirmwareMissing", "PS3", Name);

    /// <summary>
    /// RPCS3 only looks for a key next to the image and in its own folder. Many collections keep all keys in a folder
    /// beside the images, so a key found there is copied.
    /// </summary>
    /// <returns>False when no key was found.</returns>
    private bool PrepareKey(string image)
    {
        var folder = Path.GetDirectoryName(image)!;
        if (FindKey([folder, KeyFolder], image) is not null)
            return true;

        var parent = Path.GetDirectoryName(folder);
        var options = new EnumerationOptions();
        string[] nearby = [.. Directory.EnumerateDirectories(folder, "*", options), .. parent is null ? [] : Directory.EnumerateDirectories(parent, "*", options)];
        if (FindKey(nearby, image) is not { } key)
            return false;

        Directory.CreateDirectory(KeyFolder);
        File.Copy(key, Path.Combine(KeyFolder, Path.GetFileName(key)));
        Log.Info($"Copied {key} for {Name}");
        return true;
    }

    /// <summary>Original discs are encrypted, but images in a virtual drive often are not.</summary>
    private static bool IsEncrypted(string root)
    {
        try
        {
            using var program = File.OpenRead(Path.Combine(root, "PS3_GAME", "USRDIR", "EBOOT.BIN"));
            var start = new byte[3];
            program.ReadExactly(start);
            return !start.AsSpan().SequenceEqual("SCE"u8);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return true;
        }
    }

    private static string? FindKey(IEnumerable<string> folders, string image)
    {
        var name = Path.GetFileNameWithoutExtension(image);
        return folders
            .SelectMany(folder => KeyExtensions, (folder, extension) => Path.Combine(folder, name + extension))
            .FirstOrDefault(File.Exists);
    }
}

internal sealed partial class ShadPs4 : Emulator
{
    private const string UserNumber = "1000";
    private static readonly TimeSpan CreationTimeout = TimeSpan.FromSeconds(15);

    /// <summary>Settings of older versions and their place in the new file.</summary>
    private static readonly (string OldSection, string OldKey, string Section, string Key)[] MovedSettings =
    [
        ("General", "isPS4Pro", "General", "neo_mode"),
        ("General", "isTrophyPopupDisabled", "General", "notification_popup_disabled"),
        ("General", "trophyNotificationDuration", "General", "notification_duration"),
        ("General", "sideTrophy", "General", "notification_side"),
        ("General", "showSplash", "General", "show_splash"),
        ("Settings", "consoleLanguage", "General", "console_language"),
        ("Input", "cursorState", "Input", "cursor_state"),
        ("Input", "cursorHideTimeout", "Input", "cursor_hide_timeout"),
        ("Input", "useSpecialPad", "Input", "use_special_pad"),
        ("Input", "specialPadClass", "Input", "special_pad_class"),
        ("Input", "isMotionControlsEnabled", "Input", "motion_controls_enabled"),
        ("GPU", "screenWidth", "GPU", "window_width"),
        ("GPU", "screenHeight", "GPU", "window_height"),
        ("GPU", "allowHDR", "GPU", "hdr_allowed")
    ];

    public override string Name => "shadPS4";
    protected override string FolderName => "shadps4";
    protected override string[] ProgramNames => ["shadPS4.exe"];
    public override string[] Platforms => [GamePlatform.Ps4];
    public override string[] Extensions => [".bin", ".elf"];
    public override string Website => "https://shadps4.net";
    public override EmulatorSource Source { get; } = new GitHubSource("shadps4-emu/shadPS4", "^shadps4-win64-sdl.*\\.zip$");
    protected override bool NeedsVisualCpp => true;

    public string UserFolder => Path.Combine(Folder, "user");

    /// <summary>The window is a separate program since version 0.13. Only later versions tell their number.</summary>
    protected override string? WindowProgram => IsNew || ProgramVersion > new Version(0, 0) ? null : Program;

    /// <summary>True for version 0.16 and later, which store their settings in another format.</summary>
    public bool IsNew => File.Exists(Path.Combine(UserFolder, "config.json")) || ProgramVersion >= new Version(0, 16);

    private Version ProgramVersion =>
        Program is { } program && Version.TryParse(FileVersionInfo.GetVersionInfo(program).FileVersion, out var version) ? version : new Version(0, 0);

    public string SettingsFile => Path.Combine(UserFolder, IsNew ? "config.json" : "config.toml");

    /// <summary>Folder for add-ons.</summary>
    public string AddOnFolder
    {
        get
        {
            string? configured = null;
            try
            {
                configured = IsNew
                    ? JsonDocumentFile.Load(SettingsFile).Get("General", "addon_install_dir")
                    : IniDocument.LoadToml(SettingsFile).Get("GUI", "addonInstallDir");
            }
            catch (InvalidDataException e)
            {
                Log.Warn($"{SettingsFile} is damaged", e);
            }

            return Path.IsPathFullyQualified(configured ?? string.Empty) ? configured! : Path.Combine(UserFolder, "addcont");
        }
    }

    /// <summary>Folder that receives the games installed from PKG files.</summary>
    public string GamesFolder => Path.Combine(Folder, "games");

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        PrepareSettings();
        Add(info, "-g", AnsiPath(file), "-f", "true");
    }

    /// <summary>
    /// New versions ask with a message box what they should do with the settings and saved games of older versions. OrbisPro
    /// takes them over before, because nobody can answer with a gamepad. The old files stay.
    /// </summary>
    public void PrepareSettings()
    {
        // The settings are only found in this folder when it exists.
        Directory.CreateDirectory(UserFolder);
        if (!IsNew || Program is not { } program)
            return;

        CreateUser();
        if (File.Exists(SettingsFile))
            return;

        var old = IniDocument.LoadToml(Path.Combine(UserFolder, "config.toml"));
        var settings = JsonDocumentFile.Load(SettingsFile);
        settings.Set("General", "console_language", ConsoleLanguage.Current.ToString(CultureInfo.InvariantCulture));
        foreach (var (oldSection, oldKey, section, key) in MovedSettings)
        {
            if (old.Get(oldSection, oldKey) is { Length: > 0 } value)
                settings.Set(section, key, value);
        }

        settings.Save();

        // This command only stores the folder. shadPS4 adds all other settings to the file while it does this.
        var addOns = old.Get("GUI", "addonInstallDir") is { Length: > 0 } folder && Directory.Exists(folder) ? folder : Path.Combine(UserFolder, "addcont");
        Directory.CreateDirectory(addOns);
        var info = new ProcessStartInfo(program) { WorkingDirectory = Folder, UseShellExecute = false, CreateNoWindow = true };
        Add(info, "--set-addon-folder", addOns);
        using var process = Process.Start(info);
        if (process?.WaitForExit(CreationTimeout) == false)
            process.Kill();
    }

    /// <summary>
    /// Creates the folder of the first user, because shadPS4 asks a question as long as it is missing. Saved games and trophies
    /// of older versions are copied into it.
    /// </summary>
    private void CreateUser()
    {
        var user = Path.Combine(UserFolder, "home", UserNumber);
        var saves = Path.Combine(UserFolder, "savedata", "1");
        var games = Path.Combine(UserFolder, "game_data");
        string[] trophies = [.. Directory.Exists(games) ? Directory.EnumerateDirectories(games).Select(game => Path.Combine(game, "TrophyFiles")).Where(Directory.Exists).SelectMany(Directory.EnumerateDirectories) : []];
        if (Directory.Exists(user))
            return;

        // The folder only gets its name when everything is there, so an interrupted copy begins again.
        var unfinished = user + ".copy";
        if (Directory.Exists(unfinished))
            Directory.Delete(unfinished, recursive: true);
        foreach (var name in (string[])["savedata", "trophy", "inputs"])
            Directory.CreateDirectory(Path.Combine(unfinished, name));
        if (Directory.Exists(saves))
            CopyFolder(saves, Path.Combine(unfinished, "savedata"));
        foreach (var folder in trophies)
        {
            // The trophies of a game have their own number in this file.
            var list = Path.Combine(folder, "Xml", "TROP.XML");
            if (!File.Exists(list) || TrophyNumber().Match(File.ReadAllText(list)) is not { Success: true } number)
                continue;

            CopyFolder(folder, Path.Combine(UserFolder, "trophy", number.Groups[1].Value));
            File.Copy(list, Path.Combine(unfinished, "trophy", $"{number.Groups[1].Value}.xml"), overwrite: true);
        }

        UpdateFolder.Do(user, () => Directory.Move(unfinished, user));
        if (trophies.Length > 0 || Directory.Exists(saves))
            Log.Info("Copied the saved games and trophies of the old version of shadPS4");
    }

    private static void CopyFolder(string source, string target)
    {
        Directory.CreateDirectory(target);
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var copy = Path.Combine(target, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
            File.Copy(file, copy, overwrite: true);
        }
    }

    [GeneratedRegex(@"<npcommid>\s*([\w-]+)\s*</npcommid>")]
    private static partial Regex TrophyNumber();
}

internal sealed class Ppsspp : Emulator
{
    public override string Name => "PPSSPP";
    protected override string FolderName => "ppsspp";
    protected override string[] ProgramNames => ["PPSSPPWindows64.exe", "PPSSPPWindows.exe"];
    public override string[] Platforms => [GamePlatform.Psp];
    public override string[] Extensions => [".iso", ".cso", ".chd", ".pbp", ".elf"];
    public override string Website => "https://www.ppsspp.org";
    public override EmulatorSource Source { get; } = new GitHubSource("hrydgard/ppsspp", "Windows-x64\\.zip$");

    public string SettingsFile
    {
        get
        {
            var folder = File.Exists(Path.Combine(Folder, "installed.txt"))
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PPSSPP")
                : Path.Combine(Folder, "memstick");
            return Path.Combine(folder, "PSP", "SYSTEM", "ppsspp.ini");
        }
    }

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        // An extracted UMD starts from the folder that contains PSP_GAME.
        var start = file.EndsWith("EBOOT.BIN", StringComparison.OrdinalIgnoreCase) && GameMetadata.GameFolderOf(file) is { } folder ? folder : file;
        Add(info, "--fullscreen", "--escape-exit", "--pause-menu-exit", start);
    }
}

/// <summary>A package with system software for the PS Vita.</summary>
/// <param name="FileName">Name of the downloaded file.</param>
/// <param name="Drives">Drives of the console that the package fills.</param>
internal sealed record VitaPackage(string FileName, params string[] Drives);

internal sealed class Vita3K : Emulator
{
    public static VitaPackage SystemPackage { get; } = new("PSVUPDAT.PUP", "os0", "vs0");

    /// <summary>The server uses the same file name for both packages, so the second one gets its own.</summary>
    public static VitaPackage FontPackage { get; } = new("PSVUPDAT-Fonts.PUP", "sa0");

    public override string Name => "Vita3K";
    protected override string FolderName => "vita3k";
    protected override string[] ProgramNames => ["Vita3K.exe"];
    public override string[] Platforms => [GamePlatform.PsVita];
    public override string[] Extensions => [".vpk"];
    public override string Website => "https://vita3k.org";
    public override EmulatorSource Source { get; } = new GitHubSource("Vita3K/Vita3K", "^windows-latest\\.zip$", version: null);
    protected override bool NeedsVisualCpp => true;

    /// <summary>
    /// Versions since October 2026 can run a game in a plain window that closes together with it. Vita3K has no usable
    /// version number.
    /// </summary>
    public bool IsNew => Program is { } program && ProgramOptions.Contains(program, "--frontend");

    public override void PrepareInstallation(bool isNew)
    {
        if (isNew)
            Directory.CreateDirectory(Path.Combine(Folder, "portable"));
    }

    /// <summary>Older versions always keep their settings beside the program.</summary>
    public string SettingsFile
    {
        get
        {
            if (Directory.Exists(Path.Combine(Folder, "portable")))
                return Path.Combine(Folder, "portable", "config.yml");
            var own = Path.Combine(Folder, "config.yml");
            return !IsNew || File.Exists(own) ? own : Path.Combine(DefaultDataFolder, "config.yml");
        }
    }

    /// <summary>Folder with ux0, vs0 and the other drives of the emulated console.</summary>
    public string DataFolder
    {
        get
        {
            var portable = Path.Combine(Folder, "portable");
            if (Directory.Exists(portable) && IsNew)
                return Path.Combine(portable, "fs");

            var configured = YamlDocument.Load(SettingsFile).Get("", "pref-path");
            if (!string.IsNullOrWhiteSpace(configured))
                return Path.GetFullPath(configured);
            return Directory.Exists(portable) ? Path.Combine(portable, "fs") : DefaultDataFolder;
        }
    }

    /// <summary>Vita3K unpacks a package here and never deletes the files.</summary>
    public string PackageFolder => Path.Combine(DataFolder, "PUP_DEC");

    private static string DefaultDataFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Vita3K", "Vita3K");

    /// <summary>Installs system software or fonts without a window. Vita3K writes its progress as text.</summary>
    public ProcessStartInfo CreateFirmwareStart(string file)
    {
        PrepareSettings();
        var info = CreateWindowStart();
        Add(info, "--firmware", file);
        return info;
    }

    /// <summary>Programs of installed games.</summary>
    public IEnumerable<string> InstalledGames()
    {
        var folder = Path.Combine(DataFolder, "ux0", "app");
        return Directory.Exists(folder)
            ? Directory.EnumerateDirectories(folder).Select(game => Path.Combine(game, "eboot.bin")).Where(File.Exists)
            : [];
    }

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        PrepareSettings();
        if (IsNew)
        {
            HideHomeButton(info);
            Add(info, "--frontend", "sdl");
        }

        Add(info, "-F");

        // Vita3K only starts installed games. A package or folder is installed at its first start.
        if (FindTitleId(file) is { Length: > 0 } titleId && File.Exists(Path.Combine(FolderOf(titleId), "eboot.bin")))
            Add(info, "-r", titleId);
        else
            Add(info, IsProgram(file) ? Path.GetDirectoryName(file)! : file);
    }

    public override string? FindInstallationFolder(string file) =>
        IsNew && FindTitleId(file) is { Length: > 0 } titleId && FolderOf(titleId) is var folder && !Directory.Exists(folder) ? folder : null;

    private string FolderOf(string titleId) => Path.Combine(DataFolder, "ux0", "app", titleId);

    private static bool IsProgram(string file) => Path.GetFileName(file).Equals("eboot.bin", StringComparison.OrdinalIgnoreCase);

    private static string? FindTitleId(string file) => IsProgram(file) ? GameMetadata.ReadFor(file)?.TitleId : ReadTitleId(file);

    private static string? ReadTitleId(string package)
    {
        try
        {
            using var archive = ZipFile.OpenRead(package);
            if (archive.GetEntry("sce_sys/param.sfo") is not { } entry)
                return null;

            using var content = new MemoryStream();
            using (var stream = entry.Open())
                stream.CopyTo(content);
            content.Position = 0;
            return GameMetadata.ReadSfo(content, package)?.TitleId;
        }
        catch (InvalidDataException)
        {
            return null;
        }
    }

    public override string? FindProblem(string platform) => HasPackage(SystemPackage) ? null : Loc.F("Start.FirmwareMissing", "PS Vita", Name);

    public bool HasPackage(VitaPackage package) =>
        FoldersOf(package).All(folder => Directory.Exists(folder) && Directory.EnumerateFileSystemEntries(folder).Any());

    /// <summary>Folders with the installed files of a package.</summary>
    public IEnumerable<string> FoldersOf(VitaPackage package) => package.Drives.Select(drive => Path.Combine(DataFolder, drive));

    /// <summary>
    /// OrbisPro installs the system software itself, so the assistant for the first start is not needed. Older versions
    /// also crash when they have to install something before the folder of the console is known.
    /// </summary>
    private void PrepareSettings()
    {
        var settings = YamlDocument.Load(SettingsFile);
        var needsFolder = !IsNew && string.IsNullOrWhiteSpace(settings.Get("", "pref-path"));
        var needsSetup = settings.Get("", "initial-setup") is "false";
        if (needsFolder)
            settings.Set("", "pref-path", DataFolder.Replace('\\', '/'));
        if (needsSetup)
            settings.Set("", "initial-setup", "true");
        if (needsFolder || needsSetup)
            settings.Save();
    }
}
