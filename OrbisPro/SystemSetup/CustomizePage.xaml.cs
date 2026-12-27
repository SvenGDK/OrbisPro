using OrbisPro.Config;
using OrbisPro.Controls;
using OrbisPro.Home;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.SystemSetup;

/// <summary>Last step of the setup: name, background, sounds and button pictures.</summary>
internal sealed partial class CustomizePage : OrbisPage
{
    private readonly ButtonGroup _buttons;

    public CustomizePage()
    {
        InitializeComponent();
        _buttons = new ButtonGroup(Press, NameButton, BackgroundButton, SoundsButton, LayoutButton, FinishButton);
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, "Hint.Select"), new Hint(PadButton.Options, "Customize.Finish"));

        var settings = AppSettings.Current;
        if (settings.GetText("System", "Username", "").Length == 0)
            settings.Username = Environment.UserName;
        ShowValues();
    }

    public override bool OnButton(PadButton button, bool repeat)
    {
        switch (button)
        {
            case PadButton.Up or PadButton.Left or PadButton.ScrollUp:
                _buttons.Move(-1);
                return true;
            case PadButton.Down or PadButton.Right or PadButton.ScrollDown:
                _buttons.Move(1);
                return true;
            case PadButton.Cross when !repeat:
                Press(_buttons.Selected);
                return true;
            case PadButton.Options when !repeat:
                Finish();
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private void Press(OrbisButton button)
    {
        if (ReferenceEquals(button, FinishButton))
            Finish();
        else if (ReferenceEquals(button, NameButton))
            Run(ChangeNameAsync);
        else if (ReferenceEquals(button, BackgroundButton))
            Run(() => ChooseAsync(BackgroundCatalog.Names.Where(name => name != BackgroundCatalog.Custom), AppSettings.Current.Background, Loc.Choice, value => AppSettings.Current.Background = value));
        else if (ReferenceEquals(button, SoundsButton))
            Run(() => ChooseAsync(SoundService.Packs, AppSettings.Current.NavigationSounds, Loc.Choice, value => AppSettings.Current.NavigationSounds = value));
        else
            Run(() => ChooseAsync(ButtonGlyphs.Layouts, AppSettings.Current.ButtonLayout, Loc.Choice, value => AppSettings.Current.ButtonLayout = value));
    }

    private async Task ChangeNameAsync()
    {
        if (await Shell.AskTextAsync(Loc.T("Settings.Username"), AppSettings.Current.Username) is { } name && name.Trim().Length > 0)
            AppSettings.Current.Username = name.Trim();
        ShowValues();
    }

    private async Task ChooseAsync(IEnumerable<string> values, string current, Func<string, string> textOf, Action<string> apply)
    {
        var list = values.ToList();
        var choice = await Shell.ChooseAsync([.. list.Select(textOf)], list.IndexOf(current));
        if (choice < 0)
            return;

        apply(list[choice]);
        SoundService.Play(UiSound.Select);
        ShowValues();
    }

    private void ShowValues()
    {
        var settings = AppSettings.Current;
        NameButton.Content = settings.Username;
        BackgroundButton.Content = Loc.Choice(settings.Background);
        SoundsButton.Content = Loc.Choice(settings.NavigationSounds);
        LayoutButton.Content = Loc.Choice(settings.ButtonLayout);
    }

    private static void Finish()
    {
        SoundService.Play(UiSound.Select);
        AppSettings.Current.SetupDone = true;
        Shell.StartWith(new HomePage());
    }
}
