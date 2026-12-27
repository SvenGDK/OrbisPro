using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using OrbisPro.Config;

namespace OrbisPro.Localization;

/// <summary>
/// Translated texts. The files Strings contain the texts of OrbisPro, the files Options those of the emulator settings.
/// </summary>
internal sealed partial class Loc : INotifyPropertyChanged
{
    public const string Automatic = "Auto";

    /// <summary>
    /// Languages with their own names, in the order of the menu. A new language needs a file Strings, a file Options, a file for
    /// the update program, and an entry here and in <see cref="LanguageCodes"/>.
    /// </summary>
    public static readonly IReadOnlyList<(string Code, string Name)> Languages =
    [
        ("de", "Deutsch"),
        (LanguageCodes.English, "English"),
        ("es", "Español (España)"),
        ("es-419", "Español (Latinoamérica)"),
        ("fr", "Français"),
        ("it", "Italiano"),
        ("nl", "Nederlands"),
        ("pl", "Polski"),
        ("pt-BR", "Português (Brasil)"),
        ("pt-PT", "Português (Portugal)"),
        ("tr", "Türkçe"),
        ("ru", "Русский"),
        ("he", "עברית"),
        ("ar", "العربية"),
        ("ja", "日本語"),
        ("ko", "한국어"),
        ("zh-Hans", "简体中文"),
        ("zh-Hant", "繁體中文")
    ];

    private static readonly ResourceManager Texts = new("OrbisPro.Localization.Strings", typeof(Loc).Assembly);
    private static readonly ResourceManager Options = new("OrbisPro.Localization.Options", typeof(Loc).Assembly);
    private CultureInfo _culture = CultureInfo.GetCultureInfo(LanguageCodes.English);

    public static Loc Instance { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Language in use. Only texts depend on it: dates and numbers have the format of the region selected in Windows.
    /// </summary>
    public static CultureInfo Culture => Instance._culture;

    /// <summary>Code of the language in use, for example "pt-BR".</summary>
    public static string Code => Instance._culture.Name;

    /// <summary>Arabic and Hebrew mirror the pages.</summary>
    public static bool IsRightToLeft => Instance._culture.TextInfo.IsRightToLeft;

    /// <summary>Direction of the pages, for XAML bindings.</summary>
    public FlowDirection Direction => IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

    /// <summary>Used by XAML bindings.</summary>
    public string this[string key] => T(key);

    public static string T(string key) => Find(Texts, key) ?? key;

    /// <summary>Text with values. Names and numbers keep their own order in every writing direction.</summary>
    public static string F(string key, params object?[] values) =>
        string.Format(CultureInfo.InvariantCulture, T(key), [.. values.Select(value => TextDirection.Isolate(Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty))]);

    /// <summary>Number with its unit, for example "50 %". Units without a translation follow the number directly.</summary>
    public static string Unit(string number, string unit) => TextDirection.Isolate(
        Texts.GetString($"Unit.{(unit == "%" ? "Percent" : unit)}", Instance._culture) is { } format
            ? string.Format(CultureInfo.InvariantCulture, format, number)
            : number + unit);

    public static string Percent(double value) => Unit(value.ToString("0", CultureInfo.CurrentCulture), "%");

    /// <summary>Joins names with the comma of the language.</summary>
    public static string List(IEnumerable<string> names) =>
        names.Select(Part).DefaultIfEmpty(string.Empty).Aggregate((first, second) => string.Format(CultureInfo.InvariantCulture, T("Format.List"), first, second));

    /// <summary>Puts texts next to each other, for example the size and the speed of a download.</summary>
    public static string Join(string separator, params IEnumerable<string> texts) =>
        string.Join(separator, texts.Where(text => text.Length > 0).Select(Part));

    /// <summary>
    /// Text for a value that is stored in English, for example "Custom". Values without a translation, such as
    /// "PS4", are returned as they are.
    /// </summary>
    public static string Choice(string value)
    {
        var key = $"Choice.{string.Concat(value.Where(char.IsLetterOrDigit))}";
        return Find(Texts, key) ?? value;
    }

    /// <summary>
    /// Text of an emulator setting. The English text is its key. Some words need another translation for each use, so their
    /// key also tells what they belong to: "High|quality".
    /// </summary>
    public static string Option(string text)
    {
        if (Find(Options, text) is { } translated)
            return translated;

        var value = Measure().Match(text);
        return value.Success ? Unit(value.Groups["number"].Value, value.Groups["unit"].Value) : text.Split('|')[0];
    }

    /// <summary>Applies the language from the settings. "Auto" follows Windows and falls back to English.</summary>
    public static void Apply(string code)
    {
        if (code == Automatic || !LanguageCodes.Contains(code))
            code = FindLanguage(CultureInfo.CurrentUICulture);

        Instance._culture = CultureInfo.GetCultureInfo(code);
        Instance.PropertyChanged?.Invoke(Instance, new PropertyChangedEventArgs(nameof(Direction)));
        Instance.PropertyChanged?.Invoke(Instance, new PropertyChangedEventArgs(Binding.IndexerName));
    }

    /// <summary>True for a language of the menu that mirrors the pages.</summary>
    public static bool IsMirrored(string code) =>
        CultureInfo.GetCultureInfo(code == Automatic ? FindLanguage(CultureInfo.CurrentUICulture) : code).TextInfo.IsRightToLeft;

    /// <summary>Finds the texts for a language of Windows.</summary>
    public static string FindLanguage(CultureInfo system) => LanguageCodes.Find(system.Name);

    public static string LanguageName(string code) =>
        code == Automatic
            ? T("Settings.LanguageAuto")
            : Languages.FirstOrDefault(language => language.Code == code).Name ?? code;

    public static void ApplyFromSettings() => Apply(AppSettings.Current.Language);

    /// <summary>Part of a list. In Arabic and Hebrew, English parts follow each other from right to left too.</summary>
    private static string Part(string text) =>
        IsRightToLeft ? $"{MixedText.RightToLeftMark}{TextDirection.Isolate(text)}{MixedText.RightToLeftMark}" : TextDirection.Isolate(text);

    private static string? Find(ResourceManager texts, string key)
    {
        var text = texts.GetString(key, Instance._culture);
        return text is not null && IsRightToLeft ? MixedText.Isolate(text) : text;
    }

    [GeneratedRegex(@"^(?<number>\d+) (?<unit>%|ms|Hz)$")]
    private static partial Regex Measure();
}

/// <summary>Use in XAML as {l:Text Key}. The text changes immediately when the language changes.</summary>
[MarkupExtensionReturnType(typeof(object))]
internal sealed class TextExtension(string key) : MarkupExtension
{
    public string Key { get; } = key;

    public override object ProvideValue(IServiceProvider serviceProvider) =>
        new Binding($"[{Key}]") { Source = Loc.Instance, Mode = BindingMode.OneWay }.ProvideValue(serviceProvider);
}
