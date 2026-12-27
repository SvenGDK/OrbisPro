using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <param name="Start">First sector of the track.</param>
internal readonly record struct DiscTrack(int Number, long Start, bool IsData);

/// <summary>Direct access to a disc drive.</summary>
internal static class OpticalDrive
{
    private const uint GetAddress = 0x00041018;
    private const uint EjectMedia = 0x002D4808;
    private const uint ReadTableOfContents = 0x00024000;
    private const uint AllowExtendedAccess = 0x00090083;
    private const uint PassCommand = 0x0004D014;

    /// <summary>Size of a complete sector with synchronisation and error correction.</summary>
    public const int RawSectorSize = 2352;

    /// <summary>Most drives accept up to 64 KB per command.</summary>
    public const int MaximumSectors = 26;

    /// <summary>Number of the entry that marks the end of the last track.</summary>
    public const int LeadOut = 0xAA;

    [StructLayout(LayoutKind.Sequential)]
    private struct ScsiAddress
    {
        public int Length;
        public byte Port;
        public byte Path;
        public byte Target;
        public byte Unit;
    }

    /// <summary>SCSI_PASS_THROUGH_DIRECT followed by the buffer for error details.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private unsafe struct ScsiCommand
    {
        public ushort Length;
        public byte Status;
        public byte Path;
        public byte Target;
        public byte Unit;
        public byte CommandLength;
        public byte SenseLength;
        public byte Direction;
        public uint DataLength;
        public uint Timeout;
        public void* Data;
        public uint SenseOffset;
        public fixed byte Command[16];
        public uint Padding;
        public fixed byte Sense[32];
    }

    /// <summary>Opens the drive for reading, for example "E:\".</summary>
    /// <exception cref="IOException">The drive is empty or used by another program.</exception>
    public static SafeFileHandle Open(string root, bool write = false) =>
        File.OpenHandle($@"\\.\{root[..2]}", FileMode.Open, write ? FileAccess.ReadWrite : FileAccess.Read, FileShare.ReadWrite);

    /// <summary>Windows normally hides the area behind the file system. Discs with audio tracks need it.</summary>
    public static unsafe void AllowCompleteAccess(SafeFileHandle drive) =>
        Native.DeviceIoControl(drive, AllowExtendedAccess, null, 0, null, 0, out _, 0);

    /// <summary>All tracks of the disc. The last entry has the number <see cref="LeadOut"/> and marks the end.</summary>
    public static unsafe IReadOnlyList<DiscTrack> ReadTracks(SafeFileHandle drive)
    {
        const int headerSize = 4, entrySize = 8, pregap = 150;
        const byte dataFlag = 4;

        var buffer = stackalloc byte[headerSize + 100 * entrySize];
        if (!Native.DeviceIoControl(drive, ReadTableOfContents, null, 0, buffer, headerSize + 100 * entrySize, out var length, 0))
            return [];

        var tracks = new List<DiscTrack>();
        for (var entry = headerSize; entry + entrySize <= length; entry += entrySize)
        {
            // Bytes: reserved, control, track number, reserved, hour, minute, second, frame
            var number = buffer[entry + 2];
            if (number == 0)
                break;

            var start = (buffer[entry + 5] * 60 + buffer[entry + 6]) * 75 + buffer[entry + 7] - pregap;
            tracks.Add(new DiscTrack(number, start, (buffer[entry + 1] & dataFlag) != 0));
            if (number == LeadOut)
                break;
        }

        return tracks;
    }

    /// <summary>
    /// Reads complete sectors of data and audio tracks with the command READ CD. The drive must be opened for writing,
    /// because Windows only accepts direct commands then.
    /// </summary>
    /// <param name="buffer">Memory for <paramref name="count"/> sectors, aligned to 4096 bytes.</param>
    /// <returns>False when the drive reports an error.</returns>
    public static unsafe bool ReadRaw(SafeFileHandle drive, long sector, int count, byte* buffer)
    {
        const byte readCd = 0xBE, completeSector = 0xF8, dataIn = 1;
        const uint timeoutSeconds = 30;

        var command = new ScsiCommand
        {
            CommandLength = 12,
            SenseLength = 32,
            Direction = dataIn,
            DataLength = (uint)(count * RawSectorSize),
            Timeout = timeoutSeconds,
            Data = buffer
        };

        // The error details follow directly after the structure that Windows expects.
        command.SenseOffset = (uint)(command.Sense - (byte*)&command);
        command.Length = (ushort)command.SenseOffset;
        command.Command[0] = readCd;
        command.Command[2] = (byte)(sector >> 24);
        command.Command[3] = (byte)(sector >> 16);
        command.Command[4] = (byte)(sector >> 8);
        command.Command[5] = (byte)sector;
        command.Command[6] = (byte)(count >> 16);
        command.Command[7] = (byte)(count >> 8);
        command.Command[8] = (byte)count;
        command.Command[9] = completeSector;
        return Native.DeviceIoControl(drive, PassCommand, &command, sizeof(ScsiCommand), &command, sizeof(ScsiCommand), out _, 0) && command.Status == 0;
    }

    /// <summary>SCSI address of the drive, or null when Windows does not tell it.</summary>
    public static unsafe (int Port, int Target, int Unit)? ReadAddress(string root)
    {
        try
        {
            using var drive = Open(root);
            ScsiAddress address;
            return Native.DeviceIoControl(drive, GetAddress, null, 0, &address, sizeof(ScsiAddress), out _, 0)
                ? (address.Port, address.Target, address.Unit)
                : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"The address of drive {root} could not be read", e);
            return null;
        }
    }

    public static unsafe bool Eject(string root)
    {
        try
        {
            using var drive = Open(root);
            return Native.DeviceIoControl(drive, EjectMedia, null, 0, null, 0, out _, 0);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"Drive {root} could not be opened", e);
            return false;
        }
    }
}
