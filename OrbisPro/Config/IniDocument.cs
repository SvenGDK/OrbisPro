using System.IO;
using System.Text;
using OrbisPro.Core;

namespace OrbisPro.Config;

/// <summary>
/// Reads and edits INI and TOML files line by line. Also handles files without sections (Fusion.ini)
/// and files that start with global keys (PCSX2_ui.ini): those keys belong to the section "".
/// </summary>
internal sealed class IniDocument : IConfigDocument
{
    private readonly string _path;
    private readonly bool _toml;
    private readonly List<string> _lines = [];
    private Encoding _encoding;
    private readonly string _newLine;

    private IniDocument(string path, bool toml)
    {
        _path = path;
        _toml = toml;
        _encoding = new UTF8Encoding(false);
        _newLine = Environment.NewLine;

        if (!File.Exists(path))
            return;

        var bytes = File.ReadAllBytes(path);
        _encoding = DetectEncoding(bytes, out var preamble);
        var text = _encoding.GetString(bytes, preamble, bytes.Length - preamble);
        _newLine = DetectNewLine(text);
        _lines.AddRange(text.Split('\n').Select(line => line.TrimEnd('\r')));

        // Split leaves an empty entry after the final line break.
        if (_lines.Count > 0 && _lines[^1].Length == 0)
            _lines.RemoveAt(_lines.Count - 1);
    }

    public static IniDocument Load(string path) => new(path, toml: false);

    public static IniDocument LoadToml(string path) => new(path, toml: true);

    /// <summary>Stores the file as UTF-8 from now on, so names in every language survive.</summary>
    public IniDocument ConvertToUtf8()
    {
        _encoding = new UTF8Encoding(false);
        return this;
    }

    public string? Get(string section, string key)
    {
        var index = FindKey(section, key, out _);
        return index < 0 ? null : ParseLine(_lines[index]).Value;
    }

    public void Set(string section, string key, string value)
    {
        var index = FindKey(section, key, out var insertAt);
        if (index >= 0)
        {
            _lines[index] = ReplaceValue(_lines[index], value);
            return;
        }

        var line = $"{key}{(UsesSpaces() ? " = " : "=")}{(_toml ? ToTomlLiteral(value) : value)}";
        if (insertAt >= 0)
        {
            _lines.Insert(insertAt, line);
            return;
        }

        if (section.Length > 0)
        {
            if (_lines.Count > 0 && _lines[^1].Trim().Length > 0)
                _lines.Add(string.Empty);
            _lines.Add($"[{section}]");
        }

        _lines.Add(line);
    }

    public IEnumerable<(string Section, string Key, string Value)> Entries()
    {
        var section = string.Empty;
        foreach (var line in _lines)
        {
            if (IsSection(line, out var name))
                section = name;
            else if (!IsComment(line) && line.Contains('='))
            {
                var (key, value) = ParseLine(line);
                yield return (section, key, value);
            }
        }
    }

    public void Save() =>
        AtomicFile.WriteAllText(_path, string.Concat(_lines.Select(line => line + _newLine)), _encoding);

    /// <param name="insertAt">Line at which a missing key can be inserted, or -1 when the section is missing.</param>
    private int FindKey(string section, string key, out int insertAt)
    {
        var current = string.Empty;
        insertAt = section.Length == 0 ? 0 : -1;

        for (var i = 0; i < _lines.Count; i++)
        {
            var line = _lines[i];
            if (IsSection(line, out var name))
            {
                current = name;
                if (Matches(current, section))
                    insertAt = i + 1;
                continue;
            }

            if (!Matches(current, section) || line.Trim().Length == 0)
                continue;

            insertAt = i + 1;
            if (!IsComment(line) && line.Contains('=') && ParseLine(line).Key.Equals(key, StringComparison.OrdinalIgnoreCase))
                return i;
        }

        return -1;
    }

    private static bool Matches(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);

    private bool UsesSpaces() => _toml || _lines.Any(line => !IsComment(line) && line.Contains(" = ", StringComparison.Ordinal));

    private static bool IsComment(string line)
    {
        var trimmed = line.AsSpan().TrimStart();
        return trimmed.Length > 0 && trimmed[0] is ';' or '#';
    }

    private static bool IsSection(string line, out string name)
    {
        var trimmed = line.Trim();
        var end = trimmed.IndexOf(']');
        if (trimmed.Length > 2 && trimmed[0] == '[' && trimmed[1] != '[' && end > 0)
        {
            name = trimmed[1..end].Trim();
            return true;
        }

        name = string.Empty;
        return false;
    }

    private (string Key, string Value) ParseLine(string line)
    {
        var separator = line.IndexOf('=');
        var key = line[..separator].Trim();
        var raw = line[(separator + 1)..];
        if (!_toml)
            return (key, raw.Trim());

        var (start, length) = TomlValueRange(raw);
        return (key, Unquote(raw.Substring(start, length)));
    }

    private string ReplaceValue(string line, string value)
    {
        var separator = line.IndexOf('=');
        var raw = line[(separator + 1)..];

        if (!_toml)
        {
            var leading = raw.Length - raw.TrimStart().Length;
            return string.Concat(line.AsSpan(0, separator + 1), raw.AsSpan(0, Math.Min(leading, 1)), value);
        }

        var (start, length) = TomlValueRange(raw);
        var old = raw.Substring(start, length);
        var literal = old.StartsWith('"') || old.StartsWith('\'') ? Quote(value) : ToTomlLiteral(value);

        // Keep floating point values floating point: 6.0 must not turn into 6.
        if (old.Contains('.') && !literal.StartsWith('"') && long.TryParse(literal, out _))
            literal += ".0";

        return string.Concat(line.AsSpan(0, separator + 1), raw.AsSpan(0, start), literal, raw.AsSpan(start + length));
    }

    /// <summary>Finds the value inside "  value   # comment".</summary>
    private static (int Start, int Length) TomlValueRange(string raw)
    {
        var start = 0;
        while (start < raw.Length && char.IsWhiteSpace(raw[start]))
            start++;

        if (start < raw.Length && raw[start] is '"' or '\'')
        {
            var quote = raw[start];
            for (var i = start + 1; i < raw.Length; i++)
            {
                if (quote == '"' && raw[i] == '\\')
                    i++;
                else if (raw[i] == quote)
                    return (start, i - start + 1);
            }

            return (start, raw.Length - start);
        }

        var end = raw.IndexOf('#', start);
        if (end < 0)
            end = raw.Length;
        while (end > start && char.IsWhiteSpace(raw[end - 1]))
            end--;
        return (start, end - start);
    }

    private static string ToTomlLiteral(string value)
    {
        if (value is "true" or "false" ||
            double.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out _))
            return value;
        return Quote(value);
    }

    private static string Quote(string value) =>
        $"\"{value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)}\"";

    private static string Unquote(string value)
    {
        if (value.Length < 2 || value[0] != value[^1] || value[0] is not ('"' or '\''))
            return value;

        var inner = value[1..^1];
        return value[0] == '\''
            ? inner
            : inner.Replace("\\\"", "\"", StringComparison.Ordinal).Replace("\\\\", "\\", StringComparison.Ordinal);
    }

    /// <summary>Files keep their line breaks, because some emulators do not understand the other kind.</summary>
    internal static string DetectNewLine(string text) =>
        text.Contains("\r\n", StringComparison.Ordinal) || !text.Contains('\n') ? "\r\n" : "\n";

    /// <summary>Older OrbisPro versions and some emulators write the system code page instead of UTF-8.</summary>
    internal static Encoding DetectEncoding(byte[] bytes, out int preamble)
    {
        if (bytes.AsSpan().StartsWith(Encoding.UTF8.Preamble))
        {
            preamble = 3;
            return new UTF8Encoding(true);
        }

        if (bytes.AsSpan().StartsWith(Encoding.Unicode.Preamble))
        {
            preamble = 2;
            return Encoding.Unicode;
        }

        preamble = 0;
        var strict = new UTF8Encoding(false, throwOnInvalidBytes: true);
        try
        {
            strict.GetCharCount(bytes);
            return new UTF8Encoding(false);
        }
        catch (DecoderFallbackException)
        {
            return Encoding.GetEncoding(0);
        }
    }
}
