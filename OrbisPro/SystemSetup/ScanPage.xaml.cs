using System.Collections.ObjectModel;
using System.Windows;
using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.SystemSetup;

internal enum ScanKind
{
    Games,
    Apps
}

/// <summary>Searches the PC for games or applications. The checked ones are added to the library.</summary>
internal sealed partial class ScanPage : OrbisPage
{
    private readonly ScanKind _kind;
    private readonly IReadOnlyCollection<string> _drives;
    private readonly bool _isSetup;
    private readonly CancellationTokenSource _stop = new();
    private readonly ObservableCollection<Found> _found = [];
    private bool _hasMoved;

    /// <param name="drives">Drives to search for games.</param>
    /// <param name="isSetup">False when the page was opened from the library.</param>
    public ScanPage(ScanKind kind, IReadOnlyCollection<string> drives, bool isSetup)
    {
        InitializeComponent();
        _kind = kind;
        _drives = drives;
        _isSetup = isSetup;
        Frame.Title = Loc.T(kind == ScanKind.Games ? "Scan.GamesTitle" : "Scan.AppsTitle");
        Tiles.ItemsSource = _found;
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.Cross, "Hint.Check"), new Hint(PadButton.Triangle, "Hint.CheckAll"),
            new Hint(PadButton.Options, isSetup ? "Hint.Continue" : "Hint.Done"));
    }

    private sealed class Found(LibraryItem item) : ObservableObject
    {
        public LibraryItem Item { get; } = item;

        public bool IsChecked { get; set => Set(ref field, value); }
    }

    public override async void OnOpened()
    {
        Status.Text = Loc.T(_kind == ScanKind.Games ? "Scan.GamesRunning" : "Scan.AppsRunning");
        var progress = new Progress<string>(folder =>
        {
            if (Waiting.Visibility == Visibility.Visible)
                Status.Text = Loc.F("Scan.Folder", folder);
        });

        try
        {
            await Task.Run(() =>
            {
                if (_kind == ScanKind.Games)
                    GameScanner.Scan(_drives, Report, progress, _stop.Token);
                else
                    AppScanner.Scan(Report, _stop.Token);
            });
        }
        catch (OperationCanceledException)
        {
            return;
        }

        // Entries that arrived last are still on their way to the list.
        await Dispatcher.InvokeAsync(ShowResult, System.Windows.Threading.DispatcherPriority.Background);
    }

    protected override void OnClosed() => _stop.Cancel();

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Tiles.Navigate(button))
        {
            _hasMoved = true;
            return true;
        }

        switch (button)
        {
            case PadButton.Cross when !repeat:
                Toggle();
                return true;
            case PadButton.Triangle when !repeat:
                ToggleAll();
                return true;
            case PadButton.Options when !repeat:
                Finish();
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    /// <summary>Called on the worker thread for every program that was found.</summary>
    private void Report(FoundProgram program)
    {
        var item = new LibraryItem
        {
            Kind = _kind == ScanKind.Games ? LibraryKind.Game : LibraryKind.App,
            Name = program.Name,
            ExecutablePath = program.Path,
            IconPath = program.IconPath,
            Platform = _kind == ScanKind.Games ? GamePlatform.Pc : string.Empty
        };

        Dispatcher.BeginInvoke(() =>
        {
            // Entries of the library do not have to be shown again.
            if (_stop.IsCancellationRequested || LibraryStore.Current.Contains(item))
                return;

            // The list is sorted by name from the beginning, so nothing jumps at the end.
            var index = 0;
            while (index < _found.Count && string.Compare(_found[index].Item.Name, item.Name, StringComparison.CurrentCultureIgnoreCase) <= 0)
                index++;
            _found.Insert(index, new Found(item) { IsChecked = _kind == ScanKind.Games });
            if (!_hasMoved)
                Tiles.Select(0);
        });
    }

    private void ShowResult()
    {
        Waiting.Visibility = Visibility.Collapsed;
        Status.Text = _found.Count == 0
            ? Loc.T(_kind == ScanKind.Games ? "Scan.NoGames" : "Scan.NoApps")
            : Loc.F(_kind == ScanKind.Games ? "Scan.GamesFound" : "Scan.AppsFound", _found.Count);
    }

    private void OnClicked(OrbisList list) => Toggle();

    private void Toggle()
    {
        if (Tiles.SelectedItem is not Found found)
            return;

        found.IsChecked = !found.IsChecked;
        SoundService.Play(UiSound.Select);
    }

    private void ToggleAll()
    {
        var check = _found.Any(found => !found.IsChecked);
        foreach (var found in _found)
            found.IsChecked = check;
        SoundService.Play(UiSound.Select);
    }

    private void Finish()
    {
        SoundService.Play(UiSound.Select);
        LibraryStore.Current.AddRange(_found.Where(found => found.IsChecked).Select(found => found.Item));

        if (!_isSetup)
            Shell.Close(this);
        else if (_kind == ScanKind.Games)
            Shell.Open(new ScanPage(ScanKind.Apps, [], isSetup: true));
        else
            Shell.Open(new CustomizePage());
    }
}
