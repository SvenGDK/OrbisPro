using System.IO;
using System.IO.Compression;
using SharpCompress.Archives.SevenZip;
using SharpCompress.Common;

namespace OrbisPro.Core;

/// <summary>Unpacks ZIP and 7z files.</summary>
internal static class Archives
{
    /// <summary>Memory that unpacking may need. The files of RPCS3 need more than the library usually allows.</summary>
    private const long LargestDictionary = 512L * 1024 * 1024;

    static Archives()
    {
        DictionarySizeLimits.Lzma = LargestDictionary;
        DictionarySizeLimits.Lzma2 = LargestDictionary;
    }

    /// <param name="folder">Folder that receives the files. It is created when it does not exist.</param>
    /// <param name="progress">Receives the unpacked and the expected number of bytes.</param>
    /// <exception cref="InvalidDataException">The archive is damaged.</exception>
    public static void Extract(string file, string folder, Action<long, long> progress, CancellationToken stop)
    {
        try
        {
            if (file.EndsWith(".7z", StringComparison.OrdinalIgnoreCase))
                ExtractSevenZip(file, folder, progress, stop);
            else
                ExtractZip(file, folder, progress, stop);
        }
        catch (Exception e) when (e is SharpCompressException or IndexOutOfRangeException or ArgumentException or NullReferenceException)
        {
            throw new InvalidDataException($"{Path.GetFileName(file)} is damaged.", e);
        }
    }

    private static void ExtractZip(string file, string folder, Action<long, long> progress, CancellationToken stop)
    {
        using var archive = ZipFile.OpenRead(file);
        var total = archive.Entries.Sum(entry => entry.Length);
        long done = 0;
        foreach (var entry in archive.Entries.Where(entry => entry.Name.Length > 0))
        {
            using var content = entry.Open();
            Write(content, entry.FullName, entry.Length, folder, bytes => progress(done += bytes, total), stop);
        }
    }

    private static void ExtractSevenZip(string file, string folder, Action<long, long> progress, CancellationToken stop)
    {
        using var archive = SevenZipArchive.OpenArchive(file);
        var total = archive.TotalUncompressedSize;
        long done = 0;

        // Most of these files are compressed as one block, so they can only be read one after another.
        using var reader = archive.ExtractAllEntries();
        while (reader.MoveToNextEntry())
        {
            if (reader.Entry.IsDirectory || reader.Entry.Key is not { Length: > 0 } name)
                continue;

            using var content = reader.OpenEntryStream();
            Write(content, name, reader.Entry.Size, folder, bytes => progress(done += bytes, total), stop);
        }
    }

    private static void Write(Stream content, string name, long size, string folder, Action<int> written, CancellationToken stop)
    {
        // Names in an archive must not lead out of the folder.
        var target = Path.GetFullPath(Path.Combine(folder, name));
        if (!target.StartsWith(Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder)) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"The archive contains the invalid name \"{name}\".");

        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        using var file = File.Create(target);
        var buffer = new byte[256 * 1024];
        int read;
        while ((read = content.Read(buffer)) > 0)
        {
            stop.ThrowIfCancellationRequested();
            file.Write(buffer, 0, read);
            written(read);
        }

        if (file.Length != size)
            throw new InvalidDataException($"{name} is damaged.");
    }
}
