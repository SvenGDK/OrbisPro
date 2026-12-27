using System.Globalization;
using System.IO;
using OrbisPro.Config;
using OrbisPro.Explorers;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;
using OrbisPro.SystemSetup;

namespace OrbisPro.Settings;

/// <summary>Settings of OrbisPro itself.</summary>
internal static class GeneralSettings
{
    private const int AdjustableGamepads = 4;
    private static readonly int[] PollingIntervals = [1, 2, 4, 5, 8, 10, 15, 20, 30];
    private static readonly string[] Resolutions = [AppSettings.AutoScaling, "1280x720", "1600x900", "1920x1080", "2560x1440", "3840x2160"];

    private static AppSettings Current => AppSettings.Current;

    private static ShellWindow Shell => ShellWindow.Current;

    public static IReadOnlyList<SettingItem> Overview() =>
    [
        Page("Settings.User", User, "quickmenu_friends.png"),
        Page("Settings.Network", Network, "Network.png"),
        Page("Settings.Notifications", Notifications, "quickmenu_notifications.png"),
        Page("Settings.System", System, "InternalStorage.png"),
        Page("Settings.Emulators", EmulatorSettings.Overview),
        ActionSetting.ForPage(Loc.T("Settings.Bluetooth"), () => new BluetoothPage(), icon: "Bluetooth.png"),
        Page("Settings.Gamepads", Gamepads, "ControllerWhite.png")
    ];

    private static ActionSetting Page(string titleKey, Func<IReadOnlyList<SettingItem>> create, string icon = "Setting.png") =>
        ActionSetting.ForPage(Loc.T(titleKey), () => new SettingsPage(() => Loc.T(titleKey), create), icon: icon);

    private static IReadOnlyList<SettingItem> User() =>
    [
        new TextSetting(Loc.T("Settings.Username"), () => Current.Username, value =>
        {
            if (value.Length > 0)
                Current.Username = value;
        }, Loc.T("Settings.UsernameText"), "quickmenu_friends.png")
    ];

    private static IReadOnlyList<SettingItem> Network() =>
    [
        new SwitchSetting(Loc.T("Settings.Internet"), NetworkAdapterService.IsEnabled, SetNetworkAsync, Loc.T("Settings.InternetText"), "Network.png"),
        ActionSetting.ForPage(Loc.T("Settings.Wifi"), () => new WifiPage(), icon: "Wifi/WiFiHigh.png"),
        ActionSetting.ForPage(Loc.T("Settings.NetworkTest"), NetworkPages.CreateTest, icon: "Network.png"),
        ActionSetting.ForPage(Loc.T("Settings.NetworkStatus"), NetworkPages.CreateStatus, icon: "Network.png"),
        new PathSetting(Loc.T("Settings.DownloadFolder"), () => Current.DownloadFolder, value => Current.Set("Network", "DownloadPath", value), null, Loc.T("Settings.DownloadFolderText"))
    ];

    private static async Task SetNetworkAsync(bool enabled)
    {
        if (!enabled && !await Shell.ConfirmAsync(Loc.T("Settings.Internet"), Loc.T("Settings.InternetOff")))
            return;

        if (await Task.Run(() => NetworkAdapterService.SetEnabled(enabled)))
            await Task.Delay(1500);
        else
            await Shell.ShowMessageAsync(Loc.T("Settings.Internet"), Loc.T("Settings.InternetFailed"));
    }

    private static IReadOnlyList<SettingItem> Notifications() =>
    [
        new SwitchSetting(Loc.T("Settings.NotificationsOff"), () => Current.DisableNotifications, value => Current.DisableNotifications = value, icon: "quickmenu_notifications.png"),
        new ChoiceSetting(Loc.T("Settings.NotificationTime"), () => Choices(Enumerable.Range(1, 10), seconds => Loc.Unit(seconds.ToString(CultureInfo.CurrentCulture), "s")),
            () => Current.NotificationSeconds.ToString(CultureInfo.InvariantCulture), value => Current.NotificationSeconds = double.Parse(value, CultureInfo.InvariantCulture),
            Loc.T("Settings.NotificationTimeText"), "quickmenu_notifications.png")
    ];

    private static IReadOnlyList<SettingItem> System() =>
    [
        new ChoiceSetting(Loc.T("Settings.Language"), () => [.. ((string[])[Loc.Automatic, .. Loc.Languages.Select(language => language.Code)]).Select(code => new SettingChoice(code, Loc.LanguageName(code)))],
            () => Current.Language, value =>
            {
                Current.Language = value;
                Loc.ApplyFromSettings();
            }, icon: "KeyboardIcon.png"),
        Page("Settings.Audio", Audio, "Music.png"),
        Page("Settings.Video", Video, "Video.png"),
        Page("Settings.Display", Display, "TVIcon.png"),
        ActionSetting.ForPage(Loc.T("Settings.Update"), () => new UpdatePage(isSetup: false), Loc.F("Settings.Version", UpdateService.CurrentVersion.ToString(3)), "Update.png"),
        new ActionSetting(Loc.T("Settings.RestoreApps"), () =>
        {
            var added = LibraryStore.Current.RestoreDefaultApps();
            Shell.Toasts.Show(Loc.T("Settings.RestoreApps"), Loc.F("Settings.AppsRestored", added), Images.Icon("OrbisUpdate.png"));
            return Task.CompletedTask;
        }, Loc.T("Settings.RestoreAppsText"), "OrbisUpdate.png")
    ];

    private static IReadOnlyList<SettingItem> Audio() =>
    [
        new NumberSetting(Loc.T("Settings.Volume"), 0, 100, 4, "%", 0, () => SystemVolume.Level, value => SystemVolume.Level = (int)value, Loc.T("Settings.VolumeText"), "Music.png"),
        new SwitchSetting(Loc.T("Settings.Mute"), () => SystemVolume.Muted, value => SystemVolume.Muted = value, icon: "Music.png"),
        new ChoiceSetting(Loc.T("Settings.NavigationSounds"), () => Choices(SoundService.Packs), () => Current.NavigationSounds, value =>
        {
            Current.NavigationSounds = value;
            SoundService.Play(UiSound.Select);
        }, Loc.T("Settings.NavigationSoundsText"), "Music.png")
    ];

    private static IReadOnlyList<SettingItem> Video() =>
    [
        new SwitchSetting(Loc.T("Settings.HardwareDecoding"), () => PlayerSettings.HardwareDecoding, value => PlayerSettings.HardwareDecoding = value, Loc.T("Settings.HardwareDecodingText"), "Video.png"),
        new SwitchSetting(Loc.T("Settings.PlayNext"), () => PlayerSettings.PlayNext, value => PlayerSettings.PlayNext = value, Loc.T("Settings.PlayNextText"), "Video.png"),
        new ChoiceSetting(Loc.T("Settings.AudioLanguage"), () => PlayerSettings.LanguageChoices(withOff: false), () => PlayerSettings.AudioLanguage, value => PlayerSettings.AudioLanguage = value, icon: "Video.png"),
        new ChoiceSetting(Loc.T("Settings.SubtitleLanguage"), () => PlayerSettings.LanguageChoices(withOff: true), () => PlayerSettings.SubtitleLanguage, value => PlayerSettings.SubtitleLanguage = value, icon: "Video.png")
    ];

    private static IReadOnlyList<SettingItem> Display() =>
    [
        Page("Settings.BackgroundPage", Background, "GalleryTransparent.png"),
        new ChoiceSetting(Loc.T("Settings.Resolution"), () => Choices(Resolutions), () => Current.Resolution, value => Current.Resolution = value, Loc.T("Settings.ResolutionText"), "TVIcon.png")
    ];

    private static IReadOnlyList<SettingItem> Background() =>
    [
        new ChoiceSetting(Loc.T("Settings.Background"), () => Choices(BackgroundCatalog.Names), () => Current.Background, value => Current.Background = value, icon: "GalleryTransparent.png"),
        new PathSetting(Loc.T("Settings.CustomBackground"), () => Current.CustomBackgroundPath == AppSettings.DefaultPath ? string.Empty : Current.CustomBackgroundPath, path =>
        {
            Current.CustomBackgroundPath = path;
            Current.Background = BackgroundCatalog.Custom;
        }, path => ExplorerEntry.IsVideo(path) || BackgroundCatalog.IsPicture(path), Loc.T("Settings.CustomBackgroundText"), "GalleryTransparent.png"),
        new SwitchSetting(Loc.T("Settings.BackgroundAnimation"), () => Current.BackgroundAnimation, value => Current.BackgroundAnimation = value, icon: "GalleryTransparent.png"),
        new SwitchSetting(Loc.T("Settings.BackgroundMusic"), () => Current.BackgroundMusic, value => Current.BackgroundMusic = value, icon: "Music.png"),
        new SwitchSetting(Loc.T("Settings.GameBackgrounds"), () => Current.SwitchGameBackgrounds, value => Current.SwitchGameBackgrounds = value, Loc.T("Settings.GameBackgroundsText"), "GalleryTransparent.png")
    ];

    private static IReadOnlyList<SettingItem> Gamepads() =>
    [
        ActionSetting.ForPage(Loc.T("Settings.GamepadTester"), () => new GamepadTesterPage(), Loc.T("Settings.GamepadTesterText"), "ControllerWhite.png"),
        .. Enumerable.Range(0, AdjustableGamepads).Select(slot => new ChoiceSetting(
            Loc.F("Settings.PollingInterval", slot + 1), () => Choices(PollingIntervals, milliseconds => Loc.Unit(milliseconds.ToString(CultureInfo.CurrentCulture), "ms")),
            () => Current.GetPollingInterval(slot).ToString(CultureInfo.InvariantCulture), value => Current.Set("Gamepads", $"Gamepad{slot + 1}PollingRate", value),
            Loc.T("Settings.PollingIntervalText"), "ControllerWhite.png")),
        new ChoiceSetting(Loc.T("Settings.ButtonLayout"), () => Choices(ButtonGlyphs.Layouts), () => Current.ButtonLayout, value => Current.ButtonLayout = value, Loc.T("Settings.ButtonLayoutText"), "ControllerWhite.png")
    ];

    private static IReadOnlyList<SettingChoice> Choices(IEnumerable<string> values) => [.. values.Select(value => new SettingChoice(value, Loc.Choice(value)))];

    private static IReadOnlyList<SettingChoice> Choices(IEnumerable<int> values, Func<int, string> textOf) =>
        [.. values.Select(value => new SettingChoice(value.ToString(CultureInfo.InvariantCulture), textOf(value)))];
}
