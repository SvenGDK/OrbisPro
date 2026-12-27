using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using OrbisPro.Core;

namespace OrbisPro.Emulators;

/// <summary>Remembers the versions that OrbisPro has installed, because many emulators do not tell their version.</summary>
internal static partial class EmulatorVersions
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };
    private static readonly Lock Gate = new();
    private static readonly string ListFile = Path.Combine(AppPaths.Emulators, "Versions.json");

    /// <param name="ProgramSize">Together with the date, this shows whether the user has copied another version since then.</param>
    /// <param name="Files">Installed files, so an update can remove the ones that are not needed any more.</param>
    internal sealed record Entry(string Version, string Id, long ProgramSize, DateTime ProgramDate, IReadOnlyList<string> Files);

    /// <summary>Returns null for emulators that were not installed by OrbisPro.</summary>
    public static Entry? Find(Emulator emulator)
    {
        lock (Gate)
        {
            return emulator.Program is { } program && Read().TryGetValue(emulator.Name, out var entry)
                   && new FileInfo(program) is var file && file.Length == entry.ProgramSize && file.LastWriteTimeUtc == entry.ProgramDate
                ? entry
                : null;
        }
    }

    public static void Save(Emulator emulator, EmulatorRelease release, IReadOnlyList<string> files)
    {
        lock (Gate)
        {
            var program = new FileInfo(emulator.Program!);
            var entries = Read();
            entries[emulator.Name] = new Entry(release.Version, release.Id, program.Length, program.LastWriteTimeUtc, files);
            AtomicFile.WriteAllText(ListFile, JsonSerializer.Serialize(entries, Json));
        }
    }

    /// <summary>Version for the user, or empty when neither OrbisPro nor the program knows it.</summary>
    public static string Describe(Emulator emulator)
    {
        if (Find(emulator) is { } entry)
            return entry.Version;
        if (emulator.Program is not { } program)
            return string.Empty;

        // Some programs add the number of a source code version, for example "v2.7-1-g44e4c7b50" and "0.0.10-release.2+4bec27b".
        var information = FileVersionInfo.GetVersionInfo(program);
        var version = string.IsNullOrWhiteSpace(information.ProductVersion) ? information.FileVersion : information.ProductVersion;
        return SourceVersion().Replace((version ?? string.Empty).Trim().TrimStart('v'), string.Empty);
    }

    /// <summary>
    /// True when a release is newer than the installed emulator. The user can also copy an emulator, for example a test version
    /// that is newer than the latest release.
    /// </summary>
    public static bool IsUpdate(Emulator emulator, EmulatorRelease release)
    {
        if (emulator.Program is not { } program)
            return false;
        if (Find(emulator) is { } installed)
            return installed.Id != release.Id;

        // Some releases only have a date. Then the age of the program counts, which is a little older than its release.
        var version = Describe(emulator);
        return !IsDate(version, out _) && IsDate(release.Version, out var published)
            ? File.GetLastWriteTimeUtc(program) < published.AddDays(-1)
            : IsNewer(release.Version, version);
    }

    private static bool IsDate(string version, out DateTime date) =>
        DateTime.TryParseExact(version, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out date);

    /// <summary>
    /// Compares the numbers and letters of two versions. "2603a" is newer than "2603", but "2.8.2.0" is the same as "2.8.2".
    /// </summary>
    public static bool IsNewer(string version, string installed)
    {
        const string missing = "0";
        var (parts, others) = (VersionPart().Matches(version), VersionPart().Matches(installed));
        for (var i = 0; i < Math.Max(parts.Count, others.Count); i++)
        {
            var (part, other) = (i < parts.Count ? parts[i].Value : missing, i < others.Count ? others[i].Value : missing);
            var order = (ulong.TryParse(part, out var number), ulong.TryParse(other, out var otherNumber)) switch
            {
                (true, true) => number.CompareTo(otherNumber),
                (true, false) => -1,
                (false, true) => 1,
                _ => string.Compare(part, other, StringComparison.OrdinalIgnoreCase)
            };
            if (order != 0)
                return order > 0;
        }

        return false;
    }

    [GeneratedRegex("[0-9]+|[A-Za-z]+")]
    private static partial Regex VersionPart();

    [GeneratedRegex(@"[ +].*$|-\d+-g[0-9a-f]+$")]
    private static partial Regex SourceVersion();

    private static Dictionary<string, Entry> Read()
    {
        try
        {
            return File.Exists(ListFile) ? JsonSerializer.Deserialize<Dictionary<string, Entry>>(File.ReadAllText(ListFile), Json) ?? [] : [];
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
        {
            Log.Warn("The list of installed emulators could not be read", e);
            return [];
        }
    }
}
