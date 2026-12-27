using System.ComponentModel;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;
using OrbisPro.Updates;

namespace OrbisPro.SystemSetup;

/// <summary>Searches for a new version and installs it. Also the second step of the setup.</summary>
internal sealed partial class UpdatePage : OrbisPage
{
    private enum State
    {
        Checking,
        UpToDate,
        Available,
        Downloading,
        Installing,
        Failed
    }

    private readonly bool _isSetup;
    private CancellationTokenSource _stop = new();
    private State _state;
    private UpdateInfo? _update;

    public UpdatePage(bool isSetup)
    {
        InitializeComponent();
        _isSetup = isSetup;
    }

    public override void OnOpened() => Check();

    /// <summary>The next page of the setup was closed. An unfinished search starts again.</summary>
    public override void OnReturned()
    {
        if (_state != State.Checking)
            return;

        Renew();
        Check();
    }

    /// <summary>Ends what still runs, so that two searches or downloads never work at the same time.</summary>
    private void Renew()
    {
        _stop.Cancel();
        _stop = new CancellationTokenSource();
    }

    protected override void OnClosed() => _stop.Cancel();

    public override bool OnButton(PadButton button, bool repeat)
    {
        switch (button)
        {
            case PadButton.Up or PadButton.ScrollUp:
                Scroller.ScrollToVerticalOffset(Scroller.VerticalOffset - 80);
                return true;
            case PadButton.Down or PadButton.ScrollDown:
                Scroller.ScrollToVerticalOffset(Scroller.VerticalOffset + 80);
                return true;
            case PadButton.Cross when !repeat:
                Accept();
                return true;
            case PadButton.Options when !repeat && _isSetup && _state is State.Available:
                Continue();
                return true;
            case PadButton.Circle when !repeat && _state == State.Downloading:
                SoundService.Play(UiSound.Back);
                Renew();
                return true;
            case PadButton.Circle when !repeat && _state != State.Installing:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private void Accept()
    {
        switch (_state)
        {
            case State.Available:
                SoundService.Play(UiSound.Select);
                Install();
                break;
            case State.Checking or State.UpToDate or State.Failed when _isSetup:
                Continue();
                break;
            case State.UpToDate or State.Failed:
                SoundService.Play(UiSound.Select);
                Check();
                break;
        }
    }

    private void Continue()
    {
        SoundService.Play(UiSound.Select);
        Renew();
        Shell.Open(new DrivesPage());
    }

    private async void Check()
    {
        var stop = _stop.Token;
        Show(State.Checking, Loc.T("Update.Checking"));
        try
        {
            _update = await UpdateService.CheckAsync(stop);
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            return;
        }
        catch (Exception e) when (Http.IsNetworkError(e) || e is InvalidDataException)
        {
            if (stop.IsCancellationRequested)
                return;

            Log.Warn("The search for updates failed", e);
            Show(State.Failed, Loc.T("Update.Offline"));
            return;
        }

        if (_update is null)
        {
            Show(State.UpToDate, Loc.F("Update.UpToDate", UpdateService.CurrentVersion.ToString(3)));
            return;
        }

        Notes.Text = ToPlainText(_update.Changes);
        Show(State.Available, Loc.F("Update.Available", _update.Version.ToString()));
    }

    private async void Install()
    {
        if (_update is null || !await Shell.EndTasksAsync())
            return;

        if (UpdateService.IsUpdaterRunning)
        {
            Show(State.Failed, Loc.T("Update.UpdaterRunning"));
            return;
        }

        var stop = _stop.Token;
        var version = _update.Version.ToString();
        Show(State.Downloading, Loc.F("Update.Downloading", version));
        var progress = new Progress<double>(value => Progress.Value = value);
        try
        {
            var package = await UpdateService.PrepareAsync(_update, progress, runtime => Status.Text = Loc.F("Update.Runtime", runtime.ToString(2)), stop);
            stop.ThrowIfCancellationRequested();

            Show(State.Installing, Loc.F("Update.Downloading", version));
            await Task.Run(() => UpdateService.Install(package));
            ((App)Application.Current).Restart();
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            if (!IsClosed)
                Show(State.Available, Loc.F("Update.Available", _update.Version.ToString()));
        }
        catch (Exception e) when (Http.IsNetworkError(e) || e is InvalidDataException or UpdateNotReadyException or UpdateIncompleteException or UnauthorizedAccessException or Win32Exception or InvalidOperationException)
        {
            Log.Error("The update failed", e);
            Show(State.Failed, Loc.F("Update.Failed", e switch
            {
                UpdateNotReadyException => Loc.T("Update.NotReady"),
                UpdateIncompleteException => Loc.T("Update.Incomplete"),
                InvalidDataException => Loc.T("Update.Damaged"),
                Win32Exception error => Loc.F("Update.RuntimeFailed", error.NativeErrorCode),
                _ => Http.Describe(e)
            }));
        }
    }

    private void Show(State state, string text)
    {
        _state = state;
        Status.Text = text;
        Waiting.Visibility = state is State.Checking ? Visibility.Visible : Visibility.Collapsed;
        Scroller.Visibility = state is State.Available or State.Downloading or State.Installing ? Visibility.Visible : Visibility.Collapsed;
        Progress.Visibility = state is State.Downloading or State.Installing ? Visibility.Visible : Visibility.Hidden;

        Hint[] hints = (state, _isSetup) switch
        {
            (State.Downloading, _) => [new Hint(PadButton.Circle, "Hint.Cancel")],
            (State.Installing, _) => [],
            (State.Available, true) => [new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Options, "Hint.Skip"), new Hint(PadButton.Cross, "Update.Install")],
            (State.Available, false) => [new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, "Update.Install")],
            (State.Checking, true) => [new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, "Hint.Skip")],
            (State.Checking, false) => [new Hint(PadButton.Circle, "Hint.Back")],
            (_, true) => [new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, "Hint.Continue")],
            _ => [new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, "Update.CheckAgain")]
        };
        SetHints(hints);
    }

    /// <summary>Removes pictures, addresses and markup from the list of changes.</summary>
    private static string ToPlainText(string markdown)
    {
        var text = Link().Replace(Markup().Replace(markdown, string.Empty), "$1");
        return string.Join('\n', text.ReplaceLineEndings("\n").Split('\n').Select(line => line.TrimStart('#', ' ').TrimEnd())).Trim();
    }

    [GeneratedRegex(@"<[^>]+>|!\[[^\]]*\]\([^)]*\)|\*\*|`")]
    private static partial Regex Markup();

    [GeneratedRegex(@"\[([^\]]*)\]\([^)]*\)")]
    private static partial Regex Link();
}
