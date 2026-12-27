using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OrbisPro.Config;
using OrbisPro.Core;
using OrbisPro.Services;

namespace OrbisPro.Shell;

/// <summary>Background video or picture, and the backgrounds of games.</summary>
internal sealed partial class ShellWindow
{
    private const int CrossfadeTime = 500;
    private const int VideoRetriesPerGame = 2;
    private static readonly TimeSpan VideoRetryTime = TimeSpan.FromSeconds(2);

    private bool _videoFailed;
    private int _videoRetries;

    private int _gameBackgroundRequest;
    private string? _gameBackground;

    /// <summary>Shows the background of a game, or returns to the normal background when the path is null.</summary>
    public async void ShowGameBackground(string? path)
    {
        if (path == _gameBackground)
            return;

        _gameBackground = path;
        var request = ++_gameBackgroundRequest;
        var width = Native.GetSystemMetrics(0);
        var picture = path is null ? null : await Task.Run(() => Images.FromFile(path, Math.Min(width, 2560)));
        if (request != _gameBackgroundRequest)
            return;

        var old = GameBackgroundHost.Children.OfType<Image>().ToArray();
        if (picture is not null)
        {
            var image = new Image { Source = picture, Stretch = Stretch.UniformToFill, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            GameBackgroundHost.Children.Add(image);
            Anim.Fade(image, 1, CrossfadeTime, 0, RemoveOld);
        }
        else
        {
            foreach (var image in old)
                Anim.Fade(image, 0, CrossfadeTime, done: RemoveOld);
        }

        UpdateBackgroundPlayback();

        void RemoveOld()
        {
            foreach (var image in old)
                GameBackgroundHost.Children.Remove(image);
        }
    }

    private void LoadBackground()
    {
        _videoFailed = false;
        BackgroundVideo.Close();
        BackgroundVideo.Visibility = Visibility.Collapsed;
        BackgroundPicture.Source = null;

        var path = BackgroundCatalog.CurrentFile;
        PlainBackground.Visibility = BackgroundCatalog.IsBlack ? Visibility.Collapsed : Visibility.Visible;
        if (path is null)
            return;

        if (BackgroundCatalog.IsPicture(path))
        {
            BackgroundPicture.Source = Images.FromFile(path, Native.GetSystemMetrics(0));
            return;
        }

        BackgroundVideo.Source = new Uri(path);
        BackgroundVideo.Visibility = Visibility.Visible;
        BackgroundVideo.Play();
        UpdateBackgroundPlayback();
    }

    /// <summary>The video only runs while it can be seen.</summary>
    private void UpdateBackgroundPlayback()
    {
        if (BackgroundVideo.Visibility != Visibility.Visible)
            return;

        var hidden = WindowState == WindowState.Minimized || CurrentPage is { IsFullWindow: true };
        BackgroundVideo.IsMuted = !AppSettings.Current.BackgroundMusic;
        if (hidden || !AppSettings.Current.BackgroundAnimation)
            BackgroundVideo.Pause();
        else
            BackgroundVideo.Play();
    }

    private void OnVideoOpened(object sender, RoutedEventArgs e) => UpdateBackgroundPlayback();

    private void OnVideoEnded(object sender, RoutedEventArgs e)
    {
        BackgroundVideo.Position = TimeSpan.Zero;
        UpdateBackgroundPlayback();
    }

    /// <summary>
    /// Happens on Windows N editions without the Media Feature Pack, with damaged files and when a game changes the display mode.
    /// </summary>
    private void OnVideoFailed(object? sender, ExceptionRoutedEventArgs e)
    {
        Log.Warn($"Background video {Path.GetFileName(BackgroundVideo.Source?.LocalPath)} cannot be played", e.ErrorException);
        BackgroundVideo.Visibility = Visibility.Collapsed;
        _videoFailed = true;
        ReloadFailedVideo();
    }

    /// <summary>After a game the video is loaded again, because it works as soon as Windows is back in the usual display mode.</summary>
    private async void ReloadFailedVideo()
    {
        if (!_videoFailed || _videoRetries == 0 || WindowState == WindowState.Minimized)
            return;

        _videoRetries--;
        await Task.Delay(VideoRetryTime);
        if (_videoFailed)
            LoadBackground();
    }
}
