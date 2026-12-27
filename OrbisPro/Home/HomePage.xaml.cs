using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using OrbisPro.Config;
using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Dialogs;
using OrbisPro.Explorers;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Multimedia;
using OrbisPro.Queues;
using OrbisPro.Services;
using OrbisPro.Settings;
using OrbisPro.Shell;
using OrbisPro.SystemSetup;

namespace OrbisPro.Home;

/// <summary>Start page with all games, applications and folders.</summary>
internal sealed partial class HomePage : OrbisPage
{
    private enum Area
    {
        Main,
        Folder,
        Functions
    }

    private const double RowTop = 209;
    private const double PreviewTop = 660;
    private const int SlideTime = 240;
    private static readonly TimeSpan BackgroundDelay = TimeSpan.FromMilliseconds(260);
    private static readonly TimeSpan StatusInterval = TimeSpan.FromSeconds(15);

    private readonly DispatcherTimer _clockTimer = new() { Interval = TimeSpan.FromSeconds(2) };
    private readonly DispatcherTimer _backgroundTimer = new() { Interval = BackgroundDelay };
    private readonly List<(OrbisButton Button, string TextKey, Action Run)> _functions = [];
    private Area _area = Area.Main;
    private int _function;
    private DateTime _nextStatus;
    private bool _isReloading;
    private LibraryItem? _gameWithoutTile;

    public HomePage()
    {
        InitializeComponent();
        CreateFunctions();
        FolderRow.HasSelection = false;
        SetHints(new Hint(PadButton.Up, "Home.Functions"), new Hint(PadButton.Share, "Home.OpenApps"), new Hint(PadButton.Options, "Hint.Options"), new Hint(PadButton.Cross, "Hint.Start"));

        _clockTimer.Tick += (_, _) => UpdateStatus();
        _backgroundTimer.Tick += (_, _) => ShowBackground();
        LibraryStore.Current.Changed += OnLibraryChanged;
        DiscService.Current.Changed += OnLibraryChanged;
    }

    private TileRow ActiveRow => _area == Area.Folder ? FolderRow : MainRow;

    private HomeEntry? Selected => ActiveRow.Selected;

    #region Page

    public override void OnOpened()
    {
        LoadRow(select: null);
        Anim.Appear(Rows, 500);
        SoundService.Play(UiSound.Start);
        _clockTimer.Start();
        UpdateStatus();
        DiscService.Current.LookForDiscs();
    }

    public override void OnReturned()
    {
        _clockTimer.Start();
        _nextStatus = default;
        UpdateStatus();
        ShowSelection();

        // The language can be another one now.
        SelectFunction(_function);
    }

    protected override void OnClosed()
    {
        _clockTimer.Stop();
        _backgroundTimer.Stop();
        LibraryStore.Current.Changed -= OnLibraryChanged;
        DiscService.Current.Changed -= OnLibraryChanged;
        Shell.ShowGameBackground(null);
    }

    /// <summary>F1 or L1 + R1: builds the page again and selects the first tile.</summary>
    public void Reload()
    {
        LeaveFunctions();
        LeaveFolder(animate: false);
        foreach (var item in LibraryStore.Current.All)
            item.ReloadIcon();
        LoadRow(MainRow.Count > 0 ? 0 : null);
        Anim.Appear(Rows, 400);
        SoundService.Play(UiSound.Start);
    }

    /// <summary>A game was started, left or closed.</summary>
    public void OnGameChanged()
    {
        var game = FindGameWithoutTile();
        if (game is null && _gameWithoutTile is null)
            ShowSelection();
        else
            LoadRow(select: game is not null && _gameWithoutTile is null && _area != Area.Folder ? 0 : null);
    }

    /// <summary>
    /// The running game, when no tile leads back to it. This happens with games from the file browser and the backups, which get
    /// a tile in front of the others until they end.
    /// </summary>
    private static LibraryItem? FindGameWithoutTile() =>
        GameSession.Current.Item is { } running && !LibraryStore.Current.All.Any(running.IsSameAs) && !DiscService.Current.Discs.Any(disc => disc.IsRunning)
            ? running
            : null;

    private void OnLibraryChanged()
    {
        // Several changes at once only build the page once.
        if (_isReloading)
            return;

        _isReloading = true;
        Dispatcher.BeginInvoke(() =>
        {
            _isReloading = false;
            if (_area == Area.Folder && MainRow.Selected?.Folder is { } folder)
            {
                FolderRow.SetEntries(EntriesOf(folder), FolderRow.SelectedIndex);
                if (FolderRow.Count == 0)
                    LeaveFolder(animate: true);
            }

            LoadRow(select: null);
        });
    }

    private void LoadRow(int? select)
    {
        var library = LibraryStore.Current;
        _gameWithoutTile = FindGameWithoutTile();
        var visible = library.All.Where(item => item.ShowOnHome && !library.IsInFolder(item)).ToArray();
        HomeEntry[] entries =
        [
            .. _gameWithoutTile is null ? [] : (HomeEntry[])[HomeEntry.For(_gameWithoutTile)],
            .. DiscService.Current.Discs.Select(HomeEntry.For),
            .. visible.Where(item => item.SystemApp != SystemApp.None).Select(HomeEntry.For),
            .. library.Folders.Select(HomeEntry.For),
            .. visible.Where(item => item.SystemApp == SystemApp.None).Select(HomeEntry.For)
        ];

        var index = select ?? MainRow.SelectedIndex;
        if (select is null && MainRow.Selected is { } selected && Array.FindIndex(entries, selected.IsSameAs) is var same and >= 0)
            index = same;

        MainRow.SetEntries(entries, index);
        EmptyText.Visibility = entries.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        ShowSelection();
    }

    private static HomeEntry[] EntriesOf(string folder) => [.. LibraryStore.Current.ItemsIn(folder).Select(HomeEntry.For)];

    #endregion

    #region Buttons

    public override bool OnButton(PadButton button, bool repeat)
    {
        switch (button)
        {
            case PadButton.Left or PadButton.Right or PadButton.ScrollUp or PadButton.ScrollDown or PadButton.L1 or PadButton.R1:
                MoveSelection(button);
                return true;
            case PadButton.Up when !repeat:
                if (_area == Area.Folder)
                    LeaveFolder(animate: true, sound: true);
                else
                    EnterFunctions();
                return true;
            case PadButton.Down when !repeat:
                if (_area == Area.Functions)
                    LeaveFunctions(sound: true);
                else
                    EnterFolder();
                return true;
            case PadButton.Cross when !repeat:
                Accept();
                return true;
            case PadButton.Circle when !repeat:
                if (_area == Area.Folder)
                    LeaveFolder(animate: true, sound: true);
                else if (_area == Area.Functions)
                    LeaveFunctions(sound: true);
                return true;
            case PadButton.Options when !repeat && _area != Area.Functions:
                Run(ShowOptionsAsync);
                return true;
            default:
                return false;
        }
    }

    private void MoveSelection(PadButton button)
    {
        var step = button is PadButton.Left or PadButton.ScrollUp or PadButton.L1 ? -1 : 1;

        // L1 and R1 move to the side where they are on the gamepad. In a mirrored row the previous tiles are on the right.
        if (button is PadButton.L1 or PadButton.R1 && Loc.IsRightToLeft)
            step = -step;
        if (_area == Area.Functions)
        {
            SelectFunction((_function + step + _functions.Count) % _functions.Count);
            SoundService.Play(UiSound.Move);
            return;
        }

        if (button is PadButton.L1 or PadButton.R1)
            step = Math.Clamp(ActiveRow.SelectedIndex + step * 5, 0, Math.Max(0, ActiveRow.Count - 1)) - ActiveRow.SelectedIndex;
        if (step == 0 || !ActiveRow.Move(step))
            return;

        SoundService.Play(UiSound.Move);
        ShowSelection();
    }

    private void Accept()
    {
        if (_area == Area.Functions)
        {
            SoundService.Play(UiSound.Select);
            _functions[_function].Run();
            return;
        }

        if (Selected is not { } entry)
            return;

        if (entry.Folder is not null)
        {
            EnterFolder();
            return;
        }

        SoundService.Play(UiSound.Select);
        if (entry.Disc is { } disc)
            Run(() => Shell.StartDiscAsync(disc));
        else if (entry.Item is { } item)
            OpenItem(item);
    }

    private void OpenItem(LibraryItem item)
    {
        if (item.SystemApp == SystemApp.None)
        {
            Run(() => Shell.StartAsync(item));
            return;
        }

        Shell.Open(item.SystemApp switch
        {
            SystemApp.X => new BrowserPage(BrowserPage.XAddress),
            SystemApp.WebBrowser => new BrowserPage(),
            SystemApp.Gallery => new GalleryPage(),
            SystemApp.Library => new LibraryPage(),
            SystemApp.FileBrowser => new FileExplorerPage(),
            SystemApp.Update => new UpdatePage(isSetup: false),
            _ => new SettingsPage()
        });
    }

    private void OnMainTileClicked(int index, bool wasSelected)
    {
        if (_area == Area.Functions)
            LeaveFunctions();
        if (_area != Area.Main)
            return;

        ShowSelection();
        if (wasSelected)
            Accept();
    }

    private void OnFolderTileClicked(int index, bool wasSelected)
    {
        if (_area != Area.Folder)
        {
            EnterFolder();
            FolderRow.Move(index - FolderRow.SelectedIndex);
            ShowSelection();
            return;
        }

        ShowSelection();
        if (wasSelected)
            Accept();
    }

    #endregion

    #region Selection

    private void ShowSelection()
    {
        var entry = Selected;
        ItemTitle.Text = entry?.Title ?? string.Empty;
        ItemDetail.Text = entry?.Disc?.Description ?? string.Empty;

        if (_area == Area.Main)
        {
            var folder = entry?.Folder;
            FolderRow.Visibility = folder is null ? Visibility.Collapsed : Visibility.Visible;
            if (folder is not null)
                FolderRow.SetEntries(EntriesOf(folder), 0);
        }

        ActiveRow.Action = ActionText(entry);
        _backgroundTimer.Stop();
        _backgroundTimer.Start();
    }

    private static string ActionText(HomeEntry? entry)
    {
        if (entry?.Folder is not null)
            return Loc.T("Home.OpenFolder");
        if (entry?.Item is { } item && GameSession.Current.Item is { } running && running.IsSameAs(item) || entry?.Disc is { IsRunning: true })
            return Loc.T("Home.Continue");
        return Loc.T("Hint.Start");
    }

    /// <summary>Waits until the selection rests, so quick moves do not load a background for every tile.</summary>
    private async void ShowBackground()
    {
        _backgroundTimer.Stop();
        if (!ReferenceEquals(Shell.CurrentPage, this))
            return;

        var item = AppSettings.Current.SwitchGameBackgrounds ? Selected?.Item : null;
        var path = item is null ? null : await Task.Run(() => ItemPictures.FindBackground(item));

        // The texts of other pages are hard to read in front of a bright picture.
        if (ReferenceEquals(Shell.CurrentPage, this) && ReferenceEquals(item, AppSettings.Current.SwitchGameBackgrounds ? Selected?.Item : null))
            Shell.ShowGameBackground(path);
    }

    private void EnterFolder()
    {
        if (_area != Area.Main || MainRow.Selected?.Folder is null || FolderRow.Count == 0)
            return;

        _area = Area.Folder;
        SoundService.Play(UiSound.Select);
        FolderRow.HasSelection = true;
        Anim.To(MainRow, Canvas.TopProperty, -460, SlideTime);
        Anim.To(FolderRow, Canvas.TopProperty, RowTop, SlideTime);
        ShowSelection();
    }

    private void LeaveFolder(bool animate, bool sound = false)
    {
        if (_area != Area.Folder)
            return;

        if (sound)
            SoundService.Play(UiSound.Back);
        _area = Area.Main;
        FolderRow.HasSelection = false;
        Anim.To(MainRow, Canvas.TopProperty, RowTop, animate ? SlideTime : 0);
        Anim.To(FolderRow, Canvas.TopProperty, PreviewTop, animate ? SlideTime : 0);
        ShowSelection();
    }

    #endregion

    #region Functions

    private void CreateFunctions()
    {
        AddFunction("Notifications.Title", new Image { Source = Images.Icon("quickmenu_notifications.png") }, () => Shell.Open(new NotificationsPage()));
        AddFunction("Downloads.Title", new Image { Source = (System.Windows.Media.ImageSource)FindResource("DownloadPicture") }, () => Shell.Open(new DownloadsPage()));
        AddFunction("App.Settings", new Image { Source = Images.Icon("Setting.png"), Margin = new Thickness(-16) }, () => Shell.Open(new SettingsPage()));
        AddFunction("Home.Power", new Image { Source = Images.Icon("power_big_selected.png") }, () => Run(ShowPowerMenuAsync));
        SelectFunction(0);
    }

    private void AddFunction(string textKey, Image picture, Action run)
    {
        var button = new OrbisButton
        {
            Content = picture,
            Width = 108,
            Height = 108,
            Padding = new Thickness(18),
            Margin = new Thickness(0, 0, 34, 0),
            Background = System.Windows.Media.Brushes.Transparent
        };
        var index = _functions.Count;
        button.Hovered += _ => SelectFunction(index);
        button.Clicked += _ =>
        {
            SelectFunction(index);
            Accept();
        };
        _functions.Add((button, textKey, run));
        FunctionRow.Children.Add(button);
    }

    private void SelectFunction(int index)
    {
        _function = index;
        for (var i = 0; i < _functions.Count; i++)
            _functions[i].Button.IsSelected = i == index;
        FunctionTitle.Text = Loc.T(_functions[index].TextKey);
        Canvas.SetLeft(FunctionTitle, 285 + index * 142);
    }

    private void EnterFunctions()
    {
        if (_area == Area.Functions)
            return;

        _area = Area.Functions;
        SoundService.Play(UiSound.Move);
        SelectFunction(_function);
        Functions.IsHitTestVisible = true;
        Anim.Fade(Functions, 1, SlideTime);
        Anim.Fade(Status, 0, SlideTime);
        Anim.Fade(Rows, 0.45, SlideTime);
        Anim.To(Rows, Canvas.TopProperty, 70, SlideTime, 0);
        MainRow.HasSelection = false;
    }

    private void LeaveFunctions(bool sound = false)
    {
        if (_area != Area.Functions)
            return;

        _area = Area.Main;
        if (sound)
            SoundService.Play(UiSound.Back);
        Functions.IsHitTestVisible = false;
        Anim.Fade(Functions, 0, SlideTime);
        Anim.Fade(Status, 1, SlideTime);
        Anim.Fade(Rows, 1, SlideTime);
        Anim.To(Rows, Canvas.TopProperty, 0, SlideTime);
        MainRow.HasSelection = true;
        ShowSelection();
    }

    private async Task ShowPowerMenuAsync()
    {
        string[] entries = [Loc.T("Power.Exit"), Loc.T("Power.Sleep"), Loc.T("Power.Restart"), Loc.T("Power.ShutDown")];
        var choice = await Shell.ChooseAsync(entries, 0, Loc.T("Home.Power"));
        if (choice < 0)
            return;

        if (choice > 0 && !await Shell.ConfirmAsync(entries[choice], Loc.T(choice == 1 ? "Power.SleepText" : "Power.EndText")))
            return;
        if (choice != 1 && !await Shell.EndTasksAsync())
            return;

        // A suspended game cannot answer Windows and would stop the shutdown.
        if (choice > 1)
            await GameSession.Current.CloseAsync();

        switch (choice)
        {
            case 0:
                SoundService.Play(UiSound.Exit);
                await Task.Delay(450);
                Shell.Close();
                break;
            case 1:
                PowerActions.Sleep(new WindowInteropHelper(Shell).Handle);
                break;
            case 2:
                PowerActions.Restart();
                break;
            case 3:
                PowerActions.ShutDown();
                break;
        }
    }

    #endregion

    #region Options

    private async Task ShowOptionsAsync()
    {
        if (Selected is not { } entry)
            return;

        if (entry.Folder is { } folder)
            await ShowFolderOptionsAsync(folder);
        else if (entry.Item is { } item)
            await ItemOptions.ShowAsync(item);
        else if (entry.Disc is { } disc)
            await ShowDiscOptionsAsync(disc);
    }

    private static async Task ShowFolderOptionsAsync(string folder)
    {
        switch (await Shell.ChooseAsync([Loc.T("Folder.Edit"), Loc.T("Folder.Delete")], 0, folder))
        {
            case 0:
                Shell.Open(new EditFolderPage(folder));
                break;
            case 1 when await Shell.ConfirmAsync(Loc.T("Folder.Delete"), Loc.F("Folder.DeleteText", folder), "Hint.Delete"):
                LibraryStore.Current.DeleteFolder(folder);
                break;
        }
    }

    private static async Task ShowDiscOptionsAsync(InsertedDisc disc)
    {
        var isRunning = disc.IsRunning;
        List<(string TextKey, Func<Task> Run)> entries =
        [
            (isRunning ? "Home.Continue" : "Hint.Start", () => Shell.StartDiscAsync(disc)),
            ("Disc.Eject", () => DiscService.EjectAsync(disc))
        ];
        if (isRunning)
            entries.Insert(1, ("Item.Close", GameSession.Current.CloseAsync));

        var choice = await Shell.ChooseAsync([.. entries.Select(entry => Loc.T(entry.TextKey))], 0, disc.Title);
        if (choice >= 0)
            await entries[choice].Run();
    }

    #endregion

    #region Status row

    private void UpdateStatus()
    {
        Clock.Text = DateTime.Now.ToString("t", System.Globalization.CultureInfo.CurrentCulture);
        NoticeText.Text = Shell.Toasts.History.FirstOrDefault() is { } notice ? Loc.Join("  ", notice.Title, notice.Text) : $"OrbisPro {UpdateService.CurrentVersion.ToString(3)}";
        UserText.Text = AppSettings.Current.Username;

        if (DateTime.UtcNow < _nextStatus)
            return;
        _nextStatus = DateTime.UtcNow + StatusInterval;
        _ = ReadStatusAsync();
    }

    private async Task ReadStatusAsync()
    {
        var (online, hasWifi, wifi, power) = await Task.Run(() =>
            (NetworkInterface.GetIsNetworkAvailable(), WifiService.HasAdapter, WifiService.Connection, PowerInfo.Read()));

        OnlinePicture.Opacity = online ? 1 : 0.25;
        // The symbol without signal would be wrong for a PC that uses a network cable.
        WifiPanel.Visibility = wifi is not null || hasWifi && !online ? Visibility.Visible : Visibility.Collapsed;
        WifiPicture.Source = WifiService.SignalImage(wifi?.Signal ?? 0);
        WifiText.Text = wifi is var (name, signal) ? Loc.Join("  ", name, Loc.Percent(signal)) : string.Empty;
        WifiText.Visibility = wifi is null ? Visibility.Collapsed : Visibility.Visible;

        BatteryPanel.Visibility = power is null ? Visibility.Collapsed : Visibility.Visible;
        if (power is { } battery)
        {
            BatteryPicture.Source = battery.Image;
            BatteryText.Text = Loc.Percent(battery.Percent);
        }
    }

    #endregion
}
