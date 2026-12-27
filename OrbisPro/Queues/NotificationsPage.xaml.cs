using System.Collections.Specialized;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using OrbisPro.Input;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Queues;

/// <summary>Notifications since the start of OrbisPro.</summary>
internal sealed partial class NotificationsPage : OrbisPage
{
    public NotificationsPage()
    {
        InitializeComponent();
        Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Triangle, "Notifications.Clear"));
    }

    public override void OnOpened()
    {
        Notices.ItemsSource = Shell.Toasts.History;
        Notices.Select(0);
        Shell.Toasts.History.CollectionChanged += OnHistoryChanged;
        ShowState();
    }

    protected override void OnClosed() => Shell.Toasts.History.CollectionChanged -= OnHistoryChanged;

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Notices.Navigate(button))
            return true;

        switch (button)
        {
            case PadButton.Triangle when !repeat:
                SoundService.Play(UiSound.Select);
                Shell.Toasts.History.Clear();
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    /// <summary>Also new notifications can arrive while the page is open.</summary>
    private void OnHistoryChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        ShowState();
        if (Notices.SelectedIndex < 0)
            Notices.Select(0);
    }

    private void ShowState()
    {
        var isEmpty = Shell.Toasts.History.Count == 0;
        EmptyText.Visibility = isEmpty ? Visibility.Visible : Visibility.Collapsed;
        UpdateHint(PadButton.Triangle, isEmpty ? null : "Notifications.Clear");
    }
}
