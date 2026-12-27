using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Threading;
using OrbisPro.Config;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Explorers;
using OrbisPro.Home;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Queues;
using OrbisPro.Services;
using OrbisPro.SystemSetup;
using OrbisPro.Tasks;

namespace OrbisPro.Shell;

/// <summary>
/// The only window of OrbisPro. Holds the background, a stack of pages and everything shown above them.
/// </summary>
internal sealed partial class ShellWindow : Window
{
    private const int HomeHotKey = 1;
    private const uint HomeKey = 0x24;
    private const uint NoRepeat = 0x4000;

    /// <summary>A game that ends this quickly had a problem.</summary>
    private static readonly TimeSpan FailedStartTime = TimeSpan.FromSeconds(5);

    private readonly List<OrbisPage> _pages = [];
    private readonly GamepadService _gamepads = new();
    private readonly DispatcherTimer _pointerTimer = new() { Interval = TimeSpan.FromSeconds(3) };
    private Point? _lastPointer;
    private nint _handle;
    private bool _isEndingTasks;
    private int _repeatPending;

    public ShellWindow()
    {
        Current = this;
        ApplyLanguage();
        Loc.Instance.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(Loc.Direction))
                ApplyLanguage();
        };
        InitializeComponent();

        // Keys such as "S" belong to OrbisPro here. A Chinese, Japanese or Korean input method would begin a word with them. Text
        // fields have their own setting.
        InputMethod.SetIsInputMethodEnabled(this, false);
        Toasts = new ToastQueue(ToastHost);

        _pointerTimer.Tick += (_, _) => HidePointer();
        _gamepads.ButtonPressed += OnGamepadButton;
        _gamepads.ConnectionChanged += OnGamepadConnection;
        _gamepads.DriverMissing += OnDriverMissing;
        AppSettings.Current.Changed += OnSettingChanged;
        GameSession.Current.Started += OnGameStarted;
        GameSession.Current.Ended += OnGameEnded;
        DriveWatcher.Changed += OnDriveChanged;

        Loaded += OnLoaded;
        Closed += OnClosed;
        StateChanged += (_, _) =>
        {
            // The user can also return with the taskbar or Alt+Tab.
            if (WindowState != WindowState.Minimized)
            {
                _gamepads.Background = false;
                PlaceWindow();
            }

            UpdateBackgroundPlayback();
            ReloadFailedVideo();
        };
        DpiChanged += (_, _) => Dispatcher.BeginInvoke(PlaceWindow);
        PreviewKeyDown += OnKeyDown;
        PreviewMouseMove += OnPointerMoved;
        PreviewMouseWheel += OnWheel;
        PreviewMouseRightButtonUp += OnRightClick;
    }

    public static ShellWindow Current { get; private set; } = null!;

    public GamepadService Gamepads => _gamepads;

    /// <summary>
    /// True while a mouse event comes from a real movement. Windows also sends events to a resting pointer when
    /// something new appears below it, and those must not change the selection.
    /// </summary>
    public bool IsPointerMoving { get; private set; }

    /// <summary>Notifications in the upper left corner.</summary>
    public ToastQueue Toasts { get; }

    public OrbisPage? CurrentPage => _pages.Count > 0 ? _pages[^1] : null;

    private HomePage? Home => _pages.OfType<HomePage>().FirstOrDefault();

    /// <summary>The language decides which fonts and which forms of the Asian characters Windows uses.</summary>
    private void ApplyLanguage()
    {
        LanguageFonts.Apply(Application.Current.Resources);
        Language = XmlLanguage.GetLanguage(Loc.Code);
    }

    #region Pages

    /// <summary>Shows a page above the current one.</summary>
    public void Open(OrbisPage page)
    {
        var previous = CurrentPage;
        _pages.Add(page);
        (page.IsFullWindow ? FullWindowHost : PageHost).Children.Add(page);
        page.OnOpened();
        Anim.Fade(page, 1, 260, 0);

        // Bright pictures of games would make other pages hard to read.
        if (page is not HomePage)
            ShowGameBackground(null);

        if (previous is not null)
        {
            previous.IsHitTestVisible = false;
            Anim.Fade(previous, 0, 200, done: () =>
            {
                if (!ReferenceEquals(previous, CurrentPage))
                    previous.Visibility = Visibility.Hidden;
            });
        }

        UpdateBackgroundPlayback();
    }

    /// <summary>Removes a page and shows the one below.</summary>
    public void Close(OrbisPage page)
    {
        var wasCurrent = ReferenceEquals(page, CurrentPage);
        if (!_pages.Remove(page))
            return;

        page.IsHitTestVisible = false;
        page.EndUse();
        Anim.Fade(page, 0, 200, done: () => (page.IsFullWindow ? FullWindowHost : PageHost).Children.Remove(page));

        // Text fields of the closed page must not keep the keyboard.
        Focus();

        if (wasCurrent && CurrentPage is { } next)
        {
            next.Visibility = Visibility.Visible;
            next.IsHitTestVisible = true;
            Anim.Fade(next, 1, 220);
            next.OnReturned();
        }

        UpdateBackgroundPlayback();
    }

    /// <summary>Shows a page instead of the current one, for example the next step of the setup.</summary>
    public void Replace(OrbisPage page)
    {
        var old = CurrentPage;
        Open(page);
        if (old is not null)
            Close(old);
    }

    /// <summary>Closes every page and starts again with the given one.</summary>
    public void StartWith(OrbisPage page)
    {
        var old = _pages.ToArray();
        Open(page);
        foreach (var other in old)
            Close(other);
    }

    /// <summary>Closes all pages above Home.</summary>
    public void GoHome()
    {
        // The start screen closes on its own. Home would not react to buttons before that.
        if (CurrentOverlay is LaunchScreen || Home is not { } home || ReferenceEquals(home, CurrentPage) && !HasOverlay)
            return;

        DismissOverlays();
        SoundService.Play(UiSound.Back);
        while (CurrentPage is { } page && !ReferenceEquals(page, home))
            Close(page);
    }

    #endregion

    #region Buttons

    /// <summary>Single entry point for all devices.</summary>
    public void PressButton(PadButton button, ButtonSource device, bool repeat = false)
    {
        ButtonGlyphs.Device = device;
        if (device == ButtonSource.Gamepad)
            HidePointer();

        var isTested = device == ButtonSource.Gamepad && IsActive && WindowState != WindowState.Minimized && CurrentPage is { ShowsEveryButton: true };
        if (button == PadButton.PS && !isTested)
        {
            ToggleGameOrHome();
            return;
        }

        if (WindowState == WindowState.Minimized || HandleOverlayButton(button, repeat))
            return;

        if (CurrentPage is not { IsBusy: false } page)
            return;

        if (page.IsMirrored)
            button = button switch { PadButton.Left => PadButton.Right, PadButton.Right => PadButton.Left, _ => button };
        if (page.OnButton(button, repeat) || repeat)
            return;

        // "S" is Square on some pages and opens the options on the others, as in earlier versions.
        if (button == PadButton.Square && device == ButtonSource.Keyboard && page.OnButton(PadButton.Options, false))
            return;

        switch (button)
        {
            case PadButton.Share when Home is not null && page is not SwitcherPage:
                SoundService.Play(UiSound.Options);
                Open(new SwitcherPage());
                break;
            case PadButton.Reload when Home is not null:
                GoHome();
                Home.Reload();
                break;
        }
    }

    /// <summary>HOME key or PS button: leaves the running game, returns to it, or closes all pages above Home.</summary>
    private void ToggleGameOrHome()
    {
        var isInFront = IsActive && WindowState != WindowState.Minimized;
        if (GameSession.Current.IsActive && !isInFront)
            LeaveGame();
        else if (GameSession.Current.IsActive && CurrentPage is HomePage && !HasOverlay)
            ReturnToGame();
        else if (!isInFront)
            BringToFront();
        else
            GoHome();
    }

    private void OnGamepadButton(PadButton button, bool repeat)
    {
        // Held buttons must not pile up while the interface is busy.
        if (repeat && Interlocked.CompareExchange(ref _repeatPending, 1, 0) != 0)
            return;

        Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
        {
            if (repeat)
                Interlocked.Exchange(ref _repeatPending, 0);

            // Buttons belong to the program in the foreground. Only the PS button also works in games.
            if (IsActive || button == PadButton.PS)
                PressButton(button, ButtonSource.Gamepad, repeat);
        });
    }

    private void OnGamepadConnection(int slot, bool connected, string name) => Dispatcher.BeginInvoke(() =>
        Toasts.Show(name, Loc.F(connected ? "Gamepad.Connected" : "Gamepad.Disconnected", slot + 1), Images.Icon("ControllerWhite.png")));

    private void OnDriverMissing(string name) => Dispatcher.BeginInvoke(() =>
        Toasts.Show(name, Loc.T("Gamepad.DriverMissing"), Images.Icon("ControllerWhite.png")));

    private void OnKeyDown(object sender, KeyEventArgs e)
    {
        if ((Keyboard.Modifiers & (ModifierKeys.Alt | ModifierKeys.Windows)) != 0)
            return;

        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (CurrentOverlay is { IsTyping: true } overlay)
        {
            e.Handled = overlay.OnKey(key);
            return;
        }

        if (!HasOverlay && CurrentPage is { IsTyping: true } page && !page.IsButtonKey(key))
            return;

        var button = MapKey(key);
        if (button == PadButton.None)
            return;

        e.Handled = true;
        var canRepeat = button is PadButton.Up or PadButton.Down or PadButton.Left or PadButton.Right or PadButton.L1 or PadButton.R1;
        if (!e.IsRepeat || canRepeat)
            PressButton(button, ButtonSource.Keyboard, e.IsRepeat);
    }

    private static PadButton MapKey(Key key) => key switch
    {
        Key.X or Key.Enter or Key.Space => PadButton.Cross,
        Key.C or Key.Escape or Key.Back => PadButton.Circle,
        Key.A or Key.F6 => PadButton.Triangle,
        Key.S => PadButton.Square,
        Key.F2 or Key.Apps => PadButton.Options,
        Key.O => PadButton.Share,
        Key.F1 => PadButton.Reload,
        Key.Home => PadButton.PS,
        Key.PageUp => PadButton.L1,
        Key.PageDown => PadButton.R1,
        Key.Up => PadButton.Up,
        Key.Down => PadButton.Down,
        Key.Left => PadButton.Left,
        Key.Right => PadButton.Right,
        _ => PadButton.None
    };

    #endregion

    #region Mouse

    private void OnPointerMoved(object sender, MouseEventArgs e)
    {
        var position = e.GetPosition(this);
        var last = _lastPointer;
        IsPointerMoving = last is not null && (position - last.Value).Length >= 2;
        if (IsPointerMoving || last is null)
            _lastPointer = position;
        if (!IsPointerMoving)
            return;

        Cursor = null;
        ForceCursor = false;
        ButtonGlyphs.Device = ButtonSource.Mouse;
        _pointerTimer.Stop();
        _pointerTimer.Start();
    }

    private void HidePointer()
    {
        _pointerTimer.Stop();
        Cursor = Cursors.None;

        // Buttons and tiles have their own pointer.
        ForceCursor = true;
    }

    private void OnWheel(object sender, MouseWheelEventArgs e)
    {
        if (!HasOverlay && CurrentPage is { UsesMouse: true })
            return;

        e.Handled = true;
        PressButton(e.Delta > 0 ? PadButton.ScrollUp : PadButton.ScrollDown, ButtonSource.Mouse);
    }

    private void OnRightClick(object sender, MouseButtonEventArgs e)
    {
        if (!HasOverlay && CurrentPage is { UsesMouse: true })
            return;

        e.Handled = true;
        PressButton(PadButton.Circle, ButtonSource.Mouse);
    }

    #endregion

    #region Window

    /// <summary>Restores the window and brings it to the front, also while a game has the focus.</summary>
    public void BringToFront()
    {
        if (WindowState == WindowState.Minimized)
            WindowState = WindowState.Normal;

        PlaceWindow();
        Topmost = true;
        Activate();
        Native.SetForegroundWindow(_handle);
        Topmost = false;

        // An open text field keeps the keyboard.
        if (!HasOverlay)
            Focus();
    }

    /// <summary>Fills the primary screen, or centers the fixed resolution from the settings. All values are pixels.</summary>
    private void PlaceWindow()
    {
        const int screenWidthMetric = 0;
        const int screenHeightMetric = 1;
        const uint noZOrderNoActivate = 0x0004 | 0x0010;

        if (WindowState == WindowState.Minimized)
            return;

        var screenWidth = Native.GetSystemMetrics(screenWidthMetric);
        var screenHeight = Native.GetSystemMetrics(screenHeightMetric);
        var (width, height) = AppSettings.Current.FixedResolution ?? (screenWidth, screenHeight);
        Native.SetWindowPos(_handle, 0, Math.Max(0, (screenWidth - width) / 2), Math.Max(0, (screenHeight - height) / 2), width, height, noZOrderNoActivate);
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        _handle = new WindowInteropHelper(this).Handle;
        HwndSource.FromHwnd(_handle)?.AddHook(OnWindowMessage);
        PlaceWindow();
    }

    private nint OnWindowMessage(nint window, int message, nint wParam, nint lParam, ref bool handled)
    {
        switch (message)
        {
            case Native.WmHotKey when wParam == HomeHotKey:
                handled = true;
                Dispatcher.BeginInvoke(ToggleGameOrHome);
                break;
            case Native.WmDeviceChange:
                DriveWatcher.HandleMessage(wParam, lParam);
                break;
            case Native.WmDisplayChange:
                Dispatcher.BeginInvoke(PlaceWindow);
                break;
        }

        return 0;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Focus();
        HidePointer();
        LoadBackground();
        _gamepads.Start();
        Open(AppSettings.Current.SetupDone ? new HomePage() : new WelcomePage());
        Anim.Fade(Curtain, 0, 700, 1, () => Curtain.Visibility = Visibility.Collapsed);
    }

    /// <summary>Unfinished copies and downloads must not stay behind when OrbisPro closes.</summary>
    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);

        // Half replaced program files would not start again. This takes less than a second.
        e.Cancel |= UpdateService.IsInstalling;
        if (e.Cancel || !TaskCenter.HasRunning)
            return;

        e.Cancel = true;
        if (!_isEndingTasks)
            CloseAfterTasks();
    }

    private async void CloseAfterTasks()
    {
        if (await EndTasksAsync())
            Close();
    }

    /// <summary>Asks whether running copies and downloads may end, and waits for them.</summary>
    /// <returns>False when they should continue.</returns>
    public async Task<bool> EndTasksAsync()
    {
        if (!TaskCenter.HasRunning)
            return true;

        _isEndingTasks = true;
        try
        {
            if (WindowState == WindowState.Minimized)
                BringToFront();
            if (!await ConfirmAsync(Loc.T("Downloads.Title"), Loc.T("Task.EndAllText"), "Task.EndAll", "Task.Continue"))
                return false;

            await TaskCenter.CancelAllAsync();
            return true;
        }
        finally
        {
            _isEndingTasks = false;
        }
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        SetHomeHotKey(false);
        GameSession.Current.Release();
        foreach (var page in _pages.ToArray())
            page.EndUse();
        _gamepads.Dispose();
        BackgroundVideo.Close();
    }

    private void OnSettingChanged(string key) => Dispatcher.BeginInvoke(() =>
    {
        switch (key)
        {
            case "System/DisplayScaling" or "System/DisplayResolution":
                PlaceWindow();
                break;
            case "System/Background" or "System/CustomBackgroundPath":
                LoadBackground();
                break;
            case "System/BackgroundAnimation" or "System/BackgroundMusic":
                UpdateBackgroundPlayback();
                break;
            case "Gamepads/ButtonLayout":
                ButtonGlyphs.Refresh();
                break;
            case "System/Language":
                Loc.ApplyFromSettings();
                foreach (var hint in _pages.SelectMany(page => page.Hints))
                    hint.RefreshText();
                foreach (var item in LibraryStore.Current.Apps)
                    item.RefreshTitle();
                break;
        }
    });

    #endregion

    #region Running game

    /// <summary>Leaves the screen to the game that was started or continued.</summary>
    public void HideForGame()
    {
        _gamepads.Background = true;
        _videoRetries = VideoRetriesPerGame;
        SoundService.Release();
        WindowState = WindowState.Minimized;

        using var process = System.Diagnostics.Process.GetCurrentProcess();
        Native.EmptyWorkingSet(process.Handle);
    }

    private async void LeaveGame()
    {
        // OrbisPro must be visible before the game stops reacting.
        BringToFront();
        _gamepads.Background = false;
        await Task.Delay(200);

        // The button was pressed twice, so the user is in the game again.
        if (WindowState == WindowState.Minimized)
            return;

        GameSession.Current.Suspend();
        Home?.OnGameChanged();
    }

    public void ReturnToGame()
    {
        GameSession.Current.Resume();
        HideForGame();
    }

    private void OnGameStarted()
    {
        SetHomeHotKey(true);
        Home?.OnGameChanged();
    }

    private void OnGameEnded(EndedGame game) => Dispatcher.BeginInvoke(() =>
    {
        SetHomeHotKey(false);
        _gamepads.Background = false;
        if (WindowState == WindowState.Minimized)
            BringToFront();
        Home?.OnGameChanged();
        CurrentPage?.OnReturned();
        if (game.IsClosedByUser)
            return;

        var emulator = EmulatorCatalog.All.FirstOrDefault(emulator => game.Program.Equals(emulator.Program, StringComparison.OrdinalIgnoreCase));
        if (emulator is not null && game.ExitCode is { } code && emulator.IsError(code))
        {
            // The options only offer emulators for this file type, and none for a disc in the drive.
            var hasOther = Path.GetExtension(game.Item.ExecutablePath) is { Length: > 0 } extension
                           && EmulatorCatalog.For(game.Item.Platform, extension).Any(other => other.IsInstalled && other != emulator);
            var text = emulator.FindReason() ?? Loc.F(hasOther ? "Start.EmulatorStoppedOther" : "Start.EmulatorStopped", emulator.Name);
            Toasts.Show(game.Item.Title, text, game.Item.Icon);
        }
        else if (game.Duration < FailedStartTime)
        {
            Toasts.Show(game.Item.Title, Loc.T("Start.ClosedQuickly"), game.Item.Icon);
        }
    });

    /// <summary>The HOME key only belongs to OrbisPro while a game started by OrbisPro runs.</summary>
    private void SetHomeHotKey(bool enabled)
    {
        if (!enabled)
            Native.UnregisterHotKey(_handle, HomeHotKey);
        else if (!Native.RegisterHotKey(_handle, HomeHotKey, NoRepeat, HomeKey))
            Log.Warn("The HOME key is used by another program");
    }

    #endregion

    private void OnDriveChanged(DriveChange change) => Dispatcher.BeginInvoke(() =>
    {
        DiscService.Current.HandleChange(change);
        if (!change.IsDisc)
            Toasts.Show(Loc.F("Drive.Usb", change.Root), Loc.T(change.Arrived ? "Drive.Ready" : "Drive.Removed"), Images.Icon("usb-icon.png"));

        foreach (var page in _pages.OfType<FileExplorerPage>())
            page.RefreshDevices();
    });
}
