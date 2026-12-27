using System.IO;
using Microsoft.Win32;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>A program from the Windows list of installed programs.</summary>
internal sealed record InstalledProgram(string Name, string Publisher, string InstallFolder, string IconFile, string UninstallCommand);

/// <summary>Reads the list that Windows shows in Settings > Apps, for all users and for the current user.</summary>
internal static class InstalledPrograms
{
    private const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall";

    /// <summary>These programs contain the folders of their games. Their uninstaller would remove all of them.</summary>
    private static readonly string[] Stores =
        ["Steam", "Epic Games Launcher", "GOG GALAXY", "Ubisoft Connect", "Uplay", "EA app", "Origin", "Battle.net", "Rockstar Games Launcher", "Amazon Games"];

    public static IReadOnlyList<InstalledProgram> Read()
    {
        var result = new List<InstalledProgram>();
        foreach (var (hive, view) in ((RegistryHive, RegistryView)[])
                 [
                     (RegistryHive.LocalMachine, RegistryView.Registry64),
                     (RegistryHive.LocalMachine, RegistryView.Registry32),
                     (RegistryHive.CurrentUser, RegistryView.Registry64)
                 ])
        {
            using var root = RegistryKey.OpenBaseKey(hive, view);
            using var list = root.OpenSubKey(UninstallKey);
            foreach (var name in list?.GetSubKeyNames() ?? [])
            {
                try
                {
                    using var key = list!.OpenSubKey(name);
                    if (key is not null && Read(key) is { } program)
                        result.Add(program);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException)
                {
                    Log.Warn($"Installed program {name} could not be read", e);
                }
            }
        }

        return [.. result.DistinctBy(program => (program.Name, program.UninstallCommand))];
    }

    /// <summary>Entry of the program that contains the file, or null. The most specific folder wins.</summary>
    public static InstalledProgram? FindFor(string file) => Read()
        .Where(program => program.UninstallCommand.Length > 0 && Contains(program, file))
        .Where(program => !Stores.Contains(program.Name, StringComparer.OrdinalIgnoreCase) || GameAssets.IsLauncher(file))
        .MaxBy(program => FolderOf(program).Length);

    /// <summary>A folder that is only known from an icon says nothing about the folders below it.</summary>
    private static bool Contains(InstalledProgram program, string file) =>
        FolderOf(program) is { Length: > 3 } folder
        && (program.InstallFolder.Length > 0 ? IsBelow(file, folder) : folder.Equals(Path.GetDirectoryName(file), StringComparison.OrdinalIgnoreCase));

    /// <summary>"C:\Tool\app.exe,0" becomes "C:\Tool\app.exe".</summary>
    public static string CleanPath(string value)
    {
        var path = Environment.ExpandEnvironmentVariables(value).Trim().Trim('"');
        var comma = path.LastIndexOf(',');
        if (comma > 0 && int.TryParse(path.AsSpan(comma + 1), out _))
            path = path[..comma].Trim().Trim('"');
        return path;
    }

    public static bool IsBelow(string file, string folder)
    {
        // Only the root folder of a drive keeps its separator.
        var start = Path.TrimEndingDirectorySeparator(folder);
        if (!Path.EndsInDirectorySeparator(start))
            start += Path.DirectorySeparatorChar;
        return file.StartsWith(start, StringComparison.OrdinalIgnoreCase);
    }

    private static InstalledProgram? Read(RegistryKey key)
    {
        // Updates and hidden components of other programs
        if (key.GetValue("SystemComponent") is 1 || key.GetValue("ParentKeyName") is not null || Text(key, "DisplayName") is not { Length: > 0 } name)
            return null;

        return new InstalledProgram(name, Text(key, "Publisher"), CleanPath(Text(key, "InstallLocation")), CleanPath(Text(key, "DisplayIcon")), Text(key, "UninstallString"));
    }

    /// <summary>Many programs do not fill in their folder. Their icon usually lies in it.</summary>
    private static string FolderOf(InstalledProgram program) =>
        program.InstallFolder.Length > 0 ? program.InstallFolder
        : program.IconFile.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? Path.GetDirectoryName(program.IconFile) ?? string.Empty
        : string.Empty;

    private static string Text(RegistryKey key, string name) => (key.GetValue(name) as string)?.Trim() ?? string.Empty;
}
