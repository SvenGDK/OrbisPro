using System.ComponentModel;
using System.Diagnostics;
using OrbisPro.Emulators;
using OrbisPro.EmulatorSetup;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Queues;
using OrbisPro.Services;
using OrbisPro.Tasks;

namespace OrbisPro.Shell;

/// <summary>Starts games, applications and discs.</summary>
internal sealed partial class ShellWindow
{
    private static readonly TimeSpan WindowTimeout = TimeSpan.FromSeconds(8), InstallationTimeout = TimeSpan.FromMinutes(30);

    /// <summary>Starts an entry of the library, or continues it when it runs already.</summary>
    public async Task StartAsync(LibraryItem item)
    {
        if (GameSession.Current.Item is { } running && running.IsSameAs(item))
        {
            ReturnToGame();
            return;
        }

        await LaunchAsync(item, () => GameLauncher.Prepare(item));
    }

    /// <summary>Starts a game file that is not in the library.</summary>
    /// <param name="emulator">Emulator chosen by the user, or null for the usual one.</param>
    public async Task StartFileAsync(GameFileInfo file, Emulator? emulator = null)
    {
        if (file.Platform is null)
        {
            if (await ChoosePlatformAsync(file) is not { } platform)
                return;
            file = file with { Platform = platform };
        }

        var item = new LibraryItem { Kind = LibraryKind.Game, Name = file.Title, ExecutablePath = file.Path, Platform = file.Platform };
        if (emulator is null)
            await StartAsync(item);
        else
            await LaunchAsync(item, () => GameLauncher.PrepareFile(emulator, file.Path, file.Platform));
    }

    public async Task StartDiscAsync(InsertedDisc disc)
    {
        if (disc.IsRunning)
        {
            ReturnToGame();
            return;
        }

        // The copy of an earlier start is used again.
        var copy = DiscCopyTask.SheetFor(disc);
        if (GameLauncher.NeedsCopy(disc) && !System.IO.File.Exists(copy))
        {
            Open(new DiscCopyPage(disc));
            return;
        }

        if (GameLauncher.NeedsCopy(disc))
        {
            await StartAsync(new LibraryItem { Kind = LibraryKind.Game, Name = disc.Title, ExecutablePath = copy, Platform = disc.Platform });
            return;
        }

        await LaunchAsync(disc.Item, () => GameLauncher.PrepareDisc(disc));
    }

    /// <summary>Opens the window of an emulator, for example to set up its controllers.</summary>
    /// <param name="start">Creates another command, or null to open the emulator without arguments.</param>
    public Task OpenEmulatorAsync(Emulator emulator, Func<ProcessStartInfo>? start = null)
    {
        var item = new LibraryItem { Kind = LibraryKind.App, Name = emulator.Name, ExecutablePath = emulator.Program ?? string.Empty };
        if (start is null && GameSession.Current.Item is { } running && running.IsSameAs(item))
        {
            ReturnToGame();
            return Task.CompletedTask;
        }

        return LaunchAsync(item, () => new LaunchPlan(start?.Invoke() ?? emulator.CreateWindowStart(), emulator.Folder));
    }

    /// <summary>Asks for the console of a file whose content does not tell it.</summary>
    public async Task<string?> ChoosePlatformAsync(GameFileInfo file)
    {
        if (file.Candidates.Count == 1)
            return file.Candidates[0];

        var choice = await ChooseAsync([.. file.Candidates.Select(GamePlatform.FullName)], 0, Loc.T("Start.ChoosePlatform"));
        return choice < 0 ? null : file.Candidates[choice];
    }

    private async Task LaunchAsync(LibraryItem item, Func<LaunchPlan> prepare)
    {
        // A running game must not be closed for one that cannot start.
        if (await PrepareAsync(item, prepare) is not { } plan)
            return;

        var session = GameSession.Current;
        if (session.Item is { } running)
        {
            if (!await ConfirmAsync(Loc.F("Start.CloseTitle", running.Title), Loc.F("Start.CloseText", running.Title, item.Title)))
                return;
            await session.CloseAsync();

            // An emulator stores its settings when it closes, so they have to be prepared again.
            if (await PrepareAsync(item, prepare) is not { } newPlan)
                return;
            plan = newPlan;
        }

        var screen = new LaunchScreen(item, isInstallation: plan.InstallationFolder is not null);
        var shown = ShowOverlayAsync(screen);
        try
        {
            SoundService.Play(UiSound.Start);
            await session.StartAsync(item, plan);
            await WaitForWindowAsync(plan, screen);
            if (session is { IsActive: true, IsSuspended: false })
                HideForGame();
        }
        catch (Win32Exception e)
        {
            screen.Close();
            await shown;
            await ShowMessageAsync(item.Title, Loc.F("Start.Failed", e.Message));
            return;
        }

        screen.Close();
        await shown;
    }

    /// <summary>Checks the file, the emulator and its BIOS. Shows a message and returns null when something is missing.</summary>
    private async Task<LaunchPlan?> PrepareAsync(LibraryItem item, Func<LaunchPlan> prepare)
    {
        try
        {
            return await Task.Run(prepare);
        }
        catch (EmulatorMissingException e)
        {
            await EmulatorInstaller.OfferAsync(e.Emulator);
            return null;
        }
        catch (Exception e) when (e is LaunchException or System.IO.IOException or UnauthorizedAccessException)
        {
            await ShowMessageAsync(item.Title, e.Message);
            return null;
        }
    }

    /// <summary>Keeps the start screen until the game shows its window, so the desktop never becomes visible.</summary>
    private static async Task WaitForWindowAsync(LaunchPlan plan, LaunchScreen screen)
    {
        var timeout = plan.InstallationFolder is null ? WindowTimeout : InstallationTimeout;
        var watch = Stopwatch.StartNew();
        while (GameSession.Current.IsActive && (watch.Elapsed < timeout || GameSession.Current.IsWaiting))
        {
            await Task.Delay(200);
            if (screen.IsCancelled)
            {
                await GameSession.Current.CloseAsync();
                return;
            }

            if (!await Task.Run(() => GameSession.Current.HasWindow))
                continue;

            // The first frame needs a moment.
            await Task.Delay(400);
            return;
        }
    }
}
