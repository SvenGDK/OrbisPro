using System.Buffers.Binary;
using System.IO;

namespace OrbisPro.Services;

/// <summary>Reads the description of compressed images in the CHD format.</summary>
internal static class ChdFile
{
    private const uint GdRomTag = 0x43484744; // CHGD
    private const uint OldGdRomTag = 0x43484754; // CHGT

    /// <summary>True for GD-ROM images. Only the Dreamcast and the arcade systems based on it use this disc type.</summary>
    public static bool IsGdRom(Stream stream) => ReadTags(stream).Any(tag => tag is GdRomTag or OldGdRomTag);

    private static IEnumerable<uint> ReadTags(Stream stream)
    {
        const int maximumEntries = 200;
        var header = new byte[64];
        if (SectorReader.ReadAt(stream, 0, header) < header.Length)
            yield break;

        var version = BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(12));
        var position = version >= 5 ? BinaryPrimitives.ReadUInt64BigEndian(header.AsSpan(48))
            : version >= 3 ? BinaryPrimitives.ReadUInt64BigEndian(header.AsSpan(36)) : 0;

        // Every entry: tag, flags and length, position of the next entry.
        var entry = new byte[16];
        for (var i = 0; i < maximumEntries && position > 0 && position < (ulong)stream.Length; i++)
        {
            if (SectorReader.ReadAt(stream, (long)position, entry) < entry.Length)
                yield break;

            yield return BinaryPrimitives.ReadUInt32BigEndian(entry);
            position = BinaryPrimitives.ReadUInt64BigEndian(entry.AsSpan(8));
        }
    }
}
