using System.IO;
using System.IO.MemoryMappedFiles;
using System.Windows.Media;
using LibOrbisPkg.PFS;
using LibOrbisPkg.PKG;
using LibOrbisPkg.Util;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Localization;
using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>A PS4 package file. Reads its description and extracts its content for shadPS4.</summary>
internal sealed class Ps4Package : GamePackage
{
    /// <summary>Homebrew and backup packages use this passcode. Packages from the store have a secret one.</summary>
    private const string DefaultPasscode = "00000000000000000000000000000000";

    private readonly MemoryMappedFile _file;
    private readonly MemoryMappedViewStream _stream;
    private readonly Pkg _package;
    private byte[]? _key;

    /// <exception cref="InvalidDataException">The package is damaged.</exception>
    public Ps4Package(string path) : base(path)
    {
        _file = MemoryMappedFile.CreateFromFile(path, FileMode.Open, null, 0, MemoryMappedFileAccess.Read);
        MemoryMappedViewStream? stream = null;
        try
        {
            _stream = stream = _file.CreateViewStream(0, 0, MemoryMappedFileAccess.Read);
            _package = new PkgReader(stream).ReadPkg();
            if (_package.Header.package_size > (ulong)Size)
                throw new InvalidDataException(Loc.T("Pkg.Damaged"));
        }
        catch (Exception e)
        {
            // A damaged package would stay locked otherwise.
            stream?.Dispose();
            _file.Dispose();
            if (e is IOException or InvalidDataException or UnauthorizedAccessException)
                throw;
            throw new InvalidDataException(Loc.T("Pkg.Damaged"), e);
        }

        if (_package.ParamSfo?.ParamSfo is not { } sfo)
        {
            Dispose();
            throw new InvalidDataException(Loc.T("Pkg.Damaged"));
        }

        var information = GameMetadata.FromSfo(sfo);
        ContentId = _package.Header.content_id.TrimEnd('\0');
        TitleId = information.TitleId.Length > 0 ? information.TitleId : ContentId.Split('-', '_').ElementAtOrDefault(1) ?? string.Empty;
        Title = information.Title.Length > 0 ? information.Title : Path.GetFileNameWithoutExtension(path);
        Version = information.Version;

        var category = sfo["CATEGORY"]?.ToString() ?? string.Empty;
        Kind = category.StartsWith("ac", StringComparison.Ordinal) ? PackageKind.AddOn
            : category.StartsWith("gp", StringComparison.Ordinal) ? PackageKind.Update
            : PackageKind.Game;
        try
        {
            CheckIds();
        }
        catch (InvalidDataException)
        {
            Dispose();
            throw;
        }
    }

    public override string Platform => GamePlatform.Ps4;

    public override Emulator Emulator => EmulatorCatalog.ShadPs4;

    public override string TargetFolder => Kind switch
    {
        PackageKind.Update => Path.Combine(EmulatorCatalog.ShadPs4.GamesFolder, $"{TitleId}-UPDATE"),
        PackageKind.AddOn => Path.Combine(EmulatorCatalog.ShadPs4.AddOnFolder, TitleId, Label),
        _ => GameFolder
    };

    public override string GameFolder => Path.Combine(EmulatorCatalog.ShadPs4.GamesFolder, TitleId);

    public override bool NeedsGameFirst => true;

    public override ImageSource? ReadIcon() =>
        _package.Metas.Metas.FirstOrDefault(entry => entry.id == EntryId.ICON0_PNG) is { } icon ? Images.FromBytes(ReadEntry(icon)) : null;

    public override bool Unlock() => (_key ??= FindKey()) is not null;

    /// <summary>Key of the content, or null for packages that only a real console can open.</summary>
    private byte[]? FindKey()
    {
        if (_package.EntryKeys is null)
            return null;
        if (_package.CheckPasscode(DefaultPasscode))
            return Crypto.ComputeKeys(_package.Header.content_id, DefaultPasscode, 1);

        var key = _package.ImageKey is null ? null : _package.GetEkpfs();
        return key is not null && _package.CheckEkpfs(key) ? key : null;
    }

    public override Task ExtractAsync(string folder, Action<long, long> progress, CancellationToken stop)
    {
        Extract(folder, _key ?? throw new InvalidOperationException(), progress, stop);
        return Task.CompletedTask;
    }

    private void Extract(string folder, byte[] key, Action<long, long> progress, CancellationToken stop)
    {
        Directory.CreateDirectory(folder);
        ExtractInformation(Path.Combine(folder, "sce_sys"));

        // Add-ons that only unlock something have no files.
        var header = _package.Header;
        if (header.pfs_image_count == 0 || header.pfs_image_size == 0)
            return;

        using var image = _file.CreateViewAccessor((long)header.pfs_image_offset, (long)header.pfs_image_size, MemoryMappedFileAccess.Read);
        var outer = new PfsReader(image, header.pfs_flags, key);
        var content = outer.GetFile("pfs_image.dat") ?? throw new InvalidDataException(Loc.T("Pkg.Damaged"));
        using var unpacked = new PFSCReader(content.GetView());
        var files = new PfsReader(unpacked).GetAllFiles().ToArray();
        var total = files.Sum(SizeOf);
        DriveSpace.Check(folder, total);

        long extracted = 0;
        var buffer = new byte[1024 * 1024];
        foreach (var file in files)
        {
            var path = PathOf(folder, file.FullName);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            using var output = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 0);
            var size = SizeOf(file);
            output.SetLength(size);
            var isCompressed = file.flags.HasFlag(InodeFlags.compressed);
            var reader = isCompressed ? new PFSCReader(file.GetView()) : file.GetView();
            for (long position = 0; position < size;)
            {
                stop.ThrowIfCancellationRequested();
                var count = (int)Math.Min(buffer.Length, size - position);
                reader.Read(position, buffer, 0, count);
                output.Write(buffer, 0, count);
                position += count;
                extracted += count;
                progress(extracted, total);
            }
        }
    }

    public override void Dispose()
    {
        _stream.Dispose();
        _file.Dispose();
    }

    /// <summary>Pictures, trophies and PARAM.SFO are stored next to the game image.</summary>
    private void ExtractInformation(string folder)
    {
        foreach (var entry in _package.Metas.Metas)
        {
            // Names with a dot at the start are tables of the package itself.
            if (!EntryNames.IdToName.TryGetValue(entry.id, out var name) || name.StartsWith('.') || entry.DataSize == 0)
                continue;

            var data = ReadEntry(entry);
            if (entry.Encrypted)
            {
                // Only this key is known. The other files are not needed to play.
                if (entry.KeyIndex != 3)
                    continue;
                data = Entry.Decrypt(data, _package, entry)[..(int)entry.DataSize];
            }

            var path = PathOf(folder, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, data);
        }
    }

    /// <summary>Encrypted files are filled up to full blocks of 16 bytes.</summary>
    private byte[] ReadEntry(MetaEntry entry)
    {
        var data = new byte[entry.Encrypted ? (entry.DataSize + 15) & ~15u : entry.DataSize];
        _stream.Position = entry.DataOffset;
        _stream.ReadExactly(data);
        return data;
    }

    /// <summary>Names inside a package must not lead out of the target folder.</summary>
    private static string PathOf(string folder, string name)
    {
        const string root = "uroot/";
        name = name.TrimStart('/');
        if (name.StartsWith(root, StringComparison.Ordinal))
            name = name[root.Length..];

        var path = Path.GetFullPath(Path.Combine(folder, name));
        return InstalledPrograms.IsBelow(path, folder) ? path : throw new InvalidDataException(Loc.T("Pkg.Damaged"));
    }

    private static long SizeOf(PfsReader.File file) => file.flags.HasFlag(InodeFlags.compressed) ? file.compressed_size : file.size;
}
