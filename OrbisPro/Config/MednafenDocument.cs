using System.IO;
using System.Text;
using OrbisPro.Core;

namespace OrbisPro.Config;

/// <summary>Reads and edits Mednafen's configuration, which stores one "key value" pair per line.</summary>
internal sealed class MednafenDocument : IConfigDocument
{
    private readonly string _path;
    private readonly List<string> _lines = [];
    private readonly string _newLine = "\n";

    private MednafenDocument(string path)
    {
        _path = path;
        if (!File.Exists(path))
            return;

        var text = File.ReadAllText(path);
        _newLine = IniDocument.DetectNewLine(text);
        _lines.AddRange(text.TrimEnd('\r', '\n').Split('\n').Select(line => line.TrimEnd('\r')));
    }

    public static MednafenDocument Load(string path) => new(path);

    public string? Get(string section, string key)
    {
        var index = Find(key);
        return index < 0 ? null : _lines[index][key.Length..].Trim();
    }

    public void Set(string section, string key, string value)
    {
        var line = $"{key} {value}";
        var index = Find(key);
        if (index >= 0)
            _lines[index] = line;
        else
            _lines.Add(line);
    }

    public void Save() =>
        AtomicFile.WriteAllText(_path, string.Join(_newLine, _lines) + _newLine, new UTF8Encoding(false));

    private int Find(string key) =>
        _lines.FindIndex(line => line.StartsWith(key, StringComparison.Ordinal) && (line.Length == key.Length || line[key.Length] == ' '));
}
