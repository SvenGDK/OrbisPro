using System.Windows.Controls;
using OrbisPro.Config;
using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.SystemSetup;

/// <summary>First page after the installation: choice of the language.</summary>
internal sealed partial class WelcomePage : OrbisPage
{
    private bool _isReady;

    public WelcomePage()
    {
        InitializeComponent();
        SetHints(new Hint(PadButton.Cross, "Hint.Continue"));
    }

    private sealed record Row(string Code, string Text);

    public override void OnOpened()
    {
        AppPaths.EnsureRomFolders();
        Row[] rows = [new(Loc.Automatic, Loc.LanguageName(Loc.Automatic)), .. Loc.Languages.Select(language => new Row(language.Code, language.Name))];
        Languages.ItemsSource = rows;
        Languages.Select(Math.Max(0, Array.FindIndex(rows, row => row.Code == AppSettings.Current.Language)));
        _isReady = true;
    }

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Languages.Navigate(button))
            return true;
        if (button != PadButton.Cross || repeat)
            return false;

        Continue();
        return true;
    }

    private void OnClicked(OrbisList list) => Continue();

    /// <summary>The page shows the language immediately.</summary>
    private void OnLanguageSelected(object sender, SelectionChangedEventArgs e)
    {
        if (!_isReady || Languages.SelectedItem is not Row row)
            return;

        // A mirrored list would jump away from the mouse pointer. A click applies such a language.
        if (!Shell.IsPointerMoving || Loc.IsMirrored(row.Code) == Loc.IsRightToLeft)
            AppSettings.Current.Language = row.Code;
    }

    private void Continue()
    {
        if (Languages.SelectedItem is Row row)
            AppSettings.Current.Language = row.Code;

        // The next page writes its first texts at once.
        Loc.ApplyFromSettings();
        SoundService.Play(UiSound.Select);
        Shell.Open(new UpdatePage(isSetup: true));
    }
}
