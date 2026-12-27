using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Queues;

/// <summary>Open programs of the PC. Switches to them or closes them.</summary>
internal sealed partial class SwitcherPage : OrbisPage
{
    private readonly ObservableCollection<Row> _rows = [];

    public SwitcherPage()
    {
        InitializeComponent();
        Windows.ItemsSource = _rows;
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Triangle, "Item.Close"), new Hint(PadButton.Cross, "Switcher.Switch"));
    }

    private sealed class Row(OpenWindow window) : ObservableObject
    {
        public OpenWindow Window { get; } = window;

        public string Detail { get; } = window.Path ?? Loc.T("Switcher.Protected");

        public ImageSource? Picture { get; set => Set(ref field, value); } = Images.Icon("DiscApp.png");
    }

    public override async void OnOpened() => await LoadAsync();

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Windows.Navigate(button))
            return true;

        switch (button)
        {
            case PadButton.Cross when !repeat:
                Switch();
                return true;
            case PadButton.Triangle when !repeat:
                Run(CloseSelectedAsync);
                return true;
            case PadButton.Circle or PadButton.Share when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private async Task LoadAsync()
    {
        var windows = await Task.Run(WindowList.Read);
        _rows.Clear();
        foreach (var window in windows)
            _rows.Add(new Row(window));

        Windows.Select(0);
        EmptyText.Visibility = _rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        foreach (var hint in Hints.Where(hint => !hint.IsLeft))
            hint.IsVisible = _rows.Count > 0;

        foreach (var row in _rows.ToArray())
        {
            if (row.Window.Path is { } path && await Task.Run(() => Images.FromShell(path)) is { } picture)
                row.Picture = picture;
        }
    }

    private void OnClicked(OrbisList list) => Switch();

    private void Switch()
    {
        if (Windows.SelectedItem is not Row row)
            return;

        SoundService.Play(UiSound.Select);
        Shell.Close(this);

        // The running game must continue before its window can react.
        if (GameSession.Current.Owns(row.Window.ProcessId))
            Shell.ReturnToGame();
        else
            WindowList.Show(row.Window.Handle);
    }

    private async Task CloseSelectedAsync()
    {
        if (Windows.SelectedItem is not Row row
            || !await Shell.ConfirmAsync(Loc.T("Item.Close"), Loc.F("Switcher.CloseText", row.Window.Title), "Item.Close"))
            return;

        if (GameSession.Current.Owns(row.Window.ProcessId))
            await GameSession.Current.CloseAsync();
        else
            await WindowList.CloseAsync(row.Window);
        await LoadAsync();
    }
}
