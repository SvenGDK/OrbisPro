using System.IO;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>Finds console games in a folder and its subfolders.</summary>
internal static class BackupScanner
{
    private const int MaximumDepth = 8;

    /// <summary>Sheets are read first, because they own the track files next to them.</summary>
    private static readonly string[] SheetExtensions = [".m3u", ".cue", ".gdi", ".ccd", ".toc"];

    /// <param name="found">Called on the calling thread for every game.</param>
    public static void Scan(string folder, Action<GameFileInfo> found, CancellationToken stop) => Scan(folder, found, stop, 0);

    private static void Scan(string folder, Action<GameFileInfo> found, CancellationToken stop, int depth)
    {
        stop.ThrowIfCancellationRequested();

        // An extracted game is one entry. Its files are not games of their own.
        if (GameFile.Inspect(folder) is { } game)
        {
            found(game);
            return;
        }

        // Applications and add-ons of the PS5 contain many files that look like games of other consoles.
        if (File.Exists(Path.Combine(folder, "sce_sys", Ps5Parameters.FileName)))
            return;

        string[] files, folders;
        try
        {
            (files, folders) = FolderWalk.Entries(folder, FileAttributes.System);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"{folder} could not be searched", e);
            return;
        }

        var parts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var sheet in files.Where(IsSheet).OrderBy(file => Array.IndexOf(SheetExtensions, Path.GetExtension(file).ToLowerInvariant())))
        {
            if (parts.Contains(sheet))
                continue;
            parts.UnionWith(DiscSheet.FilesIn(sheet));
            Report(sheet);
        }

        foreach (var file in files.Where(file => !IsSheet(file) && !parts.Contains(file) && (GameFile.IsGameFile(file) || Path.GetExtension(file).Length == 0)))
            Report(file);

        if (depth < MaximumDepth)
        {
            foreach (var subfolder in folders)
                Scan(subfolder, found, stop, depth + 1);
        }

        // Files of unknown consoles are left out. The user can add them one by one in the file browser.
        void Report(string file)
        {
            stop.ThrowIfCancellationRequested();
            if (GameFile.Inspect(file) is { Platform: not null } info)
                found(info);
        }
    }

    private static bool IsSheet(string file) => SheetExtensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase);
}
