using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>Finds titles and covers of PS1 and PS2 games by the serial number on the disc.</summary>
internal static partial class TitleDatabase
{
    private static readonly TimeSpan ListAge = TimeSpan.FromDays(90);

    /// <summary>Returns null when the game is unknown or the PC is offline.</summary>
    public static async Task<string?> FindTitleAsync(string platform, string serial)
    {
        try
        {
            return platform switch
            {
                GamePlatform.Ps1 => await FindPs1TitleAsync(serial),
                GamePlatform.Ps2 => await Task.Run(() => FindPs2Title(serial)),
                _ => null
            };
        }
        catch (Exception e) when (Http.IsNetworkError(e) || e is UnauthorizedAccessException)
        {
            Log.Warn($"No title for {serial}", e);
            return null;
        }
    }

    /// <summary>Path of the cover, or null. Covers are downloaded once and kept.</summary>
    public static async Task<string?> FindCoverAsync(string platform, string serial)
    {
        var collection = platform switch
        {
            GamePlatform.Ps1 => "psx-covers",
            GamePlatform.Ps2 => "ps2-covers",
            _ => null
        };
        if (collection is null || !Serial().IsMatch(serial))
            return null;

        var file = Path.Combine(AppPaths.GameIcons, "Covers", $"{serial}.jpg");
        if (File.Exists(file))
            return file;

        try
        {
            var data = await Http.Client.GetByteArrayAsync($"https://raw.githubusercontent.com/xlenore/{collection}/main/covers/default/{serial}.jpg");
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            await File.WriteAllBytesAsync(file, data);
            return file;
        }
        catch (Exception e) when (Http.IsNetworkError(e) || e is UnauthorizedAccessException)
        {
            Log.Warn($"No cover for {serial}", e);
            return null;
        }
    }

    private static async Task<string?> FindPs1TitleAsync(string serial)
    {
        // Every region has its own list: Europe, America and Japan.
        var name = serial[..4] switch
        {
            "SLES" or "SCES" or "SCED" or "SLED" => "plist",
            "SLUS" or "SCUS" or "PAPX" or "PCPX" => "ulist",
            _ => "jlist"
        };

        var file = Path.Combine(AppPaths.Cache, $"{name}.html");
        if (!File.Exists(file) || DateTime.UtcNow - File.GetLastWriteTimeUtc(file) > ListAge)
        {
            var data = await Http.Client.GetByteArrayAsync($"https://psxdatacenter.com/{name}.html");
            await File.WriteAllBytesAsync(file, data);
        }

        var text = await File.ReadAllTextAsync(file, Encoding.GetEncoding(1252));
        foreach (Match row in Ps1Row().Matches(text))
        {
            if (row.Groups["serials"].Value.Contains(serial, StringComparison.OrdinalIgnoreCase))
                return CleanTitle(row.Groups["title"].Value);
        }

        return null;
    }

    /// <summary>PCSX2 brings a list of all PS2 games, so no connection is needed.</summary>
    private static string? FindPs2Title(string serial)
    {
        var newList = Path.Combine(EmulatorCatalog.Pcsx2.Folder, "resources", "GameIndex.yaml");
        var oldList = Path.Combine(EmulatorCatalog.Pcsx2.Folder, "GameIndex.dbf");
        var isNew = File.Exists(newList);
        if (!isNew && !File.Exists(oldList))
            return null;

        var found = false;
        foreach (var line in File.ReadLines(isNew ? newList : oldList))
        {
            if (!found)
            {
                found = isNew
                    ? line.StartsWith(serial + ":", StringComparison.OrdinalIgnoreCase)
                    : line.StartsWith("Serial", StringComparison.Ordinal) && line.TrimEnd().EndsWith(serial, StringComparison.OrdinalIgnoreCase);
                continue;
            }

            var separator = isNew ? ':' : '=';
            if (line.Contains(separator) && line[..line.IndexOf(separator)].Trim().Equals("name", StringComparison.OrdinalIgnoreCase))
                return line[(line.IndexOf(separator) + 1)..].Split(" //")[0].Trim().Trim('"');
        }

        return null;
    }

    /// <summary>"&amp;nbsp;GRAN TURISMO&amp;nbsp; -&amp;nbsp; [ 2 DISCS ]" becomes "Gran Turismo".</summary>
    private static string CleanTitle(string html)
    {
        var text = WebUtility.HtmlDecode(Tag().Replace(html.Split("<br", 2)[0], " ")).Replace('\u00A0', ' ');
        text = string.Join(' ', DiscCount().Replace(text, " ").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).Trim(' ', '-');
        return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text.ToLowerInvariant());
    }

    [GeneratedRegex(@"^[A-Z]{4}-\d{5}$")]
    private static partial Regex Serial();

    [GeneratedRegex("<td class=\"col2\"[^>]*>(?<serials>.*?)</td>\\s*<td class=\"col3\"[^>]*>(?<title>.*?)</td>", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex Ps1Row();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Tag();

    [GeneratedRegex(@"\[\s*\d+\s+DISCS?\s*\]", RegexOptions.IgnoreCase)]
    private static partial Regex DiscCount();
}
