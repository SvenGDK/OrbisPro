using Microsoft.Win32;

namespace OrbisPro.Core;

/// <summary>Model name of the PC. Handhelds have their own button pictures.</summary>
internal static class DeviceModel
{
    public static string Name { get; } = ReadName();

    // "ROG Ally RC71L_RC71L", "ROG Ally X RC72LA_RC72LA", "ROG Xbox Ally RC73YA"
    public static bool IsRogAlly { get; } =
        Name.Contains("ROG", StringComparison.OrdinalIgnoreCase) && Name.Contains("Ally", StringComparison.OrdinalIgnoreCase);

    private static string ReadName()
    {
        using var key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\BIOS");
        return key?.GetValue("SystemProductName") as string ?? string.Empty;
    }
}
