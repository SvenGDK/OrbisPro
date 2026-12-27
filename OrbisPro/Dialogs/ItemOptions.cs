using System.ComponentModel;
using System.IO;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Dialogs;

/// <summary>Options menu for a game or application, used on Home and in the library.</summary>
internal static class ItemOptions
{
    private static ShellWindow Shell => ShellWindow.Current;

    public static async Task ShowAsync(LibraryItem item)
    {
        var isRunning = GameSession.Current.Item is { } running && running.IsSameAs(item);
        var entries = new List<(string TextKey, Func<Task> Run)>();
        if (item.SystemApp == SystemApp.None)
            entries.Add((isRunning ? "Home.Continue" : "Hint.Start", () => Shell.StartAsync(item)));
        if (isRunning)
            entries.Add(("Item.Close", GameSession.Current.CloseAsync));

        // A game from the file browser also has a tile while it runs, but the library does not know it.
        var isInLibrary = LibraryStore.Current.All.Any(item.IsSameAs);
        if (isInLibrary && EmulatorsFor(item).Count > 1)
            entries.Add(("Item.Emulator", () => ChooseEmulatorAsync(item)));
        if (isInLibrary)
            entries.Add(("Item.AddToFolder", () => Open(new ChooseFolderPage(item))));
        if (isInLibrary && LibraryStore.Current.IsInFolder(item))
            entries.Add(("Item.RemoveFromFolder", () => RemoveFromFolder(item)));
        entries.Add(("Hint.Information", () => Open(InformationPage.For(item))));
        if (isInLibrary)
            entries.Add(("Item.Remove", () => RemoveAsync(item)));
        if (isInLibrary && item.SystemApp == SystemApp.None)
            entries.Add(("Item.Uninstall", () => UninstallAsync(item)));

        var choice = await Shell.ChooseAsync([.. entries.Select(entry => Loc.T(entry.TextKey))], 0, item.Title);
        if (choice >= 0)
            await entries[choice].Run();
    }

    /// <summary>Lets the user choose the emulator for one start. This also works for files that another console uses.</summary>
    public static async Task StartWithAsync(GameFileInfo game)
    {
        var extension = Path.GetExtension(game.Path);
        (Emulator Emulator, string Platform)[] choices =
        [
            .. from emulator in EmulatorCatalog.All
            where emulator.IsInstalled && emulator.Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase)
            from platform in emulator.Platforms
            orderby platform == game.Platform descending
            select (emulator, platform)
        ];
        if (choices.Length == 0)
        {
            await Shell.ShowMessageAsync(Loc.T("Explorer.StartWith"), Loc.T("Explorer.NoEmulator"));
            return;
        }

        var choice = await Shell.ChooseAsync([.. choices.Select(choice => $"{choice.Emulator.Name} ({choice.Platform})")], 0, Loc.T("Explorer.StartWith"));
        if (choice >= 0)
            await Shell.StartFileAsync(game with { Platform = choices[choice].Platform }, choices[choice].Emulator);
    }

    /// <summary>Installed emulators that can start the game.</summary>
    private static IReadOnlyList<Emulator> EmulatorsFor(LibraryItem item) =>
        item.IsGame && item.Platform != GamePlatform.Pc
            ? [.. EmulatorCatalog.For(item.Platform, Path.GetExtension(item.ExecutablePath)).Where(emulator => emulator.IsInstalled)]
            : [];

    private static async Task ChooseEmulatorAsync(LibraryItem item)
    {
        var emulators = EmulatorsFor(item);
        string[] names = [string.Empty, .. emulators.Select(emulator => emulator.Name)];
        var choice = await Shell.ChooseAsync([Loc.F("Item.EmulatorAuto", emulators[0].Name), .. names[1..]], Math.Max(0, Array.IndexOf(names, item.Emulator)), Loc.T("Item.Emulator"));
        if (choice >= 0)
            LibraryStore.Current.SetEmulator(item, names[choice]);
    }

    /// <summary>Removes the entry from OrbisPro. The game stays on the PC.</summary>
    public static async Task RemoveAsync(LibraryItem item)
    {
        if (await Shell.ConfirmAsync(Loc.T("Item.Remove"), Loc.F("Item.RemoveText", item.Title), "Item.Remove"))
            LibraryStore.Current.Remove(item);
    }

    /// <summary>Removes the game from the PC.</summary>
    private static async Task UninstallAsync(LibraryItem item)
    {
        if (GameSession.Current.Item is { } running && running.IsSameAs(item))
        {
            await Shell.ShowMessageAsync(Loc.T("Item.Uninstall"), Loc.F("Item.StillRunning", item.Title));
            return;
        }

        if (item.IsGame && item.Platform != GamePlatform.Pc)
            await DeleteFilesAsync(item);
        else
            await RunUninstallerAsync(item);
    }

    private static async Task RunUninstallerAsync(LibraryItem item)
    {
        if (!await Shell.ConfirmAsync(Loc.T("Item.Uninstall"), Loc.F("Item.UninstallText", item.Title), "Item.Uninstall"))
            return;

        try
        {
            switch (await Uninstaller.RunAsync(item))
            {
                case UninstallResult.NotFound:
                    await Shell.ShowMessageAsync(Loc.T("Item.Uninstall"), Loc.F("Item.NoUninstaller", item.Title, Path.GetDirectoryName(item.ExecutablePath)));
                    return;
                case UninstallResult.LeftToStore:
                    RemoveWhenGone(item);
                    return;
            }
        }
        catch (Exception e) when (e is Win32Exception or IOException)
        {
            Log.Warn($"{item.Title} could not be uninstalled", e);
            await Shell.ShowMessageAsync(Loc.T("Item.Uninstall"), e.Message);
            return;
        }

        // Many uninstallers continue in a copy of themselves, so the first program ends before anything is removed.
        if (File.Exists(item.ExecutablePath))
        {
            RemoveWhenGone(item);
            return;
        }

        LibraryStore.Current.Remove(item);
        Shell.BringToFront();
    }

    /// <summary>The entry disappears as soon as the program is removed. When the user cancels the uninstaller, it stays.</summary>
    private static async void RemoveWhenGone(LibraryItem item)
    {
        const int checks = 120;
        for (var i = 0; i < checks; i++)
        {
            await Task.Delay(TimeSpan.FromSeconds(5));

            // A drive that was unplugged is not an uninstalled game.
            if (File.Exists(item.ExecutablePath) || !Directory.Exists(Path.GetPathRoot(item.ExecutablePath)))
                continue;

            LibraryStore.Current.Remove(item);
            return;
        }
    }

    private static async Task DeleteFilesAsync(LibraryItem item)
    {
        var files = Uninstaller.FilesOf(item);
        if (files.Count == 0)
        {
            LibraryStore.Current.Remove(item);
            return;
        }

        if (!await Shell.ConfirmAsync(Loc.T("Item.Uninstall"), Loc.F("Item.DeleteFilesText", item.Title, string.Join('\n', files)), "Hint.Delete"))
            return;

        try
        {
            await Task.Run(() =>
            {
                foreach (var file in files)
                    RecycleBin.MoveTo(file);
            });
            LibraryStore.Current.Remove(item);
        }
        catch (IOException e)
        {
            Log.Warn($"The files of {item.Title} could not be deleted", e);
            await Shell.ShowMessageAsync(Loc.T("Item.Uninstall"), e.Message);
        }
    }

    private static Task RemoveFromFolder(LibraryItem item)
    {
        var library = LibraryStore.Current;
        library.SaveFolder(item.Group, item.Group, [.. library.ItemsIn(item.Group).Where(other => !other.IsSameAs(item))]);
        return Task.CompletedTask;
    }

    private static Task Open(OrbisPage page)
    {
        Shell.Open(page);
        return Task.CompletedTask;
    }
}
