using System.Globalization;
using System.Windows.Input;
using OrbisPro.Localization;

namespace OrbisPro.Typing;

/// <summary>Keys of the on-screen keyboard for one language, up to twelve in each row.</summary>
/// <param name="Code">Language of the letters.</param>
/// <param name="Name">Label of the key that changes the language.</param>
/// <param name="Letters">Label of the key that leads from the symbols back to the letters.</param>
/// <param name="Rows">Characters of the keys.</param>
/// <param name="Shifted">Characters while Shift is active. Without them, Shift types capital letters.</param>
internal sealed record KeyboardLayout(string Code, string Name, string Letters, string[] Rows, string[]? Shifted = null)
{
    public const string Japanese = "ja";
    public const string Korean = "ko";
    private const string English = "en";
    private const string LatinLetters = "ABC";

    private static readonly KeyboardLayout[] All =
    [
        new(English, "EN", LatinLetters, ["1234567890-_", "qwertyuiop@:", "asdfghjkl'\"/", "zxcvbnm,.?!&"]),
        new("de", "DE", LatinLetters, ["1234567890ß-", "qwertzuiopü@", "asdfghjklöä_", "yxcvbnm,.?!:"]),
        new("es", "ES", LatinLetters, ["1234567890-@", "qwertyuiopáé", "asdfghjklñíó", "zxcvbnmúü,.?"]),
        new("fr", "FR", LatinLetters, ["1234567890-@", "azertyuiopéè", "qsdfghjklmàç", "wxcvbn'êù,.?"]),
        new("it", "IT", LatinLetters, ["1234567890-@", "qwertyuiopèé", "asdfghjklòàù", "zxcvbnmì',.?"]),
        new("nl", "NL", LatinLetters, ["1234567890-@", "qwertyuiopéë", "asdfghjklïöü", "zxcvbnm',.?!"]),
        new("pl", "PL", LatinLetters, ["1234567890-@", "qwertyuiopęó", "asdfghjkląśł", "zxcvbnmżźćń."]),
        new("pt", "PT", LatinLetters, ["1234567890-@", "qwertyuiopáã", "asdfghjklçéê", "zxcvbnmíóõú."]),
        new("tr", "TR", LatinLetters, ["1234567890-@", "qwertyuıopğü", "asdfghjklşi'", "zxcvbnmöç,.?"]),
        new("ru", "RU", "АБВ", ["1234567890-_", "йцукенгшщзхъ", "фывапролджэё", "ячсмитьбю.,?"]),
        new("he", "עב", "אב", ["1234567890-_", "/'קראטוןםפ\"?", "שדגכעיחלךף,:", "זסבהנמצתץ.!&"]),
        new("ar", "ع", "أب", ["1234567890.،", "ضصثقفغعهخحجد", "شسيبلاتنمكطذ", "ئءؤرىةوزظأإآ"],
            ["!@#؟؛:()«»-_", "ضصثقڤغعهخحچد", "شسيپلاتنمگطذ", "ئءؤرىةوژظأإآ"]),
        new(Japanese, "あ", "あ", ["あかさたなはまやらわー゛", "いきしちにひみ「り」。゜", "うくすつぬふむゆるを、小", "えけせてねへめ（れ）・？", "おこそとのほもよろん！〜"]),
        new(Korean, "한", "가", ["1234567890-_", "ㅂㅈㄷㄱㅅㅛㅕㅑㅐㅔ@:", "ㅁㄴㅇㄹㅎㅗㅓㅏㅣ'\"/", "ㅋㅌㅊㅍㅠㅜㅡ,.?!&"],
            ["1234567890-_", "ㅃㅉㄸㄲㅆㅛㅕㅑㅒㅖ@:", "ㅁㄴㅇㄹㅎㅗㅓㅏㅣ'\"/", "ㅋㅌㅊㅍㅠㅜㅡ,.?!&"]),
        new("zh-Hans", "简", "拼", ["1234567890-_", "qwertyuiop@：", "asdfghjkl“”/", "zxcvbnm，。？！、"]),
        new("zh-Hant", "繁", "ㄅ", ["ㄅㄉˇˋㄓˊ˙ㄚㄞㄢㄦ，", "ㄆㄊㄍㄐㄔㄗㄧㄛㄟㄣ。？", "ㄇㄋㄎㄑㄕㄘㄨㄜㄠㄤ！、", "ㄈㄌㄏㄒㄖㄙㄩㄝㄡㄥ「」"])
    ];

    /// <summary>Signs for every language. Together with the English letters they are all characters allowed in Wi-Fi passwords.</summary>
    public static readonly string[] Symbols = ["1234567890-_", "!\"#$%&'()*+,", "./:;<=>?@[\\]", "^`{|}~€£¿¡§°"];

    /// <summary>Latin letters of other languages.</summary>
    public static readonly string[] Accents = ["àáâãäåæçèéêë", "ìíîïñòóôõöøœ", "ùúûüýÿąćęłńś", "źżğışčřšžőűß"];

    public bool IsLatin => Letters == LatinLetters;

    /// <summary>Katakana are used for whole words, capital letters only for one.</summary>
    public bool KeepsShift => Code == Japanese;

    /// <summary>
    /// Keyboards that the user probably needs: the language of OrbisPro, the keyboards selected in Windows, and English.
    /// </summary>
    public static IReadOnlyList<KeyboardLayout> Choices()
    {
        var windows = InputLanguageManager.Current.AvailableInputLanguages?.OfType<CultureInfo>().Select(Loc.FindLanguage) ?? [];
        return [.. ((string[])[Loc.Code, .. windows, English]).Select(For).Distinct()];
    }

    /// <summary>Rows with the character of each key.</summary>
    public string[][] Keys(bool shift)
    {
        if (shift && Shifted is not null)
            return Split(Shifted);

        return shift ? [.. Split(Rows).Select(row => row.Select(ToUpper).ToArray())] : Split(Rows);
    }

    public string ToUpper(string character) =>
        Code == Japanese ? Kana.ToKatakana(character[0]).ToString()
        // "ß" has no upper case that keyboards produce.
        : character == "ß" ? character
        : character.ToUpper(CultureInfo.GetCultureInfo(Code));

    public static string[][] Split(string[] rows) => [.. rows.Select(row => row.Select(character => character.ToString()).ToArray())];

    /// <summary>The variants of Spanish and Portuguese use the same keys.</summary>
    private static KeyboardLayout For(string language) =>
        All.FirstOrDefault(layout => layout.Code == language) ?? All.FirstOrDefault(layout => layout.Code == language.Split('-')[0]) ?? All[0];
}
