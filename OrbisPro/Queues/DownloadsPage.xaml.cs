using System.Collections.Specialized;
using System.Windows;
using OrbisPro.Controls;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;
using OrbisPro.Tasks;

namespace OrbisPro.Queues;

/// <summary>Downloads, copies and installations with their progress.</summary>
internal sealed partial class DownloadsPage : OrbisPage
{
    public DownloadsPage()
    {
        InitializeComponent();
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Triangle, "Downloads.Remove"), new Hint(PadButton.Cross, "Hint.Open"));
    }

    public override void OnOpened()
    {
        Tasks.ItemsSource = TaskCenter.Tasks;
        TaskCenter.Tasks.CollectionChanged += OnTasksChanged;
        ShowState();
        Tasks.Select(0);
    }

    protected override void OnClosed() => TaskCenter.Tasks.CollectionChanged -= OnTasksChanged;

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Tasks.Navigate(button))
            return true;

        switch (button)
        {
            case PadButton.Cross when !repeat:
                OpenSelected();
                return true;
            case PadButton.Triangle when !repeat:
                Run(RemoveAsync);
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private void OnClicked(OrbisList list) => OpenSelected();

    private void OpenSelected()
    {
        if (Tasks.SelectedItem is not BackgroundTask task)
            return;

        SoundService.Play(UiSound.Select);
        Shell.Open(new TaskPage(task, "Downloads.Title"));
    }

    private async Task RemoveAsync()
    {
        if (Tasks.SelectedItem is not BackgroundTask task)
            return;

        if (!task.IsRunning || await Shell.ConfirmAsync(Loc.T("Downloads.Remove"), Loc.F("Task.CancelText", task.Title), "Downloads.Remove", "Task.Continue"))
            TaskCenter.Remove(task);
    }

    private void OnTasksChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        ShowState();
        if (Tasks.SelectedIndex < 0)
            Tasks.Select(0);
    }

    private void ShowState()
    {
        EmptyText.Visibility = TaskCenter.Tasks.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        foreach (var hint in Hints.Where(hint => !hint.IsLeft))
            hint.IsVisible = TaskCenter.Tasks.Count > 0;
    }
}
