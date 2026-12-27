using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;
using OrbisPro.Config;
using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;
using OrbisPro.Tasks;

namespace OrbisPro.Explorers;

/// <summary>Web browser. The left stick of a gamepad moves a pointer, the right stick scrolls.</summary>
internal sealed partial class BrowserPage : OrbisPage
{
    public const string XAddress = "https://x.com/SvenGDK";
    private const string DefaultStartPage = "https://www.google.com";
    private const string SearchAddress = "https://www.google.com/search?q=";
    private const string RuntimeAddress = "https://developer.microsoft.com/microsoft-edge/webview2/";

    /// <summary>Web pages are laid out for a screen of this width, so their text is also readable on a TV with a higher resolution.</summary>
    private const double PageWidth = 1920;
    private const double PointerSpeed = 1100;
    private const double ScrollSpeed = 1800;
    private const float DeadZone = 0.18f;
    private const int ScrollStep = 240;
    private const double ZoomStep = 0.25;
    private const double MinimumZoom = 0.5;
    private const double MaximumZoom = 3;

    /// <summary>Tells whether the element with the focus accepts text or offers a list, and what it contains.</summary>
    private const string FocusScript = """
        (() => {
            const e = document.activeElement;
            if (!e) return null;
            const types = ['button', 'checkbox', 'radio', 'submit', 'reset', 'file', 'image', 'range', 'color', 'hidden'];
            if (e.tagName === 'INPUT' && !types.includes(e.type)) return { secret: e.type === 'password', text: e.value };
            if (e.tagName === 'TEXTAREA') return { secret: false, text: e.value };
            if (e.tagName === 'SELECT' && !e.multiple) return { options: [...e.options].map(option => option.text), selected: e.selectedIndex };
            return e.isContentEditable ? { secret: false, text: '' } : null;
        })()
        """;

    private static string? _language;

    private readonly string _start;
    private readonly List<WebDownloadTask> _downloads = [];
    private Point? _pointer;
    private TimeSpan _lastFrame;
    private double _scale = 1;
    private bool _isReady;

    /// <param name="address">Page that opens first, or null for the start page.</param>
    public BrowserPage(string? address = null)
    {
        InitializeComponent();
        _start = address ?? StartPage;
        SetHints(new Hint(PadButton.Circle, "Hint.Back") { KeyName = "Esc" }, new Hint(PadButton.Triangle, "Browser.Address") { KeyName = "F6" },
            new Hint(PadButton.Options, "Hint.Options"), new Hint(PadButton.Cross, "Browser.Click") { KeyName = "" });
    }

    public override bool IsFullWindow => true;

    public override bool IsMirrored => false;

    public override bool UsesMouse => true;

    /// <summary>Keys belong to the web page while it has the focus. WPF only knows this through the older interface.</summary>
    public override bool IsTyping => Web is IKeyboardInputSink sink && sink.HasFocusWithin();

    public override bool IsButtonKey(Key key) => key == Key.F6 || base.IsButtonKey(key);

    private static string StartPage
    {
        get => AppSettings.Current.GetText("Browser", "StartPage", DefaultStartPage);
        set => AppSettings.Current.Set("Browser", "StartPage", value);
    }

    #region Page

    public override async void OnOpened()
    {
        try
        {
            CoreWebView2Environment.GetAvailableBrowserVersionString();
        }
        catch (WebView2RuntimeNotFoundException)
        {
            await Shell.ShowMessageAsync(Loc.T("App.WebBrowser"), Loc.F("Browser.RuntimeMissing", RuntimeAddress));
            Shell.Close(this);
            return;
        }

        try
        {
            // The browser keeps running for a moment after the page closes, so its language must stay the same until OrbisPro ends.
            _language ??= WebLanguage();
            var environment = await CoreWebView2Environment.CreateAsync(null, AppPaths.WebViewData, new CoreWebView2EnvironmentOptions { Language = _language });
            await Web.EnsureCoreWebView2Async(environment);
        }
        catch (Exception e) when (e is COMException or InvalidOperationException or ObjectDisposedException)
        {
            if (IsClosed)
                return;

            Log.Error("The web browser could not be started", e);
            await Shell.ShowMessageAsync(Loc.T("App.WebBrowser"), e.Message);
            Shell.Close(this);
            return;
        }

        if (IsClosed)
            return;

        var core = Web.CoreWebView2;
        core.Settings.IsStatusBarEnabled = false;
        core.Settings.AreDefaultScriptDialogsEnabled = false;
        core.Profile.DefaultDownloadFolderPath = AppSettings.Current.DownloadFolder;
        core.DocumentTitleChanged += (_, _) => PageTitle.Text = core.DocumentTitle;
        core.SourceChanged += (_, _) => AddressBar.Content = core.Source;
        core.FaviconChanged += (_, _) => ShowFavicon();
        core.ContainsFullScreenElementChanged += (_, _) =>
            TopBar.Visibility = BottomBar.Visibility = core.ContainsFullScreenElement ? Visibility.Collapsed : Visibility.Visible;
        core.ScriptDialogOpening += OnScriptDialog;
        core.PermissionRequested += OnPermissionRequested;
        core.NewWindowRequested += OnNewWindow;
        core.DownloadStarting += OnDownloadStarting;
        _isReady = true;
        Web.ZoomFactor = _scale;
        Web.Focus();
        Navigate(_start);
        CompositionTarget.Rendering += OnFrame;
    }

    /// <summary>Web pages appear in the language of OrbisPro, with the country of Windows if that is known.</summary>
    private static string WebLanguage()
    {
        var system = CultureInfo.CurrentUICulture;
        return Loc.FindLanguage(system) == Loc.Code && !system.IsNeutralCulture
            ? system.Name
            : Loc.Code switch { "en" => "en-US", "zh-Hans" => "zh-CN", "zh-Hant" => "zh-TW", var code => code };
    }

    public override void OnReturned() => Web.Focus();

    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        var old = _scale;
        _scale = Math.Max(1, e.NewSize.Width / PageWidth);
        PointerScale.ScaleX = PointerScale.ScaleY = _scale;

        // Keeps a zoom level that was chosen in the options.
        if (_isReady)
            Web.ZoomFactor = Web.ZoomFactor / old * _scale;
    }

    protected override void OnClosed()
    {
        CompositionTarget.Rendering -= OnFrame;
        if (_isReady && _downloads.Any(download => download.IsRunning))
        {
            Web.CoreWebView2.IsMuted = true;
            Web.CoreWebView2.Navigate("about:blank");
        }

        _isReady = false;
        DisposeAfterDownloads();
    }

    /// <summary>The browser engine cancels its downloads when it ends.</summary>
    private async void DisposeAfterDownloads()
    {
        await Task.WhenAll(_downloads.Select(download => download.Finished));
        Web.Dispose();
    }

    private async void ShowFavicon()
    {
        try
        {
            using var stream = await Web.CoreWebView2.GetFaviconAsync(CoreWebView2FaviconImageFormat.Png);
            using var data = new MemoryStream();
            await stream.CopyToAsync(data);
            Favicon.Source = data.Length > 0 ? Images.FromBytes(data.ToArray()) : null;
        }
        catch (Exception e) when (e is COMException or IOException or InvalidOperationException or ObjectDisposedException or ArgumentException)
        {
            Favicon.Source = null;
        }
    }

    /// <summary>OrbisPro has no tabs, so new windows open in the same page.</summary>
    private static void OnNewWindow(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
    {
        e.Handled = true;
        ((CoreWebView2)sender!).Navigate(e.Uri);
    }

    /// <summary>Messages and questions of a web page. The windows of the browser engine only work with a mouse.</summary>
    private async void OnScriptDialog(object? sender, CoreWebView2ScriptDialogOpeningEventArgs e)
    {
        var waiting = e.GetDeferral();
        var title = Uri.TryCreate(e.Uri, UriKind.Absolute, out var page) ? page.Host : string.Empty;
        switch (e.Kind)
        {
            case CoreWebView2ScriptDialogKind.Alert:
                await Shell.ShowMessageAsync(title, e.Message);
                break;
            case CoreWebView2ScriptDialogKind.Confirm when await Shell.ConfirmAsync(title, e.Message):
            case CoreWebView2ScriptDialogKind.Beforeunload:
                e.Accept();
                break;
            case CoreWebView2ScriptDialogKind.Prompt when await Shell.AskTextAsync(e.Message, e.DefaultText) is { } text:
                e.ResultText = text;
                e.Accept();
                break;
        }

        // The PS button closes the dialog together with the browser.
        if (IsClosed)
            return;

        waiting.Complete();
        Web.Focus();
    }

    /// <summary>With a gamepad, nobody could answer the question of the browser engine about the camera, the location and others.</summary>
    private static void OnPermissionRequested(object? sender, CoreWebView2PermissionRequestedEventArgs e)
    {
        if (e.PermissionKind == CoreWebView2PermissionKind.MultipleAutomaticDownloads)
        {
            e.State = CoreWebView2PermissionState.Allow;
        }
        else if (ButtonGlyphs.Device == ButtonSource.Gamepad)
        {
            e.State = CoreWebView2PermissionState.Deny;
            e.SavesInProfile = false;
        }
    }

    private void OnDownloadStarting(object? sender, CoreWebView2DownloadStartingEventArgs e)
    {
        e.Handled = true;
        var old = _downloads.Find(download => download.IsRunning && download.File == e.ResultFilePath);
        if (old is not null)
        {
            old.Abandon();
            TaskCenter.Remove(old);
        }

        var task = new WebDownloadTask(e.DownloadOperation, e.ResultFilePath);
        _downloads.Add(task);
        TaskCenter.Start(task);
        if (old is null)
            Shell.Toasts.Show(task.Title, Loc.T("Browser.DownloadStarted"), task.Picture);
    }

    #endregion

    #region Buttons

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (!_isReady)
        {
            if (button == PadButton.Circle && !repeat)
                Shell.Close(this);
            return true;
        }

        switch (button)
        {
            case PadButton.Up or PadButton.Down or PadButton.Left or PadButton.Right:
                // The left stick also reports directions, but here it moves the pointer.
                if (!IsStickMoved())
                    Scroll(button switch { PadButton.Up => (0, -ScrollStep), PadButton.Down => (0, ScrollStep), PadButton.Left => (-ScrollStep, 0), _ => (ScrollStep, 0) });
                return true;
            case PadButton.ScrollUp or PadButton.ScrollDown:
                return true;
            case PadButton.Cross when !repeat:
                Run(ClickAsync);
                return true;
            case PadButton.Triangle when !repeat:
                Run(AskAddressAsync);
                return true;
            case PadButton.Options when !repeat:
                Run(ShowOptionsAsync);
                return true;
            case PadButton.L1 when !repeat && Web.CoreWebView2.CanGoBack:
                Web.CoreWebView2.GoBack();
                return true;
            case PadButton.R1 when !repeat && Web.CoreWebView2.CanGoForward:
                Web.CoreWebView2.GoForward();
                return true;
            case PadButton.Circle when !repeat:
                GoBack();
                return true;
            default:
                return false;
        }
    }

    private void GoBack()
    {
        SoundService.Play(UiSound.Back);
        if (Web.CoreWebView2.ContainsFullScreenElement)
            Run(async () => await Web.CoreWebView2.ExecuteScriptAsync("document.exitFullscreen()"));
        else if (Web.CoreWebView2.CanGoBack)
            Web.CoreWebView2.GoBack();
        else
            Shell.Close(this);
    }

    private void OnAddressClicked(OrbisButton button) => Run(AskAddressAsync);

    private async Task AskAddressAsync()
    {
        if (await Shell.AskTextAsync(Loc.T("Browser.Address"), Web.CoreWebView2.Source) is { } text && text.Trim().Length > 0)
            Navigate(text.Trim());
        Web.Focus();
    }

    private async Task ShowOptionsAsync()
    {
        string[] entries =
        [
            Loc.T("Browser.Forward"), Loc.T("Browser.Reload"), Loc.T("Browser.StartPage"), Loc.T("Browser.SetStartPage"),
            Loc.T("Browser.ZoomIn"), Loc.T("Browser.ZoomOut"), Loc.T("Browser.Close")
        ];
        switch (await Shell.ChooseAsync(entries, 0, Web.CoreWebView2.DocumentTitle))
        {
            case 0 when Web.CoreWebView2.CanGoForward:
                Web.CoreWebView2.GoForward();
                break;
            case 1:
                Web.CoreWebView2.Reload();
                break;
            case 2:
                Navigate(StartPage);
                break;
            case 3:
                StartPage = Web.CoreWebView2.Source;
                Shell.Toasts.Show(Loc.T("Browser.SetStartPage"), StartPage, Images.Icon("Browser.png"));
                break;
            case 4:
                ChangeZoom(ZoomStep);
                break;
            case 5:
                ChangeZoom(-ZoomStep);
                break;
            case 6:
                Shell.Close(this);
                return;
        }

        Web.Focus();
    }

    private void ChangeZoom(double step) => Web.ZoomFactor = Math.Clamp(Web.ZoomFactor / _scale + step, MinimumZoom, MaximumZoom) * _scale;

    private void Navigate(string text)
    {
        try
        {
            Web.CoreWebView2.Navigate(ToAddress(text));
        }
        catch (ArgumentException e)
        {
            Log.Warn($"\"{text}\" is not a valid address", e);
            Web.CoreWebView2.Navigate(SearchAddress + Uri.EscapeDataString(text));
        }
    }

    /// <summary>Addresses open directly. Everything else becomes a web search.</summary>
    internal static string ToAddress(string text)
    {
        if (Uri.TryCreate(text, UriKind.Absolute, out var address) && address.Scheme is "http" or "https" or "file" or "about")
            return address.AbsoluteUri;

        var host = text.Split('/', '?', ':')[0];
        var looksLikeAddress = !text.Contains(' ') && (host == "localhost" || host.Contains('.') && Uri.CheckHostName(host) != UriHostNameType.Unknown);
        return looksLikeAddress ? $"https://{text}" : SearchAddress + Uri.EscapeDataString(text);
    }

    #endregion

    #region Pointer

    private static bool IsStickMoved() =>
        ButtonGlyphs.Device == ButtonSource.Gamepad && Stick(state => (state.LeftX, state.LeftY)) is var (x, y) && Math.Max(Math.Abs(x), Math.Abs(y)) > DeadZone;

    /// <summary>Position of the stick that is moved the most, because several gamepads can be connected.</summary>
    private static (float X, float Y) Stick(Func<GamepadState, (float X, float Y)> stick) =>
        Shell.Gamepads.States.Select(stick).DefaultIfEmpty().MaxBy(position => Math.Max(Math.Abs(position.X), Math.Abs(position.Y)));

    /// <summary>Moves the pointer with the sticks as long as the page is in front.</summary>
    private void OnFrame(object? sender, EventArgs e)
    {
        var time = ((RenderingEventArgs)e).RenderingTime;
        var seconds = Math.Min((time - _lastFrame).TotalSeconds, 0.1);
        _lastFrame = time;

        var isGamepad = ButtonGlyphs.Device == ButtonSource.Gamepad;
        Pointer.Visibility = isGamepad ? Visibility.Visible : Visibility.Collapsed;
        if (!isGamepad || !Shell.IsActive || Shell.HasOverlay || !ReferenceEquals(Shell.CurrentPage, this) || seconds <= 0)
            return;

        var pointer = PlacePointer();
        var left = Stick(state => (state.LeftX, state.LeftY));
        var (x, y) = (Speed(left.X), Speed(left.Y));
        if (x != 0 || y != 0)
        {
            _pointer = pointer = new Point(
                Math.Clamp(pointer.X + x * PointerSpeed * _scale * seconds, 0, Math.Max(0, WebHost.ActualWidth - 2)),
                Math.Clamp(pointer.Y + y * PointerSpeed * _scale * seconds, 0, Math.Max(0, WebHost.ActualHeight - 2)));
            SendMouse("mouseMoved", "none");
        }

        Canvas.SetLeft(Pointer, pointer.X);
        Canvas.SetTop(Pointer, pointer.Y);

        var right = Stick(state => (state.RightX, state.RightY));
        var (scrollX, scrollY) = (Speed(right.X), Speed(right.Y));
        if (scrollX != 0 || scrollY != 0)
            Scroll((scrollX * ScrollSpeed * seconds, scrollY * ScrollSpeed * seconds));
    }

    /// <summary>The pointer starts in the center of the page.</summary>
    private Point PlacePointer() => _pointer ??= new Point(WebHost.ActualWidth / 2, WebHost.ActualHeight / 2);

    /// <summary>Small movements are slow, so links are easy to hit.</summary>
    private static double Speed(float value) => Math.Abs(value) < DeadZone ? 0 : value * Math.Abs(value);

    private async Task ClickAsync()
    {
        if (ButtonGlyphs.Device != ButtonSource.Gamepad)
            return;

        SendMouse("mousePressed", "left");
        SendMouse("mouseReleased", "left");
        await Task.Delay(150);

        // A text field needs the on-screen keyboard, and a list needs the menu.
        if (!_isReady || await Web.CoreWebView2.ExecuteScriptAsync(FocusScript) is not { } json || json == "null")
            return;

        using var field = JsonDocument.Parse(json);
        if (field.RootElement.TryGetProperty("options", out var options))
        {
            await ChooseOptionAsync([.. options.EnumerateArray().Select(option => option.GetString() ?? string.Empty)], field.RootElement.GetProperty("selected").GetInt32());
            return;
        }

        var isSecret = field.RootElement.GetProperty("secret").GetBoolean();
        var old = field.RootElement.GetProperty("text").GetString() ?? string.Empty;
        if (await Shell.AskTextAsync(Loc.T("Browser.Type"), old, isSecret ? TextKind.Password : TextKind.Text) is not { } text)
            return;

        Web.Focus();
        await Web.CoreWebView2.ExecuteScriptAsync("document.activeElement.select && document.activeElement.select()");
        await Web.CoreWebView2.CallDevToolsProtocolMethodAsync("Input.insertText", JsonSerializer.Serialize(new { text }));
    }

    private async Task ChooseOptionAsync(string[] options, int selected)
    {
        // Closes the list of the browser engine, which the pointer cannot reach.
        await SendKeyAsync("rawKeyDown", "Escape", 27);
        await SendKeyAsync("keyUp", "Escape", 27);

        var choice = await Shell.ChooseAsync(options, selected, Web.CoreWebView2.DocumentTitle);
        if (choice >= 0 && choice != selected)
        {
            await Web.CoreWebView2.ExecuteScriptAsync($$"""
                (() => {
                    const list = document.activeElement;
                    list.selectedIndex = {{choice}};
                    list.dispatchEvent(new Event('input', { bubbles: true }));
                    list.dispatchEvent(new Event('change', { bubbles: true }));
                })()
                """);
        }

        Web.Focus();
    }

    private Task SendKeyAsync(string type, string key, int code) =>
        Web.CoreWebView2.CallDevToolsProtocolMethodAsync("Input.dispatchKeyEvent", JsonSerializer.Serialize(new { type, key, code = key, windowsVirtualKeyCode = code }));

    private void Scroll((double X, double Y) distance)
    {
        var pointer = PlacePointer();
        Send($$"""{"type":"mouseWheel","x":{{Number(pointer.X)}},"y":{{Number(pointer.Y)}},"deltaX":{{Number(distance.X)}},"deltaY":{{Number(distance.Y)}}}""");
    }

    private void SendMouse(string type, string button)
    {
        var pointer = PlacePointer();
        Send($$"""{"type":"{{type}}","x":{{Number(pointer.X)}},"y":{{Number(pointer.Y)}},"button":"{{button}}","clickCount":{{(button == "left" ? 1 : 0)}}}""");
    }

    private async void Send(string arguments)
    {
        try
        {
            if (_isReady)
                await Web.CoreWebView2.CallDevToolsProtocolMethodAsync("Input.dispatchMouseEvent", arguments);
        }
        catch (Exception e) when (e is COMException or InvalidOperationException or ObjectDisposedException or ArgumentException)
        {
            // The page was closed or is loading.
        }
    }

    private string Number(double value) => (value / Web.ZoomFactor).ToString("0.##", CultureInfo.InvariantCulture);

    #endregion
}
