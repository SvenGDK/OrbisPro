using System.IO;
using System.Windows.Media;
using OrbisPro.Core;
using OrbisPro.Localization;
using OrbisPro.Services;

namespace OrbisPro.Tasks;

internal enum TaskState
{
    Running,
    Completed,
    Cancelled,
    Failed
}

/// <summary>Work that continues while the user does something else: downloads, copies and installations.</summary>
internal abstract class BackgroundTask : ObservableObject
{
    private static readonly TimeSpan ReportInterval = TimeSpan.FromMilliseconds(200);

    private readonly CancellationTokenSource _stop = new();
    private readonly TaskCompletionSource _finished = new();
    private DateTime _started;
    private DateTime _lastReport;
    private long _firstBytes = -1;

    protected BackgroundTask(string title, ImageSource? picture)
    {
        Title = title;
        Picture = picture;
        Status = Loc.T("Task.Preparing");
    }

    public string Title { get; protected set => Set(ref field, value); }

    public ImageSource? Picture { get; protected set => Set(ref field, value); }

    /// <summary>What the task does, for example the source and the target of a copy.</summary>
    public string Detail { get; protected set => Set(ref field, value); } = string.Empty;

    /// <summary>Current progress as text, or the reason of a failure.</summary>
    public string Status { get; protected set => Set(ref field, value); }

    /// <summary>Progress from 0 to 1.</summary>
    public double Progress { get; private set => Set(ref field, value); }

    public TaskState State
    {
        get;
        private set
        {
            if (Set(ref field, value))
                Raise(nameof(IsRunning));
        }
    } = TaskState.Running;

    public bool IsRunning => State == TaskState.Running;

    /// <summary>Ends together with the task and never fails. <see cref="State"/> tells the result.</summary>
    public Task Finished => _finished.Task;

    public void Cancel() => _stop.Cancel();

    /// <summary>Runs the task on a worker thread.</summary>
    public async Task RunAsync()
    {
        try
        {
            await Task.Run(() => WorkAsync(_stop.Token));
            Progress = 1;
            Status = Loc.T("Task.Completed");
            State = TaskState.Completed;
        }
        catch (OperationCanceledException) when (_stop.IsCancellationRequested)
        {
            Status = Loc.T("Task.Cancelled");
            State = TaskState.Cancelled;
        }
        catch (Exception e)
        {
            // Every reason is shown to the user: full drives, missing rights, lost connections, damaged packages.
            Log.Error($"{GetType().Name} \"{Title}\" failed", e);
            Status = Http.Describe(e);
            State = TaskState.Failed;
        }

        _finished.SetResult();
    }

    protected abstract Task WorkAsync(CancellationToken stop);

    /// <summary>Updates progress and status a few times per second.</summary>
    /// <param name="total">Expected number of bytes, or 0 when it is unknown.</param>
    protected void Report(long bytes, long total)
    {
        // Earlier work and waiting do not count for the speed, for example the first part of a continued download.
        var now = DateTime.UtcNow;
        if (_firstBytes < 0)
        {
            _firstBytes = bytes;
            _started = now;
        }

        if (now - _lastReport < ReportInterval && bytes != total)
            return;

        _lastReport = now;
        Progress = total > 0 ? Math.Clamp((double)bytes / total, 0, 1) : 0;

        var seconds = (now - _started).TotalSeconds;
        var speed = seconds > 0.5 ? (bytes - _firstBytes) / seconds : 0;
        Status = Loc.Join("  ",
            total > 0 ? Loc.F("Task.Progress", Format.Size(bytes), Format.Size(total)) : Format.Size(bytes),
            speed > 0 ? Loc.F("Unit.PerSecond", Format.Size((long)speed)) : string.Empty,
            speed > 0 && total > bytes ? Loc.F("Task.Remaining", Format.Duration(TimeSpan.FromSeconds(Math.Min((total - bytes) / speed, 359999)))) : string.Empty);
    }

    /// <summary>Begins another part of the work. The speed is calculated again.</summary>
    protected void StartPart(string detail)
    {
        Detail = detail;
        Progress = 0;
        _firstBytes = -1;
        _lastReport = default;
    }

    /// <summary>Removes unfinished files after an error. The original error is more important than a failure here.</summary>
    protected static void DeleteQuietly(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
            else if (Directory.Exists(path))
                Directory.Delete(path, recursive: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"{path} could not be deleted", e);
        }
    }
}
