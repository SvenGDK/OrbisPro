namespace OrbisPro.Typing;

/// <summary>
/// Puts the letters of the Korean keyboard together to syllables: ㅎ, ㅏ and ㄴ become 한. A syllable consists of a first
/// consonant, a vowel and sometimes a last consonant, and Unicode contains all of them in a fixed order.
/// </summary>
internal static class Hangul
{
    private const string Firsts = "ㄱㄲㄴㄷㄸㄹㅁㅂㅃㅅㅆㅇㅈㅉㅊㅋㅌㅍㅎ";
    private const string Vowels = "ㅏㅐㅑㅒㅓㅔㅕㅖㅗㅘㅙㅚㅛㅜㅝㅞㅟㅠㅡㅢㅣ";

    /// <summary>The first place stands for a syllable without a last consonant.</summary>
    private const string Lasts = " ㄱㄲㄳㄴㄵㄶㄷㄹㄺㄻㄼㄽㄾㄿㅀㅁㅂㅄㅅㅆㅇㅈㅊㅋㅌㅍㅎ";

    private const char FirstSyllable = '가';
    private const char LastSyllable = '힣';

    /// <summary>Letters that consist of two others.</summary>
    private static readonly string[] Pairs =
    [
        "ㅗㅏㅘ", "ㅗㅐㅙ", "ㅗㅣㅚ", "ㅜㅓㅝ", "ㅜㅔㅞ", "ㅜㅣㅟ", "ㅡㅣㅢ",
        "ㄱㅅㄳ", "ㄴㅈㄵ", "ㄴㅎㄶ", "ㄹㄱㄺ", "ㄹㅁㄻ", "ㄹㅂㄼ", "ㄹㅅㄽ", "ㄹㅌㄾ", "ㄹㅍㄿ", "ㄹㅎㅀ", "ㅂㅅㅄ"
    ];

    /// <summary>Adds a letter to the last character. Returns null when it starts a new one.</summary>
    public static string? Join(char last, char typed)
    {
        var isVowel = Vowels.Contains(typed);
        if (last is < FirstSyllable or > LastSyllable)
        {
            // Two letters that are no syllable yet
            if (isVowel && Firsts.Contains(last))
                return Syllable(last, typed).ToString();
            return isVowel && Vowels.Contains(last) ? Combine(last, typed)?.ToString() : null;
        }

        var (first, vowel, end) = Split(last);
        if (end == ' ')
        {
            if (isVowel)
                return Combine(vowel, typed) is { } both ? Syllable(first, both).ToString() : null;
            return Lasts.Contains(typed) ? Syllable(first, vowel, typed).ToString() : null;
        }

        if (!isVowel)
            return Combine(end, typed) is { } double_ ? Syllable(first, vowel, double_).ToString() : null;

        // A vowel takes the last consonant into its own syllable: 간 and ㅏ are 가나.
        var (stays, moves) = Take(end) is var (one, two) ? (one, two) : (' ', end);
        return $"{Syllable(first, vowel, stays)}{Syllable(moves, typed)}";
    }

    /// <summary>Removes the letter that was typed last. Returns an empty text for a single letter.</summary>
    public static string RemoveLast(char last)
    {
        if (last is < FirstSyllable or > LastSyllable)
            return Take(last)?.First.ToString() ?? string.Empty;

        var (first, vowel, end) = Split(last);
        if (end != ' ')
            return Syllable(first, vowel, Take(end)?.First ?? ' ').ToString();
        return Take(vowel) is { } parts ? Syllable(first, parts.First).ToString() : first.ToString();
    }

    private static char Syllable(char first, char vowel, char end = ' ') =>
        (char)(FirstSyllable + (Firsts.IndexOf(first) * Vowels.Length + Vowels.IndexOf(vowel)) * Lasts.Length + Lasts.IndexOf(end));

    private static (char First, char Vowel, char Last) Split(char syllable)
    {
        var number = syllable - FirstSyllable;
        return (Firsts[number / (Vowels.Length * Lasts.Length)], Vowels[number / Lasts.Length % Vowels.Length], Lasts[number % Lasts.Length]);
    }

    private static char? Combine(char first, char second) =>
        Pairs.FirstOrDefault(pair => pair[0] == first && pair[1] == second) is { } pair ? pair[2] : null;

    private static (char First, char Second)? Take(char letter) =>
        Pairs.FirstOrDefault(pair => pair[2] == letter) is { } pair ? (pair[0], pair[1]) : null;
}
