using System.Buffers.Binary;
using System.IO;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace OrbisPro.Services;

/// <summary>An image of a drive in the exFAT format that contains the folder of a game.</summary>
internal sealed class ExFatImage : GameContainer
{
    private const int EntrySize = 32, LargestFolder = 16 * 1024 * 1024;
    private const uint FirstCluster = 2, LastCluster = 0xFFFFFFF6;

    private readonly SafeFileHandle _file;
    private readonly long _tableOffset, _dataOffset;
    private readonly int _clusterSize;
    private readonly uint _clusterCount;

    /// <summary>Folder of the game inside of the image. In many images, it is a folder with the ID of the game.</summary>
    private readonly Entry _game;

    /// <param name="IsConnected">The clusters lie one after another and are not in the table.</param>
    private sealed record Entry(string Name, bool IsFolder, uint Cluster, long Size, bool IsConnected);

    public ExFatImage(string path)
    {
        _file = File.OpenHandle(path, options: FileOptions.RandomAccess);
        try
        {
            var start = Load(0, 512);
            if (!start.AsSpan(3, 8).SequenceEqual("EXFAT   "u8))
                throw new InvalidDataException("This is not an exFAT image.");

            int sectorBits = start[108], clusterBits = start[109];
            if (sectorBits is < 9 or > 12 || sectorBits + clusterBits > 25)
                throw new InvalidDataException("The image has an unknown cluster size.");

            _clusterSize = 1 << (sectorBits + clusterBits);
            _tableOffset = (long)Number(80) << sectorBits;
            _dataOffset = (long)Number(88) << sectorBits;
            _clusterCount = Number(92);

            var root = new Entry(string.Empty, IsFolder: true, Number(96), LargestFolder, IsConnected: false);
            var entries = ReadFolder(root);
            _game = HasProgram(entries) ? root : entries.FirstOrDefault(entry => entry.IsFolder && HasProgram(ReadFolder(entry))) ?? root;

            static bool HasProgram(List<Entry> entries) => entries.Any(entry => !entry.IsFolder && entry.Name.Equals("eboot.bin", StringComparison.OrdinalIgnoreCase));

            uint Number(int offset) => BinaryPrimitives.ReadUInt32LittleEndian(start.AsSpan(offset));
        }
        catch
        {
            _file.Dispose();
            throw;
        }
    }

    public override bool Contains(string name) => Find(name) is not null;

    protected override byte[]? ReadFile(string name, int largestSize) =>
        Find(name) is { IsFolder: false } entry && entry.Size <= largestSize ? ReadContent(entry) : null;

    public override void Dispose() => _file.Dispose();

    private Entry? Find(string name)
    {
        Entry? current = _game;
        foreach (var part in name.Split('/'))
        {
            current = current is { IsFolder: true } ? ReadFolder(current).FirstOrDefault(entry => entry.Name.Equals(part, StringComparison.OrdinalIgnoreCase)) : null;
            if (current is null)
                return null;
        }

        return current;
    }

    /// <summary>Every file has an entry of its own, one for its position and some for its name.</summary>
    private List<Entry> ReadFolder(Entry folder)
    {
        const byte end = 0, file = 0x85, position = 0xC0, name = 0xC1;
        const int folderAttribute = 0x10, connectedFlag = 2, charactersPerEntry = 15;

        var data = ReadContent(folder with { Size = Math.Min(folder.Size, LargestFolder) });
        var result = new List<Entry>();
        for (var offset = 0; offset + EntrySize <= data.Length && data[offset] != end;)
        {
            var count = data[offset] == file ? data[offset + 1] : 0;
            var next = offset + (count + 1) * EntrySize;
            if (count >= 2 && next <= data.Length && data[offset + EntrySize] == position)
            {
                var attributes = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(offset + 4));
                var stream = data.AsSpan(offset + EntrySize, EntrySize);
                var text = new StringBuilder();
                for (var part = offset + 2 * EntrySize; part < next && data[part] == name; part += EntrySize)
                    text.Append(Encoding.Unicode.GetString(data, part + 2, charactersPerEntry * 2));
                text.Length = Math.Min(text.Length, stream[3]);

                result.Add(new Entry(text.ToString(), (attributes & folderAttribute) != 0, BinaryPrimitives.ReadUInt32LittleEndian(stream[20..]),
                    BinaryPrimitives.ReadInt64LittleEndian(stream[24..]), (stream[1] & connectedFlag) != 0));
            }

            offset = next;
        }

        return result;
    }

    private byte[] ReadContent(Entry entry)
    {
        using var content = new MemoryStream();
        var cluster = entry.Cluster;
        while (content.Length < entry.Size && cluster >= FirstCluster && cluster <= LastCluster && cluster - FirstCluster < _clusterCount)
        {
            content.Write(Load(_dataOffset + (long)(cluster - FirstCluster) * _clusterSize, (int)Math.Min(_clusterSize, entry.Size - content.Length)));
            cluster = entry.IsConnected ? cluster + 1 : BinaryPrimitives.ReadUInt32LittleEndian(Load(_tableOffset + cluster * 4L, 4));
        }

        return content.ToArray();
    }

    private byte[] Load(long offset, int size)
    {
        var content = new byte[size];
        for (var done = 0; done < size;)
        {
            var read = RandomAccess.Read(_file, content.AsSpan(done), offset + done);
            if (read == 0)
                throw new EndOfStreamException();
            done += read;
        }

        return content;
    }
}
