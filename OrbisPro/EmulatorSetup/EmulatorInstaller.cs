using OrbisPro.Emulators;
using OrbisPro.Localization;
using OrbisPro.Queues;
using OrbisPro.Services;
using OrbisPro.Settings;
using OrbisPro.Shell;
using OrbisPro.Tasks;

namespace OrbisPro.EmulatorSetup;

/// <summary>Asks the user before an emulator is downloaded, and shows the progress.</summary>
internal static class EmulatorInstaller
{
    private static ShellWindow Shell => ShellWindow.Current;

    /// <summary>Explains that an emulator is missing and offers to install it.</summary>
    public static Task OfferAsync(Emulator emulator) =>
        InstallAsync(emulator, $"{Loc.F("Emulators.Missing", emulator.Name)}\n\n{Loc.F("Emulators.InstallText", emulator.Website)}");

    /// <summary>Installs an emulator, or a newer version of it.</summary>
    public static Task InstallAsync(Emulator emulator)
    {
        var text = Loc.F("Emulators.InstallText", emulator.Website);
        if (emulator.IsInstalled)
            text += $"\n\n{Loc.T(emulator.UpdateNote ?? "Emulators.KeepText")}";
        return InstallAsync(emulator, text);
    }

    private static async Task InstallAsync(Emulator emulator, string text)
    {
        if (FindRunning(emulator) is { } running)
        {
            Show(running);
            return;
        }

        if (InstallEmulatorTask.IsInUse(emulator))
        {
            await Shell.ShowMessageAsync(emulator.Name, Loc.F("Emulators.InUse", emulator.Name));
            return;
        }

        if (!await Shell.ConfirmAsync(emulator.Name, text, "Pkg.Install"))
            return;

        SoundService.Play(UiSound.Select);
        Show(Start(emulator));
    }

    private static InstallEmulatorTask? FindRunning(Emulator emulator) => TaskCenter.Find<InstallEmulatorTask>(task => task.Emulator == emulator);

    /// <summary>Starts the installation without a question, or returns the one that is running already.</summary>
    public static InstallEmulatorTask Start(Emulator emulator)
    {
        if (FindRunning(emulator) is { } running)
            return running;

        var task = new InstallEmulatorTask(emulator, Images.Icon(EmulatorSettings.IconOf(emulator)));
        TaskCenter.Start(task);
        return task;
    }

    private static void Show(InstallEmulatorTask task) => Shell.Open(new TaskPage(task, "Emulators.Installing"));
}
