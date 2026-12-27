using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using OrbisPro.Config;
using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Dialogs;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Queues;
using OrbisPro.Services;
using OrbisPro.Shell;
using OrbisPro.SystemSetup;
using OrbisPro.Tasks;

namespace OrbisPro.Explorers;

/// <summary>All games and applications of the library, and the console games in the backup folders.</summary>
internal sealed partial class LibraryPage : OrbisPage
{
    private const int BatchTime = 250;
    private static readonly StringComparer TitleOrder = StringComparer.Create(CultureInfo.CurrentCulture, CompareOptions.IgnoreCase | CompareOptions.NumericOrdering);

    private readonly ObservableCollection<Tile> _tiles = [];
    private CancellationTokenSource _search = new();
    private string? _platform;

    public LibraryPage()
    {
        InitializeComponent();
        Tabs.ItemsSource = (Tab[])
        [
            new(Loc.T("Library.Installed"), Images.Icon("quickmenu_controller.png")),
            new(Loc.T("Library.Backups"), Images.Icon("Folder.png"))
        ];
        Tiles.ItemsSource = _tiles;
    }

    private sealed record Tab(string Text, ImageSource? Picture);

    /// <param name="file">Only set for games found in a backup folder.</param>
    private sealed class Tile(LibraryItem item, GameFileInfo? file) : ObservableObject
    {
        public LibraryItem Item { get; } = item;

        public GameFileInfo? File { get; } = file;

        public string Platform { get; } = item.IsGame ? GamePlatform.FullName(item.Platform) : Loc.T("Info.Application");

        /// <summary>Backups that are in the library already have a check mark.</summary>
        public bool IsMarked { get; set => Set(ref field, value); }
    }

    private bool ShowsBackups => Tabs.SelectedIndex == 1;

    private Tile? Selected => Tiles.IsActive ? Tiles.SelectedItem as Tile : null;

    #region Page

    public override void OnOpened()
    {
        LibraryStore.Current.Changed += OnLibraryChanged;
        Tabs.Select(0);
        ShowTab();
    }

    protected override void OnClosed()
    {
        LibraryStore.Current.Changed -= OnLibraryChanged;
        _search.Cancel();
    }

    private void OnLibraryChanged()
    {
        if (ShowsBackups)
        {
            foreach (var tile in _tiles)
                tile.IsMarked = LibraryStore.Current.Contains(tile.Item);
            UpdateHints();
        }
        else
        {
            var index = Tiles.SelectedIndex;
            LoadLibrary();
            Tiles.Select(index);
        }
    }

    private void ShowTab()
    {
        _search.Cancel();
        _tiles.Clear();
        _platform = null;
        if (ShowsBackups)
        {
            FindBackups();
        }
        else
        {
            Waiting.Visibility = Visibility.Collapsed;
            LoadLibrary();
            Tiles.Select(0);
        }

        UpdateHints();
    }

    private void LoadLibrary()
    {
        _tiles.Clear();
        foreach (var item in LibraryStore.Current.All.Where(item => item.ShowInLibrary && item.SystemApp == SystemApp.None && Matches(item)).OrderBy(item => item.Title, TitleOrder))
            _tiles.Add(new Tile(item, null));
        ShowCount();
        Message.Text = _tiles.Count == 0 ? Loc.T("Library.Empty") : string.Empty;
    }

    private bool Matches(LibraryItem item) => _platform is null || item.IsGame && item.Platform == _platform;

    private void ShowCount() => CountText.Text = Loc.F("Library.Count", _tiles.Count);

    #endregion

    #region Backups

    /// <summary>The Games folder of OrbisPro and the folders the user has added.</summary>
    private static string[] BackupFolders =>
    [
        AppPaths.Games,
        .. AppSettings.Current.GetText("Library", "BackupFolders", "").Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    ];

    private async void FindBackups()
    {
        _search = new CancellationTokenSource();
        var stop = _search.Token;
        Message.Text = string.Empty;
        Waiting.Visibility = Visibility.Visible;

        // Folders can contain thousands of games. They arrive in groups, so the page stays responsive.
        var batch = new List<GameFileInfo>();
        var watch = Stopwatch.StartNew();
        try
        {
            await Task.Run(() =>
            {
                foreach (var folder in BackupFolders.Where(Directory.Exists))
                {
                    BackupScanner.Scan(folder, game =>
                    {
                        batch.Add(game);
                        if (watch.ElapsedMilliseconds > BatchTime)
                            Flush();
                    }, stop);
                }

                Flush();
            }, stop);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (stop.IsCancellationRequested)
            return;
        Waiting.Visibility = Visibility.Collapsed;
        Message.Text = _tiles.Count == 0 ? Loc.F("Library.NoBackups", AppPaths.Games) : string.Empty;

        void Flush()
        {
            var games = batch.ToArray();
            batch.Clear();
            watch.Restart();
            Dispatcher.Invoke(() => ShowBackups(games, stop), System.Windows.Threading.DispatcherPriority.Background, stop);
        }
    }

    private void ShowBackups(GameFileInfo[] games, CancellationToken stop)
    {
        if (stop.IsCancellationRequested)
            return;

        var isFirst = _tiles.Count == 0;
        foreach (var game in games)
        {
            var item = new LibraryItem
            {
                Kind = LibraryKind.Game,
                Name = game.Title,
                ExecutablePath = game.Path,
                IconPath = GameMetadata.FindIconFile(game.Path) ?? string.Empty,
                Platform = game.Platform!
            };
            if (Matches(item))
                _tiles.Add(new Tile(item, game) { IsMarked = LibraryStore.Current.Contains(item) });
        }

        ShowCount();
        if (isFirst)
            Tiles.Select(0);
        UpdateHints();
    }

    #endregion

    #region Buttons

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Tabs.IsActive)
        {
            if (Tabs.Navigate(button))
            {
                ShowTab();
                return true;
            }
        }
        else if (Tiles.Navigate(button))
        {
            UpdateHints();
            return true;
        }

        switch (button)
        {
            case PadButton.Left when Tiles.IsActive:
                SoundService.Play(UiSound.Move);
                Activate(Tabs);
                return true;
            case PadButton.Right or PadButton.Cross when Tabs.IsActive && !repeat:
                if (_tiles.Count > 0)
                {
                    SoundService.Play(UiSound.Move);
                    Activate(Tiles);
                }

                return true;
            case PadButton.Cross when !repeat:
                StartSelected();
                return true;
            case PadButton.Triangle when !repeat && Selected is not null:
                Run(AddOrRemoveAsync);
                return true;
            case PadButton.Options when !repeat:
                Run(ShowOptionsAsync);
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private void StartSelected()
    {
        if (Selected is not { } tile)
            return;

        SoundService.Play(UiSound.Select);
        Run(() => Shell.StartAsync(tile.Item));
    }

    private async Task AddOrRemoveAsync()
    {
        if (Selected is not { } tile)
            return;

        if (!ShowsBackups || tile.IsMarked)
            await ItemOptions.RemoveAsync(tile.Item);
        else if (tile.File is { } file)
            LibraryStore.Current.Add(await LibraryItems.CreateAsync(file));
    }

    private async Task ShowOptionsAsync()
    {
        var entries = new List<(string TextKey, Func<Task> Run)>();
        if (Selected is { } tile)
        {
            if (ShowsBackups)
            {
                entries.Add(("Hint.Start", () => Shell.StartAsync(tile.Item)));
                if (tile.File is { } file)
                    entries.Add(("Explorer.StartWith", () => ItemOptions.StartWithAsync(file)));
                entries.Add((tile.IsMarked ? "Item.Remove" : "Explorer.AddGame", AddOrRemoveAsync));
                entries.Add(("Hint.Information", () => { Shell.Open(InformationPage.For(tile.Item)); return Task.CompletedTask; }));
            }
            else
            {
                entries.Add(("Library.ItemOptions", () => ItemOptions.ShowAsync(tile.Item)));
            }
        }

        entries.Add(("Library.Filter", ChoosePlatformAsync));
        if (ShowsBackups)
        {
            entries.Add(("Library.AddFolder", AddBackupFolder));
            if (BackupFolders.Length > 1)
                entries.Add(("Library.RemoveFolder", RemoveBackupFolderAsync));
            entries.Add(("Library.SearchAgain", () => { ShowTab(); return Task.CompletedTask; }));
        }
        else
        {
            entries.Add(("Library.FindGames", () => { Shell.Open(new DrivesPage(isSetup: false)); return Task.CompletedTask; }));
            entries.Add(("Library.FindApps", () => { Shell.Open(new ScanPage(ScanKind.Apps, [], isSetup: false)); return Task.CompletedTask; }));
        }

        var choice = await Shell.ChooseAsync([.. entries.Select(entry => Loc.T(entry.TextKey))], 0, Selected?.Item.Title ?? string.Empty);
        if (choice >= 0)
            await entries[choice].Run();
    }

    private async Task ChoosePlatformAsync()
    {
        string[] platforms = [.. _tiles.Where(tile => tile.Item.IsGame).Select(tile => tile.Item.Platform).Distinct().OrderBy(GamePlatform.FullName, TitleOrder)];
        var choice = await Shell.ChooseAsync([Loc.T("Library.AllPlatforms"), .. platforms.Select(GamePlatform.FullName)], 0, Loc.T("Library.Filter"));
        if (choice < 0)
            return;

        var platform = choice == 0 ? null : platforms[choice - 1];
        ShowTab();
        if (platform is null)
            return;

        _platform = platform;
        if (!ShowsBackups)
            LoadLibrary();
        Tiles.Select(0);
    }

    private Task AddBackupFolder()
    {
        Shell.Open(new FileExplorerPage(ExplorerMode.PickFolder, Loc.T("Library.AddFolder"), folder => SaveBackupFolders([.. BackupFolders.Skip(1), folder])));
        return Task.CompletedTask;
    }

    private async Task RemoveBackupFolderAsync()
    {
        string[] folders = [.. BackupFolders.Skip(1)];
        var choice = await Shell.ChooseAsync(folders, 0, Loc.T("Library.RemoveFolder"));
        if (choice >= 0)
            SaveBackupFolders([.. folders.Where((_, index) => index != choice)]);
    }

    private void SaveBackupFolders(string[] folders)
    {
        AppSettings.Current.Set("Library", "BackupFolders", string.Join('|', folders.Distinct(StringComparer.OrdinalIgnoreCase)));
        ShowTab();
    }

    private void OnTabClicked(OrbisList list)
    {
        SoundService.Play(UiSound.Select);
        Activate(Tabs);
        ShowTab();
    }

    private void OnTileClicked(OrbisList list)
    {
        Activate(Tiles);
        StartSelected();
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
        var hasTile = Selected is not null;
        SetHints(
            new Hint(PadButton.Circle, "Hint.Back"),
            new Hint(PadButton.Triangle, ShowsBackups && Selected is { IsMarked: false } ? "Explorer.AddGame" : "Item.Remove") { IsVisible = hasTile },
            new Hint(PadButton.Options, "Hint.Options"),
            new Hint(PadButton.Cross, "Hint.Start") { IsVisible = hasTile });
    }

    #endregion
}
