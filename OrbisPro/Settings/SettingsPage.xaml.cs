using System.Windows.Controls;
using OrbisPro.Controls;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Settings;

/// <summary>List of settings. All settings pages of OrbisPro use it with different rows.</summary>
internal sealed partial class SettingsPage : OrbisPage
{
    private readonly Func<string> _title;
    private readonly Func<IReadOnlyList<SettingItem>> _create;
    private readonly string _emptyText;

    /// <summary>Main page of the settings.</summary>
    public SettingsPage() : this(() => Loc.T("App.Settings"), GeneralSettings.Overview)
    {
    }

    /// <param name="title">Read again when the language changes.</param>
    /// <param name="create">Creates the rows. Called every time the page becomes visible.</param>
    /// <param name="emptyText">Shown when there are no rows.</param>
    public SettingsPage(Func<string> title, Func<IReadOnlyList<SettingItem>> create, string emptyText = "")
    {
        InitializeComponent();
        _title = title;
        _create = create;
        _emptyText = emptyText;
    }

    private SettingItem? Selected => Items.SelectedItem as SettingItem;

    public override void OnOpened()
    {
        Load();
        Items.Select(0);
    }

    /// <summary>Values can change on other pages, and with the language all texts change.</summary>
    public override void OnReturned() => Load();

    public override bool OnButton(PadButton button, bool repeat)
    {
        switch (button)
        {
            case PadButton.Left or PadButton.Right when Selected?.Adjust(button == PadButton.Left ? -1 : 1) == true:
                return true;
            case PadButton.Cross when !repeat && Selected is { } item:
                SoundService.Play(UiSound.Select);
                Run(() => ActivateAsync(item));
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return Items.Navigate(button);
        }
    }

    private async Task ActivateAsync(SettingItem item)
    {
        var language = Loc.Code;
        await item.ActivateAsync();
        if (Loc.Code != language)
            Load();
    }

    private void OnClicked(OrbisList list)
    {
        if (Selected is not { } item)
            return;
        SoundService.Play(UiSound.Select);
        Run(() => ActivateAsync(item));
    }

    private void Load()
    {
        var index = Items.SelectedIndex;
        var rows = _create();
        Frame.Title = _title();
        Items.ItemsSource = rows;
        Message.Text = rows.Count == 0 ? _emptyText : string.Empty;
        Items.Select(Math.Max(0, index));
        UpdateHints();
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateHints();

    private void UpdateHints()
    {
        if (Selected is { ActionKey.Length: > 0 } item)
            SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, item.ActionKey));
        else
            SetHints(new Hint(PadButton.Circle, "Hint.Back"));
    }
}
