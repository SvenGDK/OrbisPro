using System.Globalization;
using OrbisPro.Controls;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Dialogs;

/// <summary>Creates a folder or changes the name and content of an existing one.</summary>
internal sealed partial class EditFolderPage : OrbisPage
{
    private readonly string? _folder;
    private readonly ButtonGroup _buttons;
    private IReadOnlyList<LibraryItem> _items;
    private string _name;

    /// <param name="folder">Existing folder, or null for a new one.</param>
    /// <param name="first">Entry that a new folder contains from the beginning.</param>
    public EditFolderPage(string? folder, LibraryItem? first = null)
    {
        InitializeComponent();
        _folder = folder;
        _name = folder ?? string.Empty;
        _items = folder is not null ? LibraryStore.Current.ItemsIn(folder) : first is not null ? [first] : [];
        Frame.Title = Loc.T(folder is null ? "Folder.New" : "Folder.Edit");
        _buttons = new ButtonGroup(Press, NameButton, ContentButton, CancelButton, OkButton);
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, "Hint.Select"));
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
            case PadButton.Circle when !repeat:
                Leave();
                return true;
            default:
                return false;
        }
    }

    private void Press(OrbisButton button)
    {
        if (ReferenceEquals(button, NameButton))
            Run(ChangeNameAsync);
        else if (ReferenceEquals(button, ContentButton))
            OpenContent();
        else if (ReferenceEquals(button, CancelButton))
            Leave();
        else
            Run(SaveAsync);
    }

    private void Leave()
    {
        SoundService.Play(UiSound.Back);
        Shell.Close(this);
    }

    private void OpenContent()
    {
        SoundService.Play(UiSound.Select);
        Shell.Open(new FolderContentPage(_items, items =>
        {
            _items = items;
            ShowValues();
        }));
    }

    private async Task ChangeNameAsync()
    {
        if (await Shell.AskTextAsync(Loc.T("Folder.Name"), _name) is not { } name)
            return;

        _name = name.Trim();
        ShowValues();
    }

    private async Task SaveAsync()
    {
        if (_name.Length == 0)
        {
            await ChangeNameAsync();
            if (_name.Length == 0)
                return;
        }

        var library = LibraryStore.Current;
        if (library.FolderExists(_name) && !_name.Equals(_folder, StringComparison.OrdinalIgnoreCase))
        {
            await Shell.ShowMessageAsync(Loc.T("Folder.Name"), Loc.F("Folder.Exists", _name));
            return;
        }

        if (_items.Count == 0)
        {
            await Shell.ShowMessageAsync(Loc.T("Folder.Content"), Loc.T("Folder.Empty"));
            return;
        }

        library.SaveFolder(_folder, _name, _items);
        SoundService.Play(UiSound.Select);
        Shell.Close(this);
    }

    private void ShowValues()
    {
        NameButton.Content = _name.Length > 0 ? _name : Loc.T("Folder.EnterName");
        CountText.Text = _items.Count.ToString(CultureInfo.CurrentCulture);
        Pictures.ItemsSource = _items;
    }
}
