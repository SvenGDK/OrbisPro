using System.IO;
using System.Windows.Media;
using OrbisPro.Core;
using OrbisPro.Localization;
using OrbisPro.Services;

namespace OrbisPro.Tasks;

/// <summary>What happens to files that exist in the target folder already.</summary>
internal enum CopyConflict
{
    Replace,
    KeepBoth
}

/// <summary>Copies or moves files and folders.</summary>
internal sealed class CopyTask : BackgroundTask
{
    private const int BufferSize = 1024 * 1024;

    private readonly IReadOnlyList<string> _sources;
    private readonly string _targetFolder;
    private readonly bool _isMove;
    private readonly CopyConflict _conflict;
    private long _copied;
    private long _total;

    public CopyTask(IReadOnlyList<string> sources, string targetFolder, bool isMove, CopyConflict conflict)
        : base(NameOf(sources), PictureOf(sources))
    {
        _sources = sources;
        _targetFolder = targetFolder;
        _isMove = isMove;
        _conflict = conflict;
        Detail = Loc.F("Copy.FromTo", Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(sources[0])), targetFolder);
    }

    /// <summary>Entries of the target folder that would be replaced.</summary>
    public static IReadOnlyList<string> FindConflicts(IEnumerable<string> sources, string targetFolder) =>
    [
        .. sources.Select(source => Path.GetFileName(Path.TrimEndingDirectorySeparator(source)))
            .Where(name => File.Exists(Path.Combine(targetFolder, name)) || Directory.Exists(Path.Combine(targetFolder, name)))
    ];

    protected override async Task WorkAsync(CancellationToken stop)
    {
        var jobs = new List<(string Source, string Target)>();
        var targets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var source in _sources.Select(Path.TrimEndingDirectorySeparator))
        {
            if (Directory.Exists(source) && (InstalledPrograms.IsBelow(_targetFolder, source) || _targetFolder.Equals(source, StringComparison.OrdinalIgnoreCase)))
                throw new IOException(Loc.F("Copy.IntoItself", Path.GetFileName(source)));

            var target = Path.Combine(_targetFolder, Path.GetFileName(source));
            var isSame = target.Equals(source, StringComparison.OrdinalIgnoreCase);
            if (isSame && _isMove)
                continue;

            // Entries from different folders can have the same name.
            if (isSame || _conflict == CopyConflict.KeepBoth || targets.Contains(target))
                target = FindFreeName(target, Directory.Exists(source), targets);
            targets.Add(target);
            jobs.Add((source, target));
        }

        // Within a drive, moving only changes the folder entry.
        if (_isMove && jobs.All(job => Path.GetPathRoot(job.Source) == Path.GetPathRoot(job.Target) && !File.Exists(job.Target) && !Directory.Exists(job.Target)))
        {
            foreach (var (source, target) in jobs)
            {
                if (Directory.Exists(source))
                    Directory.Move(source, target);
                else
                    File.Move(source, target);
            }

            return;
        }

        _total = jobs.Sum(job => Directory.Exists(job.Source) ? FolderSize.Measure(job.Source, stop).Size : new FileInfo(job.Source).Length);
        DriveSpace.Check(_targetFolder, _total);
        foreach (var (source, target) in jobs)
        {
            if (Directory.Exists(source))
                await CopyFolderAsync(new DirectoryInfo(source), target, stop);
            else
                await CopyFileAsync(new FileInfo(source), target, stop);
        }

        if (!_isMove)
            return;
        foreach (var (source, _) in jobs)
            Delete(Directory.Exists(source) ? new DirectoryInfo(source) : new FileInfo(source));
    }

    private static void Delete(FileSystemInfo entry)
    {
        if (entry is DirectoryInfo folder && !FolderWalk.IsLink(folder))
        {
            foreach (var child in folder.EnumerateFileSystemInfos())
                Delete(child);
        }

        // Windows does not delete write-protected entries.
        if ((entry.Attributes & FileAttributes.ReadOnly) != 0)
            entry.Attributes &= ~FileAttributes.ReadOnly;
        entry.Delete();
    }

    private async Task CopyFolderAsync(DirectoryInfo source, string target, CancellationToken stop)
    {
        Directory.CreateDirectory(target);
        foreach (var file in source.EnumerateFiles())
            await CopyFileAsync(file, Path.Combine(target, file.Name), stop);
        foreach (var folder in source.EnumerateDirectories())
        {
            var path = Path.Combine(target, folder.Name);
            if (!FolderWalk.IsLink(folder))
                await CopyFolderAsync(folder, path, stop);
            else if (!Directory.Exists(path))
                Directory.CreateSymbolicLink(path, folder.LinkTarget!);
        }
    }

    private async Task CopyFileAsync(FileInfo source, string target, CancellationToken stop)
    {
        // The old file stays complete until the new one is.
        var unfinished = target + ".copy";
        try
        {
            await using (var input = new FileStream(source.FullName, FileMode.Open, FileAccess.Read, FileShare.Read, 0, FileOptions.Asynchronous | FileOptions.SequentialScan))
            await using (var output = new FileStream(unfinished, FileMode.Create, FileAccess.Write, FileShare.None, 0, FileOptions.Asynchronous))
            {
                output.SetLength(source.Length);
                var buffer = new byte[BufferSize];
                int read;
                while ((read = await input.ReadAsync(buffer, stop)) > 0)
                {
                    await output.WriteAsync(buffer.AsMemory(0, read), stop);
                    _copied += read;
                    Report(_copied, _total);
                }
            }

            File.SetLastWriteTimeUtc(unfinished, source.LastWriteTimeUtc);
            if (File.Exists(target))
                File.SetAttributes(target, FileAttributes.Normal);
            File.Move(unfinished, target, overwrite: true);
        }
        catch
        {
            DeleteQuietly(unfinished);
            throw;
        }
    }

    /// <summary>"Game.iso" becomes "Game (2).iso".</summary>
    private static string FindFreeName(string path, bool isFolder, IReadOnlySet<string> used)
    {
        var folder = Path.GetDirectoryName(path)!;
        var name = isFolder ? Path.GetFileName(path) : Path.GetFileNameWithoutExtension(path);
        var extension = isFolder ? string.Empty : Path.GetExtension(path);
        for (var number = 2; File.Exists(path) || Directory.Exists(path) || used.Contains(path); number++)
            path = Path.Combine(folder, $"{name} ({number}){extension}");
        return path;
    }

    private static string NameOf(IReadOnlyList<string> sources) =>
        sources.Count == 1 ? Path.GetFileName(Path.TrimEndingDirectorySeparator(sources[0])) : Loc.F("Copy.Entries", sources.Count);

    private static ImageSource? PictureOf(IReadOnlyList<string> sources) =>
        sources.Count > 1 || Directory.Exists(sources[0]) ? Images.Icon("Folder.png") : Images.ForExtension(Path.GetExtension(sources[0]));
}
