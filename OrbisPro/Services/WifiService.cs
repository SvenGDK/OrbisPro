using System.ComponentModel;
using System.Text;
using System.Windows.Media;
using System.Xml.Linq;
using ManagedNativeWifi;
using OrbisPro.Core;

namespace OrbisPro.Services;

internal sealed record WifiNetwork(
    Guid InterfaceId, string Name, byte[] RawName, int Signal, bool Secured, string ProfileName, bool Connected,
    AuthenticationAlgorithm Authentication, CipherAlgorithm Cipher, BssType BssType);

internal enum WifiResult
{
    Success,
    Failed,
    NotSupported
}

/// <summary>
/// Wi-Fi functions. Every method is safe on PCs without a Wi-Fi adapter or with a stopped WLAN service:
/// those report "no Wi-Fi" instead of failing.
/// </summary>
internal static class WifiService
{
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(20);

    public static bool HasAdapter => Safe(() => NativeWifi.EnumerateInterfaces().Any(), false);

    public static bool IsRadioOn => Safe(() => NativeWifi.EnumerateInterfaceConnections().Any(item => item.IsRadioOn), false);

    /// <summary>Name and signal of the connected network, or null.</summary>
    public static (string Name, int Signal)? Connection => Safe<(string, int)?>(() =>
    {
        foreach (var item in NativeWifi.EnumerateInterfaceConnections().Where(item => item.IsConnected))
        {
            var (result, connection) = NativeWifi.GetCurrentConnection(item.Id);
            if (result == ActionResult.Success && connection is not null)
                return (NameOf(connection.Ssid), connection.SignalQuality);
        }

        return null;
    }, null);

    public static bool SetRadio(bool on) => Safe(() =>
    {
        var changed = false;
        foreach (var item in NativeWifi.EnumerateInterfaces().ToArray())
            changed |= on ? NativeWifi.TurnOnRadio(item.Id) : NativeWifi.TurnOffRadio(item.Id);
        return changed;
    }, false);

    /// <summary>
    /// Searches for networks. Each network is listed once, with the connected one first. Returns null when Windows does
    /// not allow it: since version 24H2, Windows 11 only shows networks to programs with access to the location.
    /// </summary>
    public static async Task<IReadOnlyList<WifiNetwork>?> ScanAsync()
    {
        try
        {
            await NativeWifi.ScanNetworksAsync(TimeSpan.FromSeconds(6));
            return await Task.Run(ReadNetworks);
        }
        catch (UnauthorizedAccessException e)
        {
            Log.Warn("Windows does not allow access to the Wi-Fi networks", e);
            return null;
        }
        catch (Exception e) when (IsWifiError(e))
        {
            Log.Warn("Wi-Fi scan failed", e);
            return [];
        }
    }

    /// <param name="password">Null for open networks and for networks Windows already knows.</param>
    public static async Task<WifiResult> ConnectAsync(WifiNetwork network, string? password)
    {
        try
        {
            var profile = network.ProfileName;
            var created = false;
            if (profile.Length == 0)
            {
                var xml = CreateProfile(network, password);
                if (xml is null)
                    return WifiResult.NotSupported;

                profile = network.Name;
                created = true;
                if (!NativeWifi.SetProfile(network.InterfaceId, ProfileType.AllUser, xml, null, true))
                    return WifiResult.Failed;
            }

            var connected = await NativeWifi.ConnectNetworkAsync(network.InterfaceId, profile, network.BssType, ConnectTimeout);

            // A wrong password must not stay behind as a saved network.
            if (!connected && created)
                NativeWifi.DeleteProfile(network.InterfaceId, profile);
            return connected ? WifiResult.Success : WifiResult.Failed;
        }
        catch (Exception e) when (IsWifiError(e))
        {
            Log.Warn($"Connecting to {network.Name} failed", e);
            return WifiResult.Failed;
        }
    }

    public static async Task<bool> DisconnectAsync(WifiNetwork network)
    {
        try
        {
            return await NativeWifi.DisconnectNetworkAsync(network.InterfaceId, TimeSpan.FromSeconds(10));
        }
        catch (Exception e) when (IsWifiError(e))
        {
            Log.Warn($"Disconnecting from {network.Name} failed", e);
            return false;
        }
    }

    /// <summary>Removes the saved password and settings of a network from Windows.</summary>
    public static bool Forget(WifiNetwork network) =>
        network.ProfileName.Length > 0 && Safe(() => NativeWifi.DeleteProfile(network.InterfaceId, network.ProfileName), false);

    public static ImageSource? SignalImage(int signal) => Images.Icon(signal switch
    {
        >= 80 => "Wifi/WiFiHigh.png",
        >= 40 => "Wifi/WiFiMid.png",
        >= 1 => "Wifi/WiFiLow.png",
        _ => "Wifi/WiFiOff.png"
    });

    /// <summary>Some routers use names in an old code page. The library has no text for them.</summary>
    private static string NameOf(NetworkIdentifier network) => network.ToString() ?? Encoding.Latin1.GetString(network.ToBytes());

    private static IReadOnlyList<WifiNetwork> ReadNetworks()
    {
        var connected = new Dictionary<Guid, string>();
        foreach (var item in NativeWifi.EnumerateInterfaceConnections().Where(item => item.IsConnected))
        {
            var (result, connection) = NativeWifi.GetCurrentConnection(item.Id);
            if (result == ActionResult.Success && connection is not null)
                connected[item.Id] = NameOf(connection.Ssid);
        }

        return
        [
            .. NativeWifi.EnumerateAvailableNetworks()
                .Select(item => new WifiNetwork(
                    item.InterfaceInfo.Id, NameOf(item.Ssid), item.Ssid.ToBytes(), item.SignalQuality, item.IsSecurityEnabled,
                    item.ProfileName ?? string.Empty,
                    connected.TryGetValue(item.InterfaceInfo.Id, out var name) && name == NameOf(item.Ssid),
                    item.AuthenticationAlgorithm, item.CipherAlgorithm, item.BssType))
                .Where(network => network.Name.Length > 0)
                .GroupBy(network => (network.InterfaceId, network.Name))
                .Select(group => group.OrderByDescending(network => network.Connected)
                    .ThenByDescending(network => network.ProfileName.Length > 0)
                    .ThenByDescending(network => network.Signal).First())
                .OrderByDescending(network => network.Connected)
                .ThenByDescending(network => network.Signal)
        ];
    }

    /// <summary>Returns null for networks that need more than a password, such as company networks.</summary>
    private static string? CreateProfile(WifiNetwork network, string? password)
    {
        var authentication = network.Authentication switch
        {
            AuthenticationAlgorithm.Open => "open",
            AuthenticationAlgorithm.Shared => "shared",
            AuthenticationAlgorithm.WPA_PSK => "WPAPSK",
            AuthenticationAlgorithm.RSNA_PSK => "WPA2PSK",
            AuthenticationAlgorithm.WPA3_SAE => "WPA3SAE",
            AuthenticationAlgorithm.OWE => "OWE",
            _ => null
        };
        var encryption = network.Cipher switch
        {
            CipherAlgorithm.None => "none",
            CipherAlgorithm.WEP or CipherAlgorithm.WEP_40 or CipherAlgorithm.WEP_104 => "WEP",
            CipherAlgorithm.TKIP => "TKIP",
            CipherAlgorithm.CCMP => "AES",
            CipherAlgorithm.GCMP or CipherAlgorithm.GCMP_256 => "GCMP256",
            _ => null
        };
        if (authentication is null || encryption is null)
            return null;

        XNamespace ns = "http://www.microsoft.com/networking/WLAN/profile/v1";
        var security = new XElement(ns + "security",
            new XElement(ns + "authEncryption",
                new XElement(ns + "authentication", authentication),
                new XElement(ns + "encryption", encryption),
                new XElement(ns + "useOneX", "false")));

        if (!string.IsNullOrEmpty(password))
        {
            security.Add(new XElement(ns + "sharedKey",
                new XElement(ns + "keyType", encryption == "WEP" ? "networkKey" : "passPhrase"),
                new XElement(ns + "protected", "false"),
                new XElement(ns + "keyMaterial", password)));
        }

        // The profile only exists in memory. Windows encrypts the password when it stores the profile.
        return "<?xml version=\"1.0\"?>" + new XElement(ns + "WLANProfile",
            new XElement(ns + "name", network.Name),
            new XElement(ns + "SSIDConfig",
                new XElement(ns + "SSID",
                    new XElement(ns + "hex", Convert.ToHexString(network.RawName)),
                    new XElement(ns + "name", network.Name))),
            new XElement(ns + "connectionType", "ESS"),
            new XElement(ns + "connectionMode", "auto"),
            new XElement(ns + "MSM", security)).ToString(SaveOptions.DisableFormatting);
    }

    private static T Safe<T>(Func<T> action, T fallback)
    {
        try
        {
            return action();
        }
        catch (Exception e) when (IsWifiError(e))
        {
            Log.Warn("Wi-Fi is not available", e);
            return fallback;
        }
    }

    private static bool IsWifiError(Exception e) =>
        e is Win32Exception or InvalidOperationException or ArgumentException or NotSupportedException
            or UnauthorizedAccessException or DllNotFoundException or EntryPointNotFoundException or TimeoutException;
}
