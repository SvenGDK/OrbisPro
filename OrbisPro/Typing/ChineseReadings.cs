using System.IO;
using System.Reflection;

namespace OrbisPro.Typing;

/// <summary>
/// Chinese characters for a typed pronunciation: Pinyin letters for Simplified Chinese, Bopomofo signs for Traditional Chinese.
/// Each line of the files starts with a pronunciation, followed by its characters. Frequent characters come first.
/// </summary>
internal sealed class ChineseReadings
{
    private const string Tones = "ˇˋˊ˙ˉ";

    private static readonly Dictionary<string, ChineseReadings?> Loaded = [];
    private readonly Dictionary<string, string> _characters = [];
    private readonly HashSet<char> _letters = [.. Tones];

    private ChineseReadings(Stream stream)
    {
        using var reader = new StreamReader(stream);
        while (reader.ReadLine() is { } line)
        {
            if (line.Split(' ') is not [var reading, var characters])
                continue;

            _characters[reading] = characters;
            _letters.UnionWith(reading);
        }
    }

    /// <summary>Readings for a language, or null when its keyboard types characters directly.</summary>
    public static ChineseReadings? For(string language)
    {
        if (Loaded.TryGetValue(language, out var readings))
            return readings;

        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"Typing.{language}.txt");
        return Loaded[language] = stream is null ? null : new ChineseReadings(stream);
    }

    public bool IsLetter(char character) => _letters.Contains(character);

    /// <summary>
    /// Finds the characters for the first syllable of the typed letters. The length tells how many letters belong to it.
    /// </summary>
    public (string Characters, int Length) Find(string letters)
    {
        for (var length = letters.Length; length > 0; length--)
        {
            if (!_characters.TryGetValue(letters[..length], out var characters))
                continue;

            // The tone is not needed to find a character, but it belongs to the syllable.
            while (length < letters.Length && Tones.Contains(letters[length]))
                length++;
            return (characters, length);
        }

        return (string.Empty, 0);
    }
}
