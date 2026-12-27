using System.Buffers;
using System.Text.RegularExpressions;

namespace OrbisPro.Localization;

/// <summary>
/// Keeps names and numbers in order when the text around them has the other writing direction. Without help, the sign at the edge
/// of a name such as ".NET", "C++" or "Redistributable (x64)" jumps to its other side in an Arabic or Hebrew text, and an Arabic
/// one turns "PlayStation 5" and "0.0.44-20783" around.
/// </summary>
internal static partial class MixedText
{
    /// <summary>Invisible letters that only have a direction. (WPF ignores the characters that enclose a part of a text.)</summary>
    public const char LeftToRightMark = '\u200E';
    public const char RightToLeftMark = '\u200F';

    private const string RightToLeftLetters = @"\u0590-\u08FF\uFB1D-\uFDFF\uFE70-\uFEFC";

    private static readonly SearchValues<char> LettersAndDigits = SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789");

    /// <summary>Keeps the order of a name or number that stands in a text of the other direction.</summary>
    public static string Keep(string name, bool isRightToLeft) => isRightToLeft
        ? $"{RightToLeftMark}{name}{RightToLeftMark}"
        : $"{LeftToRightMark}{Number().Replace(name, $"{LeftToRightMark}$0{LeftToRightMark}")}{LeftToRightMark}";

    /// <summary>
    /// Keeps the order of all English parts that contain more than one word or a sign. Values that only have a sign between them
    /// follow each other from right to left.
    /// </summary>
    public static string Isolate(string text)
    {
        var separated = Neighbours().Replace(text, $"{RightToLeftMark}$0{RightToLeftMark}");
        return EnglishPart().Replace(separated, part =>
        {
            var value = part.Value;
            if (value[0] == '{')
                return value;

            // The hyphen joins a Hebrew prefix to a name. It belongs to the prefix.
            var start = value[0] == '-' && part.Index > 0 && PrefixLetter().IsMatch(separated[part.Index - 1].ToString()) ? 1 : 0;
            var end = value.Length;
            while (FindEdge(value.AsSpan(start, end - start)) is var (before, after) && before + after > 0)
            {
                start += before;
                end -= after;
            }

            var name = value[start..end];
            return !name.Any(char.IsAsciiLetterOrDigit) || name.All(char.IsLetterOrDigit)
                ? value
                : $"{value[..start]}{Keep(name, isRightToLeft: false)}{value[end..]}";
        });
    }

    /// <summary>Number of signs at the beginning and at the end that belong to the text around the name.</summary>
    private static (int Before, int After) FindEdge(ReadOnlySpan<char> name)
    {
        if (name.IsEmpty)
            return (0, 0);

        // The full stop of ".NET" is part of the name, the one of a sentence is not.
        if (name[0] is ' ' or ',' or ':' or ';' or '!' or '?' or ')' || name[0] == '.' && (name.Length == 1 || !char.IsLetterOrDigit(name[1])))
            return (1, 0);
        if (name[^1] is ' ' or ',' or ':' or ';' or '!' or '?' or '(' or '.')
            return (0, 1);

        // Brackets around the complete part, or with their other half somewhere else.
        var closing = name[0] == '(' ? ClosingBracket(name) : 0;
        if (closing < 0)
            return (1, 0);
        if (closing > 0 && closing == name.Length - 1)
            return (1, 1);
        if (name[^1] == ')' && name.Count('(') < name.Count(')'))
            return (0, 1);

        // A sign of its own, for example the dash between two names.
        if (name.IndexOf(' ') is > 0 and var first && !name[..first].ContainsAny(LettersAndDigits))
            return (first, 0);
        return name.LastIndexOf(' ') is > 0 and var last && !name[last..].ContainsAny(LettersAndDigits) ? (0, name.Length - last) : (0, 0);
    }

    /// <summary>Position of the bracket that closes the first one, or -1.</summary>
    private static int ClosingBracket(ReadOnlySpan<char> text)
    {
        var depth = 0;
        for (var i = 0; i < text.Length; i++)
        {
            depth += text[i] switch { '(' => 1, ')' => -1, _ => 0 };
            if (depth == 0)
                return i;
        }

        return -1;
    }

    /// <summary>Places for values, and words without Arabic or Hebrew letters. Quotation marks and the places end them.</summary>
    [GeneratedRegex($@"\{{[^{{}}]*\}}|[^\s{{}}«»“”״،؛؟{RightToLeftLetters}]+(?: +[^\s{{}}«»“”״،؛؟{RightToLeftLetters}]+)*")]
    private static partial Regex EnglishPart();

    [GeneratedRegex($"[{RightToLeftLetters}]")]
    private static partial Regex PrefixLetter();

    [GeneratedRegex("[0-9]+")]
    private static partial Regex Number();

    /// <summary>The signs between two places for values, for example in "{0}, {1}" and "{0} ({1})".</summary>
    [GeneratedRegex(@"(?<=\{\d\})[\s\p{P}\p{S}-[{}]]+(?=\{\d\})")]
    private static partial Regex Neighbours();
}
