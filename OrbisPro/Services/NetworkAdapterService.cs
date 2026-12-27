using System.Globalization;
using System.Management;
using System.Net.NetworkInformation;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>Turns the physical network adapters of the PC on or off. Needs administrator rights.</summary>
internal static class NetworkAdapterService
{
    private const string PhysicalAdapters = "SELECT * FROM Win32_NetworkAdapter WHERE PhysicalAdapter = TRUE";

    /// <summary>True when at least one physical adapter is enabled.</summary>
    public static bool IsEnabled()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(PhysicalAdapters);
            using var adapters = searcher.Get();
            return adapters.Cast<ManagementObject>().Any(IsEnabled);
        }
        catch (ManagementException e)
        {
            Log.Warn("Network adapters could not be read", e);
            return NetworkInterface.GetIsNetworkAvailable();
        }
    }

    /// <summary>The value "NetEnabled" is also false for an adapter without a connection, so the state of the device counts.</summary>
    private static bool IsEnabled(ManagementObject adapter)
    {
        const uint disabledDevice = 22;
        return Convert.ToUInt32(adapter["ConfigManagerErrorCode"], CultureInfo.InvariantCulture) != disabledDevice;
    }

    /// <summary>Returns true when at least one adapter changed.</summary>
    public static bool SetEnabled(bool enabled)
    {
        var changed = false;
        try
        {
            using var searcher = new ManagementObjectSearcher(PhysicalAdapters);
            using var adapters = searcher.Get();
            foreach (var adapter in adapters.Cast<ManagementObject>())
            {
                using (adapter)
                {
                    // Bluetooth reports itself as network adapter. Turning it off would disconnect gamepads.
                    var name = adapter["Name"] as string ?? string.Empty;
                    if (name.Contains("Bluetooth", StringComparison.OrdinalIgnoreCase) || IsEnabled(adapter) == enabled)
                        continue;

                    var result = Convert.ToUInt32(adapter.InvokeMethod(enabled ? "Enable" : "Disable", null), CultureInfo.InvariantCulture);
                    Log.Info($"{(enabled ? "Enable" : "Disable")} network adapter \"{name}\": result {result}");
                    changed |= result == 0;
                }
            }
        }
        catch (ManagementException e)
        {
            Log.Error("Network adapters could not be changed", e);
        }

        return changed;
    }
}
