using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using OrbisPro.Core;
using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>
/// Games, applications and folders. The files have the same format as in earlier versions:
/// Games\GamesList.json, Apps\AppsList.json and System\Folders.json.
/// </summary>
internal sealed class LibraryStore
{
    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private static readonly string[] DefaultApps =
        ["X", "Web Browser", "Gallery", "Library", "File Browser", "Settings", "OrbisPro Update"];

    private readonly List<LibraryItem> _apps = [];
    private readonly List<LibraryItem> _games = [];
    private readonly List<string> _folders = [];

    private LibraryStore() => Load();

    public static LibraryStore Current { get; } = new();

    public event Action? Changed;

    public IReadOnlyList<LibraryItem> Apps => _apps;

    public IReadOnlyList<LibraryItem> Games => _games;

    public IReadOnlyList<string> Folders => _folders;

    public IEnumerable<LibraryItem> All => _apps.Concat(_games);

    public IReadOnlyList<LibraryItem> ItemsIn(string folder) =>
        [.. All.Where(item => item.Group.Equals(folder, StringComparison.OrdinalIgnoreCase))];

    /// <summary>True when the entry lies in an existing folder. Groups without a folder are ignored.</summary>
    public bool IsInFolder(LibraryItem item) => item.Group.Length > 0 && FolderExists(item.Group);

    public bool FolderExists(string name) => _folders.Contains(name, StringComparer.OrdinalIgnoreCase);

    public bool Contains(LibraryItem item) => ListOf(item.Kind).Any(existing => existing.IsSameAs(item));

    /// <summary>Adds an entry. Returns false when it is in the library already.</summary>
    public bool Add(LibraryItem item)
    {
        if (Contains(item))
            return false;

        ListOf(item.Kind).Add(item);
        Save(item.Kind);
        Changed?.Invoke();
        return true;
    }

    /// <summary>Adds all entries that are not in the library yet and returns their number.</summary>
    public int AddRange(IEnumerable<LibraryItem> items)
    {
        var added = new List<LibraryItem>();
        foreach (var item in items)
        {
            if (Contains(item))
                continue;
            ListOf(item.Kind).Add(item);
            added.Add(item);
        }

        foreach (var kind in added.Select(item => item.Kind).Distinct())
            Save(kind);
        if (added.Count > 0)
            Changed?.Invoke();
        return added.Count;
    }

    /// <summary>Brings back the applications that belong to OrbisPro.</summary>
    public int RestoreDefaultApps() => AddRange(DefaultApps.Select(CreateSystemApp));

    public void Remove(LibraryItem item)
    {
        if (ListOf(item.Kind).RemoveAll(existing => existing.IsSameAs(item)) == 0)
            return;

        Save(item.Kind);
        Changed?.Invoke();
    }

    /// <param name="emulator">Name of the emulator, or empty for the usual one.</param>
    public void SetEmulator(LibraryItem item, string emulator)
    {
        item.Emulator = emulator;
        foreach (var existing in ListOf(item.Kind).Where(existing => existing.IsSameAs(item)))
            existing.Emulator = emulator;
        Save(item.Kind);
    }

    /// <summary>
    /// Creates a folder or changes an existing one so that it contains exactly the given entries.
    /// </summary>
    /// <param name="oldName">Current name of the folder, or null for a new one.</param>
    public void SaveFolder(string? oldName, string name, IReadOnlyCollection<LibraryItem> items)
    {
        var index = oldName is null ? -1 : _folders.FindIndex(folder => folder.Equals(oldName, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
            _folders[index] = name;
        else
            _folders.Add(name);

        foreach (var item in All)
        {
            var isIn = items.Any(item.IsSameAs);
            var wasIn = item.Group.Equals(oldName ?? name, StringComparison.OrdinalIgnoreCase);
            if (isIn)
                item.Group = name;
            else if (wasIn)
                item.Group = string.Empty;
        }

        SaveAll();
    }

    /// <summary>Removes the folder. Its entries return to the Home row.</summary>
    public void DeleteFolder(string name)
    {
        _folders.RemoveAll(folder => folder.Equals(name, StringComparison.OrdinalIgnoreCase));
        foreach (var item in All.Where(item => item.Group.Equals(name, StringComparison.OrdinalIgnoreCase)))
            item.Group = string.Empty;
        SaveAll();
    }

    private static LibraryItem CreateSystemApp(string name) => new() { Kind = LibraryKind.App, Name = name, Platform = string.Empty };

    private List<LibraryItem> ListOf(LibraryKind kind) => kind == LibraryKind.Game ? _games : _apps;

    private void Load()
    {
        if (Read<AppsFile>(AppPaths.AppsFile)?.Apps is { } apps)
            _apps.AddRange(apps.Select(entry => entry.ToItem(LibraryKind.App)));
        else
            _apps.AddRange(DefaultApps.Select(CreateSystemApp));

        if (Read<GamesFile>(AppPaths.GamesFile)?.Games is { } games)
            _games.AddRange(games.Select(entry => entry.ToItem(LibraryKind.Game)));

        if (Read<FoldersFile>(AppPaths.FoldersFile)?.Folders is { } folders)
            _folders.AddRange(folders.Select(folder => folder.Name).OfType<string>().Where(name => name.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase));
    }

    private static T? Read<T>(string path) where T : class
    {
        if (!File.Exists(path))
            return null;

        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Json);
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException or NotSupportedException)
        {
            Log.Error($"{path} could not be read", e);
            try
            {
                // Keep the damaged file so nothing is lost when a new one is written.
                File.Copy(path, $"{path}.damaged", overwrite: true);
            }
            catch (Exception copyError) when (copyError is IOException or UnauthorizedAccessException)
            {
                Log.Warn("The damaged file could not be copied", copyError);
            }

            return null;
        }
    }

    private void SaveAll()
    {
        Save(LibraryKind.App);
        Save(LibraryKind.Game);
        Write(AppPaths.FoldersFile, new FoldersFile { Folders = [.. _folders.Select(name => new FolderEntry { Name = name })] });
        Changed?.Invoke();
    }

    private void Save(LibraryKind kind)
    {
        if (kind == LibraryKind.Game)
            Write(AppPaths.GamesFile, new GamesFile { Games = [.. _games.Select(Entry.From)] });
        else
            Write(AppPaths.AppsFile, new AppsFile { Apps = [.. _apps.Select(Entry.From)] });
    }

    private static void Write<T>(string path, T content)
    {
        try
        {
            AtomicFile.WriteAllText(path, JsonSerializer.Serialize(content, Json));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Error($"{path} could not be saved", e);
        }
    }

    private sealed class AppsFile
    {
        public List<Entry>? Apps { get; init; }
    }

    private sealed class GamesFile
    {
        public List<Entry>? Games { get; init; }
    }

    private sealed class FoldersFile
    {
        public List<FolderEntry>? Folders { get; init; }
    }

    private sealed class FolderEntry
    {
        public string? Name { get; init; }
    }

    private sealed class Entry
    {
        public string? Name { get; init; }
        public string? Group { get; init; }
        public string? IconPath { get; init; }
        public string? ExecutablePath { get; init; }

        [JsonConverter(typeof(TextBoolConverter))]
        public bool ShowInLibrary { get; init; } = true;

        [JsonConverter(typeof(TextBoolConverter))]
        public bool ShowOnHome { get; init; } = true;

        public string? BackgroundPath { get; init; }
        public string? Platform { get; init; }
        public string? Emulator { get; init; }

        public static Entry From(LibraryItem item) => new()
        {
            Name = item.Name,
            Group = item.Group,
            IconPath = item.IconPath,
            ExecutablePath = item.ExecutablePath,
            ShowInLibrary = item.ShowInLibrary,
            ShowOnHome = item.ShowOnHome,
            BackgroundPath = item.BackgroundPath,
            Platform = item.Platform,
            Emulator = item.Emulator.Length > 0 ? item.Emulator : null
        };

        public LibraryItem ToItem(LibraryKind kind)
        {
            var path = ExecutablePath ?? string.Empty;
            var name = Name ?? string.Empty;

            // Earlier versions showed the folder name of PS3 games. The real title is in PARAM.SFO.
            if (kind == LibraryKind.Game && (name.Length == 0 || name.Equals("EBOOT", StringComparison.OrdinalIgnoreCase)))
                name = GameMetadata.ReadFor(path)?.Title is { Length: > 0 } title ? title : Path.GetFileNameWithoutExtension(path);

            return new LibraryItem
            {
                Kind = kind,
                Name = name.Length > 0 ? name : "?",
                Group = Group ?? string.Empty,
                IconPath = IconPath ?? string.Empty,
                ExecutablePath = path,
                ShowInLibrary = ShowInLibrary,
                ShowOnHome = ShowOnHome,
                BackgroundPath = BackgroundPath ?? string.Empty,
                Platform = Platform ?? (kind == LibraryKind.Game ? GamePlatform.Pc : string.Empty),
                Emulator = Emulator ?? string.Empty
            };
        }
    }

    /// <summary>The files store these values as the texts "True" and "False".</summary>
    private sealed class TextBoolConverter : JsonConverter<bool>
    {
        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.TokenType switch
        {
            JsonTokenType.True => true,
            JsonTokenType.False => false,
            JsonTokenType.String => !"false".Equals(reader.GetString(), StringComparison.OrdinalIgnoreCase),
            _ => throw new JsonException()
        };

        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value ? "True" : "False");
    }
}
