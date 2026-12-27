using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using OrbisPro.Core;
using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>What is known about a game after its end.</summary>
/// <param name="Program">Path of the started program, for example of the emulator.</param>
/// <param name="ExitCode">Result of the program, or null when the user closed the game in OrbisPro.</param>
internal sealed record EndedGame(LibraryItem Item, string Program, TimeSpan Duration, int? ExitCode, bool IsClosedByUser);

/// <summary>
/// The game or application started by OrbisPro. Follows everything it starts itself, because many games are started
/// by a launcher that closes again.
/// </summary>
internal sealed class GameSession
{
    private static readonly TimeSpan CheckInterval = TimeSpan.FromSeconds(1);

    /// <summary>During this time a game can close and start again, for example through Steam.</summary>
    private static readonly TimeSpan StartPhase = TimeSpan.FromSeconds(90);
    private static readonly TimeSpan RestartTime = TimeSpan.FromSeconds(12);

    /// <summary>Games save their progress while they close.</summary>
    private static readonly TimeSpan CloseTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan KillTimeout = TimeSpan.FromSeconds(3);

    private readonly Lock _gate = new();
    private readonly HashSet<uint> _processes = [];
    private readonly HashSet<uint> _checked = [];
    private readonly Timer _timer;
    private string? _folder;
    private string _program = string.Empty;
    private bool _mayRestart;
    private bool _fillScreen;
    private DateTime _startTime;

    /// <summary>First window after an installation, which does not count as running time.</summary>
    private DateTime? _windowTime;
    private string? _installationFolder;
    private DateTime? _emptySince;

    /// <summary>The program that was started. Its exit code tells whether it stopped because of an error.</summary>
    private Process? _starter;
    private bool _isClosing;

    private GameSession() => _timer = new Timer(_ => Check());

    public static GameSession Current { get; } = new();

    /// <summary>Raised on the thread that started the game.</summary>
    public event Action? Started;

    /// <summary>Raised on a worker thread after the last process ended.</summary>
    public event Action<EndedGame>? Ended;

    /// <summary>The running game or application, or null.</summary>
    public LibraryItem? Item { get; private set; }

    public bool IsActive => Item is not null;

    /// <summary>Path of the started program, for example of the emulator, or null.</summary>
    public string? Program => IsActive ? _program : null;

    public bool IsSuspended { get; private set; }

    /// <summary>
    /// Starts a program and follows it. Programs in the folder of the plan belong to the game even when another program
    /// starts them.
    /// </summary>
    /// <exception cref="Win32Exception">Windows cannot start the program.</exception>
    public async Task StartAsync(LibraryItem item, LaunchPlan plan)
    {
        var startInfo = plan.StartInfo;
        await Task.Run(() =>
        {
            // Programs that run already never belong to the game.
            var before = ProcessTree.Snapshot();
            var process = Process.Start(startInfo);

            lock (_gate)
            {
                _starter = process;
                _isClosing = false;
                _processes.Clear();
                _checked.Clear();
                foreach (var running in before)
                    _checked.Add(running.Id);
                if (process is not null)
                {
                    _processes.Add((uint)process.Id);
                    _checked.Remove((uint)process.Id);
                }

                _folder = plan.Folder is not null && IsOwnFolder(plan.Folder) ? plan.Folder : null;
                _program = startInfo.FileName;
                _mayRestart = plan.MayRestart;
                _fillScreen = plan.FillScreen;
                _installationFolder = plan.InstallationFolder;
                _windowTime = null;
                _startTime = DateTime.UtcNow;
                _emptySince = null;
                IsSuspended = false;
                Item = item;
            }
        });

        Log.Info($"Started {startInfo.FileName} {string.Join(' ', startInfo.ArgumentList)}{startInfo.Arguments}");
        _timer.Change(CheckInterval, CheckInterval);
        Started?.Invoke();
    }

    /// <summary>True as soon as the game shows a window.</summary>
    public bool HasWindow
    {
        get
        {
            lock (_gate)
            {
                if (!IsActive)
                    return false;
                Update();
                return FindWindow() != 0;
            }
        }
    }

    /// <summary>True while no program of the game runs, for example until a store starts it again. This ends after a few seconds.</summary>
    public bool IsWaiting
    {
        get
        {
            lock (_gate)
                return IsActive && !IsSuspended && _emptySince is not null;
        }
    }

    /// <summary>True when the process belongs to the running game.</summary>
    public bool Owns(uint processId)
    {
        lock (_gate)
            return IsActive && _processes.Contains(processId);
    }

    /// <summary>Freezes the game. Stores and launchers continue, so downloads and chats are not interrupted.</summary>
    public void Suspend()
    {
        lock (_gate)
        {
            if (!IsActive || IsSuspended)
                return;

            // Without a program there is nothing to freeze, and the session would never end.
            Update();
            if (_processes.Count == 0)
                return;

            ProcessTree.Suspend(_processes.Where(CanSuspend).ToArray());
            IsSuspended = true;
        }
    }

    /// <summary>Continues the game and shows its window.</summary>
    public void Resume()
    {
        lock (_gate)
        {
            if (!IsActive)
                return;

            ContinueProcesses();
            if (FindWindow() is var window and not 0)
                WindowList.Show(window);
        }
    }

    /// <summary>Asks the game to close and ends it when it does not react.</summary>
    public async Task CloseAsync()
    {
        uint[] processes;
        lock (_gate)
        {
            if (!IsActive)
                return;
            _isClosing = true;
            ContinueProcesses();
            Update();
            processes = [.. _processes];
        }

        await Task.Run(() =>
        {
            processes = [.. processes.Where(CanSuspend)];
            var windows = WindowList.Read().Where(window => processes.Contains(window.ProcessId)).ToArray();
            foreach (var window in windows)
                WindowList.RequestClose(window);

            var end = DateTime.UtcNow + (windows.Length > 0 ? CloseTimeout : TimeSpan.Zero);
            foreach (var id in processes)
            {
                try
                {
                    // All children are in the list. Ending the whole tree could also end a store that the game has started.
                    using var process = Process.GetProcessById((int)id);
                    var rest = end - DateTime.UtcNow;
                    if (rest > TimeSpan.Zero && process.WaitForExit(rest))
                        continue;

                    // Its files are only free after the real end.
                    process.Kill();
                    process.WaitForExit(KillTimeout);
                }
                catch (Exception e) when (e is ArgumentException or InvalidOperationException or Win32Exception)
                {
                    // Closed in the meantime.
                }
            }
        });

        End();
    }

    /// <summary>
    /// A game that never showed a window was not installed completely, for example because the drive is full or the user
    /// closed it. Its files would count as installed at the next start.
    /// </summary>
    private static void RemoveInstallation(string? folder)
    {
        try
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, recursive: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"{folder} could not be deleted", e);
        }
    }

    /// <summary>A frozen game must not stay behind when OrbisPro closes.</summary>
    public void Release()
    {
        _timer.Change(Timeout.Infinite, Timeout.Infinite);
        lock (_gate)
            ContinueProcesses();
    }

    /// <summary>Main window of the game, or 0. Stretches it over the screen when the game cannot do this itself.</summary>
    private nint FindWindow()
    {
        var window = WindowList.FindFor(_processes);
        if (window == 0)
            return 0;

        _windowTime ??= DateTime.UtcNow;
        if (_fillScreen)
            WindowList.FillScreen(window);
        return window;
    }

    private void ContinueProcesses()
    {
        if (!IsSuspended)
            return;

        ProcessTree.Resume(_processes.Where(CanSuspend).ToArray());
        IsSuspended = false;
    }

    private void Check()
    {
        lock (_gate)
        {
            if (!IsActive || IsSuspended)
                return;

            Update();
            if (_processes.Count == 0)
                FollowRunningCopy();
            if (IsGameRunning())
            {
                _emptySince = null;
                if (_fillScreen || _windowTime is null)
                    FindWindow();
                return;
            }

            _emptySince ??= DateTime.UtcNow;
            var wait = _mayRestart && _folder is not null && _emptySince - _startTime < StartPhase ? RestartTime : TimeSpan.Zero;
            if (DateTime.UtcNow - _emptySince < wait)
                return;
        }

        End();
    }

    /// <summary>
    /// A store that the game had to start stays open after it. It only counts at the beginning, while it prepares the game.
    /// </summary>
    private bool IsGameRunning() =>
        _processes.Count > 0
        && (DateTime.UtcNow - _startTime < StartPhase
            || GameAssets.BelongsToStore(_program)
            || _processes.Any(id => ProcessTree.PathOf(id) is not { } path || !GameAssets.BelongsToStore(path)));

    /// <summary>
    /// Many applications only run once. A second start shows the window that is open already and ends at once,
    /// so the running copy is followed instead.
    /// </summary>
    private void FollowRunningCopy()
    {
        if (_folder is null || DateTime.UtcNow - _startTime > StartPhase)
            return;

        foreach (var window in WindowList.Read().Where(window => _program.Equals(window.Path, StringComparison.OrdinalIgnoreCase)))
            _processes.Add(window.ProcessId);
    }

    private void End()
    {
        EndedGame game;
        string? unfinished;
        lock (_gate)
        {
            if (!IsActive)
                return;

            _timer.Change(Timeout.Infinite, Timeout.Infinite);
            var end = _emptySince ?? DateTime.UtcNow;
            game = new EndedGame(Item!, _program, end - (_installationFolder is null ? _startTime : _windowTime ?? end), _isClosing ? null : ReadExitCode(), _isClosing);
            unfinished = _windowTime is null ? _installationFolder : null;
            Log.Info($"{game.Item.Name} ended{(game.ExitCode is null or 0 ? string.Empty : $" with 0x{game.ExitCode:X}")}");
            _starter?.Dispose();
            _starter = null;
            _processes.Clear();
            IsSuspended = false;
            Item = null;
        }

        RemoveInstallation(unfinished);
        Ended?.Invoke(game);
    }

    private int? ReadExitCode()
    {
        try
        {
            return _starter is { HasExited: true } ? _starter.ExitCode : null;
        }
        catch (Exception e) when (e is InvalidOperationException or Win32Exception)
        {
            // A program with other rights keeps it for itself.
            return null;
        }
    }

    /// <summary>Removes ended processes and adds new ones.</summary>
    private void Update()
    {
        // Children first: a launcher can end right after it started the game.
        var snapshot = ProcessTree.Snapshot();
        var candidates = snapshot.Where(process => !_checked.Contains(process.Id)).ToList();
        ProcessTree.AddChildren(_processes, candidates);
        if (_folder is not null)
            _processes.UnionWith(ProcessTree.RunningIn(_folder, candidates.Where(process => !_processes.Contains(process.Id))).ToArray());
        _processes.IntersectWith(snapshot.Select(process => process.Id));
    }

    private static bool CanSuspend(uint processId) =>
        ProcessTree.PathOf(processId) is { } path && !GameAssets.BelongsToStore(path);

    /// <summary>False for folders shared by many programs. Watching those would affect programs that are not part of the game.</summary>
    private static bool IsOwnFolder(string folder)
    {
        var path = Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder));
        if (Path.GetPathRoot(path) == path || Path.GetPathRoot(path) == path + Path.DirectorySeparatorChar)
            return false;

        var windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        if (path.StartsWith(windows, StringComparison.OrdinalIgnoreCase))
            return false;

        return !((Environment.SpecialFolder[])
            [
                Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.UserProfile,
                Environment.SpecialFolder.DesktopDirectory, Environment.SpecialFolder.CommonDesktopDirectory, Environment.SpecialFolder.MyDocuments,
                Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolder.ApplicationData, Environment.SpecialFolder.CommonApplicationData
            ])
            .Select(Environment.GetFolderPath)
            .Append(AppPaths.Root)
            .Any(shared => path.Equals(shared, StringComparison.OrdinalIgnoreCase));
    }
}
