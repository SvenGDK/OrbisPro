using System.Globalization;
using OrbisPro.Config;
using OrbisPro.Localization;

namespace OrbisPro.Settings;

/// <summary>Settings of the media player.</summary>
internal static class PlayerSettings
{
    public const string Automatic = "Auto";
    public const string Off = "Off";

    private const string Section = "Player";
    private static readonly string[] Languages = ["en", "de", "ru", "fr", "es", "it", "pt", "nl", "pl", "tr", "sv", "da", "no", "fi", "cs", "hu", "uk", "he", "ar", "ja", "ko", "zh"];

    public static bool HardwareDecoding
    {
        get => AppSettings.Current.GetBool(Section, "HardwareDecoding", true);
        set => AppSettings.Current.SetBool(Section, "HardwareDecoding", value);
    }

    /// <summary>Continues with the next video of the folder. Music always continues.</summary>
    public static bool PlayNext
    {
        get => AppSettings.Current.GetBool(Section, "PlayNext", false);
        set => AppSettings.Current.SetBool(Section, "PlayNext", value);
    }

    public static string AudioLanguage
    {
        get => AppSettings.Current.GetText(Section, "AudioLanguage", Automatic);
        set => AppSettings.Current.Set(Section, "AudioLanguage", value);
    }

    public static string SubtitleLanguage
    {
        get => AppSettings.Current.GetText(Section, "SubtitleLanguage", Automatic);
        set => AppSettings.Current.Set(Section, "SubtitleLanguage", value);
    }

    public static IReadOnlyList<SettingChoice> LanguageChoices(bool withOff) =>
    [
        new(Automatic, Loc.T("Choice.Auto")),
        .. withOff ? (SettingChoice[])[new(Off, Loc.T("Choice.Off"))] : [],
        .. Languages.Select(code => new SettingChoice(code, CultureInfo.GetCultureInfo(code).NativeName))
    ];

    /// <summary>Options for VLC.</summary>
    public static IEnumerable<string> VlcOptions()
    {
        yield return HardwareDecoding ? "--avcodec-hw=any" : "--avcodec-hw=none";
        if (AudioLanguage != Automatic)
            yield return $"--audio-language={AudioLanguage}";
        if (SubtitleLanguage == Off)
            yield return "--no-spu";
        else if (SubtitleLanguage != Automatic)
            yield return $"--sub-language={SubtitleLanguage}";
    }
}
