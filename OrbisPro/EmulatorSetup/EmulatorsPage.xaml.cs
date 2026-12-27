using System.IO;
using System.Text.Json;
using System.Windows.Controls;
using OrbisPro.Controls;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Explorers;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Queues;
using OrbisPro.Services;
using OrbisPro.Settings;
using OrbisPro.Shell;

namespace OrbisPro.EmulatorSetup;

/// <summary>Installs emulators and their updates, and shows for each one what is still missing.</summary>
internal sealed partial class EmulatorsPage : OrbisPage
{
    /// <summary>Newer versions found since the start of OrbisPro.</summary>
    private static readonly Dictionary<Emulator, EmulatorRelease> Updates = [];

    private readonly CancellationTokenSource _stop = new();
    private bool _isSearching;

    public EmulatorsPage()
    {
        InitializeComponent();
        UpdateHints();
    }

    private sealed class Row(Emulator emulator, string state) : ObservableObject
    {
        public Emulator Emulator { get; } = emulator;

        public string Name => Emulator.Name;

        public string Consoles { get; } = Loc.List(emulator.Platforms.Select(GamePlatform.FullName));

        public string State { get; set => Set(ref field, value); } = state;
    }

    private Row? Selected => Emulators.SelectedItem as Row;

    public override void OnOpened()
    {
        Load();
        Emulators.Select(0);
    }

    public override void OnReturned() => Load();

    protected override void OnClosed() => _stop.Cancel();

    public override bool OnButton(PadButton button, bool repeat)
    {
        if (Emulators.Navigate(button))
            return true;

        switch (button)
        {
            case PadButton.Cross when !repeat:
                Accept();
                return true;
            case PadButton.Square when !repeat:
                Run(SearchAsync);
                return true;
            case PadButton.Options when !repeat && Selected is { } row:
                Run(() => ShowOptionsAsync(row.Emulator));
                return true;
            case PadButton.Triangle when !repeat && Selected is { } row:
                SoundService.Play(UiSound.Select);
                OpenFolder(row.Emulator.Folder);
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private void Load()
    {
        // An update that was installed in the meantime is not new any more.
        foreach (var (emulator, _) in Updates.Where(update => !EmulatorVersions.IsUpdate(update.Key, update.Value)).ToArray())
            Updates.Remove(emulator);

        var index = Emulators.SelectedIndex;
        Emulators.ItemsSource = EmulatorCatalog.All.Select(emulator => new Row(emulator, StateOf(emulator))).ToArray();
        Emulators.Select(Math.Max(0, index));
        UpdateHints();
    }

    private static string StateOf(Emulator emulator)
    {
        if (!emulator.IsInstalled)
            return Loc.T("Settings.NotInstalled");
        if (Updates.TryGetValue(emulator, out var update))
            return Loc.F("Emulators.UpdateAvailable", update.Version);
        if (FindProblem(emulator) is { } problem)
            return problem;
        return EmulatorVersions.Describe(emulator) is { Length: > 0 } version ? Loc.F("Emulators.ReadyVersion", version) : Loc.T("Emulators.Ready");
    }

    /// <summary>What is still missing, or null when games can be started.</summary>
    private static string? FindProblem(Emulator emulator) => emulator switch
    {
        _ when emulator.FindMissingRuntime() is not null => Loc.T("Emulators.NoVisualCpp"),
        Rpcs3 { HasFirmware: false } => Loc.T("Emulators.NoFirmware"),
        Vita3K vita3K when !vita3K.HasPackage(Vita3K.SystemPackage) => Loc.T("Emulators.NoFirmware"),
        Vita3K vita3K when !vita3K.HasPackage(Vita3K.FontPackage) => Loc.T("Emulators.NoFonts"),
        _ => emulator.FindProblem(emulator.Platforms[0]) is null ? null : Loc.T("Emulators.NoBios")
    };

    private void OnClicked(OrbisList list) => Accept();

    private void Accept()
    {
        if (Selected is not { Emulator: var emulator })
            return;

        SoundService.Play(UiSound.Select);
        if (!emulator.IsInstalled || Updates.ContainsKey(emulator))
            Run(() => EmulatorInstaller.InstallAsync(emulator));
        else if (HasFirmware(emulator))
            Shell.Open(FirmwarePages.Create(emulator));
        else
            Run(() => ExplainAsync(emulator));
    }

    private static bool HasFirmware(Emulator emulator) => emulator is Rpcs3 or Vita3K;

    private async Task ShowOptionsAsync(Emulator emulator)
    {
        var actions = new List<(string Text, Func<Task> Run)>
        {
            (!emulator.IsInstalled ? Loc.T("Pkg.Install") : Updates.TryGetValue(emulator, out var update) ? Loc.F("Emulators.UpdateTo", update.Version) : Loc.T("Emulators.InstallNewest"),
                () => EmulatorInstaller.InstallAsync(emulator))
        };
        if (Updates.Count > 1)
            actions.Add((Loc.F("Emulators.UpdateAll", Updates.Count), UpdateAllAsync));
        if (emulator.IsInstalled)
        {
            if (HasFirmware(emulator))
                actions.Add((Loc.T("Emulators.Setup"), () => { Shell.Open(FirmwarePages.Create(emulator)); return Task.CompletedTask; }));
            actions.Add((Loc.T("App.Settings"), () => EmulatorSettings.OpenAsync(emulator)));
            if (emulator.HasWindow)
                actions.Add((Loc.F("Settings.OpenEmulator", emulator.Name), () => Shell.OpenEmulatorAsync(emulator)));
        }

        actions.Add((Loc.T("Hint.Information"), () => ExplainAsync(emulator)));
        actions.Add((Loc.T("Explorer.OpenFolder"), () => { OpenFolder(emulator.Folder); return Task.CompletedTask; }));

        var choice = await Shell.ChooseAsync([.. actions.Select(action => action.Text)], 0, emulator.Name);
        if (choice >= 0)
            await actions[choice].Run();
    }

    private static Task ExplainAsync(Emulator emulator)
    {
        var text = !emulator.IsInstalled
            ? Loc.F("Start.EmulatorMissing", emulator.Name, emulator.Folder, emulator.Website)
            : emulator.FindMissingRuntime() ?? emulator.FindProblem(emulator.Platforms[0])
            ?? Loc.F("Emulators.ReadyText", emulator.Name, Loc.List(emulator.Extensions.Where(extension => extension.Length > 0)));
        return Shell.ShowMessageAsync(emulator.Name, text);
    }

    private static void OpenFolder(string folder)
    {
        Directory.CreateDirectory(folder);
        Shell.Open(new FileExplorerPage(folder));
    }

    #region Updates

    /// <summary>Asks the websites of all installed emulators for their newest version.</summary>
    private async Task SearchAsync()
    {
        if (_isSearching)
            return;

        _isSearching = true;
        SoundService.Play(UiSound.Select);
        var installed = EmulatorCatalog.All.Where(emulator => emulator.IsInstalled).ToArray();
        foreach (var row in Rows().Where(row => row.Emulator.IsInstalled))
            row.State = Loc.T("Emulators.Searching");

        var failed = new List<(string Name, string Reason)>();
        await Task.WhenAll(installed.Select(SearchAsync));
        _isSearching = false;
        if (IsClosed)
            return;

        UpdateHints();
        if (failed.Count == 0)
        {
            Shell.Toasts.Show(Loc.T("Emulators.Search"), Updates.Count > 0 ? Loc.F("Emulators.UpdatesFound", Updates.Count) : Loc.T("Emulators.NoUpdates"), Images.Icon("Update.png"));
            return;
        }

        // Without a connection, or at the limit of GitHub, all emulators have the same problem.
        var reasons = failed.GroupBy(entry => entry.Reason, entry => entry.Name).ToArray();
        var text = reasons.Length == 1 && failed.Count == installed.Length
            ? reasons[0].Key
            : Loc.F("Emulators.SearchFailed", string.Join("\n\n", reasons.Select(reason => Loc.F("Format.Pair", Loc.List(reason), reason.Key))));
        await Shell.ShowMessageAsync(Loc.T("Emulators.Search"), text);

        async Task SearchAsync(Emulator emulator)
        {
            try
            {
                var release = await emulator.Source.FindAsync(_stop.Token);
                if (EmulatorVersions.IsUpdate(emulator, release))
                    Updates[emulator] = release;
                else
                    Updates.Remove(emulator);
            }
            catch (OperationCanceledException) when (_stop.IsCancellationRequested)
            {
                return;
            }
            catch (Exception e) when (Http.IsNetworkError(e) || e is InvalidDataException or JsonException or KeyNotFoundException)
            {
                Log.Warn($"The newest version of {emulator.Name} could not be found", e);
                failed.Add((emulator.Name, Http.Describe(e)));
            }

            foreach (var row in Rows().Where(row => row.Emulator == emulator))
                row.State = StateOf(emulator);
        }
    }

    private async Task UpdateAllAsync()
    {
        var emulators = EmulatorCatalog.All.Where(Updates.ContainsKey).ToArray();
        var notes = emulators.Select(emulator => emulator.UpdateNote ?? "Emulators.KeepText").Distinct().Select(Loc.T);
        var text = string.Join("\n\n", [Loc.List(emulators.Select(emulator => emulator.Name)), .. notes]);
        if (!await Shell.ConfirmAsync(Loc.F("Emulators.UpdateAll", emulators.Length), text, "Pkg.Install"))
            return;

        foreach (var emulator in emulators)
            EmulatorInstaller.Start(emulator);
        Shell.Open(new DownloadsPage());
    }

    #endregion

    private IEnumerable<Row> Rows() => Emulators.Items.OfType<Row>();

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateHints();

    private void UpdateHints()
    {
        var action = Selected?.Emulator is not { } emulator ? "Hint.Information"
            : !emulator.IsInstalled ? "Pkg.Install"
            : Updates.ContainsKey(emulator) ? "Emulators.Update"
            : HasFirmware(emulator) ? "Emulators.Setup"
            : "Hint.Information";
        SetHints(
            new Hint(PadButton.Circle, "Hint.Back"),
            new Hint(PadButton.Square, "Emulators.Search"),
            new Hint(PadButton.Options, "Hint.Options"),
            new Hint(PadButton.Cross, action));
    }
}
