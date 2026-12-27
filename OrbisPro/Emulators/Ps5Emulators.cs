using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using OrbisPro.Config;
using OrbisPro.Core;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;

namespace OrbisPro.Emulators;

/// <summary>
/// The emulator receives all settings as options. Its launcher stores them, so OrbisPro uses the same file: a change in one of
/// both programs also counts in the other.
/// </summary>
internal sealed partial class KytyPs5 : Emulator
{
    private const string AllGames = "GlobalConfiguration", SingleGames = "GameConfigurations", Launcher = "Launcher", AddOns = "AdditionalContent";
    private const string Resolution = "screen_resolution", ProMode = "pro_enabled", Upscaler = "pssr_upscaler", Yes = "true", No = "false";
    private const int LongestUserName = 16;

    /// <summary>Settings of the launcher with their standard value and the option of the emulator.</summary>
    /// <param name="IsSwitch">The option has no value and is only used when the setting is on.</param>
    private sealed record Setting(string Key, string Standard, string Option, bool IsSwitch = false);

    private static readonly Setting[] Settings =
    [
        new("user_name", "Kyty", "--user-name"),
        new("user_id", "1000", "--user-id"),
        new("audio_input_device", "", "--mic"),
        new("audio_output", "TV", "--audio-output"),
        new("audio_3d_enabled", No, "--audio-3d", IsSwitch: true),
        new("present_mode", "Mailbox", "--present-mode"),
        new("gpu_index", "-1", "--gpu"),
        new("fullscreen_enabled", Yes, "--fullscreen", IsSwitch: true),
        new("hdr_enabled", No, "--hdr", IsSwitch: true),
        new("hide_cursor_enabled", Yes, "--hide-cursor", IsSwitch: true),
        new("stretch_enabled", No, "--stretch", IsSwitch: true),
        new("readback_linear_images", No, "--readback-linear-images", IsSwitch: true),
        new("readback_tiled_images", No, "--readback-tiled-images", IsSwitch: true),
        new("readback_storage_images", No, "--readback-storage-images", IsSwitch: true),
        new("sync_raw_image_buffers", No, "--sync-raw-image-buffers", IsSwitch: true),
        new("flush_draws", "0", "--flush-draws"),
        new("tessellation_enabled", No, "--tessellation", IsSwitch: true),
        new("occlusion_queries_enabled", No, "--occlusion-queries", IsSwitch: true),
        new("relaxed_shader_float", No, "--relaxed-shader-float", IsSwitch: true),
        new("native_rt", No, "--native-rt", IsSwitch: true),
        new("shader_cache_enabled", Yes, "--shader-cache", IsSwitch: true),
        new("trophy_duration_seconds", "6", "--trophy-duration"),
        new("perf_overlay_enabled", No, "--perf-overlay", IsSwitch: true),
        new("skip_notice_screen", No, "--skip-notice-screen", IsSwitch: true),
        new("network_connected", No, "--network-connected", IsSwitch: true),
        new("psn_emulation_enabled", No, "--emulate-psn", IsSwitch: true),
        new("vblank_frequency", "60", "--vblank-frequency"),
        new("console_language", "1", "--console-language"),
        new("vulkan_validation_enabled", No, "--vulkan-validation", IsSwitch: true),
        new("shader_validation_enabled", No, "--shader-validation", IsSwitch: true),
        new("shader_log_direction", "Silent", "--shader-log-direction"),
        new("shader_log_folder", "_Shaders", "--shader-log-folder"),
        new("command_buffer_dump_enabled", No, "--command-buffer-dump", IsSwitch: true),
        new("command_buffer_dump_folder", "_Buffers", "--command-buffer-dump-folder"),
        new("printf_direction", "Silent", "--printf-direction"),
        new("printf_output_file", "_kyty.txt", "--printf-output-file"),
        new("profiler_enabled", No, "--profile", IsSwitch: true),
        new("renderdoc_enabled", No, "--rd", IsSwitch: true),
        new(ProMode, No, "--trinity", IsSwitch: true),
        new("amd_cpu_enabled", No, "--amd-cpu", IsSwitch: true),
        new("guest_tsc_enabled", No, "--guest-tsc", IsSwitch: true),
        new("red_zone_protection_enabled", No, "--redzone", IsSwitch: true)
    ];

    /// <summary>Settings of the gamepads. They are the same for all games.</summary>
    private static readonly Setting[] GamepadSettings =
    [
        new("controller_color", "", "--controller-color"),
        new("controller_speaker_volume", "50", "--controller-volume"),
        new("controller_vibration_intensity", "100", "--controller-vibration"),
        new("controller_keyboard_player", "0", "--keyboard-player")
    ];

    public override string Name => "KytyPS5";
    protected override string FolderName => "KytyPS5";
    protected override string[] ProgramNames => ["kyty_emulator.exe"];
    public override string[] Platforms => [GamePlatform.Ps5];
    public override string[] Extensions => [".bin", ".elf", ".zar"];
    public override string Website => "https://github.com/KytyPS5/KytyPS5";
    public override EmulatorSource Source { get; } = new GitHubSource("KytyPS5/KytyPS5", "-Windows-x64\\.zip$", @"\d{4}-\d{2}-\d{2}");
    protected override bool NeedsVisualCpp => true;

    /// <summary>The emulator ends with this number when a game needs something that it does not know yet.</summary>
    public override bool IsError(int exitCode) => exitCode == 321 || base.IsError(exitCode);

    /// <summary>The emulator reserves the whole memory of the console at once. Windows refuses this when too much is in use.</summary>
    public override string? FindReason()
    {
        const long consoleMemory = 12736L * 1024 * 1024;
        var status = new Native.MemoryStatus { Length = (uint)Marshal.SizeOf<Native.MemoryStatus>() };
        return Native.GlobalMemoryStatusEx(ref status) && status.AvailablePageFile < consoleMemory
            ? Loc.F("Start.MemoryLow", Name, Format.Size(consoleMemory), Format.Size((long)status.AvailablePageFile))
            : null;
    }

    protected override string? WindowProgram => Path.Combine(Folder, "kyty_launcher.exe") is var launcher && File.Exists(launcher) ? launcher : null;

    /// <summary>Without a file beside the program, the launcher uses a common one for all users of the PC.</summary>
    public string SettingsFile
    {
        get
        {
            var own = Path.Combine(Folder, "Kyty.ini");
            var common = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Kyty", "Kyty.ini");
            return File.Exists(own) || !File.Exists(common) ? own : common;
        }
    }

    /// <summary>The launcher takes missing values as zero and not as its standard, so all of them have to be there.</summary>
    public void PrepareSettings()
    {
        var file = QtDocument.Load(SettingsFile);
        var missing = Settings.Concat(GamepadSettings).Where(setting => file.Get(AllGames, setting.Key) is null).ToArray();
        if (missing.Length == 0)
            return;

        var isNew = file.Get(AllGames, Settings[0].Key) is null;
        foreach (var setting in missing)
            file.Set(AllGames, setting.Key, setting.Standard);
        if (isNew)
        {
            file.Set(AllGames, Resolution, "1920x1080");
            file.Set(AllGames, "trophy_enabled", Yes);
            file.Set(AllGames, Upscaler, "Linear");
            file.Set(AllGames, "elf", "eboot.bin");
            file.Set(AllGames, "console_language", ConsoleLanguage.Current.ToString(CultureInfo.InvariantCulture));
            if (AppSettings.Current.Username is var user && user != "User" && Encoding.UTF8.GetByteCount(user) <= LongestUserName)
                file.Set(AllGames, "user_name", user);

            // Otherwise the launcher asks for a folder before it shows anything else.
            var games = Directory.CreateDirectory(Path.Combine(AppPaths.Games, "PS5"));
            if (file.Get(Launcher, "game_dirs") is null)
                file.Set(Launcher, "game_dirs", games.FullName.Replace('\\', '/'));
        }

        file.Save();
    }

    protected override void AddWindow(ProcessStartInfo info) => PrepareSettings();

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        PrepareSettings();
        var settings = QtDocument.Load(SettingsFile);
        var game = GameMetadata.GameFolderOf(file) ?? file;
        var (section, prefix) = FindOwnSettings(settings, game) is { } number ? (SingleGames, $"{number}\\") : (AllGames, string.Empty);

        AddOption(info, "--fullscreen");
        foreach (var setting in Settings.Where(setting => setting.Option != "--fullscreen"))
            AddSetting(info, setting, Value(setting.Key));
        foreach (var setting in GamepadSettings)
            AddSetting(info, setting, settings.Get(AllGames, setting.Key));

        // The size of the window only counts when the user leaves the fullscreen mode.
        if (Value(Resolution)?.Split('x') is [var width, var height])
        {
            AddOption(info, "--screen-width", width);
            AddOption(info, "--screen-height", height);
        }

        if (Value("trophy_enabled") == No)
            AddOption(info, "--no-trophy-notifications");
        if (Value(ProMode) == Yes)
            AddUpscaler(info, Value(Upscaler), Value);
        foreach (var assignment in settings.GetList(AllGames, "host_input_mapping"))
            AddOption(info, "--keymap", assignment);

        AddOnsOf(info, settings, GameMetadata.ReadFor(file)?.TitleId ?? string.Empty);
        Add(info, "--game", Value("elf") is { Length: > 0 } program && Directory.Exists(game) ? Path.Combine(game, program) : file);

        string? Value(string key) => settings.Get(section, prefix + key);
    }

    private static void AddUpscaler(ProcessStartInfo info, string? upscaler, Func<string, string?> value)
    {
        if (upscaler is null or "Linear")
            return;

        AddOption(info, "--pssr-upscaler", upscaler);
        var (option, key) = upscaler == "FSR" ? ("--fsr-folder", "fsr_folder") : ("--dlss-folder", "dlss_folder");
        if (value(key) is { Length: > 0 } folder)
            AddOption(info, option, folder);
    }

    /// <summary>Adds the add-ons from the launcher, those that OrbisPro has installed, and the changes to the game that the launcher offers.</summary>
    private void AddOnsOf(ProcessStartInfo info, QtDocument settings, string titleId)
    {
        if (settings.Get(Launcher, "addons_dir") is { Length: > 0 } folder && Directory.Exists(folder))
            AddOption(info, "--addcont-dir", folder);
        if (titleId.Length == 0)
            return;

        foreach (var addOn in settings.GetList(AddOns, titleId))
            AddOption(info, "--addcont", addOn);

        var installed = EmulatorCatalog.SharpEmu.AddOnFolder(titleId);
        if (Directory.Exists(installed))
        {
            foreach (var addOn in Directory.EnumerateDirectories(installed).Where(addOn => File.Exists(Path.Combine(addOn, "sce_sys", Ps5Parameters.FileName))))
                AddOption(info, "--addcont", $"{Path.GetFileName(addOn)}={addOn}");
        }

        var changes = Path.Combine(Folder, "_Patches", $"{titleId}.json");
        if (File.Exists(changes))
            AddOption(info, "--game-patch", changes);
    }

    private static void AddSetting(ProcessStartInfo info, Setting setting, string? value)
    {
        if (setting.IsSwitch && value == Yes)
            AddOption(info, setting.Option);
        else if (!setting.IsSwitch && !string.IsNullOrEmpty(value) && value != setting.Standard && IsAccepted(setting.Key, value))
            AddOption(info, setting.Option, value);
    }

    /// <summary>With another value, the emulator would not start at all.</summary>
    private static bool IsAccepted(string key, string value) => key switch
    {
        "user_name" => Encoding.UTF8.GetByteCount(value) <= LongestUserName,
        "controller_color" => Color().IsMatch(value),
        _ => true
    };

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
    private static partial Regex Color();

    /// <summary>Leaves out options that this version does not have.</summary>
    private static void AddOption(ProcessStartInfo info, string option, string? value = null)
    {
        if (!ProgramOptions.Contains(info.FileName, option))
        {
            Log.Warn($"This version of KytyPS5 does not know the option {option}");
            return;
        }

        Add(info, option);
        if (value is not null)
            Add(info, value);
    }

    /// <summary>Number of the settings that the user has saved in the launcher only for this game, or null.</summary>
    private static int? FindOwnSettings(QtDocument settings, string game)
    {
        _ = int.TryParse(settings.Get(SingleGames, "size"), CultureInfo.InvariantCulture, out var count);
        for (var number = 1; number <= count; number++)
        {
            if (settings.Get(SingleGames, $"{number}\\basedir") is { Length: > 0 } folder && Path.GetFullPath(folder).Equals(Path.GetFullPath(game), StringComparison.OrdinalIgnoreCase))
                return number;
        }

        return null;
    }
}

/// <summary>Plays PS5 games. PS4 games also work, but shadPS4 is made for them.</summary>
internal sealed class SharpEmu : Emulator
{
    private const string AddOnVariable = "SHARPEMU_ADDCONT_DIR";

    public override string Name => "SharpEmu";
    protected override string FolderName => "SharpEmu";
    protected override string[] ProgramNames => ["SharpEmu.exe"];
    public override string[] Platforms => [GamePlatform.Ps5, GamePlatform.Ps4];
    public override string[] Extensions => [".bin", ".elf", ".zar", ".exfat"];
    public override string Website => "https://sharpemu.app";
    public override EmulatorSource Source { get; } = new GitHubSource("sharpemu/sharpemu", "-win-x64\\.zip$");

    /// <summary>Settings for all games. SharpEmu reads its own ones for a game in addition.</summary>
    public string SettingsFile => Path.Combine(Folder, "user", "game_defaults.json");

    /// <summary>Settings of the console and the program.</summary>
    public string ConsoleSettingsFile => Path.Combine(Folder, "gui-settings.json");

    /// <summary>Folder that receives the games installed from PKG files.</summary>
    public string GamesFolder => Path.Combine(Folder, "games");

    /// <summary>Contains a folder for each game that has add-ons.</summary>
    public string AddOnsFolder => Path.Combine(Folder, "addcont");

    /// <summary>Folder with the installed add-ons of a game.</summary>
    public string AddOnFolder(string titleId) => Path.Combine(AddOnsFolder, titleId);

    /// <summary>Unpacks a package without a window. SharpEmu writes its progress as text.</summary>
    public ProcessStartInfo CreatePackageStart(string package, string folder)
    {
        var info = CreateWindowStart();
        Add(info, "--install-pkg", package, folder);
        return info;
    }

    public void PrepareSettings()
    {
        if (File.Exists(ConsoleSettingsFile))
            return;

        var settings = JsonDocumentFile.Load(ConsoleSettingsFile);
        settings.Set("", "ConsoleLanguage", ConsoleLanguage.CurrentName);
        if (AppSettings.Current.Username is var user && user != "User")
            settings.SetText("", "DefaultProfile", user);
        settings.Save();
    }

    protected override void AddWindow(ProcessStartInfo info) => PrepareSettings();

    protected override void AddFile(ProcessStartInfo info, string file, string platform)
    {
        PrepareSettings();
        if (GameMetadata.ReadFor(file)?.TitleId is { Length: > 0 } titleId && Directory.Exists(AddOnFolder(titleId)))
            info.Environment.TryAdd(AddOnVariable, AddOnFolder(titleId));
        Add(info, "--no-console", "--window-mode=borderless", file);
    }
}
