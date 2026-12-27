using System.Runtime.InteropServices;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>Pairs gamepads directly through the Bluetooth driver.</summary>
internal static partial class BluetoothService
{
    private const int LegacyPin = 1, PinSize = 16;
    private const int NoProtectionNeeded = 0;

    private static readonly Guid InputService = new("00001124-0000-1000-8000-00805F9B34FB");

    /// <summary>
    /// Pairs a gamepad without the pairing service of Windows. This service refuses every new attempt when an earlier one
    /// got stuck. Waits until the gamepad has answered.
    /// </summary>
    private static unsafe bool PairGamepad(string address) => UseRadio(radio =>
    {
        // Removes what an unfinished attempt left behind.
        var value = ParseAddress(address);
        BluetoothRemoveDevice(&value);

        var device = new DeviceInfo { Size = Marshal.SizeOf<DeviceInfo>(), Address = value, Name = string.Empty };
        var error = BluetoothRegisterForAuthenticationEx(ref device, out var registration, &Answer, radio);
        if (error != 0)
        {
            Log.Warn($"The gamepad cannot be paired: error {error}");
            return false;
        }

        try
        {
            error = BluetoothAuthenticateDeviceEx(0, radio, ref device, 0, NoProtectionNeeded);
        }
        finally
        {
            BluetoothUnregisterAuthentication(registration);
        }

        // This also installs the driver of Windows for gamepads and connects them.
        if (error == 0)
            error = BluetoothSetServiceState(radio, ref device, InputService, ServiceEnable);
        Log.Info($"Direct pairing with the gamepad: {(error == 0 ? "done" : $"error {error}")}");
        return error == 0;
    });

    /// <summary>Called by Windows when the gamepad asks for the consent of the PC.</summary>
    [UnmanagedCallersOnly]
    private static unsafe int Answer(nint radio, byte* request)
    {
        const int address = 8, method = 560, number = 572;
        var response = new AuthenticationResponse { Address = *(ulong*)(request + address), Method = *(int*)(request + method) };
        if (response.Method == LegacyPin)
        {
            // Devices without a display use this PIN.
            var pin = "0000"u8;
            pin.CopyTo(new Span<byte>(response.Pin, PinSize));
            response.PinLength = (byte)pin.Length;
        }
        else
        {
            response.Number = *(uint*)(request + number);
        }

        return BluetoothSendAuthenticationResponseEx(radio, &response) == 0 ? 1 : 0;
    }

    [StructLayout(LayoutKind.Explicit, Size = 48)]
    private unsafe struct AuthenticationResponse
    {
        [FieldOffset(0)] public ulong Address;
        [FieldOffset(8)] public int Method;
        [FieldOffset(12)] public uint Number;
        [FieldOffset(12)] public fixed byte Pin[PinSize];
        [FieldOffset(28)] public byte PinLength;
        [FieldOffset(44)] public byte IsRefused;
    }

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode)]
    private static extern unsafe int BluetoothRegisterForAuthenticationEx(ref DeviceInfo device, out nint registration, delegate* unmanaged<nint, byte*, int> answer, nint parameter);

    [LibraryImport("bthprops.cpl")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool BluetoothUnregisterAuthentication(nint registration);

    [DllImport("bthprops.cpl", CharSet = CharSet.Unicode)]
    private static extern int BluetoothAuthenticateDeviceEx(nint window, nint radio, ref DeviceInfo device, nint secret, int requirement);

    [LibraryImport("bthprops.cpl")]
    private static unsafe partial int BluetoothSendAuthenticationResponseEx(nint radio, AuthenticationResponse* response);

    [LibraryImport("bthprops.cpl")]
    private static unsafe partial int BluetoothRemoveDevice(ulong* address);
}
