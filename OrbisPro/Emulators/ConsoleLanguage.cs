using System.Globalization;
using OrbisPro.Localization;

namespace OrbisPro.Emulators;

/// <summary>Languages of the PS4 and PS5 in the order of their numbers.</summary>
internal static class ConsoleLanguage
{
    private const int English = 1, French = 2, BritishEnglish = 18, CanadianFrench = 22;

    private static readonly string[] Names =
    [
        "Japanese", "EnglishUS", "French", "SpanishSpain", "German", "Italian", "Dutch", "PortuguesePortugal", "Russian", "Korean", "ChineseTraditional",
        "ChineseSimplified", "Finnish", "Swedish", "Danish", "Norwegian", "Polish", "PortugueseBrazil", "EnglishUK", "Turkish", "SpanishLatinAmerica",
        "Arabic", "FrenchCanada", "Czech", "Hungarian", "Greek", "Romanian", "Thai", "Vietnamese", "Indonesian", "Ukrainian"
    ];

    /// <summary>Number of the language in which OrbisPro is shown. The console does not know Hebrew, so its games start in English.</summary>
    public static int Current => Loc.Culture.Name switch
    {
        "ja" => 0,
        "fr" => CultureInfo.CurrentCulture.Name == "fr-CA" ? CanadianFrench : French,
        "es" => 3,
        "de" => 4,
        "it" => 5,
        "nl" => 6,
        "pt-PT" => 7,
        "ru" => 8,
        "ko" => 9,
        "zh-Hant" => 10,
        "zh-Hans" => 11,
        "pl" => 16,
        "pt-BR" => 17,
        "tr" => 19,
        "es-419" => 20,
        "ar" => 21,
        _ => CultureInfo.CurrentCulture.Name is "en-GB" or "en-IE" or "en-AU" or "en-NZ" ? BritishEnglish : English
    };

    public static string CurrentName => Names[Current];
}
