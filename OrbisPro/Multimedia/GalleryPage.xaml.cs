using System.IO;
using System.Windows;
using System.Windows.Media;
using OrbisPro.Config;
using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Dialogs;
using OrbisPro.Explorers;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Multimedia;

/// <summary>Pictures and videos from the folders of the user, newest first.</summary>
internal sealed partial class GalleryPage : OrbisPage
{
    private const int MaximumFiles = 5000;

    private string[] _files = [];
    private int _request;

    public GalleryPage()
    {
        InitializeComponent();
        Tabs.ItemsSource = (Tab[])
        [
            new(Loc.T("Gallery.Pictures"), Images.Icon("Picture.png")),
            new(Loc.T("Gallery.Videos"), Images.Icon("Video.png"))
        ];
    }

    private sealed record Tab(string Text, ImageSource? Picture);

    private sealed class Tile(string path) : ObservableObject
    {
        private static readonly SemaphoreSlim Loader = new(4);
        private ImageSource? _picture;
        private bool _requested;

        public string Path { get; } = path;

        public string Name { get; } = System.IO.Path.GetFileNameWithoutExtension(path);

        public ImageSource? Picture
        {
            get
            {
                if (!_requested)
                {
                    _requested = true;
                    LoadPicture();
                }

                return _picture;
            }
            private set => Set(ref _picture, value);
        }

        private async void LoadPicture()
        {
            await Loader.WaitAsync();
            try
            {
                Picture = await Task.Run(() => Images.Thumbnail(Path)) ?? Images.ForExtension(System.IO.Path.GetExtension(Path));
            }
            finally
            {
                Loader.Release();
            }
        }
    }

    private bool ShowsVideos => Tabs.SelectedIndex == 1;

    public override void OnOpened()
    {
        Tabs.Select(0);
        Activate(Tiles);
        Load();
    }

    public override void OnReturned() => UpdateHints();

    protected override void OnClosed() => _request++;

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Tabs.IsActive)
        {
            if (Tabs.Navigate(button))
            {
                Load();
                return true;
            }
        }
        else if (Tiles.Navigate(button))
        {
            return true;
        }

        switch (button)
        {
            case PadButton.Left when Tiles.IsActive:
                SoundService.Play(UiSound.Move);
                Activate(Tabs);
                return true;
            case PadButton.Right or PadButton.Cross when Tabs.IsActive && !repeat:
                if (_files.Length > 0)
                {
                    SoundService.Play(UiSound.Move);
                    Activate(Tiles);
                }

                return true;
            case PadButton.Cross when !repeat:
                OpenSelected();
                return true;
            case PadButton.Options when !repeat && Tiles is { IsActive: true, SelectedItem: Tile tile }:
                SoundService.Play(UiSound.Select);
                Shell.Open(InformationPage.For(tile.Path, tile.Picture));
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private async void Load()
    {
        var request = ++_request;
        var videos = ShowsVideos;
        Tiles.ItemsSource = null;
        Message.Text = string.Empty;
        Waiting.Visibility = Visibility.Visible;

        var files = await Task.Run(() => FindFiles(videos));
        if (request != _request)
            return;

        _files = files;
        Waiting.Visibility = Visibility.Collapsed;
        Message.Text = files.Length == 0 ? Loc.T(videos ? "Gallery.NoVideos" : "Gallery.NoPictures") : string.Empty;
        CountText.Text = files.Length.ToString(System.Globalization.CultureInfo.CurrentCulture);
        Tiles.ItemsSource = files.Select(file => new Tile(file)).ToArray();
        Tiles.Select(0);
        UpdateHints();
    }

    private static string[] FindFiles(bool videos)
    {
        var known = videos ? Environment.SpecialFolder.MyVideos : Environment.SpecialFolder.MyPictures;
        var shared = videos ? Environment.SpecialFolder.CommonVideos : Environment.SpecialFolder.CommonPictures;
        string[] folders = [Environment.GetFolderPath(known), Environment.GetFolderPath(shared), AppSettings.Current.DownloadFolder];
        Func<string, bool> matches = videos ? ExplorerEntry.IsVideo : ExplorerEntry.IsPicture;

        return
        [
            .. folders.Where(folder => folder.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).Where(Directory.Exists)
                .SelectMany(folder => FolderWalk.Files(folder))
                .Where(file => matches(file.Name) && (file.Attributes & FileAttributes.Hidden) == 0)
                .OrderByDescending(file => file.LastWriteTimeUtc)
                .Take(MaximumFiles)
                .Select(file => file.FullName)
        ];
    }

    private void OpenSelected()
    {
        if (Tiles.SelectedIndex < 0)
            return;

        SoundService.Play(UiSound.Select);
        if (ShowsVideos)
            Shell.Open(new MediaPlayerPage(_files[Tiles.SelectedIndex]));
        else
            Shell.Open(new ImageViewerPage(_files, Tiles.SelectedIndex));
    }

    private void OnTabClicked(OrbisList list)
    {
        SoundService.Play(UiSound.Select);
        Activate(Tabs);
        Load();
    }

    private void OnTileClicked(OrbisList list)
    {
        Activate(Tiles);
        OpenSelected();
    }

    private void OnTabsActivated(OrbisList list) => Activate(Tabs);

    private void OnTilesActivated(OrbisList list) => Activate(Tiles);

    private void Activate(OrbisList list)
    {
        Tabs.IsActive = ReferenceEquals(list, Tabs);
        Tiles.IsActive = !Tabs.IsActive;
        UpdateHints();
    }

    private void UpdateHints()
    {
        var hasTile = Tiles.IsActive && _files.Length > 0;
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Options, "Hint.Information") { IsVisible = hasTile }, new Hint(PadButton.Cross, "Hint.Open") { IsVisible = hasTile });
    }
}
