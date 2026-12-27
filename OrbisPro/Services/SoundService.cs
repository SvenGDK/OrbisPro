using System.Reflection;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using OrbisPro.Config;
using OrbisPro.Core;

namespace OrbisPro.Services;

internal enum UiSound
{
    Start,
    Exit,
    Move,
    Select,
    Back,
    Options,
    CloseOptions,
    Message,
    Notification,
    Trophy
}

/// <summary>Plays the navigation sounds. Several sounds can overlap, and the audio device sleeps while nothing plays.</summary>
internal static class SoundService
{
    public const string Off = "Off";
    public static readonly string[] Packs = [Off, "PS2", "PS3", "PS4", "PS5"];

    private static readonly WaveFormat Mix = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);
    private static readonly TimeSpan IdleTime = TimeSpan.FromSeconds(8);
    private static readonly Lock Gate = new();
    private static readonly Dictionary<string, float[]> Loaded = [];
    private static readonly MixingSampleProvider Mixer = new(Mix) { ReadFully = true };
    private static readonly Timer IdleTimer = new(_ => StopWhenIdle());
    private static WasapiPlayer? _player;
    private static DateTime _retryAfter;

    public static void Play(UiSound sound)
    {
        var name = FileName(AppSettings.Current.NavigationSounds, sound);
        if (name is null)
            return;

        // Opening the audio device can take a moment, so the interface never waits for it.
        ThreadPool.QueueUserWorkItem(static file => PlayFile((string)file!), name);
    }

    /// <summary>Releases the audio device, for example before a game starts.</summary>
    public static void Release()
    {
        lock (Gate)
        {
            Mixer.RemoveAllMixerInputs();
            _player?.Dispose();
            _player = null;
        }
    }

    private static string? FileName(string pack, UiSound sound) => pack switch
    {
        "PS2" => sound switch
        {
            UiSound.Move => "ps2_move",
            UiSound.Back or UiSound.CloseOptions or UiSound.Exit => "ps2_back",
            UiSound.Options => "ps2_listmove",
            _ => "ps2_select"
        },
        "PS3" => sound switch
        {
            UiSound.Start => "ps3_start",
            UiSound.Message or UiSound.Notification => "ps3_message",
            UiSound.Move or UiSound.Select => "ps3_tick",
            UiSound.Options => "ps3_options",
            UiSound.Trophy => "ps4_trophy",
            _ => "ps3_back"
        },
        "PS4" => sound switch
        {
            UiSound.Start => "ps4_start",
            UiSound.Exit => "ps4_logout",
            UiSound.Move => "ps4_move",
            UiSound.Select => "ps4_select",
            UiSound.Back => "ps4_back",
            UiSound.Options => "ps4_options",
            UiSound.CloseOptions => "ps4_back2",
            UiSound.Message => "ps4_message",
            UiSound.Notification => "ps4_notification",
            _ => "ps4_trophy"
        },
        "PS5" => sound switch
        {
            UiSound.Start => "ps5_start",
            UiSound.Move => "ps5_uimove",
            UiSound.Select or UiSound.Options => "ps5_uiselect",
            UiSound.Message or UiSound.Notification => "ps5_notification",
            UiSound.Trophy => "ps5_trophy",
            _ => "ps5_uiback"
        },
        _ => null
    };

    private static void PlayFile(string name)
    {
        lock (Gate)
        {
            if (DateTime.UtcNow < _retryAfter)
                return;

            try
            {
                if (!Loaded.TryGetValue(name, out var samples))
                    Loaded[name] = samples = Load(name);

                if (_player is null)
                {
                    using var devices = new MMDeviceEnumerator();
                    if (!devices.HasDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia))
                    {
                        _retryAfter = DateTime.UtcNow.AddSeconds(10);
                        return;
                    }

                    _player = new WasapiPlayerBuilder().WithDefaultDeviceStreamRouting().WithSharedMode().WithLatency(60).BuildAsync().GetAwaiter().GetResult();
                    _player.Init(Mixer.ToWaveProvider());
                }

                Mixer.AddMixerInput(new CachedSound(samples));
                if (_player.PlaybackState != PlaybackState.Playing)
                    _player.Play();
                IdleTimer.Change(IdleTime, Timeout.InfiniteTimeSpan);
            }
            catch (Exception e)
            {
                // Audio drivers fail in many ways. The interface keeps working without sound.
                Log.Warn("Navigation sound could not be played", e);
                _player?.Dispose();
                _player = null;
                _retryAfter = DateTime.UtcNow.AddSeconds(10);
            }
        }
    }

    private static void StopWhenIdle()
    {
        lock (Gate)
        {
            if (Mixer.MixerInputs.Any())
            {
                IdleTimer.Change(IdleTime, Timeout.InfiniteTimeSpan);
                return;
            }

            _player?.Dispose();
            _player = null;
        }
    }

    private static float[] Load(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"Sounds.{name}.wav")
                           ?? throw new InvalidOperationException($"Sound {name} is missing.");
        using var reader = new WaveFileReader(stream);

        var source = reader.ToSampleProvider();
        if (source.WaveFormat.SampleRate != Mix.SampleRate)
            source = new WdlResamplingSampleProvider(source, Mix.SampleRate);
        if (source.WaveFormat.Channels == 1)
            source = new MonoToStereoSampleProvider(source);

        var samples = new List<float>(Mix.SampleRate);
        var buffer = new float[Mix.SampleRate];
        int read;
        while ((read = source.Read(buffer)) > 0)
            samples.AddRange(buffer.AsSpan(0, read));
        return [.. samples];
    }

    private sealed class CachedSound(float[] samples) : ISampleProvider
    {
        private int _position;

        public WaveFormat WaveFormat => Mix;

        public int Read(Span<float> buffer)
        {
            var count = Math.Min(buffer.Length, samples.Length - _position);
            samples.AsSpan(_position, count).CopyTo(buffer);
            _position += count;
            return count;
        }
    }
}
