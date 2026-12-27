using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;
using OrbisPro.Tasks;

namespace OrbisPro.Queues;

/// <summary>Progress of one task. It continues in the background when the page is closed.</summary>
internal sealed partial class TaskPage : OrbisPage
{
    private readonly Action? _finished;

    /// <param name="finished">Runs when the task ended while the page was open.</param>
    public TaskPage(BackgroundTask task, string titleKey, Action? finished = null)
    {
        InitializeComponent();
        Work = task;
        _finished = finished;
        Frame.Title = Loc.T(titleKey);
        Details.DataContext = task;
        SetHints(new Hint(PadButton.Circle, "Hint.Cancel"), new Hint(PadButton.Cross, "Task.Hide"));
    }

    public BackgroundTask Work { get; }

    public override async void OnOpened()
    {
        await Work.Finished;
        if (IsClosed)
            return;

        SetHints(new Hint(PadButton.Cross, "Hint.Close"));
        SoundService.Play(Work.State == TaskState.Completed ? UiSound.Trophy : UiSound.Message);
        _finished?.Invoke();
    }

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (repeat)
            return false;

        switch (button)
        {
            case PadButton.Cross:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            case PadButton.Circle when Work.IsRunning:
                Run(CancelAsync);
                return true;
            case PadButton.Circle:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private async Task CancelAsync()
    {
        if (await Shell.ConfirmAsync(Loc.T("Hint.Cancel"), Loc.F("Task.CancelText", Work.Title), "Hint.Cancel", "Task.Continue"))
            Work.Cancel();
    }
}
