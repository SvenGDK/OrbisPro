using System.IO;
using System.Text;
using OrbisPro.Core;

namespace OrbisPro.Config;

/// <summary>
/// Reads and edits single values in the YAML files of RPCS3 and Vita3K.
/// A section is the path of parent keys separated by '/', for example "Video/Performance Overlay".
/// </summary>
internal sealed class YamlDocument : IConfigDocument
{
    private readonly string _path;
    private readonly Encoding _encoding = new UTF8Encoding(false);
    private readonly List<string> _lines = [];
    private readonly string _newLine = "\n";

    private YamlDocument(string path)
    {
        _path = path;
        if (!File.Exists(path))
            return;

        var bytes = File.ReadAllBytes(path);
        _encoding = IniDocument.DetectEncoding(bytes, out var preamble);
        var text = _encoding.GetString(bytes, preamble, bytes.Length - preamble);
        _newLine = IniDocument.DetectNewLine(text);
        _lines.AddRange(text.Split('\n').Select(line => line.TrimEnd('\r')));
        while (_lines.Count > 0 && _lines[^1].Length == 0)
            _lines.RemoveAt(_lines.Count - 1);
    }

    public static YamlDocument Load(string path) => new(path);

    public string? Get(string section, string key)
    {
        var index = Find(section, key, out _, out _);
        return index < 0 ? null : Unquote(Split(_lines[index]).Value);
    }

    public void Set(string section, string key, string value)
    {
        var index = Find(section, key, out var insertAt, out var indent);
        if (index >= 0)
        {
            var line = _lines[index];
            _lines[index] = $"{line[..Indentation(line)]}{Split(line).Key}: {ToScalar(value)}";
            return;
        }

        if (insertAt < 0)
        {
            // Create the missing parents at the end of the file.
            insertAt = EndOfDocument;
            var parents = section.Split('/', StringSplitOptions.RemoveEmptyEntries);
            for (var depth = 0; depth < parents.Length; depth++)
                _lines.Insert(insertAt++, $"{new string(' ', depth * 2)}{parents[depth]}:");
            indent = parents.Length * 2;
        }

        // An empty section is written as "Section: {}" and must be opened first.
        if (insertAt > 0 && section.Length > 0 && Split(_lines[insertAt - 1]).Value is "{}")
            _lines[insertAt - 1] = _lines[insertAt - 1].TrimEnd()[..^2].TrimEnd();
        _lines.Insert(insertAt, $"{new string(' ', indent)}{key}: {ToScalar(value)}");
    }

    public void Save() =>
        AtomicFile.WriteAllText(_path, string.Join(_newLine, _lines) + _newLine, _encoding);

    /// <summary>Position behind the last entry. Some files end with the marker "...".</summary>
    private int EndOfDocument => _lines.FindLastIndex(line => line.Trim() is not ("" or "...")) + 1;

    /// <param name="insertAt">
    /// Line for a missing key, or -1 when the section is missing. It is directly below the name of the section, because
    /// the lines behind the last key can belong to a deeper section.
    /// </param>
    private int Find(string section, string key, out int insertAt, out int indent)
    {
        var target = section.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var stack = new List<(int Indent, string Key)>();
        insertAt = target.Length == 0 ? EndOfDocument : -1;
        indent = target.Length * 2;

        for (var i = 0; i < _lines.Count; i++)
        {
            var line = _lines[i];
            var trimmed = line.TrimStart();
            if (trimmed.Length == 0 || trimmed[0] == '#' || trimmed.StartsWith("---", StringComparison.Ordinal) ||
                trimmed.StartsWith("- ", StringComparison.Ordinal) || !trimmed.Contains(':'))
                continue;

            var level = Indentation(line);
            while (stack.Count > 0 && stack[^1].Indent >= level)
                stack.RemoveAt(stack.Count - 1);

            var (name, _) = Split(line);
            var inTarget = stack.Count == target.Length && !stack.Where((entry, n) => entry.Key != target[n]).Any();
            if (inTarget)
            {
                indent = level;
                if (name == key)
                    return i;
            }

            stack.Add((level, name));
            if (target.Length > 0 && insertAt < 0 && stack.Count == target.Length &&
                !stack.Where((entry, n) => entry.Key != target[n]).Any())
            {
                insertAt = i + 1;
                indent = level + 2;
            }
        }

        return -1;
    }

    private static int Indentation(string line) => line.Length - line.TrimStart(' ').Length;

    private static (string Key, string Value) Split(string line)
    {
        // Keys can be quoted and values can contain colons (paths), so only ": " or a final ":" separates them.
        var trimmed = line.Trim();
        var separator = trimmed.IndexOf(": ", StringComparison.Ordinal);
        if (separator < 0)
            separator = trimmed.EndsWith(':') ? trimmed.Length - 1 : trimmed.IndexOf(':');
        return (Unquote(trimmed[..separator]), trimmed[(separator + 1)..].Trim());
    }

    private static string Unquote(string value) =>
        value.Length >= 2 && value[0] == value[^1] && value[0] is '"' or '\''
            ? value[1..^1].Replace("\\\"", "\"", StringComparison.Ordinal).Replace("\\\\", "\\", StringComparison.Ordinal)
            : value;

    private static string ToScalar(string value)
    {
        var mustQuote = value.Length == 0
                        || value.Equals("null", StringComparison.OrdinalIgnoreCase)
                        || value == "~"
                        || value != value.Trim()
                        || value.Contains(": ", StringComparison.Ordinal)
                        || value.Contains(" #", StringComparison.Ordinal)
                        || "!&*-?|>@`%{}[],#\"':".Contains(value[0], StringComparison.Ordinal) && !double.TryParse(value, System.Globalization.CultureInfo.InvariantCulture, out _);
        return mustQuote
            ? $"\"{value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)}\""
            : value;
    }
}
