using System.Buffers.Binary;
using System.IO;
using System.Text.RegularExpressions;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>Result of looking into a game file.</summary>
/// <param name="Path">File that is started. For a folder this is the program inside.</param>
/// <param name="Platform">Console, or null when the content does not tell it.</param>
/// <param name="Candidates">Consoles the user can choose from when <paramref name="Platform"/> is null.</param>
internal sealed record GameFileInfo(string Path, string? Platform, string Title, string GameId, IReadOnlyList<string> Candidates);

/// <summary>Finds out for which console a file or folder was made.</summary>
internal static partial class GameFile
{
    /// <summary>File types that belong to exactly one console.</summary>
    private static readonly Dictionary<string, string> PlatformByExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        [".nes"] = GamePlatform.Nes, [".fds"] = GamePlatform.Nes, [".unf"] = GamePlatform.Nes, [".unif"] = GamePlatform.Nes,
        [".smc"] = GamePlatform.Snes, [".sfc"] = GamePlatform.Snes, [".swc"] = GamePlatform.Snes, [".fig"] = GamePlatform.Snes,
        [".gb"] = GamePlatform.GameBoy, [".gbc"] = GamePlatform.GameBoy, [".cgb"] = GamePlatform.GameBoy,
        [".gba"] = GamePlatform.GameBoyAdvance, [".agb"] = GamePlatform.GameBoyAdvance,
        [".vb"] = GamePlatform.VirtualBoy, [".vboy"] = GamePlatform.VirtualBoy,
        [".sms"] = GamePlatform.MasterSystem, [".sg"] = GamePlatform.MasterSystem, [".sc"] = GamePlatform.MasterSystem, [".gg"] = GamePlatform.GameGear,
        [".gen"] = GamePlatform.MegaDrive, [".md"] = GamePlatform.MegaDrive, [".smd"] = GamePlatform.MegaDrive, [".32x"] = GamePlatform.Sega32X,
        [".pce"] = GamePlatform.PcEngine, [".sgx"] = GamePlatform.PcEngine,
        [".ngp"] = GamePlatform.NeoGeoPocket, [".ngc"] = GamePlatform.NeoGeoPocket, [".lnx"] = GamePlatform.Lynx,
        [".ws"] = GamePlatform.WonderSwan, [".wsc"] = GamePlatform.WonderSwan,
        [".cdi"] = GamePlatform.Dreamcast, [".gdi"] = GamePlatform.Dreamcast,
        [".dol"] = GamePlatform.GameCube, [".wad"] = GamePlatform.Wii,
        [".pbp"] = GamePlatform.Psp, [".vpk"] = GamePlatform.PsVita, [".self"] = GamePlatform.Ps3,
        [".xex"] = GamePlatform.Xbox360
    };

    /// <summary>Disc images. Their content decides.</summary>
    private static readonly HashSet<string> DiscExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".iso", ".img", ".mdf", ".mds", ".nrg", ".cue", ".ccd", ".toc", ".m3u", ".chd", ".cso", ".zso", ".ecm", ".dump",
        ".gcm", ".gcz", ".tgc", ".wbfs", ".ciso", ".wia", ".rvz"
    };

    /// <summary>These formats have a clear signature. Files without it only share the extension, such as compiled shaders (.cso).</summary>
    private static readonly HashSet<string> SignedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".cso", ".gcm", ".gcz", ".tgc", ".wbfs", ".ciso", ".wia", ".rvz"
    };

    /// <summary>True when an emulator can open the file type. The content is not checked.</summary>
    public static bool IsGameFile(string path)
    {
        var extension = Path.GetExtension(path);
        return PlatformByExtension.ContainsKey(extension) || DiscExtensions.Contains(extension) || GameContainer.IsContainer(path)
               || extension.Equals(".bin", StringComparison.OrdinalIgnoreCase) || extension.Equals(".elf", StringComparison.OrdinalIgnoreCase)
               || IsCompressedImage(path) || HasXboxPackageName(path) && IsXboxPackage(path);
    }

    /// <summary>PCSX2 opens images such as "Game.iso.gz". Other files with this ending are usual archives.</summary>
    private static bool IsCompressedImage(string path) =>
        path.EndsWith(".iso.gz", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".bin.gz", StringComparison.OrdinalIgnoreCase);

    /// <summary>The names of downloaded Xbox 360 games are long numbers without an extension, for example "4D5307D20000...".</summary>
    private static bool HasXboxPackageName(string path) =>
        Path.GetFileName(path) is { Length: >= 8 } name && name.All(character => character is >= '0' and <= '9' or >= 'A' and <= 'F');

    /// <summary>Returns null when the file or folder is not a game.</summary>
    public static GameFileInfo? Inspect(string path)
    {
        if (Directory.Exists(path))
            return InspectFolder(path);

        var extension = Path.GetExtension(path);
        if (PlatformByExtension.TryGetValue(extension, out var platform))
        {
            // Text files in the Markdown format use the extension of Mega Drive games.
            return extension.Equals(".md", StringComparison.OrdinalIgnoreCase) && !ReadStart(path, 1024).Contains((byte)0) ? null : Create(path, platform);
        }

        if (GameContainer.IsContainer(path))
            return FromContainer(path);

        if (DiscExtensions.Contains(extension))
            return FromDisc(path, extension);

        if (extension.Equals(".elf", StringComparison.OrdinalIgnoreCase))
            return Create(path, InspectElf(path)) ?? Unknown(path, extension);

        if (extension.Equals(".bin", StringComparison.OrdinalIgnoreCase))
            return InspectProgramOfFolder(path) ?? Create(path, InspectSegaRom(path)) ?? FromDisc(path, extension);

        if (IsCompressedImage(path))
            return new GameFileInfo(path, GamePlatform.Ps2, CleanTitle(Path.ChangeExtension(path, null)), "", []);

        // Downloaded Xbox 360 games have no file extension.
        return extension.Length == 0 && IsXboxPackage(path) ? Create(path, GamePlatform.Xbox360) : null;
    }

    /// <summary>
    /// "Gran Turismo 4 (Europe) [!].iso" becomes "Gran Turismo 4". The number of a disc stays, because the discs
    /// of a game are separate entries.
    /// </summary>
    public static string CleanTitle(string path)
    {
        var name = Path.GetFileNameWithoutExtension(path);

        // Images for xemu are often called "Game.xiso.iso".
        const string xiso = ".xiso";
        if (name.EndsWith(xiso, StringComparison.OrdinalIgnoreCase))
            name = name[..^xiso.Length];

        if (GeneralName().Match(name) is not { Success: true } general)
            return CleanName(name);

        // "Game\DVD1.iso" and "Game\Disc 1\game.iso": only the folder has the name of the game.
        var number = general.Groups["number"].Value;
        var folder = Path.GetDirectoryName(path);
        while (DiscFolder().Match(Path.GetFileName(folder) ?? string.Empty) is { Success: true } disc)
        {
            number = disc.Groups["number"].Value;
            folder = Path.GetDirectoryName(folder);
        }

        if (Path.GetFileName(folder) is not { Length: > 0 } game)
            return CleanName(name);

        var title = CleanName(game);
        return number.TrimStart('0') is { Length: > 0 } digits && !DiscNumber().IsMatch(title) ? $"{title} (Disc {digits})" : title;
    }

    private static string CleanName(string name)
    {
        name = name.Replace('_', ' ');
        var disc = DiscNumber().Match(name);
        var clean = Remarks().Replace(name, " ").Trim();
        var title = string.Join(' ', (clean.Length > 0 ? clean : name).Split(' ', StringSplitOptions.RemoveEmptyEntries));

        // File collections write "Simpsons, The - Hit & Run", so the names are sorted correctly.
        if (Article().Match(title) is { Success: true } article)
            title = $"{article.Groups["article"].Value} {article.Groups["name"].Value}{article.Groups["rest"].Value}";
        return disc.Success ? $"{title} ({disc.Groups["disc"].Value})" : title;
    }

    private static GameFileInfo? InspectFolder(string folder)
    {
        if (GameMetadata.FindPs3Executable(folder) is { } ps3)
            return FromFolder(folder, ps3, GamePlatform.Ps3);
        if (GameMetadata.FindSystemFolderGame(folder) is var (platform, executable))
            return FromFolder(folder, executable, platform);

        if (GameMetadata.FindPspExecutable(folder) is { } psp)
            return FromFolder(folder, psp, GamePlatform.Psp);

        var homebrew = Path.Combine(folder, "EBOOT.PBP");
        return File.Exists(homebrew) ? new GameFileInfo(homebrew, GamePlatform.Psp, Path.GetFileName(folder), "", []) : null;
    }

    /// <summary>EBOOT.BIN is the program of extracted PlayStation games.</summary>
    private static GameFileInfo? InspectProgramOfFolder(string path) =>
        Path.GetFileName(path).Equals("eboot.bin", StringComparison.OrdinalIgnoreCase)
            ? InspectFolder(GameMetadata.GameFolderOf(path) ?? Path.GetDirectoryName(path)!)
            : null;

    private static GameFileInfo FromFolder(string folder, string executable, string platform)
    {
        var information = GameMetadata.ReadFor(executable);
        var title = information?.Title is { Length: > 0 } name ? name : Path.GetFileName(folder);
        return new GameFileInfo(executable, platform, title, information?.TitleId ?? "", []);
    }

    /// <summary>One file with a complete game folder: ZArchive files of Xbox 360, PS4 and PS5 games, and exFAT images of PS5 games.</summary>
    private static GameFileInfo? FromContainer(string path)
    {
        if (GameMetadata.ReadContainer(path) is not var (platform, description))
            return null;

        var title = description?.Title is { Length: > 0 } name ? name : CleanTitle(path);
        return new GameFileInfo(path, platform, title, description?.TitleId ?? "", []);
    }

    private static GameFileInfo? FromDisc(string path, string extension)
    {
        if (DiscImage.Inspect(path) is not { } disc)
            return SignedExtensions.Contains(extension) ? null : Unknown(path, extension);

        // The names of image files are usually better than the short names stored on old discs.
        var title = disc.Title.Length > 0 && disc.Platform is GamePlatform.Ps3 or GamePlatform.Psp ? disc.Title : CleanTitle(path);
        return new GameFileInfo(path, disc.Platform, title, disc.GameId, []);
    }

    private static GameFileInfo? Create(string path, string? platform) =>
        platform is null ? null : new GameFileInfo(path, platform, CleanTitle(path), "", []);

    private static GameFileInfo? Unknown(string path, string extension)
    {
        string[] candidates =
        [
            .. EmulatorCatalog.All
                .Where(emulator => emulator.Extensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                .SelectMany(emulator => emulator.Platforms).Distinct()
        ];
        return candidates.Length == 0 ? null : new GameFileInfo(path, null, CleanTitle(path), "", candidates);
    }

    /// <summary>The processor of an ELF file tells the console.</summary>
    private static string? InspectElf(string path)
    {
        const ushort mips = 8, powerPc = 20, powerPc64 = 21, arm = 40, x64 = 62;
        const uint pspFlags = 0x10A23000;
        const byte ps5Interface = 2;

        var header = ReadStart(path, 0x34);
        if (header.Length < 0x34 || !header.AsSpan(0, 4).SequenceEqual((ReadOnlySpan<byte>)[0x7F, (byte)'E', (byte)'L', (byte)'F']))
            return null;

        var isLittleEndian = header[5] == 1;
        var machine = isLittleEndian ? BinaryPrimitives.ReadUInt16LittleEndian(header.AsSpan(18)) : BinaryPrimitives.ReadUInt16BigEndian(header.AsSpan(18));
        return machine switch
        {
            mips => (BinaryPrimitives.ReadUInt32LittleEndian(header.AsSpan(0x24)) & 0xFFFFF000) == pspFlags ? GamePlatform.Psp : GamePlatform.Ps2,
            powerPc => GamePlatform.GameCube,
            powerPc64 => GamePlatform.Ps3,
            arm => GamePlatform.PsVita,
            x64 => header[8] == ps5Interface ? GamePlatform.Ps5 : GamePlatform.Ps4,
            _ => null
        };
    }

    private static string? InspectSegaRom(string path)
    {
        var header = ReadStart(path, 0x110);
        if (header.Length < 0x110)
            return null;

        var name = System.Text.Encoding.ASCII.GetString(header, 0x100, 16);
        return name.Contains("SEGA 32X", StringComparison.Ordinal) ? GamePlatform.Sega32X
            : name.Contains("SEGA MEGA", StringComparison.Ordinal) || name.Contains("SEGA GENESIS", StringComparison.Ordinal)
                ? header.AsSpan().StartsWith("SEGADISCSYSTEM"u8) ? GamePlatform.MegaCd : GamePlatform.MegaDrive
                : null;
    }

    private static bool IsXboxPackage(string path)
    {
        var start = ReadStart(path, 4);
        return start.AsSpan().SequenceEqual("CON "u8) || start.AsSpan().SequenceEqual("LIVE"u8) || start.AsSpan().SequenceEqual("PIRS"u8);
    }

    private static byte[] ReadStart(string path, int length)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var buffer = new byte[length];
            return buffer[..stream.ReadAtLeast(buffer, length, throwOnEndOfStream: false)];
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"{path} could not be read", e);
            return [];
        }
    }

    [GeneratedRegex(@"^(?:dvd|cd|disc|disk|game|image|iso|rom)[ _-]?(?<number>\d{0,2})$", RegexOptions.IgnoreCase)]
    private static partial Regex GeneralName();

    [GeneratedRegex(@"\([^)]*\)|\[[^\]]*\]")]
    private static partial Regex Remarks();

    [GeneratedRegex(@"^(?<name>[^,]+), (?<article>The|A|An|Der|Die|Das|Le|La|Les|L'|El|Los|Las|Il)(?<rest> - .*)?$")]
    private static partial Regex Article();

    [GeneratedRegex(@"^(?:dvd|cd|disc|disk)[ _-]?(?<number>\d{1,2})$", RegexOptions.IgnoreCase)]
    private static partial Regex DiscFolder();

    [GeneratedRegex(@"[(\[](?<disc>(?:Disc|Disk|CD|DVD)\s*\w{1,2})(?:\s+of\s+\w{1,2})?[)\]]", RegexOptions.IgnoreCase)]
    private static partial Regex DiscNumber();
}
