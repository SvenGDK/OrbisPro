using System.Windows;
using System.Windows.Media;

namespace OrbisPro.Localization;

/// <summary>
/// Fonts of the interface. The SST fonts are used when they are installed, all others are part of Windows. Chinese, Japanese and
/// Korean share many characters but write them differently, so the font of the selected language comes first.
/// </summary>
internal static class LanguageFonts
{
    private const string Japanese = "Yu Gothic UI";
    private const string Korean = "Malgun Gothic";
    private const string Simplified = "Microsoft YaHei UI";
    private const string Traditional = "Microsoft JhengHei UI";

    /// <summary>Sets the fonts that the styles use. Visible texts change immediately.</summary>
    public static void Apply(ResourceDictionary resources)
    {
        string[] asian = Loc.Code switch
        {
            "ko" => [Korean, Japanese, Simplified, Traditional],
            "zh-Hans" => [Simplified, Traditional, Japanese, Korean],
            "zh-Hant" => [Traditional, Simplified, Japanese, Korean],
            _ => [Japanese, Simplified, Traditional, Korean]
        };

        resources["FontLight"] = new FontFamily(string.Join(", ", ["SST Light", "Segoe UI", .. asian]));
        resources["FontRoman"] = new FontFamily(string.Join(", ", ["SST Roman", "Segoe UI", .. asian]));
    }
}
