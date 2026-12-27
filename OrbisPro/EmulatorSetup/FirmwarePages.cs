using System.IO;
using OrbisPro.Config;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Explorers;
using OrbisPro.Localization;
using OrbisPro.Queues;
using OrbisPro.Services;
using OrbisPro.Settings;
using OrbisPro.Shell;
using OrbisPro.Tasks;

namespace OrbisPro.EmulatorSetup;

/// <summary>Steps that prepare RPCS3 and Vita3K: requirements, system software and games.</summary>
internal static class FirmwarePages
{
    private static ShellWindow Shell => ShellWindow.Current;

    public static SettingsPage Create(Emulator emulator) =>
        new(() => Loc.F("Firmware.Title", emulator.Name), () => emulator switch
        {
            Rpcs3 rpcs3 => RowsFor(rpcs3),
            Vita3K vita3K => RowsFor(vita3K),
            _ => throw new ArgumentOutOfRangeException(nameof(emulator))
        });

    private static IReadOnlyList<SettingItem> RowsFor(Rpcs3 emulator)
    {
        var file = Path.Combine(AppSettings.Current.DownloadFolder, Rpcs3.FirmwareFile);
        return
        [
            Requirements("Firmware.RequirementsPs3"),
            Download("Firmware.Download", file, "rpcs3.png", async () =>
            {
                var firmware = await FirmwareService.FindPs3Async();
                return ($"PS3 {firmware.Version}", firmware);
            }),
            Install("Firmware.Install", file, () => emulator.HasFirmware, Loc.F("Firmware.OpensInfo", emulator.Name), async () =>
            {
                if (await Shell.ConfirmAsync(Loc.T("Firmware.Install"), Loc.F("Firmware.InstallText", emulator.Name), "Firmware.InstallNow"))
                    await Shell.OpenEmulatorAsync(emulator, () => emulator.CreateFirmwareStart(file));
            }),
            Games("PS3")
        ];
    }

    private static IReadOnlyList<SettingItem> RowsFor(Vita3K emulator)
    {
        return
        [
            Requirements("Firmware.RequirementsVita"),
            Download("Firmware.Download", FileOf(Vita3K.SystemPackage), "Setting.png", async () =>
            {
                var firmware = (await FirmwareService.FindVitaAsync()).System;
                return ($"PS Vita {firmware.Version}", firmware);
            }),
            Install("Firmware.Install", emulator, Vita3K.SystemPackage),
            Download("Firmware.DownloadFonts", FileOf(Vita3K.FontPackage), "Setting.png",
                async () => (Loc.T("Firmware.Fonts"), (await FirmwareService.FindVitaAsync()).Fonts)),
            Install("Firmware.InstallFonts", emulator, Vita3K.FontPackage),
            Games("PSVita")
        ];
    }

    private static string FileOf(VitaPackage package) => Path.Combine(AppSettings.Current.DownloadFolder, package.FileName);

    private static ActionSetting Requirements(string textKey) =>
        new(Loc.T("Firmware.Requirements"), () => Shell.ShowMessageAsync(Loc.T("Firmware.Requirements"), Loc.T(textKey)), Loc.T("Firmware.RequirementsText"));

    private static ActionSetting Download(string titleKey, string file, string icon, Func<Task<(string Title, FirmwareInfo Firmware)>> find) =>
        new(Loc.T(titleKey), async () =>
        {
            if (TaskCenter.Find<DownloadTask>(task => task.File == file) is { } running)
            {
                Shell.Open(new TaskPage(running, "Downloads.Title"));
                return;
            }

            try
            {
                var (title, firmware) = await find();
                var task = new DownloadTask(title, Images.Icon(icon), firmware.Address, file, firmware.Size);
                TaskCenter.Start(task);
                Shell.Open(new TaskPage(task, "Downloads.Title"));
            }
            catch (Exception e) when (Http.IsNetworkError(e) || e is InvalidDataException)
            {
                Log.Warn("The list of system software could not be loaded", e);
                await Shell.ShowMessageAsync(Loc.T(titleKey), Loc.F("Firmware.ListFailed", Http.Describe(e)));
            }
        }, Loc.T("Firmware.DownloadText"), "Update.png", () => Loc.T(File.Exists(file) ? "Firmware.Downloaded" : "Firmware.NotDownloaded"));

    private static ActionSetting Install(string titleKey, string file, Func<bool> isInstalled, string text, Func<Task> install) =>
        new(Loc.T(titleKey), async () =>
        {
            if (!File.Exists(file))
            {
                await Shell.ShowMessageAsync(Loc.T(titleKey), Loc.T("Firmware.DownloadFirst"));
                return;
            }

            await install();
        }, text, "InternalStorage.png", () => Loc.T(isInstalled() ? "Firmware.Installed" : "Firmware.NotInstalled"));

    private static ActionSetting Install(string titleKey, Vita3K emulator, VitaPackage package) =>
        Install(titleKey, FileOf(package), () => emulator.HasPackage(package), Loc.F("Firmware.InstallInfo", emulator.Name),
            () => InstallInBackground(titleKey, emulator, package));

    private static async Task InstallInBackground(string titleKey, Vita3K emulator, VitaPackage package)
    {
        var title = Loc.T(titleKey);
        var task = TaskCenter.Find<FirmwareTask>(running => running.Title == title);
        if (task is null)
        {
            try
            {
                task = new FirmwareTask(title, Images.Icon("InternalStorage.png"), emulator, package, FileOf(package));
            }
            catch (LaunchException e)
            {
                await Shell.ShowMessageAsync(title, e.Message);
                return;
            }

            TaskCenter.Start(task);
        }

        Shell.Open(new TaskPage(task, "Downloads.Title"));
    }

    private static ActionSetting Games(string folder)
    {
        var path = Path.Combine(AppPaths.Games, folder);
        return ActionSetting.ForPage(Loc.T("Firmware.Games"), () =>
        {
            Directory.CreateDirectory(path);
            return new FileExplorerPage(path);
        }, Loc.F("Firmware.GamesText", path), "Folder.png");
    }
}
