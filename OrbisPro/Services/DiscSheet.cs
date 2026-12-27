using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>Reads the text files that describe a disc: .cue, .gdi, .ccd, .m3u and .toc.</summary>
internal static partial class DiscSheet
{
    /// <summary>Full paths of the files a sheet refers to. Empty for other files.</summary>
    public static IReadOnlyList<string> FilesIn(string path)
    {
        var folder = Path.GetDirectoryName(path) ?? string.Empty;
        try
        {
            var names = Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".cue" or ".toc" => CueFile().Matches(ReadText(path)).Select(NameIn),
                ".gdi" => GdiTrack().Matches(ReadText(path)).Select(NameIn),
                ".ccd" => [Path.GetFileNameWithoutExtension(path) + ".img", Path.GetFileNameWithoutExtension(path) + ".sub"],
                ".m3u" => ReadText(path).Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0 && !line.StartsWith('#')),
                _ => []
            };

            var files = names.Select(name => Path.GetFullPath(Path.Combine(folder, name))).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            // A playlist refers to other sheets.
            return path.EndsWith(".m3u", StringComparison.OrdinalIgnoreCase)
                ? [.. files.Concat(files.Where(file => !file.EndsWith(".m3u", StringComparison.OrdinalIgnoreCase) && File.Exists(file)).SelectMany(FilesIn)).Distinct(StringComparer.OrdinalIgnoreCase)]
                : files;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Log.Warn($"{path} could not be read", e);
            return [];
        }
    }

    /// <summary>Data tracks with the position at which they begin in their file.</summary>
    public static IReadOnlyList<(string File, long Start)> DataTracksIn(string path)
    {
        var folder = Path.GetDirectoryName(path) ?? string.Empty;
        switch (Path.GetExtension(path).ToLowerInvariant())
        {
            case ".ccd":
                return [(Path.ChangeExtension(path, ".img"), 0)];
            case ".gdi":
                // Track type 4 is data. The game is in the last area of the disc, so the tracks are read backwards.
                return [.. GdiTrack().Matches(ReadText(path)).Where(match => match.Groups["type"].Value == "4").Reverse()
                    .Select(match => (Path.Combine(folder, NameIn(match)), 0L))];
        }

        var tracks = new List<(string, long)>();
        var file = string.Empty;
        var sectorSize = 0;
        foreach (var line in ReadText(path).Split('\n').Select(line => line.Trim()))
        {
            if (CueFile().Match(line) is { Success: true } newFile)
            {
                file = Path.Combine(folder, NameIn(newFile));
            }
            else if (CueTrack().Match(line) is { Success: true } track)
            {
                // Audio tracks have no mode.
                sectorSize = track.Groups["size"].Success ? int.Parse(track.Groups["size"].Value, CultureInfo.InvariantCulture) : 0;
            }
            else if (sectorSize > 0 && CueIndex().Match(line) is { Success: true } index)
            {
                // Times are minutes, seconds and 1/75 seconds. One sector lasts 1/75 second.
                var sectors = (Number(index, "minutes") * 60 + Number(index, "seconds")) * 75 + Number(index, "frames");
                tracks.Add((file, sectors * sectorSize));
                sectorSize = 0;
            }
        }

        // Sheets of other programs do not have to follow the CUE format. Their first file is the best guess.
        if (tracks.Count == 0 && FilesIn(path) is [var first, ..])
            tracks.Add((first, 0));
        return tracks;

        static long Number(Match match, string group) => long.Parse(match.Groups[group].Value, CultureInfo.InvariantCulture);
    }

    private static string NameIn(Match match) => match.Groups["quoted"].Success ? match.Groups["quoted"].Value : match.Groups["plain"].Value;

    private static string ReadText(string path)
    {
        var bytes = File.ReadAllBytes(path);
        var encoding = Config.IniDocument.DetectEncoding(bytes, out var preamble);
        return encoding.GetString(bytes, preamble, bytes.Length - preamble);
    }

    [GeneratedRegex("^[ \\t]*(?:FILE|DATAFILE|AUDIOFILE)[ \\t]+(?:\"(?<quoted>[^\"]+)\"|(?<plain>\\S+))", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex CueFile();

    /// <summary>Lines such as: 1 0 4 2352 "track01.bin" 0. The first line only contains the number of tracks.</summary>
    [GeneratedRegex("^[ \\t]*\\d+[ \\t]+\\d+[ \\t]+(?<type>\\d+)[ \\t]+\\d+[ \\t]+(?:\"(?<quoted>[^\"]+)\"|(?<plain>\\S+))", RegexOptions.Multiline)]
    private static partial Regex GdiTrack();

    /// <summary>Lines such as: TRACK 02 MODE1/2352</summary>
    [GeneratedRegex("^TRACK\\s+\\d+\\s+(?:MODE\\d/(?<size>\\d+)|\\S+)", RegexOptions.IgnoreCase)]
    private static partial Regex CueTrack();

    [GeneratedRegex("^INDEX\\s+01\\s+(?<minutes>\\d+):(?<seconds>\\d+):(?<frames>\\d+)", RegexOptions.IgnoreCase)]
    private static partial Regex CueIndex();
}
