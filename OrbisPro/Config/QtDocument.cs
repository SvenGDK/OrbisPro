using System.Globalization;
using System.Text;

namespace OrbisPro.Config;

/// <summary>Settings of programs that use Qt. Special characters of a text are escaped, and commas separate the entries of a list.</summary>
internal sealed class QtDocument : IConfigDocument
{
    private const string EscapedCharacters = "abfnrtv\"'?\\", Characters = "\a\b\f\n\r\t\v\"'?\\";

    private readonly IniDocument _file;

    private QtDocument(string path) => _file = IniDocument.Load(path).ConvertToUtf8();

    public static QtDocument Load(string path) => new(path);

    public string? Get(string section, string key) => _file.Get(section, key) is { } text ? string.Join(", ", Decode(text)) : null;

    public IReadOnlyList<string> GetList(string section, string key) => _file.Get(section, key) is { Length: > 0 } text ? Decode(text) : [];

    public void Set(string section, string key, string value) => _file.Set(section, key, Encode(value));

    public void Save() => _file.Save();

    internal static IReadOnlyList<string> Decode(string text)
    {
        var entries = new List<string>();
        var entry = new StringBuilder();
        var isQuoted = false;
        for (var i = 0; i < text.Length; i++)
        {
            switch (text[i])
            {
                case '"':
                    isQuoted = !isQuoted;
                    break;
                case ',' when !isQuoted:
                    entries.Add(Finish());
                    break;
                case '\\' when i + 1 < text.Length:
                    i = AddEscaped(text, i + 1, entry);
                    break;
                case ' ' when !isQuoted && entry.Length == 0:
                    break;
                default:
                    entry.Append(text[i]);
                    break;
            }
        }

        entries.Add(Finish());
        return entries;

        // Qt marks its own data types with "@", so a text with this character at the beginning has two of them.
        string Finish()
        {
            var result = entry.ToString();
            entry.Clear();
            return result.StartsWith("@@", StringComparison.Ordinal) ? result[1..] : result;
        }
    }

    internal static string Encode(string value)
    {
        var result = new StringBuilder(value.StartsWith('@') ? "@" : string.Empty);
        foreach (var character in value)
        {
            if (character is '"' or '\\')
                result.Append('\\').Append(character);
            else if (Characters.IndexOf(character, StringComparison.Ordinal) is var index and >= 0 && char.IsControl(character))
                result.Append('\\').Append(EscapedCharacters[index]);
            else
                result.Append(character);
        }

        var needsQuotes = value.StartsWith(' ') || value.EndsWith(' ') || value.AsSpan().ContainsAny(',', ';', '=');
        return needsQuotes ? $"\"{result}\"" : result.ToString();
    }

    /// <returns>Position of the last character of the sequence.</returns>
    private static int AddEscaped(string text, int position, StringBuilder entry)
    {
        if (text[position] != 'x')
        {
            var index = EscapedCharacters.IndexOf(text[position], StringComparison.Ordinal);
            entry.Append(index >= 0 ? Characters[index] : text[position]);
            return position;
        }

        var end = position + 1;
        while (end < text.Length && end - position <= 4 && char.IsAsciiHexDigit(text[end]))
            end++;
        if (ushort.TryParse(text.AsSpan(position + 1, end - position - 1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var code))
            entry.Append((char)code);
        return end - 1;
    }
}
