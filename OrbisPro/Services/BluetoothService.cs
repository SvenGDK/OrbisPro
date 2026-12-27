using System.Runtime.InteropServices;
using OrbisPro.Core;
using Windows.Devices.Bluetooth;
using Windows.Devices.Enumeration;
using Windows.Devices.Radios;

namespace OrbisPro.Services;

/// <summary>State of the Bluetooth adapter.</summary>
internal enum BluetoothState
{
    NoAdapter,
    Off,
    On
}

internal enum BluetoothPairing
{
    Paired,
    Failed,

    /// <summary>Windows still works on an older attempt with the same device.</summary>
    Busy
}

/// <summary>Turns Bluetooth on or off, pairs devices, and connects or disconnects them.</summary>
internal static partial class BluetoothService
{
    /// <summary>Classic Bluetooth and Bluetooth Low Energy. Newer Xbox controllers only use the second one.</summary>
    private const string AllDevices =
        "System.Devices.Aep.ProtocolId:=\"{e0cbf06c-cd8b-4647-bb8a-263b43f0f974}\" OR System.Devices.Aep.ProtocolId:=\"{bb7bb05e-5972-42b5-94fc-76eaa7084d49}\"";

    public const string ConnectedProperty = "System.Devices.Aep.IsConnected";
    public const string AddressProperty = "System.Devices.Aep.DeviceAddress";
    public const string MajorClassProperty = "System.Devices.Aep.Bluetooth.Cod.Major";
    public const string MinorClassProperty = "System.Devices.Aep.Bluetooth.Cod.Minor";
    public const string AppearanceProperty = "System.Devices.Aep.Bluetooth.Le.Appearance.Category";

    /// <summary>Gamepads need no input of the user, so they answer within a few seconds.</summary>
    private static readonly TimeSpan PairingTimeout = TimeSpan.FromSeconds(60), GamepadPairingTimeout = TimeSpan.FromSeconds(15);

    /// <summary>Services of headphones, speakers and headsets: A2DP, hands-free and headset.</summary>
    private static readonly Guid[] AudioServices =
        [new("0000110B-0000-1000-8000-00805F9B34FB"), new("0000111E-0000-1000-8000-00805F9B34FB"), new("00001108-0000-1000-8000-00805F9B34FB")];

    private static readonly string[] Properties =
        [ConnectedProperty, "System.Devices.Aep.IsPaired", AddressProperty, MajorClassProperty, MinorClassProperty, AppearanceProperty];

    public static async Task<BluetoothState> GetStateAsync()
    {
        try
        {
            if (await BluetoothAdapter.GetDefaultAsync() is not { } adapter || await adapter.GetRadioAsync() is not { } radio)
                return BluetoothState.NoAdapter;
            return radio.State == RadioState.On ? BluetoothState.On : BluetoothState.Off;
        }
        catch (Exception e) when (IsBluetoothError(e))
        {
            Log.Warn("Bluetooth is not available", e);
            return BluetoothState.NoAdapter;
        }
    }

    public static async Task<bool> SetRadioAsync(bool on)
    {
        try
        {
            return await BluetoothAdapter.GetDefaultAsync() is { } adapter && await adapter.GetRadioAsync() is { } radio
                   && await radio.SetStateAsync(on ? RadioState.On : RadioState.Off) == RadioAccessStatus.Allowed;
        }
        catch (Exception e) when (IsBluetoothError(e))
        {
            Log.Warn("The Bluetooth radio could not be switched", e);
            return false;
        }
    }

    /// <summary>Reports paired devices immediately and new ones as soon as they are found.</summary>
    public static DeviceWatcher CreateWatcher() =>
        DeviceInformation.CreateWatcher(AllDevices, Properties, DeviceInformationKind.AssociationEndpoint);

    /// <summary>No search may run at the same time, because it keeps the adapter busy.</summary>
    /// <param name="gamepadAddress">Address of a gamepad, or null for other devices.</param>
    /// <param name="requested">Answers the question of the device, for example for a PIN.</param>
    public static async Task<BluetoothPairing> PairAsync(
        DeviceInformation device, string? gamepadAddress,
        Windows.Foundation.TypedEventHandler<DeviceInformationCustomPairing, DevicePairingRequestedEventArgs> requested, CancellationToken stop)
    {
        var result = await PairAsync(device, gamepadAddress is null ? PairingTimeout : GamepadPairingTimeout, requested, stop);
        if (result == BluetoothPairing.Paired || gamepadAddress is null || stop.IsCancellationRequested)
            return result;

        return await Task.Run(() => PairGamepad(gamepadAddress)) ? BluetoothPairing.Paired : result;
    }

    private static async Task<BluetoothPairing> PairAsync(
        DeviceInformation device, TimeSpan timeout,
        Windows.Foundation.TypedEventHandler<DeviceInformationCustomPairing, DevicePairingRequestedEventArgs> requested, CancellationToken stop)
    {
        const DevicePairingKinds kinds = DevicePairingKinds.ConfirmOnly | DevicePairingKinds.DisplayPin | DevicePairingKinds.ProvidePin | DevicePairingKinds.ConfirmPinMatch;
        var pairing = device.Pairing.Custom;
        pairing.PairingRequested += requested;
        try
        {
            var operation = pairing.PairAsync(kinds, DevicePairingProtectionLevel.Default);
            var work = operation.AsTask();
            if (await Task.WhenAny(work, Task.Delay(timeout, stop)) != work)
            {
                // Windows would keep an unfinished attempt and refuse every new one.
                operation.Cancel();
                Log.Warn($"Pairing with {device.Name} was cancelled, because the device did not answer");
                return BluetoothPairing.Failed;
            }

            var status = (await work).Status;
            Log.Info($"Pairing with {device.Name}: {status}");
            return status switch
            {
                DevicePairingResultStatus.Paired or DevicePairingResultStatus.AlreadyPaired => BluetoothPairing.Paired,
                DevicePairingResultStatus.OperationAlreadyInProgress => BluetoothPairing.Busy,
                _ => BluetoothPairing.Failed
            };
        }
        catch (Exception e) when (IsBluetoothError(e))
        {
            Log.Warn($"Pairing with {device.Name} failed", e);
            return BluetoothPairing.Failed;
        }
        finally
        {
            pairing.PairingRequested -= requested;
        }
    }

    public static async Task<bool> UnpairAsync(DeviceInformation device)
    {
        try
        {
            var result = await device.Pairing.UnpairAsync();
            return result.Status is DeviceUnpairingResultStatus.Unpaired or DeviceUnpairingResultStatus.AlreadyUnpaired;
        }
        catch (Exception e) when (IsBluetoothError(e))
        {
            Log.Warn($"{device.Name} could not be removed", e);
            return false;
        }
    }

    /// <summary>
    /// Asks Windows to connect paired headphones or speakers again. Turning their services off and on starts a new connection.
    /// Gamepads, keyboards and mice connect on their own when a button is pressed. Their service must stay on, because Windows
    /// removes the pairing when it does not reach the device at this moment.
    /// </summary>
    /// <returns>False when the device has to start the connection itself.</returns>
    public static bool Connect(string address) => UseRadio(radio =>
    {
        var device = new DeviceInfo { Size = Marshal.SizeOf<DeviceInfo>(), Address = ParseAddress(address) };
        if (BluetoothGetDeviceInfo(radio, ref device) != 0)
            return false;

        uint count = 64;
        var services = new Guid[count];
        if (BluetoothEnumerateInstalledServices(radio, ref device, ref count, services) != 0)
            return false;

        // Windows only lists services that are on. Without any of them, an earlier attempt was interrupted after it had turned them off.
        var active = services.Take((int)count).Intersect(AudioServices).ToArray();
        var isAudio = (device.Class >> MajorClassShift & MajorClassMask) == AudioVideoClass;
        var connected = false;
        foreach (var service in active.Length > 0 || !isAudio ? active : AudioServices)
        {
            BluetoothSetServiceState(radio, ref device, service, ServiceDisable);
            connected |= TurnOn(radio, ref device, service);
        }

        return connected;
    });

    /// <summary>A service that stays off would be missing until the device is paired again.</summary>
    private static bool TurnOn(nint radio, ref DeviceInfo device, Guid service)
    {
        const int maximumAttempts = 3;
        for (var attempt = 1; attempt <= maximumAttempts; attempt++)
        {
            if (BluetoothSetServiceState(radio, ref device, service, ServiceEnable) == 0)
                return true;
            Thread.Sleep(400);
        }

        return false;
    }

    public static unsafe bool Disconnect(string address) => UseRadio(radio =>
    {
        var value = ParseAddress(address);
        using var handle = new Microsoft.Win32.SafeHandles.SafeFileHandle(radio, ownsHandle: false);
        return Native.DeviceIoControl(handle, DisconnectDevice, &value, sizeof(ulong), null, 0, out _, 0);
    });

    private static bool UseRadio(Func<nint, bool> action)
    {
        var parameters = new FindRadioParameters { Size = Marshal.SizeOf<FindRadioParameters>() };
        var search = BluetoothFindFirstRadio(ref parameters, out var radio);
        if (search == 0)
            return false;

        try
        {
            return action(radio);
        }
        finally
        {
            Native.CloseHandle(radio);
            BluetoothFindRadioClose(search);
        }
    }

    /// <summary>"aa:bb:cc:dd:ee:ff" as number.</summary>
    private static ulong ParseAddress(string address) =>
        Convert.ToUInt64(address.Replace(":", string.Empty, StringComparison.Ordinal), 16);

    private static bool IsBluetoothError(Exception e) =>
        e is COMException or InvalidOperationException or UnauthorizedAccessException or ArgumentException or System.IO.IOException or NotSupportedException or TypeLoadException;

    private const int MajorClassShift = 8, MajorClassMask = 0x1F, AudioVideoClass = 4;
    private const uint ServiceDisable = 0;
    private const uint ServiceEnable = 1;
    private const uint DisconnectDevice = 0x0041000C;

    [StructLayout(LayoutKind.Sequential)]
    private struct FindRadioParameters
    {
        public int Size;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SystemTime
    {
        public ushort Year, Month, DayOfWeek, Day, Hour, Minute, Second, Milliseconds;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DeviceInfo
    {
        public int Size;
        public ulong Address;
        public uint Class;
        public int Connected;
        public int Remembered;
        public int Authenticated;
        public SystemTime LastSeen;
        public SystemTime LastUsed;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 248)] public string Name;
    }

    [LibraryImport("bthprops.cpl")]
    private static partial nint BluetoothFindFirstRadio(ref FindRadioParameters parameters, out nint radio);

    [LibraryImport("bthprops.cpl")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool BluetoothFindRadioClose(nint search);

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode)]
    private static extern int BluetoothGetDeviceInfo(nint radio, ref DeviceInfo device);

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode)]
    private static extern int BluetoothEnumerateInstalledServices(nint radio, ref DeviceInfo device, ref uint count, [Out] Guid[] services);

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode)]
    private static extern int BluetoothSetServiceState(nint radio, ref DeviceInfo device, in Guid service, uint flags);
}
