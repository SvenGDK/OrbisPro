using System.Globalization;
using System.Text.Json;
using OrbisPro.Core;
using OrbisPro.Localization;

namespace OrbisPro.Services;

internal enum Ps5Content
{
    Game,

    /// <summary>Application of the console, for example a video service.</summary>
    Application,
    AddOn
}

/// <summary>Description of a PS5 game, application or add-on from its file param.json.</summary>
/// <param name="Title">Title in the language of OrbisPro, when the game has one.</param>
/// <param name="TitleId">For example PPSA01880.</param>
internal sealed record Ps5Parameters(string Title, string TitleId, string ContentId, string Version, Ps5Content Content)
{
    public const string FileName = "param.json";
    public const int LargestSize = 1024 * 1024;

    /// <param name="source">Name for the log.</param>
    /// <returns>Null when the file is damaged.</returns>
    public static Ps5Parameters? Read(ReadOnlyMemory<byte> file, string source)
    {
        ReadOnlySpan<byte> byteOrderMark = [0xEF, 0xBB, 0xBF];
        try
        {
            using var document = JsonDocument.Parse(file.Span.StartsWith(byteOrderMark) ? file[byteOrderMark.Length..] : file);
            var root = document.RootElement;
            var contentId = Text(root, "contentId");
            var titleId = Text(root, "titleId");

            // "UP1003-PPSA01880_00-PROJECTSILVER000" also contains the ID of the game.
            if (titleId.Length == 0 && contentId.Split('-', '_') is { Length: > 1 } parts)
                titleId = parts[1];

            var content = !root.TryGetProperty("applicationCategoryType", out var category) ? Ps5Content.AddOn
                : category.TryGetInt32(out var number) && number == 0 ? Ps5Content.Game
                : Ps5Content.Application;
            return new Ps5Parameters(FindTitle(root), titleId, contentId, Text(root, "contentVersion"), content);
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException)
        {
            Log.Warn($"{source} is damaged", e);
            return null;
        }
    }

    /// <summary>The console has titles for languages and regions, for example "pt-BR", "es-419" and "zh-Hans".</summary>
    private static string FindTitle(JsonElement root)
    {
        if (!root.TryGetProperty("localizedParameters", out var regions) || regions.ValueKind != JsonValueKind.Object)
            return string.Empty;

        var titles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var region in regions.EnumerateObject().Where(region => region.Value.ValueKind == JsonValueKind.Object))
        {
            if (Text(region.Value, "titleName") is { Length: > 0 } title)
                titles[region.Name] = GameMetadata.CleanTitle(title);
        }

        // Readers of simplified and traditional Chinese need their own characters.
        var culture = Loc.Culture;
        var relatives = culture.TwoLetterISOLanguageName is "zh" ? [] : titles.Keys.Where(name => name.StartsWith(culture.TwoLetterISOLanguageName + "-", StringComparison.OrdinalIgnoreCase));
        string[] names = [culture.Name, CultureInfo.CreateSpecificCulture(culture.Name).Name, .. relatives, Text(regions, "defaultLanguage"), "en-US", .. titles.Keys];
        return names.Where(titles.ContainsKey).Select(name => titles[name]).FirstOrDefault() ?? string.Empty;
    }

    private static string Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString()!.Trim() : string.Empty;
}
