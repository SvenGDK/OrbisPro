using NAudio.CoreAudioApi;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>Volume of the Windows playback device.</summary>
internal static class SystemVolume
{
    /// <summary>Volume from 0 to 100, or null when no playback device exists.</summary>
    public static int? Level
    {
        get => Use(volume => (int)Math.Round(volume.MasterVolumeLevelScalar * 100));
        set
        {
            if (value is { } level)
                Use(volume => volume.MasterVolumeLevelScalar = Math.Clamp(level, 0, 100) / 100f);
        }
    }

    public static bool Muted
    {
        get => Use(volume => volume.Mute) ?? false;
        set => Use(volume => volume.Mute = value);
    }

    private static T? Use<T>(Func<AudioEndpointVolume, T> action) where T : struct
    {
        try
        {
            using var devices = new MMDeviceEnumerator();
            if (!devices.TryGetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia, out var device))
                return null;

            using (device)
                return action(device.AudioEndpointVolume);
        }
        catch (Exception e)
        {
            Log.Warn("The system volume is not available", e);
            return null;
        }
    }
}
