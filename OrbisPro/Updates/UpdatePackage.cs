using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Text.Json;

namespace OrbisPro.Updates;

/// <summary>A program file that an update replaces, adds or removes.</summary>
/// <param name="Name">Path below the folder of OrbisPro.</param>
/// <param name="Exists">The installed version has this file.</param>
/// <param name="IsObsolete">The new version does not have it.</param>
internal readonly record struct FileChange(string Name, bool Exists, bool IsObsolete);

/// <summary>The files of a new version.</summary>
/// <param name="folder">Folder with the extracted files.</param>
internal sealed class UpdatePackage(string folder)
{
    public const string Program = "OrbisPro.exe";
    private const string Dependencies = "OrbisPro.deps.json";
    private const string PlayerFolder = "libvlc";

    /// <summary>The program itself, in the order of its replacement.</summary>
    private static readonly string[] MainFiles = [Dependencies, "OrbisPro.runtimeconfig.json", "OrbisPro.dll", Program];

    /// <summary>A package with these parts contains the complete media player.</summary>
    private static readonly string[] PlayerParts =
        [@"libvlc\win-x64\libvlc.dll", @"libvlc\win-x64\libvlccore.dll", @"libvlc\win-x64\plugins\codec\libavcodec_plugin.dll"];

    /// <summary>Files with the data of the user. An update never replaces them.</summary>
    private static readonly string[] UserFiles =
        [@"System\Settings.ini", @"System\Folders.json", @"Apps\AppsList.json", @"Games\GamesList.json"];

    public string Folder { get; } = folder;

    /// <summary>Extracts a downloaded package and checks it.</summary>
    /// <param name="expected">Version that the package must contain.</param>
    /// <exception cref="InvalidDataException">The package is damaged.</exception>
    /// <exception cref="UpdateNotReadyException">The package contains another version.</exception>
    public static UpdatePackage Extract(string file, string folder, Version expected)
    {
        if (Directory.Exists(folder))
            Directory.Delete(folder, recursive: true);
        ZipFile.ExtractToDirectory(file, folder);
        CheckFiles(file, folder);

        var version = ReadVersion(folder);
        return version == expected ? new UpdatePackage(folder) : throw new UpdateNotReadyException(version, expected);
    }

    /// <summary>
    /// Compares the sizes, because .NET does not notice when the data of a file ends too early. Also writes everything to
    /// the drive, so the files are complete before they replace others.
    /// </summary>
    private static void CheckFiles(string file, string folder)
    {
        using var package = ZipFile.OpenRead(file);
        foreach (var entry in package.Entries.Where(entry => entry.Name.Length > 0))
        {
            using var handle = File.OpenHandle(Path.Combine(folder, entry.FullName), FileMode.Open, FileAccess.ReadWrite);
            if (RandomAccess.GetLength(handle) != entry.Length)
                throw new InvalidDataException($"{entry.FullName} is damaged.");
            RandomAccess.FlushToDisk(handle);
        }
    }

    /// <summary>Version of the program in a folder, or null when it is not there.</summary>
    public static Version? ReadVersion(string programFolder)
    {
        var program = Path.Combine(programFolder, Program);
        return File.Exists(program) && Version.TryParse(FileVersionInfo.GetVersionInfo(program).FileVersion, out var version)
            ? UpdateSource.Normalize(version)
            : null;
    }

    /// <summary>
    /// Everything that changes in the folder of OrbisPro. The libraries come first, and files are only removed at the end:
    /// this way, the old version can still start after an interruption and return to its files.
    /// </summary>
    public IReadOnlyList<FileChange> FindChanges(string programFolder)
    {
        var files = Directory.EnumerateFiles(Folder, "*", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(Folder, file))
            .Select(name => new FileChange(name, File.Exists(Path.Combine(programFolder, name)), IsObsolete: false))
            .Where(change => !change.Exists || !UserFiles.Contains(change.Name, StringComparer.OrdinalIgnoreCase))
            .OrderBy(change => Array.FindIndex(MainFiles, name => name.Equals(change.Name, StringComparison.OrdinalIgnoreCase)));
        return [.. files, .. FindObsolete(programFolder).Select(name => new FileChange(name, Exists: true, IsObsolete: true))];
    }

    /// <summary>Program files of the installed version that the new one does not have. Files of the user are never part of this.</summary>
    private List<string> FindObsolete(string programFolder)
    {
        // Without one of the lists nobody knows what belongs to OrbisPro, so everything stays.
        if (ReadLibraries(programFolder) is not { } old || ReadLibraries(Folder) is not { } current)
            return [];

        // Older versions also brought the documentation of each library as XML file.
        var names = old.Except(current, StringComparer.OrdinalIgnoreCase)
            .SelectMany(IEnumerable<string> (name) => [name, name + ".config", Path.ChangeExtension(name, ".pdb")])
            .Concat(old.Select(name => Path.ChangeExtension(name, ".xml")));

        var player = Path.Combine(programFolder, PlayerFolder);
        if (PlayerParts.All(part => File.Exists(Path.Combine(Folder, part))) && Directory.Exists(player))
            names = names.Concat(Directory.EnumerateFiles(player, "*", SearchOption.AllDirectories).Select(file => Path.GetRelativePath(programFolder, file)));

        return [.. names.Distinct(StringComparer.OrdinalIgnoreCase).Where(name => !File.Exists(Path.Combine(Folder, name)) && File.Exists(Path.Combine(programFolder, name)))];
    }

    /// <summary>Every version brings a list of its libraries. Returns null when it is missing or damaged.</summary>
    private static IReadOnlyList<string>? ReadLibraries(string programFolder)
    {
        var list = Path.Combine(programFolder, Dependencies);
        if (!File.Exists(list))
            return null;

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllBytes(list));
            var files = new List<string>();
            foreach (var library in document.RootElement.GetProperty("targets").EnumerateObject().SelectMany(target => target.Value.EnumerateObject()))
            {
                foreach (var kind in library.Value.EnumerateObject())
                {
                    if (kind.Name is "runtime" or "native")
                        files.AddRange(kind.Value.EnumerateObject().Select(file => Path.GetFileName(file.Name)));
                    else if (kind.Name is "runtimeTargets")
                        files.AddRange(kind.Value.EnumerateObject().Select(file => file.Name.Replace('/', '\\')));
                }
            }

            return files.Count > 0 ? files : null;
        }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return null;
        }
    }
}
