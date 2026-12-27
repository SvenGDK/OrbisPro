using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OrbisPro.Localization;
using OrbisPro.Updates;

namespace OrbisPro.Updater;

/// <summary>
/// Texts in the language of OrbisPro, or in the language of Windows. The folder Texts contains one file for each language.
/// </summary>
internal static partial class Texts
{
    private const string LanguageEntry = "Language=";
    private static Dictionary<string, string> _texts = [];

    /// <summary>Arabic and Hebrew mirror the windows.</summary>
    public static bool IsRightToLeft { get; private set; }

    public static string Title => Find();
    public static string Searching => Find();
    public static string Extracting => Find();
    public static string Closing => Find();
    public static string Replacing => Find();
    public static string InstallAgainQuestion => Find();
    public static string InstallAgain => Find();
    public static string Failed => Find();
    public static string NotFound => Find();
    public static string NotFoundText => Find();
    public static string TryAgain => Find();
    public static string Close => Find();
    public static string Cancel => Find();
    public static string Offline => Find();
    public static string Damaged => Find();
    public static string NotReady => Find();
    public static string InUse => Find();
    public static string Incomplete => Find();
    public static string NotStarted => Find();

    public static string Updating(Version version) => Format(Find(), version);

    public static string InstallingRuntime(Version version) => Format(Find(), version.ToString(2));

    public static string UpToDate(Version version) => Format(Find(), version);

    public static string RuntimeFailed(int error) => Format(Find(), error < 0 ? $"0x{error:X8}" : $"{error}");

    public static string Downloading(string name, DownloadState state)
    {
        const double megabyte = 1024 * 1024;
        var done = $"{state.Done / megabyte:0}";
        return state.Total > 0
            ? Format(Find(), name, done, $"{state.Total / megabyte:0}")
            : Format(Find("DownloadingUnknown"), name, done);
    }

    /// <param name="settings">Settings file of OrbisPro. Version 0.4.1 has no language in it.</param>
    public static void ChooseLanguage(string settings)
    {
        var language = File.Exists(settings)
            ? File.ReadLines(settings).FirstOrDefault(line => line.StartsWith(LanguageEntry, StringComparison.OrdinalIgnoreCase))?[LanguageEntry.Length..].Trim()
            : null;
        if (language is null || !LanguageCodes.Contains(language))
            language = LanguageCodes.Find(WindowsLanguage());

        IsRightToLeft = language is "ar" or "he";
        using var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream($"{language}.txt")!);
        _texts = reader.ReadToEnd().ReplaceLineEndings("\n").Split('\n').Select(line => line.Split('=', 2)).Where(parts => parts.Length == 2)
            .ToDictionary(parts => parts[0], parts => IsRightToLeft ? MixedText.Isolate(parts[1]) : parts[1]);
    }

    private static string Find([CallerMemberName] string name = "") => _texts.GetValueOrDefault(name, name);

    /// <summary>In Arabic and Hebrew texts, names and numbers keep their own order.</summary>
    private static string Format(string text, params object[] values) => string.Format(CultureInfo.InvariantCulture, text,
        [.. values.Select(value => IsRightToLeft ? MixedText.Keep($"{value}", isRightToLeft: false) : value)]);

    /// <summary>Name of the language that Windows uses, for example "pt-BR".</summary>
    private static unsafe string WindowsLanguage()
    {
        const int longestName = 85;
        var name = stackalloc char[longestName];
        return LCIDToLocaleName(GetUserDefaultUILanguage(), name, longestName, 0) > 0 ? new string(name) : LanguageCodes.English;
    }

    [LibraryImport("kernel32.dll")]
    private static partial ushort GetUserDefaultUILanguage();

    [LibraryImport("kernel32.dll")]
    private static unsafe partial int LCIDToLocaleName(uint number, char* name, int size, uint flags);
}
