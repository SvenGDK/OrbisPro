using System.Buffers.Binary;
using System.IO;
using System.Text;
using OrbisPro.Core;
using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>What was found on a disc or in a disc image.</summary>
/// <param name="GameId">Serial number such as "SLES-50330", or empty.</param>
/// <param name="Number">Number of the disc when a game has several ones and the disc tells it, or empty.</param>
/// <param name="Fingerprint">Identifies a disc in a drive that has no serial number.</param>
internal sealed record DiscInfo(string Platform, string GameId = "", string Title = "", string Number = "", string Fingerprint = "");

/// <summary>Recognises the console of a disc or disc image by its content.</summary>
internal static class DiscImage
{
    /// <summary>"The program in this disc belongs to ..." in Japanese, found on every PC Engine CD.</summary>
    private static ReadOnlySpan<byte> PcEngineLicence =>
    [
        0x82, 0xB1, 0x82, 0xCC, 0x83, 0x76, 0x83, 0x8D, 0x83, 0x4F, 0x83, 0x89, 0x83, 0x80, 0x82, 0xCC,
        0x92, 0x98, 0x8D, 0xEC, 0x8C, 0xA0, 0x82, 0xCD, 0x8A, 0x94, 0x8E, 0xAE, 0x89, 0xEF, 0x8E, 0xD0
    ];

    /// <summary>Returns null when the content is unknown or the file cannot be read.</summary>
    public static DiscInfo? Inspect(string path)
    {
        try
        {
            switch (Path.GetExtension(path).ToLowerInvariant())
            {
                case ".cdi":
                    // DiscJuggler images have no fixed layout. For games they are only common on Dreamcast.
                    return new DiscInfo(GamePlatform.Dreamcast);
                case ".cue" or ".gdi" or ".ccd" or ".toc":
                    return InspectTracks(path);
                case ".m3u":
                    return DiscSheet.FilesIn(path).FirstOrDefault(File.Exists) is { } first && !first.EndsWith(".m3u", StringComparison.OrdinalIgnoreCase) ? Inspect(first) : null;
            }

            using var stream = Open(path);
            return Inspect(stream);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Log.Warn($"{path} could not be inspected", e);
            return null;
        }
    }

    public static DiscInfo? Inspect(Stream stream)
    {
        var header = new byte[SectorReader.SectorSize];
        if (SectorReader.ReadAt(stream, 0, header) < 0x200)
            return null;

        return InspectContainer(stream, header) ?? InspectTrack(SectorReader.ForTrack(stream)) ?? InspectXbox(stream);
    }

    /// <summary>
    /// True for the copy of a PS3 disc whose program is still encrypted. Copies made with a 3k3y device contain their key.
    /// </summary>
    public static bool NeedsPs3Key(string path)
    {
        try
        {
            using var stream = Open(path);
            var reader = SectorReader.ForTrack(stream);
            var second = reader.Read(1);
            if (second.Length < SectorReader.SectorSize || second.AsSpan(0x770).StartsWith("Encrypted 3K BLD"u8))
                return false;

            var folder = ReadRoot(reader);
            foreach (var name in (string[])["PS3_GAME", "USRDIR"])
                folder = folder is not null && folder.TryGetValue(name, out var entry) && entry.IsDirectory ? ReadDirectory(reader, entry) : null;
            return folder is not null && folder.TryGetValue("EBOOT.BIN", out var program) && !ReadFile(reader, program, 3).AsSpan().SequenceEqual("SCE"u8);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"{path} could not be inspected", e);
            return false;
        }
    }

    /// <summary>Checks a data track of a disc in a drive.</summary>
    /// <param name="start">Position of the track in bytes.</param>
    public static DiscInfo? InspectAt(Stream stream, long start) =>
        InspectTrack(SectorReader.ForTrack(stream, start)) ?? (start == 0 ? InspectXbox(stream) : null);

    /// <summary>Checks the data tracks of an image with several files or tracks.</summary>
    private static DiscInfo? InspectTracks(string path)
    {
        foreach (var (file, start) in DiscSheet.DataTracksIn(path))
        {
            if (!File.Exists(file))
                continue;

            using var stream = Open(file);
            if (InspectTrack(SectorReader.ForTrack(stream, start)) is { } info)
                return info;
        }

        return path.EndsWith(".gdi", StringComparison.OrdinalIgnoreCase) ? new DiscInfo(GamePlatform.Dreamcast) : null;
    }

    private static DiscInfo? InspectTrack(SectorReader reader)
    {
        var first = reader.Read(0);
        return InspectNintendo(first) ?? InspectSega(first) ?? InspectIso9660(reader) ?? InspectPcEngine(first, reader.Read(1));
    }

    /// <summary>File formats that compress a disc or carry their own signature.</summary>
    private static DiscInfo? InspectContainer(Stream stream, byte[] header)
    {
        switch (BinaryPrimitives.ReadUInt32BigEndian(header))
        {
            case 0x57424653: // WBFS
                return InspectNintendo(header.AsSpan(0x200, 0x80).ToArray()) ?? new DiscInfo(GamePlatform.Wii);
            case 0x52565A01 or 0x57494101: // RVZ and WIA contain the disc header without compression.
                return InspectNintendo(header.AsSpan(0x58, 0x80).ToArray()) ?? new DiscInfo(GamePlatform.GameCube);
            case 0x01C00BB1: // GCZ stores the console in the second number.
                return new DiscInfo(BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(4)) == 1 ? GamePlatform.Wii : GamePlatform.GameCube);
            case 0xAE0F38A2: // TGC
                return new DiscInfo(GamePlatform.GameCube);
            case 0x4349534F: // "CISO" is used by two different formats.
                var data = new byte[SectorReader.SectorSize];
                if (SectorReader.ReadAt(stream, 0x8000, data) == data.Length && InspectNintendo(data) is { } nintendo)
                    return nintendo;
                return SectorReader.ForCso(stream) is { } reader ? InspectTrack(reader) : null;
            case 0x4D436F6D: // MComprHD
                return ChdFile.IsGdRom(stream) ? new DiscInfo(GamePlatform.Dreamcast) : null;
            default:
                return null;
        }
    }

    private static DiscInfo? InspectNintendo(byte[] sector)
    {
        if (sector.Length < 0x80)
            return null;

        var platform =
            BinaryPrimitives.ReadUInt32BigEndian(sector.AsSpan(0x18)) == 0x5D1C9EA3 ? GamePlatform.Wii :
            BinaryPrimitives.ReadUInt32BigEndian(sector.AsSpan(0x1C)) == 0xC2339F3D ? GamePlatform.GameCube : null;
        return platform is null ? null : new DiscInfo(platform, Text(sector, 0, 6), Text(sector, 0x20, 0x40));
    }

    private static DiscInfo? InspectSega(byte[] sector)
    {
        if (sector.Length < 0x200)
            return null;

        var hardware = Encoding.ASCII.GetString(sector, 0, 16);
        if (hardware.StartsWith("SEGA SEGASATURN", StringComparison.Ordinal))
            return new DiscInfo(GamePlatform.Saturn, Text(sector, 0x20, 10), Text(sector, 0x60, 0x70), SaturnDiscNumber(Text(sector, 0x38, 8)));
        if (hardware.StartsWith("SEGA SEGAKATANA", StringComparison.Ordinal))
            return new DiscInfo(GamePlatform.Dreamcast, Text(sector, 0x40, 10), Text(sector, 0x80, 0x80));
        if (hardware.StartsWith("SEGADISCSYSTEM", StringComparison.Ordinal) || hardware.StartsWith("SEGABOOTDISC", StringComparison.Ordinal))
            return new DiscInfo(GamePlatform.MegaCd, Text(sector, 0x180, 14), Text(sector, 0x150, 0x30));
        return null;
    }

    /// <summary>"CD-2/4" is the second of four discs. "CD-1/1" needs no number.</summary>
    private static string SaturnDiscNumber(string device) =>
        device.IndexOf('/') is var slash and > 0 && slash + 1 < device.Length && device[slash + 1] is > '1' and <= '9' && char.IsAsciiDigit(device[slash - 1])
            ? device[(slash - 1)..slash]
            : string.Empty;

    /// <summary>
    /// Position of the game files in the image of an Xbox disc in bytes. Images of the complete disc begin with a short film
    /// for DVD players. Images in the XISO format only contain the game, so it is 0.
    /// </summary>
    public static long FindXboxFiles(string path)
    {
        using var stream = Open(path);
        return FindXboxFiles(stream)?.Start ?? 0;
    }

    private static DiscInfo? InspectXbox(Stream stream)
    {
        if (FindXboxFiles(stream) is not var (_, directory))
            return null;

        // Both consoles use the same format. Games for the first one start with "default.xbe".
        var isFirst = Encoding.ASCII.GetString(directory).Contains("default.xbe", StringComparison.OrdinalIgnoreCase);
        return new DiscInfo(isFirst ? GamePlatform.Xbox : GamePlatform.Xbox360);
    }

    /// <summary>The game files of an Xbox disc have their own file system. It starts at a different place in each disc version.</summary>
    private static (long Start, byte[] Directory)? FindXboxFiles(Stream stream)
    {
        const int maximumDirectory = 256 * 1024;
        foreach (var start in (long[])[0, 0x02080000, 0x0FD90000, 0x18300000])
        {
            var sector = new byte[SectorReader.SectorSize];
            if (SectorReader.ReadAt(stream, start + 0x10000, sector) < sector.Length || !sector.AsSpan().StartsWith("MICROSOFT*XBOX*MEDIA"u8))
                continue;

            var position = start + BinaryPrimitives.ReadUInt32LittleEndian(sector.AsSpan(20)) * (long)SectorReader.SectorSize;
            var directory = new byte[Math.Min(BinaryPrimitives.ReadUInt32LittleEndian(sector.AsSpan(24)), maximumDirectory)];
            SectorReader.ReadAt(stream, position, directory);
            return (start, directory);
        }

        return null;
    }

    private static DiscInfo? InspectIso9660(SectorReader reader)
    {
        if (ReadRoot(reader) is not { } root)
            return null;
        if (root.TryGetValue("SYSTEM.CNF", out var systemFile))
            return ReadSystemCnf(Encoding.ASCII.GetString(ReadFile(reader, systemFile, 4096)));
        if (root.ContainsKey("PS3_GAME") || root.ContainsKey("PS3_DISC.SFB"))
            return FromSfo(GamePlatform.Ps3, ReadSfo(reader, root, "PS3_GAME"));
        if (root.ContainsKey("PSP_GAME") || root.ContainsKey("UMD_DATA.BIN"))
            return FromSfo(GamePlatform.Psp, ReadSfo(reader, root, "PSP_GAME"));

        // Early PS1 games start PSX.EXE without a SYSTEM.CNF.
        return root.ContainsKey("PSX.EXE") ? new DiscInfo(GamePlatform.Ps1) : null;
    }

    /// <summary>"BOOT2 = cdrom0:\SLES_503.30;1" belongs to a PS2 disc, "BOOT = ..." to a PS1 disc.</summary>
    internal static DiscInfo? ReadSystemCnf(string text)
    {
        foreach (var line in text.Split('\n'))
        {
            var separator = line.IndexOf('=');
            if (separator < 0)
                continue;

            var key = line[..separator].Trim();
            var platform = key.Equals("BOOT2", StringComparison.OrdinalIgnoreCase) ? GamePlatform.Ps2
                : key.Equals("BOOT", StringComparison.OrdinalIgnoreCase) ? GamePlatform.Ps1
                : null;
            if (platform is null)
                continue;

            var file = line[(separator + 1)..].Trim();
            file = file[(file.LastIndexOfAny(['\\', ':', '/']) + 1)..].Split(';')[0].Trim();
            return new DiscInfo(platform, ToSerial(file));
        }

        return null;
    }

    /// <summary>"SLES_503.30" becomes "SLES-50330". Other names have no serial number.</summary>
    private static string ToSerial(string executable)
    {
        var compact = string.Concat(executable.Where(char.IsAsciiLetterOrDigit)).ToUpperInvariant();
        return compact.Length >= 8 && compact[..4].All(char.IsAsciiLetter) && compact[4..].All(char.IsAsciiDigit)
            ? $"{compact[..4]}-{compact[4..]}"
            : string.Empty;
    }

    private static DiscInfo? InspectPcEngine(byte[] first, byte[] second)
    {
        var hasLicence = first.AsSpan().StartsWith(PcEngineLicence);
        var hasName = second.Length > 0 && second.AsSpan(0x20).StartsWith("PC Engine CD-ROM SYSTEM"u8);
        return hasLicence || hasName ? new DiscInfo(GamePlatform.PcEngine, "", second.Length > 0 ? Text(second, 0x6A, 22) : "") : null;
    }

    private static DiscInfo FromSfo(string platform, GameMetadata.GameDescription? sfo) => new(platform, sfo?.TitleId ?? "", sfo?.Title ?? "");

    private static GameMetadata.GameDescription? ReadSfo(SectorReader reader, Dictionary<string, IsoEntry> root, string folder)
    {
        if (!root.TryGetValue(folder, out var directory) || !directory.IsDirectory || !ReadDirectory(reader, directory).TryGetValue("PARAM.SFO", out var file))
            return null;

        using var stream = new MemoryStream(ReadFile(reader, file, 65536));
        return GameMetadata.ReadSfo(stream, "PARAM.SFO of a disc image");
    }

    private readonly record struct IsoEntry(uint Sector, uint Size, bool IsDirectory);

    /// <summary>Returns null when the track has no ISO 9660 file system.</summary>
    private static Dictionary<string, IsoEntry>? ReadRoot(SectorReader reader)
    {
        var descriptor = reader.Read(16);
        if (descriptor.Length < SectorReader.SectorSize || !descriptor.AsSpan(1, 5).SequenceEqual("CD001"u8))
            return null;

        var sector = BinaryPrimitives.ReadUInt32LittleEndian(descriptor.AsSpan(158));
        var size = BinaryPrimitives.ReadUInt32LittleEndian(descriptor.AsSpan(166));
        return ReadDirectory(reader, new IsoEntry(sector, size, true));
    }

    private static Dictionary<string, IsoEntry> ReadDirectory(SectorReader reader, IsoEntry directory)
    {
        const int maximumSectors = 64;
        var entries = new Dictionary<string, IsoEntry>(StringComparer.OrdinalIgnoreCase);
        var sectors = Math.Min((directory.Size + 2047) / 2048, maximumSectors);
        for (uint i = 0; i < sectors; i++)
        {
            var data = reader.Read(directory.Sector + i);
            var position = 0;
            while (position + 33 < data.Length && data[position] > 0)
            {
                var length = data[position];
                var nameLength = data[position + 32];
                if (position + length > data.Length || position + 33 + nameLength > data.Length)
                    break;

                var name = Encoding.ASCII.GetString(data, position + 33, nameLength).Split(';')[0].TrimEnd('.');

                // The names 0 and 1 mean the folder itself and its parent.
                if (name.Length > 0 && name[0] > 1)
                {
                    entries.TryAdd(name, new IsoEntry(
                        BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(position + 2)),
                        BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(position + 10)),
                        (data[position + 25] & 2) != 0));
                }

                position += length;
            }
        }

        return entries;
    }

    private static byte[] ReadFile(SectorReader reader, IsoEntry file, int limit)
    {
        var size = (int)Math.Min(file.Size, limit);
        var result = new byte[size];
        for (var position = 0; position < size; position += SectorReader.SectorSize)
        {
            var data = reader.Read(file.Sector + position / SectorReader.SectorSize);
            data.AsSpan(0, Math.Min(data.Length, size - position)).CopyTo(result.AsSpan(position));
        }

        return result;
    }

    private static string Text(byte[] data, int start, int length)
    {
        if (start + length > data.Length)
            return string.Empty;

        var text = Encoding.ASCII.GetString(data, start, length).Split('\0')[0];
        return text.Any(character => character is < ' ' or > '~' or '?')
            ? string.Empty
            : string.Join(' ', text.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    private static FileStream Open(string path) => new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 65536);
}
