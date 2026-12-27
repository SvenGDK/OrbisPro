using System.Globalization;
using System.IO;
using OrbisPro.Core;

namespace OrbisPro.Config;

/// <summary>
/// OrbisPro's own settings from System\Settings.ini. Missing or damaged values fall back to their defaults,
/// so a broken file can never keep OrbisPro from starting.
/// </summary>
internal sealed class AppSettings
{
    public const string AutoScaling = "AutoScaling";
    public const string DefaultPath = "Default";

    private readonly Lock _gate = new();
    private readonly IniDocument _file;

    public static AppSettings Current { get; } = new(AppPaths.SettingsFile);

    internal AppSettings(string path)
    {
        _file = LoadFile(path);
    }

    /// <summary>Raised with "Section/Key" after a value was saved.</summary>
    public event Action<string>? Changed;

    public bool SetupDone { get => GetBool("Setup", "Done", false); set => SetBool("Setup", "Done", value); }

    public string Username { get => GetText("System", "Username", "User"); set => Set("System", "Username", value); }

    /// <summary>Two-letter language code, or "Auto" for the Windows language.</summary>
    public string Language { get => GetText("System", "Language", "Auto"); set => Set("System", "Language", value); }

    public string Background { get => GetText("System", "Background", "Orange/Red Gradient Waves"); set => Set("System", "Background", value); }

    public string CustomBackgroundPath { get => GetText("System", "CustomBackgroundPath", DefaultPath); set => Set("System", "CustomBackgroundPath", value); }

    public bool BackgroundAnimation { get => GetBool("System", "BackgroundAnimation", true); set => SetBool("System", "BackgroundAnimation", value); }

    public bool BackgroundMusic { get => GetBool("System", "BackgroundMusic", true); set => SetBool("System", "BackgroundMusic", value); }

    // The key contains a typo since v0.1. It stays, so existing files keep working.
    public bool SwitchGameBackgrounds { get => GetBool("System", "BackgroundSwitchtingAnimation", true); set => SetBool("System", "BackgroundSwitchtingAnimation", value); }

    public bool DisableNotifications { get => GetBool("Notifications", "DisableNotifications", false); set => SetBool("Notifications", "DisableNotifications", value); }

    public double NotificationSeconds
    {
        get => Math.Clamp(GetNumber("Notifications", "NotificationDuration", 3), 1, 30);
        set => Set("Notifications", "NotificationDuration", value.ToString(CultureInfo.InvariantCulture));
    }

    public string NavigationSounds { get => GetText("Audio", "Navigation Audio Pack", "PS4"); set => Set("Audio", "Navigation Audio Pack", value); }

    public string ButtonLayout { get => GetText("Gamepads", "ButtonLayout", "Auto"); set => Set("Gamepads", "ButtonLayout", value); }

    /// <summary>Name of the emulator that plays the games of a console, or empty for the usual one.</summary>
    public string PreferredEmulator(string platform) => GetText("Emulators", platform, string.Empty);

    public void SetPreferredEmulator(string platform, string name) => Set("Emulators", platform, name);

    public string DownloadFolder
    {
        get
        {
            var path = GetText("Network", "DownloadPath", DefaultPath);
            return path == DefaultPath || !Path.IsPathFullyQualified(path) ? AppPaths.DefaultDownloads : path;
        }
    }

    /// <summary>
    /// Fixed window size in pixels, or null to fill the screen.
    /// Version 0.4.1 stored "AutoScaling" as resolution and then crashed on every start; that value is accepted here.
    /// </summary>
    public (int Width, int Height)? FixedResolution
    {
        get
        {
            if (GetText("System", "DisplayScaling", AutoScaling) == AutoScaling)
                return null;

            var parts = GetText("System", "DisplayResolution", "").Split('x');
            return parts.Length == 2
                   && int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var width)
                   && int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var height)
                   && width >= 640 && height >= 360
                ? (width, height)
                : null;
        }
    }

    public string Resolution
    {
        get => FixedResolution is var (width, height) ? $"{width}x{height}" : AutoScaling;
        set
        {
            Set("System", "DisplayScaling", value == AutoScaling ? AutoScaling : "Manual");
            if (value != AutoScaling)
                Set("System", "DisplayResolution", value);
        }
    }

    /// <summary>
    /// Milliseconds between two readings of gamepad 1 to 4. Version 0.4.1 always stored 60, which is far too slow,
    /// so values above the largest choice of the settings page become the default.
    /// </summary>
    public int GetPollingInterval(int slot)
    {
        const int standard = 10, slowest = 30;
        var value = GetNumber("Gamepads", $"Gamepad{slot + 1}PollingRate", standard);
        return value is >= 1 and <= slowest ? (int)value : standard;
    }

    public string GetText(string section, string key, string fallback)
    {
        lock (_gate)
        {
            var value = _file.Get(section, key);
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }
    }

    public bool GetBool(string section, string key, bool fallback) =>
        ParseBool(GetText(section, key, "")) ?? fallback;

    public void SetBool(string section, string key, bool value) => Set(section, key, value ? "true" : "false");

    public void Set(string section, string key, string value)
    {
        lock (_gate)
        {
            _file.Set(section, key, value);
            try
            {
                _file.Save();
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Log.Error("Settings.ini could not be saved", e);
            }
        }

        Changed?.Invoke($"{section}/{key}");
    }

    public static bool? ParseBool(string value) => value.Trim().ToLowerInvariant() switch
    {
        "true" or "on" or "enabled" or "1" or "yes" => true,
        "false" or "off" or "disabled" or "0" or "no" => false,
        _ => null
    };

    private double GetNumber(string section, string key, double fallback) =>
        double.TryParse(GetText(section, key, "").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number)
            ? number
            : fallback;

    private static IniDocument LoadFile(string path)
    {
        try
        {
            return IniDocument.Load(path).ConvertToUtf8();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Error("Settings.ini could not be read, default settings are used", e);
            return IniDocument.Load(Path.Combine(AppPaths.System, "Settings.recovered.ini"));
        }
    }
}
