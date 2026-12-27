using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OrbisPro.Config;
using OrbisPro.Core;
using OrbisPro.Services;

namespace OrbisPro.Shell;

internal sealed record Notice(DateTime Time, string Title, string Text, ImageSource? Icon);

/// <summary>Shows notifications one after another and remembers them for the notifications page.</summary>
internal sealed class ToastQueue(Canvas host)
{
    private const int HistorySize = 50;
    private const double Top = 130;
    private const double HiddenLeft = -600;
    private const int SlideTime = 320;

    private readonly Queue<(Notice Notice, UiSound Sound)> _waiting = new();
    private bool _isShowing;

    /// <summary>Newest notifications first.</summary>
    public ObservableCollection<Notice> History { get; } = [];

    /// <summary>Shows a notification. Can be called from every thread.</summary>
    public void Show(string title, string text, ImageSource? icon, UiSound sound = UiSound.Notification)
    {
        if (!host.Dispatcher.CheckAccess())
        {
            host.Dispatcher.BeginInvoke(() => Show(title, text, icon, sound));
            return;
        }

        var notice = new Notice(DateTime.Now, title, text, icon);
        History.Insert(0, notice);
        while (History.Count > HistorySize)
            History.RemoveAt(History.Count - 1);

        // Nobody sees it while a game runs, and the sound would only disturb.
        if (AppSettings.Current.DisableNotifications || ShellWindow.Current.WindowState == WindowState.Minimized)
            return;

        _waiting.Enqueue((notice, sound));
        if (!_isShowing)
            ShowWaiting();
    }

    private async void ShowWaiting()
    {
        _isShowing = true;
        while (_waiting.TryDequeue(out var next))
        {
            var toast = new Toast(next.Notice);
            Canvas.SetTop(toast, Top);
            host.Children.Add(toast);
            SoundService.Play(next.Sound);

            Anim.MoveLeft(toast, 0, SlideTime, HiddenLeft);
            await Task.Delay(TimeSpan.FromSeconds(AppSettings.Current.NotificationSeconds) + TimeSpan.FromMilliseconds(SlideTime));
            Anim.MoveLeft(toast, HiddenLeft, SlideTime);
            await Task.Delay(SlideTime);
            host.Children.Remove(toast);
        }

        _isShowing = false;
    }
}
