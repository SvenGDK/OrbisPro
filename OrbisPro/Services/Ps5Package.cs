using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Media;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Localization;
using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>
/// A PS5 package file. Its description and pictures are readable. SharpEmu extracts the game, which only works with
/// packages that were not encrypted for a real console.
/// </summary>
internal sealed partial class Ps5Package : GamePackage
{
    private const uint DescriptionEntry = 0x2000, IconEntry = 0x1200, UpdateFlag = 0x40000000;
    private const int EntrySize = 32, LargestEntry = 64 * 1024 * 1024;

    /// <summary>Add-ons without files only unlock something in the game.</summary>
    private const int SizeWithoutFiles = 2 * 1024 * 1024;

    private readonly bool _isReadable;
    private readonly byte[] _description;
    private readonly byte[]? _icon;

    /// <exception cref="InvalidDataException">The package is damaged.</exception>
    public Ps5Package(string path) : base(path)
    {
        using var file = File.OpenRead(path);
        var header = Read(file, 0, 0x100);
        _isReadable = header[5] == 0 && !IsEncrypted(file, BinaryPrimitives.ReadInt64LittleEndian(header.AsSpan(0x20)));

        var information = BinaryPrimitives.ReadInt64LittleEndian(header.AsSpan(0x58));
        var table = Read(file, information, 0x80);
        if (!table.AsSpan().StartsWith("\u007FCNT"u8))
            throw new InvalidDataException(Loc.T("Pkg.Damaged"));

        var count = Math.Min(BinaryPrimitives.ReadUInt32BigEndian(table.AsSpan(0x10)), 4096);
        var entries = Read(file, information + BinaryPrimitives.ReadUInt32BigEndian(table.AsSpan(0x18)), (int)count * EntrySize);
        _description = ReadEntry(DescriptionEntry) ?? throw new InvalidDataException(Loc.T("Pkg.Damaged"));
        _icon = ReadEntry(IconEntry);

        var parameters = Ps5Parameters.Read(_description, path) ?? throw new InvalidDataException(Loc.T("Pkg.Damaged"));
        if (parameters.Content == Ps5Content.Application)
            throw new InvalidDataException(Loc.T("Pkg.NotSupported"));

        ContentId = parameters.ContentId.Length > 0 ? parameters.ContentId : Encoding.ASCII.GetString(table, 0x40, 0x24).TrimEnd('\0');
        TitleId = parameters.TitleId.Length > 0 ? parameters.TitleId : ContentId.Split('-', '_').ElementAtOrDefault(1) ?? string.Empty;
        Title = parameters.Title.Length > 0 ? parameters.Title : Path.GetFileNameWithoutExtension(path);
        Version = parameters.Version;
        Kind = parameters.Content == Ps5Content.AddOn ? PackageKind.AddOn
            : (BinaryPrimitives.ReadUInt32BigEndian(table.AsSpan(0x78)) & UpdateFlag) != 0 ? PackageKind.Update
            : PackageKind.Game;
        CheckIds();

        byte[]? ReadEntry(uint id)
        {
            const uint encrypted = 0x80000000;
            for (var offset = 0; offset < entries.Length; offset += EntrySize)
            {
                if (Number(0) != id || (Number(8) & encrypted) != 0)
                    continue;
                return Number(20) is > 0 and <= LargestEntry and var size ? Read(file, information + Number(16), (int)size) : null;

                uint Number(int field) => BinaryPrimitives.ReadUInt32BigEndian(entries.AsSpan(offset + field));
            }

            return null;
        }
    }

    public override string Platform => GamePlatform.Ps5;

    public override Emulator Emulator => EmulatorCatalog.SharpEmu;

    public override string GameFolder => Path.Combine(EmulatorCatalog.SharpEmu.GamesFolder, TitleId);

    /// <summary>
    /// Both emulators find the description of an add-on in a folder with its name. SharpEmu can also open whole packages. An
    /// update consists of complete files, which replace those of the game, because KytyPS5 only knows one folder for a game.
    /// </summary>
    public override string TargetFolder => Kind == PackageKind.AddOn
        ? Path.Combine(EmulatorCatalog.SharpEmu.AddOnFolder(TitleId), HasFiles ? ContentId : Label)
        : GameFolder;

    /// <summary>PS5 games can be in any folder, and the emulators find their add-ons nevertheless.</summary>
    public override bool NeedsGameFirst => Kind == PackageKind.Update;

    private bool HasFiles => Size > SizeWithoutFiles;

    public override ImageSource? ReadIcon() => _icon is null ? null : Images.FromBytes(_icon);

    public override bool Unlock() => _isReadable;

    /// <summary>Packages for real consoles are encrypted with a secret key. The others name the key that everybody knows.</summary>
    /// <param name="offset">Position of the file system with the game.</param>
    private static bool IsEncrypted(FileStream file, long offset)
    {
        const int modeOffset = 0x1C, encryptedMode = 4, keyOffset = 0x370, keySize = 16;
        var start = Read(file, offset, keyOffset + keySize);
        return (start[modeOffset] & encryptedMode) != 0 && !start.AsSpan(keyOffset).SequenceEqual("PPRPLAIN-NOAUTH!"u8);
    }

    public override async Task ExtractAsync(string folder, Action<long, long> progress, CancellationToken stop)
    {
        if (Kind == PackageKind.AddOn)
            await CopyAddOnAsync(folder, stop);
        else
            await RunSharpEmuAsync(folder, progress, stop);
    }

    private async Task CopyAddOnAsync(string folder, CancellationToken stop)
    {
        if (HasFiles)
        {
            Directory.CreateDirectory(folder);
            await using var source = File.OpenRead(FilePath);
            await using var target = File.Create(Path.Combine(folder, Path.GetFileName(FilePath)));
            await source.CopyToAsync(target, stop);
            return;
        }

        var system = Path.Combine(folder, "sce_sys");
        Directory.CreateDirectory(system);
        await File.WriteAllBytesAsync(Path.Combine(system, Ps5Parameters.FileName), _description, stop);
        if (_icon is not null)
            await File.WriteAllBytesAsync(Path.Combine(system, "icon0.png"), _icon, stop);
    }

    private async Task RunSharpEmuAsync(string folder, Action<long, long> progress, CancellationToken stop)
    {
        var start = EmulatorCatalog.SharpEmu.CreatePackageStart(FilePath, folder);
        start.RedirectStandardOutput = start.RedirectStandardError = true;
        start.StandardOutputEncoding = start.StandardErrorEncoding = Encoding.UTF8;

        using var process = Process.Start(start) ?? throw new InvalidOperationException();
        var last = string.Empty;
        process.ErrorDataReceived += (_, line) => last = line.Data ?? last;
        process.BeginErrorReadLine();
        try
        {
            while (await process.StandardOutput.ReadLineAsync(stop) is { } line)
            {
                last = line;
                if (Percent().Match(line) is { Success: true } percent)
                    progress(Size * int.Parse(percent.Groups[1].Value, CultureInfo.InvariantCulture) / 100, Size);
            }

            await process.WaitForExitAsync(stop);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync(CancellationToken.None);
            throw;
        }

        if (process.ExitCode != 0 || Kind == PackageKind.Game && !File.Exists(Path.Combine(folder, "eboot.bin")))
        {
            Log.Warn($"SharpEmu could not install {FilePath} (exit code {process.ExitCode}): {last}");
            throw Explain(last, folder);
        }
    }

    /// <summary>SharpEmu knows the size of the unpacked game, and the reason when it cannot read the package.</summary>
    private static IOException Explain(string line, string folder)
    {
        const double gigabyte = 1024 * 1024 * 1024;
        if (SpaceNeeded().Match(line) is { Success: true } space)
            return new IOException(Loc.F("Task.DriveFull", Path.GetPathRoot(Path.GetFullPath(folder)), SizeOf("needed"), SizeOf("free")));

        const string start = "failed: ";
        var reason = line.IndexOf(start, StringComparison.Ordinal) is >= 0 and var index ? line[(index + start.Length)..].Trim() : string.Empty;
        return new IOException(reason.Length > 0 ? Loc.F("Format.Pair", EmulatorCatalog.SharpEmu.Name, reason) : Loc.T("Pkg.Damaged"));

        string SizeOf(string group) => Format.Size((long)(double.Parse(space.Groups[group].Value, CultureInfo.InvariantCulture) * gigabyte));
    }

    private static byte[] Read(FileStream file, long offset, int size)
    {
        if (offset < 0 || offset > file.Length - size)
            throw new InvalidDataException(Loc.T("Pkg.Damaged"));

        var content = new byte[size];
        file.Position = offset;
        file.ReadExactly(content);
        return content;
    }

    [GeneratedRegex(@"\b(\d{1,3})%\s")]
    private static partial Regex Percent();

    [GeneratedRegex(@"need (?<needed>[\d.]+) GB, (?<free>[\d.]+) GB free")]
    private static partial Regex SpaceNeeded();
}
