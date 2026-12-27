using System.IO;

namespace OrbisPro.Updates;

/// <summary>An update failed, and some files of the old version could not return to their place.</summary>
internal sealed class UpdateIncompleteException(IReadOnlyList<string> files, Exception reason)
    : Exception($"{reason.Message} Not restored: {string.Join(", ", files)}", reason);

/// <summary>
/// Working folder of an update. Replaces the files of OrbisPro, an emulator or a game so that the installed version returns after
/// every interruption, even when the PC was switched off.
/// </summary>
/// <param name="programFolder">Folder of the installed program.</param>
/// <param name="workFolder">Lies on the same drive, so the finished files only have to be moved. Null for OrbisPro itself.</param>
internal sealed class UpdateFolder(string programFolder, string? workFolder = null)
{
    /// <summary>Name that exists in Windows while OrbisProUpdate.exe runs.</summary>
    public const string UpdaterName = "OrbisPro.Update";

    /// <summary>
    /// Windows allows to rename files that are in use, but not to delete them. So replaced files get one of these endings
    /// and are deleted later.
    /// </summary>
    private const string OldEnding = ".old", NewEnding = ".new";

    private const char Replaced = '-', Added = '+';
    private const int MaximumAttempts = 5;

    private readonly string _folder = workFolder ?? Path.Combine(programFolder, "System", "Cache", "Update");

    /// <summary>Downloaded package.</summary>
    public string Package => Path.Combine(_folder, "Update.zip");

    /// <summary>Downloaded installer of the .NET Desktop Runtime.</summary>
    public string Runtime => Path.Combine(_folder, "windowsdesktop-runtime.exe");

    /// <summary>Folder with the extracted files.</summary>
    public string Files => Path.Combine(_folder, "Files");

    /// <summary>Exists while files are replaced. Each line is a sign and the name of a file.</summary>
    private string Changes => Path.Combine(_folder, "Changes.txt");

    /// <summary>List of the files that nobody needs anymore.</summary>
    private string Unused => Path.Combine(_folder, "Unused.txt");

    /// <summary>True when the last update did not come to its end.</summary>
    public bool WasInterrupted => File.Exists(Changes);

    public void Create() => Directory.CreateDirectory(_folder);

    /// <summary>Replaces the program files and removes those that the new version no longer has.</summary>
    /// <exception cref="UpdateIncompleteException">The update failed, and the old version could not be restored completely.</exception>
    public void Install(UpdatePackage package) => Install(package.Folder, package.FindChanges(programFolder));

    /// <param name="source">Folder with the new files.</param>
    public void Install(string source, IReadOnlyList<FileChange> changes)
    {
        // The rest of an earlier update must not be mistaken for the installed file.
        foreach (var change in changes.Where(change => change.Exists))
            Do(change.Name, () => Delete(PathOf(change.Name) + OldEnding));

        WriteList(Changes, changes.Select(change => (change.Exists ? Replaced : Added) + change.Name));
        try
        {
            foreach (var change in changes)
            {
                var target = PathOf(change.Name);
                if (change.Exists)
                    Do(change.Name, () => File.Move(target, target + OldEnding));
                if (change.IsObsolete)
                    continue;

                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                Do(change.Name, () => File.Move(Path.Combine(source, change.Name), target));
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            var missing = RestoreFiles();
            if (missing.Count > 0)
                throw new UpdateIncompleteException(missing, e);
            throw;
        }

        Finish(changes.Where(change => change.Exists).Select(change => change.Name + OldEnding));
    }

    /// <summary>
    /// Returns to the version before an interrupted update, no matter how many files were replaced already. A running
    /// OrbisPro has to start again afterwards.
    /// </summary>
    /// <returns>False when other programs block some files.</returns>
    public bool Restore() => RestoreFiles().Count == 0;

    /// <summary>Undoes an interrupted update and deletes everything that the last one left behind.</summary>
    /// <returns>False when some files are still in use.</returns>
    public bool Clear()
    {
        if (!Directory.Exists(_folder))
            return true;
        if (WasInterrupted && !Restore())
            return false;

        if (File.Exists(Unused))
        {
            var remaining = File.ReadAllLines(Unused).Where(name => name.Length > 0 && !DeleteUnused(name)).ToArray();
            if (remaining.Length > 0)
            {
                WriteList(Unused, remaining);
                return false;
            }
        }

        Directory.Delete(_folder, recursive: true);
        return true;
    }

    /// <returns>Files that could not return to their place.</returns>
    private List<string> RestoreFiles()
    {
        var changes = File.ReadAllLines(Changes).Where(line => line.Length > 1).Reverse().ToArray();
        var missing = changes.Where(line => !Try(line[1..], () => RestoreFile(PathOf(line[1..]), wasAdded: line[0] == Added))).Select(line => line[1..]).ToList();

        // The list stays when something is missing, so the next start tries it again.
        if (missing.Count == 0)
            Finish(changes.Select(line => line[1..] + NewEnding));
        return missing;
    }

    private static void RestoreFile(string file, bool wasAdded)
    {
        // Without an old file, this one was not replaced yet, or it is back already.
        if (!wasAdded && !File.Exists(file + OldEnding))
            return;

        if (File.Exists(file))
            File.Move(file, file + NewEnding, overwrite: true);
        if (!wasAdded)
            File.Move(file + OldEnding, file);
    }

    /// <summary>All files are in their place. From here on, an interruption only leaves unused files behind.</summary>
    private void Finish(IEnumerable<string> unused)
    {
        WriteList(Unused, unused);
        File.Delete(Changes);
    }

    /// <summary>Deletes a file and the folders that become empty. Returns false when it is still in use.</summary>
    private bool DeleteUnused(string name)
    {
        try
        {
            Delete(PathOf(name));
            for (var parent = Path.GetDirectoryName(name); !string.IsNullOrEmpty(parent); parent = Path.GetDirectoryName(parent))
            {
                var folder = PathOf(parent);
                if (!Directory.Exists(folder) || Directory.EnumerateFileSystemEntries(folder).Any())
                    break;
                Directory.Delete(folder);
            }

            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static void Delete(string file)
    {
        if (!File.Exists(file))
            return;

        File.SetAttributes(file, FileAttributes.Normal);
        File.Delete(file);
    }

    private static bool Try(string name, Action action)
    {
        try
        {
            Do(name, action);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
    }

    /// <summary>Virus scanners open new files for a moment, so a failed attempt is repeated.</summary>
    /// <param name="name">The reason from Windows does not contain the name of the file.</param>
    public static void Do(string name, Action action)
    {
        for (var attempt = 1;; attempt++)
        {
            try
            {
                action();
                return;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                if (attempt == MaximumAttempts)
                    throw new IOException($"{name}: {e.Message}", e);
                Thread.Sleep(200 * attempt);
            }
        }
    }

    private static void WriteList(string file, IEnumerable<string> lines)
    {
        using var stream = new FileStream(file, FileMode.Create, FileAccess.Write);
        using var writer = new StreamWriter(stream);
        foreach (var line in lines)
            writer.WriteLine(line);
        writer.Flush();
        stream.Flush(flushToDisk: true);
    }

    private string PathOf(string name) => Path.Combine(programFolder, name);
}
