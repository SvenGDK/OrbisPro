namespace OrbisPro.Typing;

/// <summary>Japanese syllables. Three keys change the last one: か becomes が, は becomes ぱ, つ becomes っ.</summary>
internal static class Kana
{
    private const char Voiced = '゛';
    private const char HalfVoiced = '゜';
    private const char Small = '小';

    /// <summary>Katakana follow hiragana in Unicode at this distance.</summary>
    private const int KatakanaDistance = 'ア' - 'あ';

    private const string Plain = "かきくけこさしすせそたちつてとはひふへほう";
    private const string WithVoice = "がぎぐげござじずぜぞだぢづでどばびぶべぼゔ";
    private const string PlainHalf = "はひふへほ";
    private const string WithHalfVoice = "ぱぴぷぺぽ";
    private const string Large = "あいうえおつやゆよわかけ";
    private const string SmallForms = "ぁぃぅぇぉっゃゅょゎゕゖ";

    /// <summary>True for a key that changes the last character instead of typing one.</summary>
    public static bool IsChange(char key) => key is Voiced or HalfVoiced or Small;

    /// <summary>Changes a character, or changes it back. Returns null when it has no such form.</summary>
    public static string? Change(char last, char key)
    {
        var isKatakana = last is >= 'ァ' and <= 'ヶ';
        var letter = isKatakana ? (char)(last - KatakanaDistance) : last;
        var plain = Plainest(letter);
        var (from, to) = key switch
        {
            Voiced => (Plain, WithVoice),
            HalfVoiced => (PlainHalf, WithHalfVoice),
            _ => (Large, SmallForms)
        };

        var index = from.IndexOf(plain);
        if (index < 0)
            return null;

        var changed = letter == to[index] ? plain : to[index];
        return (isKatakana ? (char)(changed + KatakanaDistance) : changed).ToString();
    }

    public static char ToKatakana(char letter) => letter is >= 'ぁ' and <= 'ゖ' ? (char)(letter + KatakanaDistance) : letter;

    private static char Plainest(char letter)
    {
        foreach (var (from, to) in ((string From, string To)[])[(Plain, WithVoice), (PlainHalf, WithHalfVoice), (Large, SmallForms)])
        {
            if (to.IndexOf(letter) is >= 0 and var index)
                return from[index];
        }

        return letter;
    }
}
