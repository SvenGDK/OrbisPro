using System.Runtime.InteropServices;

namespace OrbisPro.Services;

/// <param name="Root">Root folder, for example "E:\".</param>
/// <param name="IsDisc">A disc was inserted or ejected. Otherwise a whole drive was plugged in or removed.</param>
internal readonly record struct DriveChange(string Root, bool Arrived, bool IsDisc);

/// <summary>Reports new and removed drives from the WM_DEVICECHANGE messages Windows sends to every window.</summary>
internal static class DriveWatcher
{
    private const int DeviceArrived = 0x8000;
    private const int DeviceRemoved = 0x8004;
    private const int VolumeType = 2;
    private const ushort MediaFlag = 1;

    public static event Action<DriveChange>? Changed;

    public static void HandleMessage(nint wParam, nint lParam)
    {
        if (wParam is not (DeviceArrived or DeviceRemoved) || lParam == 0)
            return;

        var volume = Marshal.PtrToStructure<BroadcastVolume>(lParam);
        if (volume.DeviceType != VolumeType)
            return;

        for (var i = 0; i < 26; i++)
        {
            if ((volume.UnitMask & (1u << i)) != 0)
                Changed?.Invoke(new DriveChange($"{(char)('A' + i)}:\\", wParam == DeviceArrived, (volume.Flags & MediaFlag) != 0));
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BroadcastVolume
    {
        public int Size;
        public int DeviceType;
        public int Reserved;
        public uint UnitMask;
        public ushort Flags;
    }
}
