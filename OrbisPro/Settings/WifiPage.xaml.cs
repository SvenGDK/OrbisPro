using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OrbisPro.Controls;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Settings;

/// <summary>Lists the wireless networks and connects to them.</summary>
internal sealed partial class WifiPage : OrbisPage
{
    private const string LocationSettings = "ms-settings:privacy-location";

    private bool _hasAdapter;
    private bool _isRadioOn;
    private bool _isBlocked;

    public WifiPage()
    {
        InitializeComponent();
        UpdateHints();
    }

    private sealed record Row(WifiNetwork Network)
    {
        public ImageSource? Picture { get; } = WifiService.SignalImage(Network.Signal);

        public string Signal { get; } = Loc.Percent(Network.Signal);

        public string State { get; } = Network.Connected ? Loc.T("Wifi.Connected")
            : Network.ProfileName.Length > 0 ? Loc.T("Wifi.Saved")
            : Loc.T(Network.Secured ? "Wifi.Secured" : "Wifi.Open");
    }

    private WifiNetwork? Selected => (Networks.SelectedItem as Row)?.Network;

    public override void OnOpened() => Run(SearchAsync);

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Networks.Navigate(button))
            return true;

        switch (button)
        {
            case PadButton.Cross when !repeat && Selected is { } network:
                SoundService.Play(UiSound.Select);
                Run(() => ToggleConnectionAsync(network));
                return true;
            case PadButton.Cross when !repeat && _isBlocked:
                SoundService.Play(UiSound.Select);
                OpenLocationSettings();
                return true;
            case PadButton.Triangle when !repeat && _isRadioOn:
                SoundService.Play(UiSound.Select);
                Run(SearchAsync);
                return true;
            case PadButton.Square when !repeat && _hasAdapter:
                SoundService.Play(UiSound.Select);
                Run(ToggleRadioAsync);
                return true;
            case PadButton.Options when !repeat && Selected is { ProfileName.Length: > 0 } network:
                Run(() => ForgetAsync(network));
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private async Task SearchAsync()
    {
        Waiting.Visibility = Visibility.Visible;
        Message.Text = string.Empty;
        (_hasAdapter, _isRadioOn) = await Task.Run(() => (WifiService.HasAdapter, WifiService.IsRadioOn));

        var name = Selected?.Name;
        var networks = _isRadioOn ? await WifiService.ScanAsync() : [];
        _isBlocked = networks is null;
        Row[] rows = [.. (networks ?? []).Select(network => new Row(network))];
        Networks.ItemsSource = rows;
        Networks.Select(Math.Max(0, Array.FindIndex(rows, row => row.Network.Name == name)));

        Waiting.Visibility = Visibility.Collapsed;
        Message.Text = !_hasAdapter ? Loc.T("Wifi.NoAdapter")
            : !_isRadioOn ? Loc.T("Wifi.Off")
            : _isBlocked ? Loc.T("Wifi.Blocked")
            : rows.Length == 0 ? Loc.T("Wifi.NoNetworks") : string.Empty;
        UpdateHints();
    }

    private static void OpenLocationSettings()
    {
        using var process = Process.Start(new ProcessStartInfo(LocationSettings) { UseShellExecute = true });
        Shell.WindowState = WindowState.Minimized;
    }

    private async Task ToggleRadioAsync()
    {
        var on = !_isRadioOn;
        if (!await Task.Run(() => WifiService.SetRadio(on)))
        {
            await Shell.ShowMessageAsync(Loc.T("Settings.Wifi"), Loc.T("Wifi.RadioFailed"));
            return;
        }

        // The adapter needs a moment before it finds networks.
        await Task.Delay(on ? 2500 : 500);
        await SearchAsync();
    }

    private async Task ToggleConnectionAsync(WifiNetwork network)
    {
        if (network.Connected)
        {
            if (await Shell.ConfirmAsync(Loc.T("Wifi.Disconnect"), Loc.F("Wifi.DisconnectText", network.Name), "Wifi.Disconnect"))
            {
                await WifiService.DisconnectAsync(network);
                await SearchAsync();
            }

            return;
        }

        string? password = null;
        if (network is { Secured: true, ProfileName.Length: 0 })
        {
            password = await Shell.AskTextAsync(Loc.F("Wifi.Password", network.Name), kind: TextKind.Password);
            if (password is null)
                return;
        }

        Waiting.Visibility = Visibility.Visible;
        var result = await WifiService.ConnectAsync(network, password);
        Waiting.Visibility = Visibility.Collapsed;
        if (result == WifiResult.Success)
            Shell.Toasts.Show(network.Name, Loc.T("Wifi.Connected"), Images.Icon("Wifi/WiFiHigh.png"));
        else
            await Shell.ShowMessageAsync(network.Name, Loc.T(result == WifiResult.NotSupported ? "Wifi.NotSupported" : password is null ? "Wifi.Failed" : "Wifi.WrongPassword"));
        await SearchAsync();
    }

    private async Task ForgetAsync(WifiNetwork network)
    {
        if (!await Shell.ConfirmAsync(Loc.T("Wifi.Forget"), Loc.F("Wifi.ForgetText", network.Name), "Wifi.Forget"))
            return;

        WifiService.Forget(network);
        await SearchAsync();
    }

    private void OnClicked(OrbisList list)
    {
        if (Selected is { } network)
            Run(() => ToggleConnectionAsync(network));
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateHints();

    private void UpdateHints() => SetHints(
        new Hint(PadButton.Circle, "Hint.Back"),
        new Hint(PadButton.Square, _isRadioOn ? "Wifi.TurnOff" : "Wifi.TurnOn") { IsVisible = _hasAdapter },
        new Hint(PadButton.Triangle, "Wifi.Search") { IsVisible = _isRadioOn },
        new Hint(PadButton.Options, "Wifi.Forget") { IsVisible = Selected is { ProfileName.Length: > 0 } },
        new Hint(PadButton.Cross, _isBlocked ? "Wifi.OpenLocation" : Selected is { Connected: true } ? "Wifi.Disconnect" : "Wifi.Connect") { IsVisible = _isBlocked || Selected is not null });
}
