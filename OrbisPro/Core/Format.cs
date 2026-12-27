using System.Globalization;
using OrbisPro.Localization;

namespace OrbisPro.Core;

internal static class Format
{
    private static readonly string[] Units = ["B", "KB", "MB", "GB", "TB"];

    /// <summary>Formats a size in bytes, for example "1.50 GB".</summary>
    /// <param name="decimals">Fewer decimals are enough for drives.</param>
    public static string Size(long bytes, int decimals = 2)
    {
        if (bytes < 0)
            return string.Empty;

        double value = bytes;
        var unit = 0;
        while (value >= 1024 && unit < Units.Length - 1)
        {
            value /= 1024;
            unit++;
        }

        return Loc.Unit(value.ToString(unit == 0 ? "N0" : $"N{decimals}", CultureInfo.CurrentCulture), Units[unit]);
    }

    /// <summary>Reads a typed number with a point or a comma, also in the digits of an Arabic keyboard.</summary>
    public static double? ReadNumber(string text)
    {
        var plain = string.Concat(text.Trim().Select(character =>
            char.IsDigit(character) ? ((int)char.GetNumericValue(character)).ToString(CultureInfo.InvariantCulture) : character is ',' or '\u066B' ? "." : character.ToString()));
        return double.TryParse(plain, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;
    }

    /// <summary>Formats a duration as m:ss or h:mm:ss.</summary>
    public static string Duration(TimeSpan time)
    {
        if (time < TimeSpan.Zero)
            time = TimeSpan.Zero;

        return time.TotalHours >= 1
            ? $"{(int)time.TotalHours}:{time.Minutes:00}:{time.Seconds:00}"
            : $"{time.Minutes}:{time.Seconds:00}";
    }
}
