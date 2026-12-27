using System.Collections.ObjectModel;
using OrbisPro.Localization;
using OrbisPro.Queues;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Tasks;

/// <summary>All downloads, copies and installations since the start of OrbisPro. Newest first.</summary>
internal static class TaskCenter
{
    public static ObservableCollection<BackgroundTask> Tasks { get; } = [];

    public static bool HasRunning => Tasks.Any(task => task.IsRunning);

    /// <summary>Starts a task and tells the user when it is done. Must be called on the interface thread.</summary>
    public static async void Start(BackgroundTask task)
    {
        Tasks.Insert(0, task);
        await task.RunAsync();

        var shell = ShellWindow.Current;
        if (task.State == TaskState.Cancelled || shell.CurrentPage is TaskPage page && ReferenceEquals(page.Work, task))
            return;

        var text = task.State == TaskState.Completed ? Loc.T("Task.Completed") : Loc.F("Task.Failed", task.Status);
        shell.Toasts.Show(task.Title, text, task.Picture, task.State == TaskState.Completed ? UiSound.Trophy : UiSound.Notification);
    }

    /// <summary>Returns a running task, for example to show it instead of starting the same work twice.</summary>
    public static T? Find<T>(Func<T, bool> condition) where T : BackgroundTask =>
        Tasks.OfType<T>().FirstOrDefault(task => task.IsRunning && condition(task));

    /// <summary>Cancels everything and waits until the unfinished files are deleted.</summary>
    public static Task CancelAllAsync()
    {
        var running = Tasks.Where(task => task.IsRunning).ToArray();
        foreach (var task in running)
            task.Cancel();
        return Task.WhenAll(running.Select(task => task.Finished));
    }

    /// <summary>Removes a finished task from the list, or cancels a running one.</summary>
    public static void Remove(BackgroundTask task)
    {
        if (task.IsRunning)
            task.Cancel();
        Tasks.Remove(task);
    }
}
