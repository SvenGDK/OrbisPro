using System.Windows.Media;
using OrbisPro.Controls;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Dialogs;

/// <summary>Adds a game or application to a folder.</summary>
internal sealed partial class ChooseFolderPage : OrbisPage
{
    private const int PreviewCount = 6;

    private readonly LibraryItem _item;

    public ChooseFolderPage(LibraryItem item)
    {
        InitializeComponent();
        _item = item;
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, "Hint.Select"));
    }

    private sealed record Row(string? Folder, string Text, ImageSource? Picture, IReadOnlyList<LibraryItem> Items, string Count);

    public override void OnOpened()
    {
        var library = LibraryStore.Current;
        var rows = new List<Row> { new(null, Loc.T("Folder.New"), Images.Icon("Folder.png"), [], "+") };
        foreach (var folder in library.Folders)
        {
            var items = library.ItemsIn(folder);
            rows.Add(new Row(folder, folder, Images.Icon("Folder.png"), [.. items.Take(PreviewCount)], items.Count.ToString(System.Globalization.CultureInfo.CurrentCulture)));
        }

        Folders.ItemsSource = rows;
        Folders.Select(0);
    }

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Folders.Navigate(button))
            return true;

        switch (button)
        {
            case PadButton.Cross when !repeat:
                Accept();
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private void OnClicked(OrbisList list) => Accept();

    private void Accept()
    {
        if (Folders.SelectedItem is not Row row)
            return;

        SoundService.Play(UiSound.Select);
        if (row.Folder is null)
        {
            Shell.Replace(new EditFolderPage(null, _item));
            return;
        }

        var library = LibraryStore.Current;
        library.SaveFolder(row.Folder, row.Folder, [.. library.ItemsIn(row.Folder), _item]);
        Shell.Toasts.Show(_item.Title, Loc.F("Folder.Added", row.Folder), Images.Icon("Folder.png"));
        Shell.Close(this);
    }
}
