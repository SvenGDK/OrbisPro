using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using Microsoft.Win32.SafeHandles;
using OrbisPro.Core;
using OrbisPro.Localization;
using OrbisPro.Models;
using OrbisPro.Services;

namespace OrbisPro.Tasks;

/// <summary>Copies a CD with data and audio tracks into a BIN file with a CUE sheet and adds it to the library.</summary>
internal sealed class DiscCopyTask : BackgroundTask
{
    /// <summary>Sectors between a data track and an audio track are often unreadable. A few of them are normal.</summary>
    private const int AllowedErrors = 600;

    private readonly InsertedDisc _disc;

    public DiscCopyTask(InsertedDisc disc) : base(disc.Title, disc.Picture)
    {
        _disc = disc;
        Sheet = SheetFor(disc);
        Detail = Loc.F("Copy.FromTo", disc.Root, Sheet);
    }

    /// <summary>Path of the finished CUE sheet.</summary>
    public string Sheet { get; }

    /// <summary>The copy belongs to the folder of its console, so it also appears in the library.</summary>
    public static string SheetFor(InsertedDisc disc)
    {
        var folder = Path.Combine(AppPaths.Games, disc.Platform switch
        {
            GamePlatform.PcEngine => "PCEngine",
            GamePlatform.MegaCd => "MegaCD",
            _ => disc.Platform
        });

        // Not every disc has a serial number, and different discs can have the same title.
        var id = disc.Info.GameId.Length > 0 ? disc.Info.GameId : disc.Info.Fingerprint;
        var name = id.Length > 0 && !disc.Title.Contains(id, StringComparison.OrdinalIgnoreCase) ? $"{disc.Title} [{id}]" : disc.Title;
        return Path.Combine(folder, string.Join('_', name.Split(Path.GetInvalidFileNameChars())).Trim() + ".cue");
    }

    protected override Task WorkAsync(CancellationToken stop)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Sheet)!);
        var image = Path.ChangeExtension(Sheet, ".bin");
        var unfinished = image + ".part";
        try
        {
            using var drive = OpticalDrive.Open(_disc.Root, write: true);
            var tracks = OpticalDrive.ReadTracks(drive);
            if (tracks.Count < 2 || tracks[^1].Number != OpticalDrive.LeadOut)
                throw new IOException(Loc.F("Disc.NotReadable", _disc.Root));

            var length = tracks[^1].Start * OpticalDrive.RawSectorSize;
            DriveSpace.Check(Path.GetDirectoryName(Sheet)!, length);
            CopySectors(drive, unfinished, tracks[^1].Start, stop);
            File.Move(unfinished, image, overwrite: true);
            WriteSheet(image, tracks);
        }
        catch
        {
            DeleteQuietly(unfinished);
            throw;
        }

        var item = new LibraryItem { Kind = LibraryKind.Game, Name = _disc.Title, ExecutablePath = Sheet, Platform = _disc.Platform };
        Application.Current.Dispatcher.Invoke(() => LibraryStore.Current.Add(item));
        return Task.CompletedTask;
    }

    private unsafe void CopySectors(SafeFileHandle drive, string image, long sectors, CancellationToken stop)
    {
        const int blockSize = OpticalDrive.MaximumSectors * OpticalDrive.RawSectorSize;
        var memory = (byte*)NativeMemory.AlignedAlloc(blockSize, 4096);
        try
        {
            using var output = new FileStream(image, FileMode.Create, FileAccess.Write, FileShare.None, 1024 * 1024);
            var errors = 0;
            for (long sector = 0; sector < sectors;)
            {
                stop.ThrowIfCancellationRequested();
                var count = (int)Math.Min(OpticalDrive.MaximumSectors, sectors - sector);
                if (OpticalDrive.ReadRaw(drive, sector, count, memory))
                    output.Write(new ReadOnlySpan<byte>(memory, count * OpticalDrive.RawSectorSize));
                else
                    errors += CopySingleSectors(drive, output, sector, count, memory, stop);

                if (errors > AllowedErrors)
                    throw new IOException(Loc.F("Disc.NotReadable", _disc.Root));
                sector += count;
                Report(sector * OpticalDrive.RawSectorSize, sectors * OpticalDrive.RawSectorSize);
            }

            if (errors > 0)
                Log.Warn($"{errors} sectors of {_disc.Title} could not be read");
        }
        finally
        {
            NativeMemory.AlignedFree(memory);
        }
    }

    /// <summary>Repeats a failed block sector by sector. Unreadable sectors are written as zeros.</summary>
    private static unsafe int CopySingleSectors(SafeFileHandle drive, FileStream output, long first, int count, byte* memory, CancellationToken stop)
    {
        var errors = 0;
        for (var i = 0; i < count; i++)
        {
            stop.ThrowIfCancellationRequested();
            if (!OpticalDrive.ReadRaw(drive, first + i, 1, memory) && !OpticalDrive.ReadRaw(drive, first + i, 1, memory))
            {
                NativeMemory.Clear(memory, OpticalDrive.RawSectorSize);
                errors++;
            }

            output.Write(new ReadOnlySpan<byte>(memory, OpticalDrive.RawSectorSize));
        }

        return errors;
    }

    private void WriteSheet(string image, IReadOnlyList<DiscTrack> tracks)
    {
        using var stream = File.OpenRead(image);
        var sheet = new StringBuilder();
        sheet.AppendLine(CultureInfo.InvariantCulture, $"FILE \"{Path.GetFileName(image)}\" BINARY");
        foreach (var track in tracks.Where(track => track.Number != OpticalDrive.LeadOut))
        {
            // The mode of a data track is stored in the header of its sectors.
            var type = "AUDIO";
            if (track.IsData)
            {
                stream.Position = track.Start * OpticalDrive.RawSectorSize + 15;
                type = stream.ReadByte() == 2 ? "MODE2/2352" : "MODE1/2352";
            }

            var (minutes, rest) = Math.DivRem(track.Start, 75 * 60);
            sheet.AppendLine(CultureInfo.InvariantCulture, $"  TRACK {track.Number:00} {type}");
            sheet.AppendLine(CultureInfo.InvariantCulture, $"    INDEX 01 {minutes:00}:{rest / 75:00}:{rest % 75:00}");
        }

        AtomicFile.WriteAllText(Sheet, sheet.ToString());
    }
}
