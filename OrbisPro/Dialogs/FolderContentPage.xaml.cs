using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Dialogs;

/// <summary>Selects the games and applications of a folder.</summary>
internal sealed partial class FolderContentPage : OrbisPage
{
    private readonly Action<IReadOnlyList<LibraryItem>> _done;
    private readonly Choice[] _choices;

    public FolderContentPage(IReadOnlyList<LibraryItem> selected, Action<IReadOnlyList<LibraryItem>> done)
    {
        InitializeComponent();
        _done = done;
        _choices = [.. LibraryStore.Current.All.Select(item => new Choice(item) { IsChecked = selected.Any(item.IsSameAs) })];
        SetHints(new Hint(PadButton.Circle, "Hint.Cancel"), new Hint(PadButton.Cross, "Hint.Check"), new Hint(PadButton.Options, "Hint.Done"));
    }

    private sealed class Choice(LibraryItem item) : ObservableObject
    {
        public LibraryItem Item { get; } = item;

        public bool IsChecked { get; set => Set(ref field, value); }
    }

    public override void OnOpened()
    {
        Tiles.ItemsSource = _choices;
        Tiles.Select(0);
        ShowCount();
    }

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Tiles.Navigate(button))
            return true;

        switch (button)
        {
            case PadButton.Cross or PadButton.Triangle when !repeat:
                Toggle();
                return true;
            case PadButton.Options when !repeat:
                SoundService.Play(UiSound.Select);
                Shell.Close(this);
                _done([.. _choices.Where(choice => choice.IsChecked).Select(choice => choice.Item)]);
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private void OnClicked(OrbisList list) => Toggle();

    private void Toggle()
    {
        if (Tiles.SelectedItem is not Choice choice)
            return;

        choice.IsChecked = !choice.IsChecked;
        SoundService.Play(UiSound.Select);
        ShowCount();
    }

    private void ShowCount() => CountText.Text = Loc.F("Folder.Selected", _choices.Count(choice => choice.IsChecked));
}
