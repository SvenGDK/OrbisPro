using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media;
using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Dialogs;
using OrbisPro.Emulators;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Multimedia;
using OrbisPro.Queues;
using OrbisPro.Services;
using OrbisPro.Shell;
using OrbisPro.Tasks;

namespace OrbisPro.Explorers;

/// <summary>What the page is used for.</summary>
internal enum ExplorerMode
{
    Browse,
    PickFolder,
    PickFile
}

/// <summary>Browses the drives of the PC, opens files, and copies, moves or deletes them.</summary>
internal sealed partial class FileExplorerPage : OrbisPage
{
    private readonly ExplorerMode _mode;
    private readonly Action<string>? _picked;
    private readonly Func<string, bool> _filter;
    private string? _folder;
    private int _request;
    private ExplorerEntry? _observed;

    /// <param name="start">Folder that is open at the beginning.</param>
    public FileExplorerPage(string? start = null)
    {
        InitializeComponent();
        _filter = _ => true;
        _folder = start;
        UpdateHints();
    }

    /// <summary>Lets the user select a folder or a file.</summary>
    /// <param name="filter">Files that can be selected.</param>
    public FileExplorerPage(ExplorerMode mode, string title, Action<string> picked, string? start = null, Func<string, bool>? filter = null) : this(start)
    {
        _mode = mode;
        _picked = picked;
        _filter = filter ?? (mode == ExplorerMode.PickFolder ? static _ => false : static _ => true);
        Frame.Title = title;
        UpdateHints();
    }

    /// <summary>Entries waiting to be pasted. They stay when the page is closed and opened again.</summary>
    private static IReadOnlyList<string> Clipboard { get; set; } = [];

    private static bool ClipboardIsMove { get; set; }

    private sealed record Device(string Root, string Name, ImageSource? Picture);

    private ExplorerEntry? Selected => Files.IsActive ? Files.SelectedItem as ExplorerEntry : null;

    #region Page

    public override async void OnOpened()
    {
        await LoadDevicesAsync();
        if (_folder is not null && Directory.Exists(_folder))
        {
            Activate(Files);
            Open(_folder);
        }
        else
        {
            _folder = null;
            Activate(Devices);
            ShowDevice();
        }
    }

    /// <summary>A drive was plugged in or removed.</summary>
    public async void RefreshDevices()
    {
        await LoadDevicesAsync();
        if (_folder is not null && !Directory.Exists(_folder))
        {
            _folder = null;
            Activate(Devices);
            ShowDevice();
        }
        else if (_folder is not null && Files.ItemsSource is null)
        {
            // The drive was empty before.
            Open(_folder);
        }
    }

    private async Task LoadDevicesAsync()
    {
        var selected = (Devices.SelectedItem as Device)?.Root;
        var devices = await Task.Run(ReadDevices);
        Devices.ItemsSource = devices;
        Devices.Select(Math.Max(0, devices.FindIndex(device => device.Root == selected || selected is null && _folder?.StartsWith(device.Root, StringComparison.OrdinalIgnoreCase) == true)));
    }

    private static List<Device> ReadDevices()
    {
        var result = new List<Device>();
        foreach (var drive in DriveInfo.GetDrives())
        {
            try
            {
                var letter = drive.Name.TrimEnd('\\');
                var label = drive.IsReady ? drive.VolumeLabel : string.Empty;
                result.Add(new Device(drive.Name, label.Length > 0 ? $"{letter} {label}" : letter, Images.Icon(drive.DriveType switch
                {
                    DriveType.CDRom => "CDDrive.png",
                    DriveType.Removable => "USBDevice.png",
                    DriveType.Network => "Network.png",
                    _ => "Storage.png"
                })));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Log.Warn($"Drive {drive.Name} could not be read", e);
            }
        }

        result.Add(new Device(AppPaths.Root, "OrbisPro", Images.Icon("InternalStorage.png")));
        return result;
    }

    #endregion

    #region Buttons

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Devices.IsActive ? NavigateDevices(button) : Files.Navigate(button))
        {
            UpdateHints();
            return true;
        }

        switch (button)
        {
            case PadButton.Right when Devices.IsActive && Files.Items.Count > 0:
                SoundService.Play(UiSound.Move);
                Activate(Files);
                return true;
            case PadButton.Left when Files.IsActive:
                SoundService.Play(UiSound.Move);
                Activate(Devices);
                return true;
            case PadButton.Cross when !repeat:
                Accept();
                return true;
            case PadButton.Circle when !repeat:
                GoBack();
                return true;
            case PadButton.Triangle when !repeat && _mode == ExplorerMode.Browse:
                Run(CopyOrPasteAsync);
                return true;
            case PadButton.Options when !repeat:
                if (_mode == ExplorerMode.PickFolder)
                    Pick(_folder);
                else if (_mode == ExplorerMode.Browse)
                    Run(ShowOptionsAsync);
                return true;
            default:
                return false;
        }
    }

    private bool NavigateDevices(PadButton button)
    {
        if (!Devices.Navigate(button))
            return false;
        ShowDevice();
        return true;
    }

    private void Accept()
    {
        if (Devices.IsActive)
        {
            if (Files.Items.Count == 0)
                return;
            SoundService.Play(UiSound.Select);
            Activate(Files);
            return;
        }

        if (Selected is not { } entry)
            return;

        SoundService.Play(UiSound.Select);
        if (entry.IsDirectory && (entry.Kind == EntryKind.Folder || _mode != ExplorerMode.Browse))
            Open(entry.Path);
        else if (_mode == ExplorerMode.Browse)
            Run(() => OpenEntryAsync(entry));
        else
            Pick(entry.Path);
    }

    private void GoBack()
    {
        SoundService.Play(UiSound.Back);
        if (Devices.IsActive || _folder is null)
        {
            Shell.Close(this);
            return;
        }

        if (IsRoot(_folder) || Directory.GetParent(_folder)?.FullName is not { } parent)
            Activate(Devices);
        else
            Open(parent, _folder);
    }

    private void Pick(string? path)
    {
        if (path is null)
            return;

        SoundService.Play(UiSound.Select);
        Shell.Close(this);
        _picked?.Invoke(path);
    }

    private void OnDeviceClicked(OrbisList list)
    {
        Activate(Devices);
        ShowDevice();
        SoundService.Play(UiSound.Select);
    }

    private void OnFileClicked(OrbisList list)
    {
        Activate(Files);
        Accept();
    }

    private void OnDevicesActivated(OrbisList list) => Activate(Devices);

    private void OnFilesActivated(OrbisList list) => Activate(Files);

    private void Activate(OrbisList list)
    {
        Devices.IsActive = ReferenceEquals(list, Devices);
        Files.IsActive = !Devices.IsActive;
        UpdateHints();
    }

    /// <summary>Whether a folder contains a game is only known a moment later.</summary>
    private void OnSelectedEntryChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ExplorerEntry.Kind))
            UpdateHints();
    }

    private void UpdateHints()
    {
        if (!ReferenceEquals(_observed, Selected))
        {
            if (_observed is not null)
                _observed.PropertyChanged -= OnSelectedEntryChanged;
            _observed = Selected;
            if (_observed is not null)
                _observed.PropertyChanged += OnSelectedEntryChanged;
        }

        if (_mode != ExplorerMode.Browse)
        {
            SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, _mode == ExplorerMode.PickFolder ? "Hint.Open" : "Hint.Select"),
                new Hint(PadButton.Options, "Explorer.PickThis") { IsVisible = _mode == ExplorerMode.PickFolder });
            return;
        }

        var action = Selected?.Kind switch
        {
            EntryKind.Video or EntryKind.Audio => "Explorer.Play",
            EntryKind.Picture => "Explorer.ShowPicture",
            EntryKind.Program or EntryKind.Game => "Hint.Start",
            EntryKind.Package => "Pkg.Install",
            _ => "Hint.Open"
        };
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Triangle, Clipboard.Count > 0 ? "Explorer.Paste" : "Explorer.Copy"),
            new Hint(PadButton.Options, "Hint.Options"), new Hint(PadButton.Cross, action));
    }

    #endregion

    #region Folders

    private void ShowDevice()
    {
        if (Devices.SelectedItem is Device device)
            Open(device.Root);
    }

    /// <param name="select">Entry that is selected afterwards, for example the folder the user comes from.</param>
    private async void Open(string folder, string? select = null)
    {
        var request = ++_request;
        _folder = folder;
        PathText.Text = folder;
        Files.ItemsSource = null;
        Message.Text = string.Empty;
        Waiting.Visibility = Visibility.Visible;

        List<ExplorerEntry> entries;
        try
        {
            entries = await Task.Run(() => ReadFolder(folder));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            if (request != _request)
                return;
            Log.Warn($"Folder {folder} could not be opened", e);
            Waiting.Visibility = Visibility.Collapsed;
            Message.Text = Loc.T(e is UnauthorizedAccessException ? "Explorer.NoAccess" : "Explorer.NotReady");
            UpdateHints();
            return;
        }

        // The user has opened another folder in the meantime.
        if (request != _request)
            return;

        Waiting.Visibility = Visibility.Collapsed;
        Message.Text = entries.Count == 0 ? Loc.T("Explorer.Empty") : string.Empty;
        Files.ItemsSource = entries;
        Files.Select(select is null ? 0 : Math.Max(0, entries.FindIndex(entry => entry.Path.Equals(select, StringComparison.OrdinalIgnoreCase))));
        UpdateHints();
    }

    private void Refresh() => Open(_folder!, Selected?.Path);

    private List<ExplorerEntry> ReadFolder(string folder)
    {
        const FileAttributes hiddenSystem = FileAttributes.Hidden | FileAttributes.System;

        var directory = new DirectoryInfo(folder);
        var folders = directory.EnumerateDirectories().Where(entry => (entry.Attributes & hiddenSystem) != hiddenSystem).Select(entry => entry.FullName).Order(ExplorerEntry.NameOrder);
        var files = directory.EnumerateFiles().Where(entry => (entry.Attributes & hiddenSystem) != hiddenSystem).Select(entry => entry.FullName).Where(_filter).Order(ExplorerEntry.NameOrder);
        return
        [
            .. folders.Select(path => new ExplorerEntry(path, isFolder: true) { IsDirectory = true }),
            .. files.Select(path => new ExplorerEntry(path, isFolder: false))
        ];
    }

    private static bool IsRoot(string folder) =>
        Path.GetPathRoot(folder)?.Equals(folder, StringComparison.OrdinalIgnoreCase) == true || folder.Equals(AppPaths.Root, StringComparison.OrdinalIgnoreCase);

    #endregion

    #region Open files

    private async Task OpenEntryAsync(ExplorerEntry entry)
    {
        switch (entry.Kind)
        {
            case EntryKind.Video or EntryKind.Audio:
                Shell.Open(new MediaPlayerPage(entry.Path));
                break;
            case EntryKind.Picture:
                string[] pictures = [.. Files.Items.OfType<ExplorerEntry>().Where(other => other.Kind == EntryKind.Picture).Select(other => other.Path)];
                Shell.Open(new ImageViewerPage(pictures, Array.IndexOf(pictures, entry.Path)));
                break;
            case EntryKind.Package:
                Shell.Open(new PkgInstallerPage(entry.Path));
                break;
            case EntryKind.Program:
                await Shell.StartAsync(new LibraryItem { Kind = LibraryKind.App, Name = ProgramFilter.NameOf(entry.Path), ExecutablePath = entry.Path });
                break;
            case EntryKind.Game when await InspectAsync(entry) is { } game:
                await Shell.StartFileAsync(game);
                break;
            default:
                await Shell.ShowMessageAsync(entry.Name, Loc.T("Explorer.UnknownType"));
                break;
        }
    }

    private static Task<GameFileInfo?> InspectAsync(ExplorerEntry entry) => Task.Run(() => GameFile.Inspect(entry.Path));

    #endregion

    #region Options

    private async Task ShowOptionsAsync()
    {
        var actions = new List<(string Text, Func<Task> Run)>();
        var entry = Selected;
        if (entry is not null)
        {
            switch (entry.Kind)
            {
                case EntryKind.Program:
                    actions.Add((Loc.T("Hint.Start"), () => OpenEntryAsync(entry)));
                    actions.Add((Loc.T("Explorer.AddGame"), () => AddProgramAsync(entry, LibraryKind.Game)));
                    actions.Add((Loc.T("Explorer.AddApp"), () => AddProgramAsync(entry, LibraryKind.App)));
                    break;
                case EntryKind.Game when await InspectAsync(entry) is { } game:
                    actions.Add((Loc.T("Hint.Start"), () => Shell.StartFileAsync(game)));
                    actions.Add((Loc.T("Explorer.StartWith"), () => ItemOptions.StartWithAsync(game)));
                    actions.Add((Loc.T("Explorer.AddGame"), () => AddGameAsync(game)));
                    if (entry.IsDirectory)
                        actions.Add((Loc.T("Explorer.OpenFolder"), () => { Open(entry.Path); return Task.CompletedTask; }));
                    break;
                case EntryKind.Folder:
                    actions.Add((Loc.T("Explorer.AddFolder"), () => AddFolderAsync(entry.Path)));
                    break;
                case EntryKind.Other or EntryKind.Game:
                    actions.Add((Loc.T("Explorer.OpenInWindows"), () => OpenInWindowsAsync(entry)));
                    break;
                default:
                    actions.Add((Loc.T("Hint.Open"), () => OpenEntryAsync(entry)));
                    break;
            }

            actions.Add((Loc.T("Explorer.Copy"), () => SetClipboard(entry, isMove: false)));
            actions.Add((Loc.T("Explorer.Move"), () => SetClipboard(entry, isMove: true)));
        }

        if (Clipboard.Count > 0 && _folder is not null)
        {
            actions.Add((Loc.T("Explorer.Paste"), PasteAsync));
            actions.Add((Loc.T("Explorer.ClearClipboard"), () => { ClearClipboard(); return Task.CompletedTask; }));
        }

        if (entry is not null)
        {
            actions.Add((Loc.T("Hint.Delete"), () => DeleteAsync(entry)));
            actions.Add((Loc.T("Hint.Information"), () => { Shell.Open(InformationPage.For(entry.Path, entry.Picture)); return Task.CompletedTask; }));
        }

        if (_folder is not null)
            actions.Add((Loc.T("Explorer.NewFolder"), CreateFolderAsync));

        var choice = await Shell.ChooseAsync([.. actions.Select(action => action.Text)], 0, entry?.Name ?? string.Empty);
        if (choice >= 0)
            await actions[choice].Run();
    }

    private static Task AddProgramAsync(ExplorerEntry entry, LibraryKind kind)
    {
        Add(new LibraryItem
        {
            Kind = kind,
            Name = ProgramFilter.NameOf(entry.Path),
            ExecutablePath = entry.Path,
            Platform = kind == LibraryKind.Game ? GamePlatform.Pc : string.Empty
        });
        return Task.CompletedTask;
    }

    private static async Task AddGameAsync(GameFileInfo game)
    {
        if ((game.Platform ?? await Shell.ChoosePlatformAsync(game)) is { } platform)
            Add(await LibraryItems.CreateAsync(game with { Platform = platform }));
    }

    private static void Add(LibraryItem item)
    {
        var added = LibraryStore.Current.Add(item);
        Shell.Toasts.Show(item.Title, Loc.T(added ? "Explorer.Added" : "Explorer.AlreadyAdded"), Images.Icon("Library.png"));
    }

    /// <summary>Adds all games in a folder and its subfolders.</summary>
    private static Task AddFolderAsync(string folder)
    {
        var task = new AddGamesTask(folder);
        TaskCenter.Start(task);
        Shell.Open(new TaskPage(task, "Explorer.AddFolder"));
        return Task.CompletedTask;
    }

    private static async Task OpenInWindowsAsync(ExplorerEntry entry)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo(entry.Path) { UseShellExecute = true });
            Shell.WindowState = WindowState.Minimized;
        }
        catch (Win32Exception e)
        {
            await Shell.ShowMessageAsync(entry.Name, e.Message);
        }
    }

    #endregion

    #region Copy, move, delete

    private async Task CopyOrPasteAsync()
    {
        if (Clipboard.Count > 0)
            await PasteAsync();
        else if (Selected is { } entry)
            await SetClipboard(entry, isMove: false);
    }

    private Task SetClipboard(ExplorerEntry entry, bool isMove)
    {
        // Several entries can be collected before they are pasted.
        Clipboard = Clipboard.Count > 0 && ClipboardIsMove == isMove ? [.. Clipboard.Append(entry.Path).Distinct(StringComparer.OrdinalIgnoreCase)] : [entry.Path];
        ClipboardIsMove = isMove;
        SoundService.Play(UiSound.Select);
        Shell.Toasts.Show(entry.Name, Loc.F(isMove ? "Explorer.ReadyToMove" : "Explorer.ReadyToCopy", Clipboard.Count), entry.Picture);
        UpdateHints();
        return Task.CompletedTask;
    }

    private void ClearClipboard()
    {
        Clipboard = [];
        UpdateHints();
    }

    private async Task PasteAsync()
    {
        if (_folder is not { } target)
            return;

        string[] sources = [.. Clipboard.Where(path => File.Exists(path) || Directory.Exists(path))];
        if (sources.Length == 0)
        {
            ClearClipboard();
            return;
        }

        var conflict = CopyConflict.KeepBoth;
        var conflicts = CopyTask.FindConflicts(sources, target);
        if (conflicts.Count > 0 && !sources.All(source => Path.GetDirectoryName(source)?.Equals(target, StringComparison.OrdinalIgnoreCase) == true))
        {
            var choice = await Shell.ChooseAsync([Loc.T("Copy.KeepBoth"), Loc.T("Copy.Replace"), Loc.T("Hint.Cancel")], 0, Loc.F("Copy.Exists", conflicts[0]));
            if (choice is < 0 or 2)
                return;
            conflict = choice == 0 ? CopyConflict.KeepBoth : CopyConflict.Replace;
        }

        var title = ClipboardIsMove ? "Explorer.Move" : "Copy.Title";
        var task = new CopyTask(sources, target, ClipboardIsMove, conflict);
        ClearClipboard();
        TaskCenter.Start(task);
        Shell.Open(new TaskPage(task, title, Refresh));
    }

    private async Task DeleteAsync(ExplorerEntry entry)
    {
        if (!await Shell.ConfirmAsync(Loc.T("Hint.Delete"), Loc.F("Explorer.DeleteText", entry.Path), "Hint.Delete"))
            return;

        try
        {
            await Task.Run(() => RecycleBin.MoveTo(entry.Path));
        }
        catch (IOException e)
        {
            Log.Warn($"{entry.Path} could not be deleted", e);
            await Shell.ShowMessageAsync(Loc.T("Hint.Delete"), e.Message);
        }

        Open(_folder!);
    }

    private async Task CreateFolderAsync()
    {
        if (await Shell.AskTextAsync(Loc.T("Explorer.NewFolder")) is not { } name || name.Trim().Length == 0)
            return;

        var path = Path.Combine(_folder!, string.Join('_', name.Trim().Split(Path.GetInvalidFileNameChars())));
        try
        {
            Directory.CreateDirectory(path);
            Activate(Files);
            Open(_folder!, path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            await Shell.ShowMessageAsync(Loc.T("Explorer.NewFolder"), e.Message);
        }
    }

    #endregion
}
