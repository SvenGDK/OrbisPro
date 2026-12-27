using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;

namespace OrbisPro.Services;

/// <summary>Reads the 2048 data bytes of single sectors from a disc or a disc image.</summary>
internal abstract class SectorReader
{
    public const int SectorSize = 2048;

    /// <summary>Returns the data of a sector, or an empty array behind the end of the disc.</summary>
    public abstract byte[] Read(long sector);

    /// <summary>Creates a reader for a data track that begins at the given position of the stream.</summary>
    public static SectorReader ForTrack(Stream stream, long start = 0)
    {
        // Disc drives only accept reads of whole sectors, so the first sector is read completely.
        var header = new byte[SectorSize];
        var length = ReadAt(stream, start, header);

        // Raw images start every sector with a synchronisation pattern: 00 FF FF ... FF 00.
        var isRaw = length >= 16 && header[0] == 0 && header[11] == 0 && header.AsSpan(1, 10).IndexOfAnyExcept((byte)0xFF) < 0;
        return isRaw
            ? new TrackReader(stream, start, 2352, header[15] == 2 ? 24 : 16)
            : new TrackReader(stream, start, SectorSize, 0);
    }

    /// <summary>Creates a reader for a compressed image (.cso), or returns null for other formats.</summary>
    public static SectorReader? ForCso(Stream stream)
    {
        var header = new byte[0x18];
        if (ReadAt(stream, 0, header) < header.Length || !header.AsSpan(0, 4).SequenceEqual("CISO"u8))
            return null;

        var blockSize = BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(0x10));
        return blockSize is >= SectorSize and <= 1 << 20 && blockSize % SectorSize == 0
            ? new CsoReader(stream, (int)blockSize, header[0x15])
            : null;
    }

    /// <summary>Returns the number of bytes read. Positions behind the end return 0.</summary>
    public static int ReadAt(Stream stream, long position, byte[] buffer)
    {
        try
        {
            stream.Position = position;
            return stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
        }
        catch (IOException)
        {
            return 0;
        }
    }

    private sealed class TrackReader(Stream stream, long start, int sectorSize, int dataOffset) : SectorReader
    {
        public override byte[] Read(long sector)
        {
            var buffer = new byte[SectorSize];
            return ReadAt(stream, start + sector * sectorSize + dataOffset, buffer) == buffer.Length ? buffer : [];
        }
    }

    private sealed class CsoReader(Stream stream, int blockSize, int alignment) : SectorReader
    {
        private const int IndexStart = 0x18;
        private const uint PlainFlag = 0x80000000;

        public override byte[] Read(long sector)
        {
            var block = sector * SectorSize / blockSize;
            var index = new byte[8];
            if (ReadAt(stream, IndexStart + block * 4, index) < index.Length)
                return [];

            var first = BinaryPrimitives.ReadUInt32LittleEndian(index);
            var next = BinaryPrimitives.ReadUInt32LittleEndian(index.AsSpan(4));
            var position = (long)(first & ~PlainFlag) << alignment;
            var length = ((long)(next & ~PlainFlag) << alignment) - position;
            if (length <= 0 || length > blockSize * 2L)
                return [];

            var data = new byte[length];
            if (ReadAt(stream, position, data) == 0)
                return [];

            var content = data;
            if ((first & PlainFlag) == 0)
            {
                content = new byte[blockSize];
                try
                {
                    using var deflate = new DeflateStream(new MemoryStream(data), CompressionMode.Decompress);
                    deflate.ReadAtLeast(content, content.Length, throwOnEndOfStream: false);
                }
                catch (InvalidDataException)
                {
                    return [];
                }
            }

            var offset = (int)(sector * SectorSize % blockSize);
            return offset + SectorSize <= content.Length ? content.AsSpan(offset, SectorSize).ToArray() : [];
        }
    }
}
