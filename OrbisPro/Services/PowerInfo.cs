using System.Windows.Media;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>Battery of the PC.</summary>
internal readonly record struct PowerInfo(int Percent, bool Charging)
{
    private const byte NoBattery = 128;
    private const byte Unknown = 255;
    private const byte ChargingFlag = 8;

    /// <summary>Returns null on PCs without a battery.</summary>
    public static PowerInfo? Read()
    {
        if (!Native.GetSystemPowerStatus(out var status)
            || status.BatteryFlag == Unknown
            || (status.BatteryFlag & NoBattery) != 0
            || status.BatteryLifePercent > 100)
            return null;

        return new PowerInfo(status.BatteryLifePercent, (status.BatteryFlag & ChargingFlag) != 0 || status.AcLineStatus == 1);
    }

    public ImageSource? Image => Images.Icon(Percent switch
    {
        >= 95 when Charging => "Battery/BatteryFullCharging.png",
        >= 95 => "Battery/BatteryFull.png",
        >= 70 => "Battery/Battery80.png",
        >= 50 => "Battery/Battery60.png",
        >= 30 => "Battery/Battery40.png",
        >= 12 => "Battery/Battery20.png",
        _ => "Battery/BatteryCritical.png"
    });
}
