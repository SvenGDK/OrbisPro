using System.Windows.Media;
using OrbisPro.Core;
using OrbisPro.Localization;
using OrbisPro.Services;

namespace OrbisPro.Models;

internal enum LibraryKind
{
    App,
    Game
}

/// <summary>Pages of OrbisPro that appear as applications.</summary>
internal enum SystemApp
{
    None,
    X,
    WebBrowser,
    Gallery,
    Library,
    FileBrowser,
    Settings,
    Update
}

/// <summary>A game or application from GamesList.json or AppsList.json.</summary>
internal sealed class LibraryItem : ObservableObject
{
    private ImageSource? _icon;
    private bool _iconRequested;

    public required LibraryKind Kind { get; init; }

    public required string Name { get; set => Set(ref field, value); }

    /// <summary>Name of the folder on the Home screen, or empty.</summary>
    public string Group { get; set => Set(ref field, value); } = string.Empty;

    public string ExecutablePath { get; init; } = string.Empty;

    public string IconPath { get; init; } = string.Empty;

    public string BackgroundPath { get; init; } = string.Empty;

    public string Platform { get; init; } = GamePlatform.Pc;

    /// <summary>Name of the emulator that the user has chosen for this game, or empty.</summary>
    public string Emulator { get; set; } = string.Empty;

    public bool ShowInLibrary { get; init; } = true;

    public bool ShowOnHome { get; init; } = true;

    public bool IsGame => Kind == LibraryKind.Game;

    /// <summary>Entries without a path open a page of OrbisPro. Their stored name decides which one.</summary>
    public SystemApp SystemApp => ExecutablePath.Length > 0 || IsGame
        ? SystemApp.None
        : Name switch
        {
            "X" or "Twitter" => SystemApp.X,
            "Web Browser" => SystemApp.WebBrowser,
            "Gallery" => SystemApp.Gallery,
            "Library" => SystemApp.Library,
            "File Browser" => SystemApp.FileBrowser,
            "Settings" => SystemApp.Settings,
            "OrbisPro Update" => SystemApp.Update,
            _ => SystemApp.None
        };

    public string Title => SystemApp is SystemApp.None or SystemApp.X ? Name : Loc.T($"App.{SystemApp}");

    /// <summary>Loads in the background. The interface updates when the picture is ready.</summary>
    public ImageSource? Icon
    {
        get
        {
            if (!_iconRequested)
            {
                _iconRequested = true;
                if (SystemApp != SystemApp.None)
                    _icon = ItemPictures.ForSystemApp(SystemApp);
                else
                    ItemPictures.LoadIcon(this, icon => Icon = icon);
            }

            return _icon;
        }
        private set => Set(ref _icon, value);
    }

    /// <summary>Uses a picture that is known already.</summary>
    public void UseIcon(ImageSource? icon)
    {
        _iconRequested = true;
        Icon = icon;
    }

    /// <summary>Looks for the picture again, for example after the user has added an own one.</summary>
    public void ReloadIcon()
    {
        _iconRequested = false;
        Raise(nameof(Icon));
    }

    /// <summary>True when both entries mean the same program or game.</summary>
    public bool IsSameAs(LibraryItem other) =>
        Kind == other.Kind && (ExecutablePath.Length > 0
            ? ExecutablePath.Equals(other.ExecutablePath, StringComparison.OrdinalIgnoreCase)
            : other.ExecutablePath.Length == 0 && Name == other.Name);

    public void RefreshTitle() => Raise(nameof(Title));
}
