using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace OrbisPro.Services;

/// <summary>
/// A .zar file. It stores a folder in compressed blocks of 64 KB. The end of the file tells where the tables are, and all
/// numbers begin with the highest byte.
/// </summary>
internal sealed class ZArchive : GameContainer
{
    private const int BlockSize = 64 * 1024, BlocksPerRecord = 16, RecordSize = 8 + BlocksPerRecord * 2, NodeSize = 16, FooterSize = 144;
    private const uint Magic = 0x169F52D6, Version = 0x61BF3A01, FileFlag = 0x80000000;
    private const int LargestTable = 256 * 1024 * 1024;

    private readonly SafeFileHandle _file;
    private readonly (long Offset, long Size) _data, _records;
    private readonly byte[] _names, _nodes;

    public ZArchive(string path)
    {
        _file = File.OpenHandle(path, options: FileOptions.RandomAccess);
        try
        {
            var length = RandomAccess.GetLength(_file);
            var footer = Load(length - FooterSize, FooterSize);
            if (BinaryPrimitives.ReadUInt32BigEndian(footer.AsSpan(140)) != Magic || BinaryPrimitives.ReadUInt32BigEndian(footer.AsSpan(136)) != Version)
                throw new InvalidDataException("This is not a ZArchive file.");

            _data = Section(0);
            _records = Section(1);
            var (names, nodes) = (Section(2), Section(3));
            if (names.Size > LargestTable || nodes.Size is < NodeSize or > LargestTable)
                throw new InvalidDataException("The tables of the archive are damaged.");
            _names = Load(names.Offset, (int)names.Size);
            _nodes = Load(nodes.Offset, (int)nodes.Size);

            (long Offset, long Size) Section(int index)
            {
                var offset = BinaryPrimitives.ReadInt64BigEndian(footer.AsSpan(index * 16));
                var size = BinaryPrimitives.ReadInt64BigEndian(footer.AsSpan(index * 16 + 8));
                return offset >= 0 && size >= 0 && offset <= length - size ? (offset, size) : throw new InvalidDataException("The archive is incomplete.");
            }
        }
        catch
        {
            _file.Dispose();
            throw;
        }
    }

    public override bool Contains(string name) => Find(name) >= 0;

    protected override byte[]? ReadFile(string name, int largestSize)
    {
        var node = Find(name);
        if (node < 0 || !IsFile(node))
            return null;

        var high = Number(node, 3);
        var offset = Number(node, 1) | (long)(high & 0xFFFF) << 32;
        var size = Number(node, 2) | (long)(high >> 16) << 32;
        if (size > largestSize)
            return null;

        var content = new byte[size];
        for (var done = 0; done < content.Length;)
        {
            var (block, start) = Math.DivRem(offset + done, BlockSize);
            var part = LoadBlock(block).AsSpan((int)start);
            part = part[..Math.Min(part.Length, content.Length - done)];
            part.CopyTo(content.AsSpan(done));
            done += part.Length;
        }

        return content;
    }

    public override void Dispose() => _file.Dispose();

    /// <summary>Number of an entry, or -1. Entry 0 is the main folder.</summary>
    private int Find(string name)
    {
        var node = 0;
        foreach (var part in name.Split('/'))
        {
            if (IsFile(node))
                return -1;

            var first = Number(node, 1);
            var count = Math.Min(Number(node, 2), (uint)(_nodes.Length / NodeSize));
            var next = -1;
            for (var i = 0; i < count && next < 0; i++)
            {
                var child = first + i;
                if (child < _nodes.Length / NodeSize && NameOf((int)child).Equals(part, StringComparison.OrdinalIgnoreCase))
                    next = (int)child;
            }

            if (next < 0)
                return -1;
            node = next;
        }

        return node;
    }

    private uint Number(int node, int index) => BinaryPrimitives.ReadUInt32BigEndian(_nodes.AsSpan(node * NodeSize + index * 4));

    private bool IsFile(int node) => (Number(node, 0) & FileFlag) != 0;

    /// <summary>The length in front of a name needs two bytes for more than 127 characters.</summary>
    private string NameOf(int node)
    {
        var offset = (int)(Number(node, 0) & ~FileFlag);
        if (offset + 1 >= _names.Length)
            return string.Empty;

        int length = _names[offset++];
        if (length > 127)
            length = length & 127 | _names[offset++] << 7;
        return offset + length <= _names.Length ? Encoding.UTF8.GetString(_names, offset, length) : string.Empty;
    }

    private byte[] LoadBlock(long block)
    {
        var (record, index) = Math.DivRem(block, BlocksPerRecord);
        if ((record + 1) * RecordSize > _records.Size)
            throw new InvalidDataException("The archive has no such block.");

        // A record has the position of its first block and the sizes of all of them, reduced by one.
        var table = Load(_records.Offset + record * RecordSize, RecordSize);
        var offset = BinaryPrimitives.ReadInt64BigEndian(table);
        for (var i = 0; i < index; i++)
            offset += SizeOf(i);

        var size = SizeOf((int)index);
        if (offset < 0 || offset + size > _data.Size)
            throw new InvalidDataException("A block lies outside of the archive.");

        var stored = Load(_data.Offset + offset, size);
        if (size == BlockSize)
            return stored;

        var result = new byte[BlockSize];
        return ZstandardDecoder.TryDecompress(stored, result, out var written) && written == BlockSize ? result : throw new InvalidDataException("A block is damaged.");

        int SizeOf(int number) => BinaryPrimitives.ReadUInt16BigEndian(table.AsSpan(8 + number * 2)) + 1;
    }

    private byte[] Load(long offset, int size)
    {
        var content = new byte[size];
        for (var done = 0; done < size;)
        {
            var read = offset < 0 ? 0 : RandomAccess.Read(_file, content.AsSpan(done), offset + done);
            if (read == 0)
                throw new EndOfStreamException();
            done += read;
        }

        return content;
    }
}
