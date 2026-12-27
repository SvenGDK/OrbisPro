using System.ComponentModel;
using System.Windows.Media;
using OrbisPro.Core;
using OrbisPro.Models;
using OrbisPro.Services;

namespace OrbisPro.Home;

/// <summary>Tile on the Home screen: a game or application, a folder, or the inserted disc.</summary>
internal sealed class HomeEntry : ObservableObject
{
    private const int FolderPictures = 4;

    private HomeEntry()
    {
    }

    public LibraryItem? Item { get; private init; }

    /// <summary>Name of the folder, or null.</summary>
    public string? Folder { get; private init; }

    public InsertedDisc? Disc { get; private init; }

    /// <summary>First entries of a folder. Their pictures are shown on its tile.</summary>
    public IReadOnlyList<LibraryItem> Preview { get; private init; } = [];

    public string Title => Item?.Title ?? Disc?.Title ?? Folder ?? string.Empty;

    public ImageSource? Picture => Item is not null ? Item.Icon : Disc?.Picture;

    public static HomeEntry For(LibraryItem item)
    {
        var entry = new HomeEntry { Item = item };
        entry.Follow(item);
        return entry;
    }

    public static HomeEntry For(string folder) =>
        new() { Folder = folder, Preview = [.. LibraryStore.Current.ItemsIn(folder).Take(FolderPictures)] };

    public static HomeEntry For(InsertedDisc disc)
    {
        var entry = new HomeEntry { Disc = disc };
        entry.Follow(disc);
        return entry;
    }

    /// <summary>True when both tiles mean the same thing, also after the library was loaded again.</summary>
    public bool IsSameAs(HomeEntry other) =>
        Item is not null && other.Item is not null ? Item.IsSameAs(other.Item)
        : Folder is not null ? Folder.Equals(other.Folder, StringComparison.OrdinalIgnoreCase)
        : Disc is not null && ReferenceEquals(Disc, other.Disc);

    /// <summary>The library lives longer than the tiles, so the subscription must not keep them alive.</summary>
    private void Follow(ObservableObject source) =>
        PropertyChangedEventManager.AddHandler(source, OnSourceChanged, string.Empty);

    private void OnSourceChanged(object? sender, PropertyChangedEventArgs e)
    {
        Raise(nameof(Picture));
        Raise(nameof(Title));
    }
}
