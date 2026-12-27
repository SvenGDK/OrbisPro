using System.Globalization;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using OrbisPro.Core;

namespace OrbisPro.Config;

/// <summary>
/// Reads and edits settings of the form { "Section": { "key": value } }. A key such as "List/NAME" stands for the entry
/// "NAME=value" of the list "List".
/// </summary>
internal sealed class JsonDocumentFile : IConfigDocument
{
    private static readonly JsonSerializerOptions Format = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private readonly string _path;
    private readonly JsonObject _root;

    private JsonDocumentFile(string path)
    {
        _path = path;
        try
        {
            _root = File.Exists(path) && JsonNode.Parse(File.ReadAllText(path)) is JsonObject root ? root : [];
        }
        catch (JsonException e)
        {
            throw new InvalidDataException(e.Message, e);
        }
    }

    /// <exception cref="InvalidDataException">The file is damaged.</exception>
    public static JsonDocumentFile Load(string path) => new(path);

    public string? Get(string section, string key)
    {
        var parent = Find(section, create: false);
        if (key.Split('/') is [var list, var name])
            return parent?[list] is JsonArray entries && FindEntry(entries, name) is { } entry ? entry.Contains('=') ? entry[(entry.IndexOf('=') + 1)..].Trim() : "1" : null;

        return parent?[key] switch
        {
            null => null,
            JsonValue value when value.TryGetValue<string>(out var text) => text,
            var value => value.ToJsonString()
        };
    }

    public void SetText(string section, string key, string value) => Find(section, create: true)![key] = value;

    public void Set(string section, string key, string value)
    {
        var target = Find(section, create: true)!;
        if (key.Split('/') is [var list, var name])
        {
            if (target[list] is not JsonArray entries)
                target[list] = entries = [];
            while (FindEntry(entries, name) is { } entry)
                entries.Remove(entries.First(node => TextOf(node) == entry));
            entries.Add($"{name}={value}");
            return;
        }

        // The type of an existing value decides. New values are numbers or switches when they look like it.
        var isText = target[key] is JsonValue old && old.GetValueKind() == JsonValueKind.String;
        target[key] = isText ? JsonValue.Create(value)
            : value is "true" or "false" ? JsonValue.Create(value == "true")
            : long.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) ? JsonValue.Create(number)
            : double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var fraction) ? JsonValue.Create(fraction)
            : JsonValue.Create(value);
    }

    private static string? FindEntry(JsonArray entries, string name) =>
        entries.Select(TextOf).LastOrDefault(entry => entry?.Split('=')[0].Trim().Equals(name, StringComparison.OrdinalIgnoreCase) == true);

    private static string? TextOf(JsonNode? node) => node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    public void Save() => AtomicFile.WriteAllText(_path, _root.ToJsonString(Format));

    private JsonObject? Find(string section, bool create)
    {
        if (section.Length == 0)
            return _root;
        if (_root[section] is JsonObject existing)
            return existing;
        if (!create)
            return null;

        var added = new JsonObject();
        _root[section] = added;
        return added;
    }
}
