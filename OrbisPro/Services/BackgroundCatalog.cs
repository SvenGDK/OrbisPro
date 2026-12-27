using System.IO;
using OrbisPro.Config;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>Backgrounds that can be selected in the settings.</summary>
internal static class BackgroundCatalog
{
    public const string Custom = "Custom";
    public const string None = "None";

    private static readonly Dictionary<string, string> Files = new()
    {
        ["Blue Bubbles"] = "bluecircles.mp4",
        ["Blue Bokeh Dust"] = "Bluebokehdust.mp4",
        ["Golden Dust"] = "Goldendust.mp4",
        ["Orange/Red Gradient Waves"] = "gradient_bg.mp4",
        ["PS2 Dots"] = "ps2_bg.mp4"
    };

    /// <summary>Names as they are stored in Settings.ini.</summary>
    public static IReadOnlyList<string> Names { get; } = [.. Files.Keys, Custom, None];

    public static bool IsBlack => AppSettings.Current.Background == None;

    /// <summary>File of the selected background, or null when there is none or the file is missing.</summary>
    public static string? CurrentFile
    {
        get
        {
            var name = AppSettings.Current.Background;
            var path = name == Custom
                ? AppSettings.Current.CustomBackgroundPath
                : Files.TryGetValue(name, out var file) ? Path.Combine(AppPaths.Backgrounds, file) : null;
            return path is not null && Path.IsPathFullyQualified(path) && File.Exists(path) ? path : null;
        }
    }

    public static bool IsPicture(string path) =>
        Path.GetExtension(path).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png" or ".bmp" or ".webp" or ".tif" or ".tiff";
}
