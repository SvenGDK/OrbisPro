using System.IO;
using OrbisPro.Core;
using SDL;
using static SDL.SDL3;

namespace OrbisPro.Input;

/// <summary>
/// PS3 controllers with the driver of Windows. They wait for a start command that this driver does not pass on, so only
/// some models send data. All others need the driver DsHidMini.
/// </summary>
internal static class Ps3Controller
{
    private const ushort Sony = 0x054C, DualShock3 = 0x0268;

    /// <summary>Size of the data of a PS3 controller, including the number of the report.</summary>
    private const int ReportSize = 49;

    private static readonly TimeSpan ReadTime = TimeSpan.FromMilliseconds(500);

    /// <summary>The driver of Windows lists the buttons in another order than the driver of Sony, which SDL expects.</summary>
    private static ReadOnlySpan<byte> Buttons =>
        "*,PS3 Controller,type:ps3,face:sony,a:b14,b:b13,x:b15,y:b12,back:b0,start:b3,guide:b16,dpup:b4,dpright:b5,dpdown:b6,dpleft:b7,leftshoulder:b10,rightshoulder:b11,lefttrigger:b8,righttrigger:b9,leftstick:b1,rightstick:b2,leftx:a0,lefty:a1,rightx:a2,righty:a3,"u8;

    /// <summary>With the driver of Windows, all 19 buttons are separate. The other drivers combine the directional buttons.</summary>
    public static unsafe bool UsesWindowsDriver(SDL_JoystickID id)
    {
        if (SDL_GetJoystickVendorForID(id) != Sony || SDL_GetJoystickProductForID(id) != DualShock3)
            return false;

        var joystick = SDL_OpenJoystick(id);
        if (joystick == null)
            return false;

        const int separateButtons = 19;
        var result = SDL_GetNumJoystickButtons(joystick) == separateButtons && SDL_GetNumJoystickHats(joystick) == 0;
        SDL_CloseJoystick(joystick);
        return result;
    }

    public static void SetButtons(SDL_JoystickID id)
    {
        if (!SDL_SetGamepadMapping(id, Buttons))
            Log.Warn($"The buttons of the PS3 controller could not be set: {SDL_GetError()}");
    }

    /// <summary>Waits a moment for data of the controller.</summary>
    public static Task<bool> SendsDataAsync(SDL_JoystickID id)
    {
        var path = SDL_GetJoystickPathForID(id);
        return path is null ? Task.FromResult(false) : Task.Run(() => SendsDataAsync(path));
    }

    private static async Task<bool> SendsDataAsync(string path)
    {
        using var stop = new CancellationTokenSource(ReadTime);
        try
        {
            using var device = File.OpenHandle(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, FileOptions.Asynchronous);
            return await RandomAccess.ReadAsync(device, new byte[ReportSize], 0, stop.Token) > 0;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or OperationCanceledException or NotSupportedException)
        {
            if (e is not OperationCanceledException)
                Log.Warn("The PS3 controller could not be read", e);
            return false;
        }
    }
}
