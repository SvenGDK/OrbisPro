using System.Diagnostics;
using System.Globalization;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using OrbisPro.Core;
using OrbisPro.Localization;
using OrbisPro.Services;

namespace OrbisPro.Settings;

/// <summary>Test of the internet connection and details about the network adapters.</summary>
internal static class NetworkPages
{
    private const string TestPage = "http://www.msftconnecttest.com/connecttest.txt";
    private const string TestAnswer = "Microsoft Connect Test";
    private const string SpeedTest = "https://speed.cloudflare.com/__down?bytes=50000000";
    private static readonly TimeSpan SpeedTestTime = TimeSpan.FromSeconds(8);

    public static SettingsPage CreateStatus() =>
        new(() => Loc.T("Settings.NetworkStatus"), ReadStatus, Loc.T("Network.NoAdapter"));

    public static SettingsPage CreateTest()
    {
        var address = new InfoSetting(Loc.T("Network.Address"), Loc.T("Network.Testing"), icon: "Network.png");
        var internet = new InfoSetting(Loc.T("Network.Internet"), Loc.T("Network.Testing"), icon: "Network.png");
        var response = new InfoSetting(Loc.T("Network.ResponseTime"), Loc.T("Network.Testing"), icon: "Network.png");
        var speed = new InfoSetting(Loc.T("Network.Speed"), Loc.T("Network.Testing"), icon: "Network.png");
        _ = TestAsync(address, internet, response, speed);
        return new SettingsPage(() => Loc.T("Settings.NetworkTest"), () => [address, internet, response, speed]);
    }

    private static async Task TestAsync(InfoSetting address, InfoSetting internet, InfoSetting response, InfoSetting speed)
    {
        address.Show(await Task.Run(FindAddress) ?? Loc.T("Network.Failed"));

        try
        {
            var watch = Stopwatch.StartNew();
            var answer = await Http.Client.GetStringAsync(TestPage);
            var isOnline = answer.Contains(TestAnswer, StringComparison.Ordinal);
            internet.Show(Loc.T(isOnline ? "Network.Works" : "Network.Failed"));

            // The first request also contains the connection. The second one only measures the answer.
            watch.Restart();
            await Http.Client.GetStringAsync(TestPage);
            response.Show(isOnline ? Loc.Unit(watch.ElapsedMilliseconds.ToString(CultureInfo.CurrentCulture), "ms") : Loc.T("Network.Failed"));
            speed.Show(await MeasureSpeedAsync());
        }
        catch (Exception e) when (Http.IsNetworkError(e))
        {
            Log.Warn("The test of the internet connection failed", e);
            var failed = Loc.T("Network.Failed");
            foreach (var row in (InfoSetting[])[internet, response, speed])
            {
                if (row.Value == Loc.T("Network.Testing"))
                    row.Show(failed);
            }
        }
    }

    private static async Task<string> MeasureSpeedAsync()
    {
        using var time = new CancellationTokenSource(SpeedTestTime);
        long bytes = 0;
        var watch = new Stopwatch();
        try
        {
            using var response = await Http.Downloads.GetAsync(SpeedTest, System.Net.Http.HttpCompletionOption.ResponseHeadersRead, time.Token);
            response.EnsureSuccessStatusCode();
            await using var stream = await response.Content.ReadAsStreamAsync(time.Token);
            watch.Start();
            var buffer = new byte[128 * 1024];
            int read;
            while ((read = await stream.ReadAsync(buffer, time.Token)) > 0)
                bytes += read;
        }
        catch (OperationCanceledException)
        {
            // The time is over. The data so far is enough.
        }

        return bytes == 0 || watch.Elapsed.TotalSeconds <= 0
            ? Loc.T("Network.Failed")
            : SpeedText(bytes * 8 / watch.Elapsed.TotalSeconds, "N1");
    }

    private static string SpeedText(double bitsPerSecond, string format) =>
        Loc.Unit((bitsPerSecond / 1_000_000).ToString(format, CultureInfo.CurrentCulture), "Mbit");

    private static IEnumerable<NetworkInterface> ActiveAdapters() =>
        NetworkInterface.GetAllNetworkInterfaces().Where(adapter =>
            adapter.OperationalStatus == OperationalStatus.Up && adapter.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel));

    private static string? FindAddress() =>
        ActiveAdapters().Select(adapter => adapter.GetIPProperties()).Where(properties => properties.GatewayAddresses.Count > 0)
            .SelectMany(properties => properties.UnicastAddresses).FirstOrDefault(address => address.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString();

    private static IReadOnlyList<SettingItem> ReadStatus()
    {
        var rows = new List<SettingItem>();
        foreach (var adapter in ActiveAdapters())
        {
            var isWifi = adapter.NetworkInterfaceType == NetworkInterfaceType.Wireless80211;
            var properties = adapter.GetIPProperties();
            rows.Add(new InfoSetting(adapter.Name, adapter.Speed > 0 ? SpeedText(adapter.Speed, "N0") : string.Empty, adapter.Description, isWifi ? "Wifi/WiFiHigh.png" : "Network.png"));
            if (isWifi && WifiService.Connection is var (name, signal))
                rows.Add(new InfoSetting(Loc.T("Network.Wifi"), Loc.Join("  ", name, Loc.Percent(signal)), icon: "Wifi/WiFiHigh.png"));

            Add("Network.Address", properties.UnicastAddresses.Where(address => address.Address.AddressFamily == AddressFamily.InterNetwork).Select(address => address.Address.ToString()));
            Add("Network.AddressV6", properties.UnicastAddresses.Where(address => address.Address.AddressFamily == AddressFamily.InterNetworkV6 && !address.Address.IsIPv6LinkLocal).Take(1).Select(address => address.Address.ToString()));
            Add("Network.Gateway", properties.GatewayAddresses.Select(address => address.Address.ToString()).Where(address => !address.StartsWith("fe80", StringComparison.OrdinalIgnoreCase)));
            Add("Network.Dns", properties.DnsAddresses.Select(address => address.ToString()).Take(2));
            Add("Network.Mac", [string.Join(':', adapter.GetPhysicalAddress().GetAddressBytes().Select(value => value.ToString("X2", CultureInfo.InvariantCulture)))]);
        }

        return rows;

        void Add(string key, IEnumerable<string> values)
        {
            var text = Loc.List(values.Where(value => value.Length > 0));
            if (text.Length > 0)
                rows.Add(new InfoSetting(Loc.T(key), text, icon: "Network.png"));
        }
    }
}
