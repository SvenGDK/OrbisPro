namespace OrbisPro.Localization;

/// <summary>Languages of OrbisPro and of its update program.</summary>
internal static class LanguageCodes
{
    public const string English = "en";

    private static readonly string[] All =
        [English, "de", "es", "es-419", "fr", "it", "nl", "pl", "pt-BR", "pt-PT", "tr", "ru", "he", "ar", "ja", "ko", "zh-Hans", "zh-Hant"];

    public static bool Contains(string code) => All.Contains(code);

    /// <summary>
    /// Finds the texts for a language of Windows, for example "es-419" for "es-MX". Spanish, Portuguese and Chinese have two
    /// variants. Languages without texts get English.
    /// </summary>
    public static string Find(string windowsName)
    {
        var parts = windowsName.Split('-');
        var region = parts.Length > 1 ? parts[^1] : string.Empty;
        var code = parts[0] switch
        {
            "es" => region.Length == 0 || region.StartsWith("ES", StringComparison.Ordinal) ? "es" : "es-419",
            "pt" => region is "" or "BR" ? "pt-BR" : "pt-PT",
            "zh" => parts.Contains("Hant") || !parts.Contains("Hans") && region is "TW" or "HK" or "MO" ? "zh-Hant" : "zh-Hans",
            var language => language
        };
        return Contains(code) ? code : English;
    }
}
