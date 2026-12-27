using System.Diagnostics;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>Sleep, restart and shutdown of the PC.</summary>
internal static class PowerActions
{
    /// <param name="window">Window of OrbisPro.</param>
    public static void Sleep(nint window)
    {
        if (Native.SetSuspendState(hibernate: false, force: false, disableWakeEvent: false))
            return;

        // Portable devices with "Modern Standby" do not know the old sleep mode. They sleep as soon as the display is off.
        const uint systemCommand = 0x0112;
        const int displayPower = 0xF170, off = 2;
        Native.PostMessage(window, systemCommand, displayPower, off);
    }

    // Programs with unsaved work can still stop Windows, because the "force" switch is not used.
    public static void Restart() => RunShutdown("/r", "/t", "0");

    public static void ShutDown() => RunShutdown("/s", "/t", "0");

    private static void RunShutdown(params string[] arguments)
    {
        var path = System.IO.Path.Combine(Environment.SystemDirectory, "shutdown.exe");
        using var process = Process.Start(new ProcessStartInfo(path, arguments) { UseShellExecute = false, CreateNoWindow = true });
    }
}
