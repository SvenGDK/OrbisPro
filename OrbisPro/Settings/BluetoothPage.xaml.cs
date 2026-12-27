using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;
using Windows.Devices.Enumeration;
using Windows.Foundation;

namespace OrbisPro.Settings;

/// <summary>Finds Bluetooth devices, pairs them and connects them.</summary>
internal sealed partial class BluetoothPage : OrbisPage
{
    private readonly ObservableCollection<Device> _devices = [];
    private readonly Dictionary<string, DeviceInformation> _unnamed = [];
    private Action? _stopWatcher;
    private readonly CancellationTokenSource _stop = new();
    private int _search;

    /// <summary>A question of the device, for example for its PIN, is on the screen.</summary>
    private bool _isAsking;

    /// <summary>Device that is selected again when a new search finds it.</summary>
    private string? _wanted;
    private BluetoothState _state = BluetoothState.NoAdapter;

    public BluetoothPage()
    {
        InitializeComponent();
        Devices.ItemsSource = _devices;
        UpdateHints();
    }

    private sealed class Device(DeviceInformation information) : ObservableObject
    {
        private const int Phone = 2, AudioVideo = 4, Peripheral = 5;
        private const int Joystick = 1, Gamepad = 2;
        private const int KeyboardAppearance = 15;

        public DeviceInformation Information { get; } = information;

        public string Name => Information.Name.Length > 0 ? Information.Name : Address;

        public string Address => Text(BluetoothService.AddressProperty);

        public bool IsPaired => Information.Pairing.IsPaired;

        /// <summary>Joysticks and gamepads. The upper bits of the minor class stand for keyboards and mice.</summary>
        public bool IsGamepad => Number(BluetoothService.MajorClassProperty) == Peripheral && Number(BluetoothService.MinorClassProperty) is Joystick or Gamepad;

        public bool IsConnected => Information.Properties.TryGetValue(BluetoothService.ConnectedProperty, out var value) && value is true;

        /// <summary>A new device also has a short connection while Windows asks for its name.</summary>
        public string State => Loc.T(!IsPaired ? "Bluetooth.New" : IsConnected ? "Bluetooth.Connected" : "Bluetooth.Paired");

        public ImageSource? Picture
        {
            get
            {
                // The kind of keyboards and mice is stored in the upper bits of the minor class.
                var (major, minor) = (Number(BluetoothService.MajorClassProperty), Number(BluetoothService.MinorClassProperty));
                var isKeyboard = major == Peripheral && (minor & 0x10) != 0 || Number(BluetoothService.AppearanceProperty) == KeyboardAppearance;
                return Images.Icon(major switch
                {
                    _ when isKeyboard => "KeyboardIcon.png",
                    Phone => "PhoneIcon.png",
                    AudioVideo when Name.Contains("TV", StringComparison.OrdinalIgnoreCase) => "TVIcon.png",
                    AudioVideo => "HeadsetIcon.png",
                    Peripheral => "ControllerWhite.png",
                    _ => Name.Contains("Controller", StringComparison.OrdinalIgnoreCase) ? "ControllerWhite.png" : "Bluetooth.png"
                });
            }
        }

        public void Update(DeviceInformationUpdate update)
        {
            Information.Update(update);
            foreach (var property in (string[])[nameof(Name), nameof(State), nameof(Picture)])
                Raise(property);
        }

        private string Text(string property) => Information.Properties.TryGetValue(property, out var value) ? value?.ToString() ?? string.Empty : string.Empty;

        private int Number(string property) => int.TryParse(Text(property), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : 0;
    }

    private Device? Selected => Devices.SelectedItem as Device;

    #region Page

    public override void OnOpened() => Run(SearchAsync);

    protected override void OnClosed()
    {
        StopSearch();
        _stop.Cancel();
    }

    private async Task SearchAsync()
    {
        StopSearch();
        _wanted = Selected?.Information.Id;
        _devices.Clear();
        _unnamed.Clear();
        _state = await BluetoothService.GetStateAsync();
        if (IsClosed)
            return;

        Message.Text = _state switch
        {
            BluetoothState.NoAdapter => Loc.T("Bluetooth.NoAdapter"),
            BluetoothState.Off => Loc.T("Bluetooth.Off"),
            _ => string.Empty
        };
        UpdateHints();
        if (_state == BluetoothState.On)
            StartWatcher();
    }

    private void StartWatcher()
    {
        Waiting.Visibility = Visibility.Visible;
        var search = _search;
        var watcher = BluetoothService.CreateWatcher();
        TypedEventHandler<DeviceWatcher, DeviceInformation> added = (_, information) => Post(() => Add(information));
        TypedEventHandler<DeviceWatcher, DeviceInformationUpdate> updated = (_, update) => Post(() =>
        {
            // Some devices send their name a moment after their address.
            if (_unnamed.Remove(update.Id, out var information))
            {
                information.Update(update);
                Add(information);
            }

            Find(update.Id)?.Update(update);
            UpdateHints();
        });
        TypedEventHandler<DeviceWatcher, DeviceInformationUpdate> removed = (_, update) => Post(() =>
        {
            _unnamed.Remove(update.Id);
            if (Find(update.Id) is { } device)
                _devices.Remove(device);
            if (Devices.SelectedIndex < 0 && _devices.Count > 0)
                Devices.Select(0);
        });
        TypedEventHandler<DeviceWatcher, object> completed = (_, _) => Post(() =>
        {
            Waiting.Visibility = Visibility.Collapsed;
            if (_devices.Count == 0)
                Message.Text = Loc.T("Bluetooth.NoDevices");
        });
        watcher.Added += added;
        watcher.Updated += updated;
        watcher.Removed += removed;
        watcher.EnumerationCompleted += completed;

        // Windows keeps the page in memory as long as one of the handlers exists.
        _stopWatcher = () =>
        {
            watcher.Added -= added;
            watcher.Updated -= updated;
            watcher.Removed -= removed;
            watcher.EnumerationCompleted -= completed;
            if (watcher.Status is DeviceWatcherStatus.Started or DeviceWatcherStatus.EnumerationCompleted)
                watcher.Stop();
        };
        watcher.Start();

        // Windows reports on its own threads. Reports of an older search are ignored.
        void Post(Action action) => Dispatcher.BeginInvoke(() =>
        {
            if (search == _search)
                action();
        });
    }

    private void StopSearch()
    {
        Waiting.Visibility = Visibility.Collapsed;
        _search++;
        _stopWatcher?.Invoke();
        _stopWatcher = null;
    }

    private void Add(DeviceInformation information)
    {
        if (Find(information.Id) is not null)
            return;

        // Devices without a name cannot be told apart, and most of them belong to neighbours.
        if (information.Name.Length == 0 && !information.Pairing.IsPaired)
        {
            _unnamed[information.Id] = information;
            return;
        }

        // Paired devices stand at the beginning.
        var device = new Device(information);
        var index = device.IsPaired ? _devices.Count(other => other.IsPaired) : _devices.Count;
        _devices.Insert(index, device);
        Message.Text = string.Empty;
        if (_devices.Count == 1 || information.Id == _wanted)
            Devices.Select(index);
        UpdateHints();
    }

    private Device? Find(string id) => _devices.FirstOrDefault(device => device.Information.Id == id);

    #endregion

    #region Buttons

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Devices.Navigate(button))
        {
            _wanted = null;
            return true;
        }

        switch (button)
        {
            case PadButton.Cross when !repeat && Selected is { } device:
                SoundService.Play(UiSound.Select);
                Run(() => device.IsPaired ? ToggleConnectionAsync(device) : PairAsync(device));
                return true;
            case PadButton.Triangle when !repeat && Selected is { IsPaired: true } device:
                Run(() => RemoveAsync(device));
                return true;
            case PadButton.Square when !repeat && _state != BluetoothState.NoAdapter:
                SoundService.Play(UiSound.Select);
                Run(ToggleRadioAsync);
                return true;
            case PadButton.Options when !repeat && _state == BluetoothState.On:
                SoundService.Play(UiSound.Select);
                Run(SearchAsync);
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private async Task ToggleRadioAsync()
    {
        if (!await BluetoothService.SetRadioAsync(_state != BluetoothState.On))
        {
            await Shell.ShowMessageAsync(Loc.T("Settings.Bluetooth"), Loc.T("Bluetooth.RadioFailed"));
            return;
        }

        await Task.Delay(800);
        await SearchAsync();
    }

    private async Task PairAsync(Device device)
    {
        StopSearch();
        Waiting.Visibility = Visibility.Visible;
        var result = await BluetoothService.PairAsync(device.Information, device.IsGamepad ? device.Address : null, OnPairingRequested, _stop.Token);

        // The device does not wait forever. An answer would have no effect anymore.
        if (_isAsking)
            Shell.CancelOverlay();
        if (IsClosed)
            return;

        Waiting.Visibility = Visibility.Collapsed;
        if (result == BluetoothPairing.Paired)
            Shell.Toasts.Show(device.Name, Loc.T("Bluetooth.Paired"), device.Picture);
        else
            await Shell.ShowMessageAsync(device.Name, Loc.T(result == BluetoothPairing.Busy ? "Bluetooth.PairingBusy" : "Bluetooth.PairingFailed"));
        await SearchAsync();
    }

    /// <summary>Raised on a worker thread while the device waits for an answer.</summary>
    private void OnPairingRequested(DeviceInformationCustomPairing sender, DevicePairingRequestedEventArgs e)
    {
        var name = e.DeviceInformation.Name;
        Log.Info($"{name} asks: {e.PairingKind}");

        // The user has chosen the device, so gamepads and headphones need no further question.
        if (e.PairingKind == DevicePairingKinds.ConfirmOnly)
        {
            e.Accept();
            return;
        }

        if (e.PairingKind == DevicePairingKinds.DisplayPin)
        {
            // The device only continues when the answer is complete, so the message must not hold it back.
            var text = Loc.F("Bluetooth.TypePin", e.Pin);
            e.Accept();
            Dispatcher.BeginInvoke(() => Shell.ShowMessageAsync(name, text));
            return;
        }

        var waiting = e.GetDeferral();
        Dispatcher.BeginInvoke(async () =>
        {
            _isAsking = true;
            try
            {
                switch (e.PairingKind)
                {
                    case DevicePairingKinds.ConfirmPinMatch when await Shell.ConfirmAsync(name, Loc.F("Bluetooth.ComparePin", e.Pin)):
                        e.Accept();
                        break;
                    case DevicePairingKinds.ProvidePin when await Shell.AskTextAsync(Loc.F("Bluetooth.EnterPin", name), kind: TextKind.Code) is { Length: > 0 } pin:
                        e.Accept(pin.Trim());
                        break;
                }
            }
            finally
            {
                _isAsking = false;
                waiting.Complete();
            }
        });
    }

    private async Task ToggleConnectionAsync(Device device)
    {
        Waiting.Visibility = Visibility.Visible;
        var connect = !device.IsConnected;
        var done = await Task.Run(() => connect ? BluetoothService.Connect(device.Address) : BluetoothService.Disconnect(device.Address));
        await Task.Delay(1500);

        // The list no longer receives changes after the user has left the page.
        if (IsClosed)
            return;

        Waiting.Visibility = Visibility.Collapsed;
        if (!done || device.IsConnected != connect)
            await Shell.ShowMessageAsync(device.Name, Loc.T(connect ? "Bluetooth.ConnectFailed" : "Bluetooth.DisconnectFailed"));
        UpdateHints();
    }

    private async Task RemoveAsync(Device device)
    {
        if (!await Shell.ConfirmAsync(Loc.T("Bluetooth.Remove"), Loc.F("Bluetooth.RemoveText", device.Name), "Hint.Remove"))
            return;

        if (!await BluetoothService.UnpairAsync(device.Information))
            await Shell.ShowMessageAsync(device.Name, Loc.T("Bluetooth.RemoveFailed"));
        await SearchAsync();
    }

    private void OnClicked(OrbisList list)
    {
        if (Selected is { } device)
            Run(() => device.IsPaired ? ToggleConnectionAsync(device) : PairAsync(device));
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateHints();

    private void UpdateHints()
    {
        var action = Selected switch
        {
            { IsPaired: false } => "Bluetooth.Pair",
            { IsConnected: true } => "Wifi.Disconnect",
            _ => "Wifi.Connect"
        };
        SetHints(
            new Hint(PadButton.Circle, "Hint.Back"),
            new Hint(PadButton.Square, _state == BluetoothState.On ? "Wifi.TurnOff" : "Wifi.TurnOn") { IsVisible = _state != BluetoothState.NoAdapter },
            new Hint(PadButton.Options, "Wifi.Search") { IsVisible = _state == BluetoothState.On },
            new Hint(PadButton.Triangle, "Hint.Remove") { IsVisible = Selected is { IsPaired: true } },
            new Hint(PadButton.Cross, action) { IsVisible = Selected is not null });
    }

    #endregion
}
