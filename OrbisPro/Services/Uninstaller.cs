using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using OrbisPro.Core;
using OrbisPro.Models;

namespace OrbisPro.Services;

internal enum UninstallResult
{
    /// <summary>Windows has no uninstaller for the program.</summary>
    NotFound,

    /// <summary>The uninstaller has ended.</summary>
    Ended,

    /// <summary>A store such as Steam asks the user and removes the game on its own.</summary>
    LeftToStore
}

/// <summary>Removes games and applications from the PC.</summary>
internal static class Uninstaller
{
    /// <summary>Starts the uninstaller that Windows knows for a program and waits for it.</summary>
    /// <exception cref="Win32Exception">The uninstaller could not be started.</exception>
    public static async Task<UninstallResult> RunAsync(LibraryItem item)
    {
        if (await Task.Run(() => InstalledPrograms.FindFor(item.ExecutablePath)) is not { } program)
            return UninstallResult.NotFound;

        var (file, arguments) = SplitCommand(program.UninstallCommand);
        Log.Info($"Uninstalling {program.Name}: {program.UninstallCommand}");
        using var process = Process.Start(new ProcessStartInfo(file, arguments) { UseShellExecute = true });

        // The program of a store ends at once when it runs already, or it stays open.
        if (GameAssets.IsLauncher(file))
            return UninstallResult.LeftToStore;

        if (process is not null)
            await process.WaitForExitAsync();
        return UninstallResult.Ended;
    }

    /// <summary>
    /// Files that belong to a console game: the whole folder of an extracted game, or the image with the files it refers to.
    /// </summary>
    public static IReadOnlyList<string> FilesOf(LibraryItem item)
    {
        var path = item.ExecutablePath;
        var folder = Path.GetDirectoryName(path);
        if (!File.Exists(path) || folder is null)
            return [];

        if (GameMetadata.GameFolderOf(path) is { } game)
            return [game];

        var files = new List<string> { path };
        foreach (var part in DiscSheet.FilesIn(path))
        {
            // Only files next to the sheet belong to it.
            if (InstalledPrograms.IsBelow(part, folder) && File.Exists(part))
                files.Add(part);
        }

        return files;
    }

    /// <summary>Splits a command such as "C:\Program Files\App\unins000.exe" /SILENT, with or without quotes.</summary>
    internal static (string File, string Arguments) SplitCommand(string command)
    {
        command = Environment.ExpandEnvironmentVariables(command.Trim());
        if (command.StartsWith('"') && command.IndexOf('"', 1) is var end and > 0)
            return (command[1..end], command[(end + 1)..].Trim());

        // Paths with spaces are often stored without quotes.
        var extension = command.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
        if (extension > 0)
            return (command[..(extension + 4)], command[(extension + 4)..].Trim());

        var space = command.IndexOf(' ');
        return space < 0 ? (command, string.Empty) : (command[..space], command[(space + 1)..].Trim());
    }
}
