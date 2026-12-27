using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using LibVLCSharp.Shared;
using OrbisPro.Core;
using OrbisPro.Explorers;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Settings;
using OrbisPro.Shell;

namespace OrbisPro.Multimedia;

/// <summary>Plays videos and music with VLC.</summary>
internal sealed partial class MediaPlayerPage : OrbisPage
{
    private const int JumpSeconds = 10;
    private const int VolumeStep = 5;
    private const int MaximumVolume = 100;
    private const double ControlsHeight = 230;
    private static readonly TimeSpan ControlsTime = TimeSpan.FromSeconds(4);
    private static readonly float[] Speeds = [0.5f, 0.75f, 1f, 1.25f, 1.5f, 2f];

    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(250) };
    private readonly string[] _playlist;
    private readonly bool _isMusic;
    private int _index;
    private LibVLC? _library;
    private MediaPlayer? _player;
    private DateTime _hideControls;
    private int _volume = MaximumVolume;
    private volatile bool _hasPlayed;
    private Point _lastPointer;

    /// <param name="path">File to play. The other files of the same type in its folder follow.</param>
    public MediaPlayerPage(string path)
    {
        InitializeComponent();
        _isMusic = ExplorerEntry.IsAudio(path);
        _playlist = FindPlaylist(path, _isMusic);
        _index = Math.Max(0, Array.FindIndex(_playlist, file => file.Equals(path, StringComparison.OrdinalIgnoreCase)));
        _timer.Tick += (_, _) => UpdateControls();
        SizeChanged += (_, _) => PlaceControls();

        SetHints(new Hint(PadButton.Circle, "Hint.Close"), new Hint(PadButton.Left, "Player.Back"), new Hint(PadButton.Right, "Player.Forward"),
            new Hint(PadButton.Up, "Player.Volume"), new Hint(PadButton.Options, "Hint.Options"), new Hint(PadButton.Cross, "Player.Pause"));
        HintRow.Hints = Hints;
    }

    public override bool IsFullWindow => true;

    public override bool IsMirrored => false;

    #region Page

    public override async void OnOpened()
    {
        MusicPanel.Visibility = _isMusic ? Visibility.Visible : Visibility.Collapsed;
        Video.Visibility = _isMusic ? Visibility.Collapsed : Visibility.Visible;

        LibVLC library;
        try
        {
            // Loading the VLC plugins takes a moment at the first start.
            library = await Task.Run(() =>
            {
                LibVLCSharp.Shared.Core.Initialize();
                return new LibVLC(["--no-video-title-show", "--no-snapshot-preview", .. PlayerSettings.VlcOptions()]);
            });
        }
        catch (Exception e) when (e is VLCException or DllNotFoundException or BadImageFormatException)
        {
            Log.Error("VLC could not be started", e);
            if (IsClosed)
                return;
            HideVideo();
            await Shell.ShowMessageAsync(Loc.T("Player.Title"), Loc.T("Player.NotInstalled"));
            Shell.Close(this);
            return;
        }

        if (IsClosed)
        {
            library.Dispose();
            return;
        }

        _library = library;
        _player = new MediaPlayer(library) { EnableKeyInput = false, EnableMouseInput = false, Volume = _volume };
        if (!_isMusic)
            _player.Hwnd = Video.Handle;

        _player.TimeChanged += OnTimeChanged;
        _player.EndReached += OnEndReached;
        _player.EncounteredError += OnError;
        Native.SetThreadExecutionState(KeepDisplayOn);
        PlaceControls();
        _timer.Start();
        Play();
    }

    protected override void OnClosed()
    {
        _timer.Stop();
        Controls.IsOpen = false;
        Native.SetThreadExecutionState(Continuous);

        var (player, library) = (_player, _library);
        _player = null;
        _library = null;
        Release(player, library);
    }

    private async void Release(MediaPlayer? player, LibVLC? library)
    {
        // Stopping waits for the threads of VLC, so the interface must not do it.
        await Task.Run(() =>
        {
            if (player is not null)
            {
                player.TimeChanged -= OnTimeChanged;
                player.EndReached -= OnEndReached;
                player.EncounteredError -= OnError;
                player.Stop();
                player.Dispose();
            }

            library?.Dispose();
        });

        // VLC draws into this window until it has stopped. WPF only forgets it when it leaves the page first.
        ((Panel)Video.Parent).Children.Remove(Video);
        Video.Dispose();
    }

    // VLC raises these events on its own threads and must not be called from them.
    private void OnTimeChanged(object? sender, MediaPlayerTimeChangedEventArgs e) => _hasPlayed = true;

    // VLC does not report an error for files without any video or sound. They just end at once.
    private void OnEndReached(object? sender, EventArgs e) => Dispatcher.BeginInvoke(_hasPlayed ? PlayNext : ShowError);

    private void OnError(object? sender, EventArgs e) => Dispatcher.BeginInvoke(ShowError);

    private const uint Continuous = 0x80000000;
    private const uint KeepDisplayOn = Continuous | 0x1 | 0x2;

    private void Play()
    {
        if (_player is null || _library is null)
            return;

        var file = _playlist[_index];
        Heading.Text = SongTitle.Text = Path.GetFileNameWithoutExtension(file);
        SongDetail.Text = _playlist.Length > 1 ? $"{_index + 1} / {_playlist.Length}" : string.Empty;
        Cover.Source = Images.Icon("Music.png");

        _hasPlayed = false;
        using var media = new Media(_library, file, FromType.FromPath);
        _player.Play(media);
        if (_isMusic)
            ReadTags(file);
        ShowControls();
    }

    private async void ReadTags(string file)
    {
        if (_library is null)
            return;

        using var media = new Media(_library, file, FromType.FromPath);
        var status = await media.Parse(MediaParseOptions.ParseLocal, 5000);
        if (status != MediaParsedStatus.Done || _player is null || _playlist[_index] != file)
            return;

        if (media.Meta(MetadataType.Title) is { Length: > 0 } title)
            Heading.Text = SongTitle.Text = title;
        if (Loc.Join("  -  ", media.Meta(MetadataType.Artist)?.Trim() ?? string.Empty, media.Meta(MetadataType.Album)?.Trim() ?? string.Empty) is { Length: > 0 } details)
            SongDetail.Text = details;
        if (Uri.TryCreate(media.Meta(MetadataType.ArtworkURL), UriKind.Absolute, out var cover) && cover.IsFile && Images.FromFile(cover.LocalPath) is { } picture)
            Cover.Source = picture;
    }

    private void PlayNext()
    {
        if (_index < _playlist.Length - 1 && (_isMusic || PlayerSettings.PlayNext))
        {
            _index++;
            Play();
        }
        else if (_player is not null)
        {
            Shell.Close(this);
        }
    }

    private async void ShowError()
    {
        if (_player is null)
            return;

        HideVideo();
        await Shell.ShowMessageAsync(Loc.T("Player.Title"), Loc.F("Player.Failed", Path.GetFileName(_playlist[_index])));
        Shell.Close(this);
    }

    private static string[] FindPlaylist(string path, bool isMusic)
    {
        try
        {
            string[] files = [.. Directory.EnumerateFiles(Path.GetDirectoryName(path)!).Where(isMusic ? ExplorerEntry.IsAudio : ExplorerEntry.IsVideo).Order(ExplorerEntry.NameOrder)];
            return files.Length > 0 ? files : [path];
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return [path];
        }
    }

    #endregion

    #region Buttons

    public override bool OnButton(PadButton button, bool repeat)
    {
        switch (button)
        {
            case PadButton.Cross when !repeat:
                TogglePause();
                break;
            case PadButton.Left:
                Jump(-JumpSeconds);
                break;
            case PadButton.Right:
                Jump(JumpSeconds);
                break;
            case PadButton.Up or PadButton.ScrollUp:
                ChangeVolume(VolumeStep);
                break;
            case PadButton.Down or PadButton.ScrollDown:
                ChangeVolume(-VolumeStep);
                break;
            case PadButton.L1 when !repeat:
                Skip(-1);
                break;
            case PadButton.R1 when !repeat:
                Skip(1);
                break;
            case PadButton.Triangle when !repeat:
                _player?.SeekTo(TimeSpan.Zero);
                break;
            case PadButton.Options when !repeat:
                Run(ShowOptionsAsync);
                return true;
            case PadButton.Circle when !repeat:
                Shell.Close(this);
                return true;
            default:
                return false;
        }

        ShowControls();
        return true;
    }

    private void TogglePause()
    {
        if (_player is null)
            return;
        _player.SetPause(_player.IsPlaying);
    }

    private void Jump(int seconds)
    {
        if (_player is { IsSeekable: true } player)
            player.Time = Math.Clamp(player.Time + seconds * 1000L, 0, Math.Max(0, player.Length - 1000));
    }

    private void Skip(int step)
    {
        var index = _index + step;
        if (index < 0 || index >= _playlist.Length)
            return;
        _index = index;
        Play();
    }

    private void ChangeVolume(int step)
    {
        _volume = Math.Clamp(_volume + step, 0, MaximumVolume);
        if (_player is not null)
            _player.Volume = _volume;
    }

    private void OnClicked(object sender, MouseButtonEventArgs e)
    {
        TogglePause();
        ShowControls();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var position = e.GetPosition(this);
        if ((position - _lastPointer).Length < 3)
            return;
        _lastPointer = position;
        ShowControls();
    }

    private async Task ShowOptionsAsync()
    {
        if (_player is not { } player)
            return;

        var wasPlaying = player.IsPlaying;
        player.SetPause(true);
        HideVideo();

        var entries = new List<(string TextKey, Func<Task> Run)> { ("Player.AudioTrack", () => ChooseAudioAsync(player)), ("Player.Speed", () => ChooseSpeedAsync(player)) };
        if (!_isMusic)
        {
            entries.Insert(1, ("Player.Subtitles", () => ChooseSubtitlesAsync(player)));
            entries.Add(("Player.Aspect", () => ChooseAspectAsync(player)));
        }

        var choice = await Shell.ChooseAsync([.. entries.Select(entry => Loc.T(entry.TextKey))], 0, Heading.Text);
        if (choice >= 0)
            await entries[choice].Run();

        if (_player is null)
            return;
        if (!_isMusic)
            Video.Visibility = Visibility.Visible;
        if (wasPlaying)
            player.SetPause(false);
        ShowControls();
    }

    /// <summary>Menus and messages cannot appear above the video window.</summary>
    private void HideVideo()
    {
        Controls.IsOpen = false;
        if (!_isMusic)
            Video.Visibility = Visibility.Hidden;
    }

    private static async Task ChooseAudioAsync(MediaPlayer player)
    {
        var tracks = player.AudioTrackDescription;
        var choice = await Shell.ChooseAsync([.. tracks.Select(track => track.Name)], Array.FindIndex(tracks, track => track.Id == player.AudioTrack), Loc.T("Player.AudioTrack"));
        if (choice >= 0)
            player.SetAudioTrack(tracks[choice].Id);
    }

    private static async Task ChooseSubtitlesAsync(MediaPlayer player)
    {
        var tracks = player.SpuDescription;
        if (tracks.Length == 0)
        {
            await Shell.ShowMessageAsync(Loc.T("Player.Subtitles"), Loc.T("Player.NoSubtitles"));
            return;
        }

        var choice = await Shell.ChooseAsync([.. tracks.Select(track => track.Name)], Array.FindIndex(tracks, track => track.Id == player.Spu), Loc.T("Player.Subtitles"));
        if (choice >= 0)
            player.SetSpu(tracks[choice].Id);
    }

    private static async Task ChooseSpeedAsync(MediaPlayer player)
    {
        var choice = await Shell.ChooseAsync([.. Speeds.Select(speed => $"{speed:0.##}x")], Array.IndexOf(Speeds, player.Rate), Loc.T("Player.Speed"));
        if (choice >= 0)
            player.SetRate(Speeds[choice]);
    }

    private static async Task ChooseAspectAsync(MediaPlayer player)
    {
        string?[] values = [null, "16:9", "4:3", "21:9"];
        var choice = await Shell.ChooseAsync([.. values.Select(value => value ?? Loc.T("Choice.Auto"))], Array.IndexOf(values, player.AspectRatio), Loc.T("Player.Aspect"));
        if (choice >= 0)
            player.AspectRatio = values[choice];
    }

    #endregion

    #region Controls

    /// <summary>The controls are a window of their own and must not cover other pages and programs.</summary>
    private bool IsInFront => Shell.IsActive && !Shell.HasOverlay && ReferenceEquals(Shell.CurrentPage, this);

    private void PlaceControls()
    {
        var scale = ActualWidth / 1920;
        ControlsScale.Width = ActualWidth;
        ControlsScale.Height = ControlsHeight * scale;
        Controls.HorizontalOffset = 0;
        Controls.VerticalOffset = ActualHeight - ControlsScale.Height;
    }

    private void ShowControls()
    {
        _hideControls = DateTime.UtcNow + ControlsTime;
        UpdateControls();
        if (_player is not null && IsInFront)
            Controls.IsOpen = true;
    }

    private void UpdateControls()
    {
        if (_player is not { } player)
            return;

        var length = Math.Max(0, player.Length);
        var time = Math.Clamp(player.Time, 0, Math.Max(0, length));
        Elapsed.Text = Format.Duration(TimeSpan.FromMilliseconds(time));
        Total.Text = Format.Duration(TimeSpan.FromMilliseconds(length));
        Timeline.Value = length > 0 ? (double)time / length : 0;
        Info.Text = Loc.F("Player.VolumeValue", Loc.Percent(_volume));
        UpdateHint(PadButton.Cross, player.IsPlaying ? "Player.Pause" : "Player.Play");

        // Music keeps its controls, and so does a paused video.
        var keep = _isMusic || !player.IsPlaying;
        if (!IsInFront || !keep && DateTime.UtcNow > _hideControls)
            Controls.IsOpen = false;
        else if (keep)
            Controls.IsOpen = true;
    }

    #endregion
}
