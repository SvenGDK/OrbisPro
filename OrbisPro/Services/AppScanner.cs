using System.IO;
using Microsoft.Win32;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>Finds installed applications through the Start menu, the registered programs and the list of installed programs.</summary>
internal static class AppScanner
{
    private const string AppPathsKey = @"Software\Microsoft\Windows\CurrentVersion\App Paths";

    public static void Scan(Action<FoundProgram> found, CancellationToken stop)
    {
        var known = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Shortcuts come first because their names are made for users.
        foreach (var program in FromStartMenu().Concat(FromRegisteredPrograms()).Concat(FromInstalledPrograms()))
        {
            stop.ThrowIfCancellationRequested();
            if (IsApplication(program.Path) && known.Add(Path.GetFullPath(program.Path)))
                found(program);
        }
    }

    private static IEnumerable<FoundProgram> FromStartMenu()
    {
        foreach (var folder in ((Environment.SpecialFolder[])[Environment.SpecialFolder.CommonPrograms, Environment.SpecialFolder.Programs]).Select(Environment.GetFolderPath))
        {
            if (!Directory.Exists(folder))
                continue;

            foreach (var shortcut in FolderWalk.Files(folder, "*.lnk").Select(file => file.FullName))
            {
                if (ShortcutFile.ReadTarget(shortcut) is { } target)
                    yield return new FoundProgram(Path.GetFileNameWithoutExtension(shortcut), target);
            }
        }
    }

    private static IEnumerable<FoundProgram> FromRegisteredPrograms()
    {
        foreach (var (hive, view) in ((RegistryHive, RegistryView)[])
                 [
                     (RegistryHive.LocalMachine, RegistryView.Registry64), (RegistryHive.LocalMachine, RegistryView.Registry32), (RegistryHive.CurrentUser, RegistryView.Registry64)
                 ])
        {
            using var root = RegistryKey.OpenBaseKey(hive, view);
            using var list = root.OpenSubKey(AppPathsKey);
            foreach (var name in list?.GetSubKeyNames() ?? [])
            {
                using var key = list!.OpenSubKey(name);
                if (key?.GetValue(null) is string { Length: > 0 } value && InstalledPrograms.CleanPath(value) is var path && File.Exists(path))
                    yield return new FoundProgram(ProgramFilter.NameOf(path), path);
            }
        }
    }

    private static IEnumerable<FoundProgram> FromInstalledPrograms() =>
        from program in InstalledPrograms.Read()
        where program.IconFile.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
        select new FoundProgram(program.Name, program.IconFile);

    private static bool IsApplication(string path)
    {
        var windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        return path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
               && Path.IsPathFullyQualified(path)
               && !InstalledPrograms.IsBelow(path, windows)
               && !InstalledPrograms.IsBelow(path, AppPaths.Root)
               && !ProgramFilter.IsHelper(path)
               && File.Exists(path);
    }
}
