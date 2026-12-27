using System.IO;
using System.Security.Cryptography;
using System.Text;
using LibOrbisPkg.SFO;
using OrbisPro.Core;
using OrbisPro.Emulators;
using OrbisPro.Models;

namespace OrbisPro.Services;

/// <summary>Reads titles and pictures from extracted PlayStation games.</summary>
internal static class GameMetadata
{
    private const string SystemFolder = "sce_sys";
    private const int LargestPicture = 64 * 1024 * 1024;

    /// <summary>What a game tells about itself: in PARAM.SFO, or in param.json on the PS5.</summary>
    /// <param name="IsVita">True for a PS Vita game. PS4 and Vita games have the same folder layout.</param>
    internal sealed record GameDescription(string Title, string TitleId, string Version, bool IsVita);

    /// <summary>Path of the PS3 executable when the folder holds a PS3 game, otherwise null.</summary>
    public static string? FindPs3Executable(string folder)
    {
        foreach (var candidate in (string[])[Path.Combine(folder, "PS3_GAME", "USRDIR", "EBOOT.BIN"), Path.Combine(folder, "USRDIR", "EBOOT.BIN")])
        {
            if (File.Exists(candidate))
                return candidate;
        }

        return null;
    }

    /// <summary>Program of an extracted UMD when the folder holds one, otherwise null.</summary>
    public static string? FindPspExecutable(string folder)
    {
        var executable = Path.Combine(folder, "PSP_GAME", "SYSDIR", "EBOOT.BIN");
        return File.Exists(executable) ? executable : null;
    }

    /// <summary>Program of a PS4, PS5 or PS Vita game when the folder holds one, otherwise null.</summary>
    public static (string Platform, string Executable)? FindSystemFolderGame(string folder)
    {
        var executable = Path.Combine(folder, "eboot.bin");
        var system = Path.Combine(folder, SystemFolder);
        if (!File.Exists(executable))
            return null;
        if (ReadPs5(system) is { } ps5)
            return ps5.Content == Ps5Content.Game ? (GamePlatform.Ps5, executable) : null;

        var information = Path.Combine(system, "param.sfo");
        return File.Exists(information) ? (ReadSfo(information)?.IsVita == true ? GamePlatform.PsVita : GamePlatform.Ps4, executable) : null;
    }

    /// <summary>Console and description of a game that is stored in one file.</summary>
    /// <returns>Null when the file contains no game or only an application of the console.</returns>
    public static (string Platform, GameDescription? Description)? ReadContainer(string path)
    {
        using var container = GameContainer.Open(path);
        if (container is null)
            return null;
        if (container.Contains("default.xex"))
            return (GamePlatform.Xbox360, null);
        if (!container.Contains("eboot.bin"))
            return null;

        if (container.Read($"{SystemFolder}/{Ps5Parameters.FileName}", Ps5Parameters.LargestSize) is { } parameters && Ps5Parameters.Read(parameters, path) is { } ps5)
            return ps5.Content == Ps5Content.Game ? (GamePlatform.Ps5, Describe(ps5)) : null;
        if (container.Read($"{SystemFolder}/param.sfo", Ps5Parameters.LargestSize) is not { } information)
            return (GamePlatform.Ps5, null);

        using var stream = new MemoryStream(information);
        return (GamePlatform.Ps4, ReadSfo(stream, path));
    }

    /// <summary>Title and ID of a game, found from the file that starts it.</summary>
    public static GameDescription? ReadFor(string executablePath)
    {
        if (GameContainer.IsContainer(executablePath))
            return File.Exists(executablePath) ? ReadContainer(executablePath)?.Description : null;
        if (InfoFolder(executablePath) is not { } folder)
            return null;
        if (ReadPs5(folder) is { } ps5)
            return Describe(ps5);

        var file = ((string[])["param.sfo", "PARAM.SFO"]).Select(name => Path.Combine(folder, name)).FirstOrDefault(File.Exists);
        return file is null ? null : ReadSfo(file);
    }

    private static GameDescription Describe(Ps5Parameters parameters) => new(parameters.Title, parameters.TitleId, parameters.Version, IsVita: false);

    /// <param name="folder">Folder that holds param.json.</param>
    private static Ps5Parameters? ReadPs5(string folder)
    {
        var file = Path.Combine(folder, Ps5Parameters.FileName);
        try
        {
            return File.Exists(file) ? Ps5Parameters.Read(File.ReadAllBytes(file), file) : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"{file} could not be read", e);
            return null;
        }
    }

    public static GameDescription? ReadSfo(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            return ReadSfo(stream, path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"{path} could not be read", e);
            return null;
        }
    }

    /// <param name="source">Name for the log.</param>
    public static GameDescription? ReadSfo(Stream stream, string source)
    {
        try
        {
            return FromSfo(ParamSfo.FromStream(stream));
        }
        catch (Exception e)
        {
            // Dumps are often incomplete or damaged. The file name is used as title then.
            Log.Warn($"{source} is damaged", e);
            return null;
        }
    }

    /// <summary>Titles can contain line breaks and trademark signs.</summary>
    public static string CleanTitle(string title) =>
        string.Concat(title.ReplaceLineEndings(" ").Where(character => character is not ('™' or '®' or '©'))).Trim();

    public static GameDescription FromSfo(ParamSfo sfo)
    {
        var title = CleanTitle(Text("TITLE"));

        // PSP games use another name for the ID.
        var id = Text("TITLE_ID") is { Length: > 0 } titleId ? titleId : Text("DISC_ID");
        return new GameDescription(title, id, Text("APP_VER") is { Length: > 0 } version ? version : Text("VERSION"), sfo["PSP2_DISP_VER"] is not null || sfo["PSP2_SYSTEM_VER"] is not null);

        string Text(string key) => sfo[key]?.ToString()?.TrimEnd('\0').Trim() ?? string.Empty;
    }

    public static string? FindIconFile(string executablePath) => FindPicture(executablePath, "icon0.png", "ICON0.PNG");

    public static string? FindBackgroundFile(string executablePath) => FindPicture(executablePath, "pic1.png", "PIC1.PNG", "pic0.png", "PIC0.PNG");

    /// <summary>Main folder of an extracted PlayStation game, or null for other files.</summary>
    public static string? GameFolderOf(string executablePath)
    {
        if (InfoFolder(executablePath) is not { } info)
            return null;

        // "GAME\PS3_GAME\USRDIR\EBOOT.BIN" is a disc game, "NPXX12345\USRDIR\EBOOT.BIN" an installed one.
        var name = Path.GetFileName(info);
        return name.Equals(SystemFolder, StringComparison.OrdinalIgnoreCase) || name.Equals("PS3_GAME", StringComparison.OrdinalIgnoreCase)
               || name.Equals("PSP_GAME", StringComparison.OrdinalIgnoreCase)
            ? Path.GetDirectoryName(info)
            : info;
    }

    /// <summary>The pictures of many PS Vita copies are encrypted. Vita3K has readable ones after the first start of the game.</summary>
    private static string? FindPicture(string executablePath, params string[] names)
    {
        if (GameContainer.IsContainer(executablePath))
            return ExtractPicture(executablePath, names);
        if (InfoFolder(executablePath) is not { } folder)
            return null;
        if (First(folder) is { } picture)
            return picture;

        return ReadFor(executablePath) is { IsVita: true, TitleId.Length: > 0 } game
            ? First(Path.Combine(EmulatorCatalog.Vita3K.DataFolder, "ux0", "app", game.TitleId, SystemFolder))
            : null;

        string? First(string from) => names.Select(name => Path.Combine(from, name)).FirstOrDefault(file => File.Exists(file) && IsReadable(file));
    }

    /// <summary>Saves a picture from the file of a game below System\Cache, because pictures are loaded by their path.</summary>
    private static string? ExtractPicture(string path, string[] names)
    {
        var number = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path.ToUpperInvariant())))[..16];
        var file = Path.Combine(AppPaths.Cache, "Pictures", $"{number}_{names[0]}");
        if (File.Exists(file))
            return file;
        if (!File.Exists(path))
            return null;

        using var container = GameContainer.Open(path);
        if (container is null || names.Select(name => container.Read($"{SystemFolder}/{name}", LargestPicture)).FirstOrDefault(content => content is not null) is not { } picture)
            return null;

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllBytes(file, picture);
            return IsReadable(file) ? file : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"{file} could not be saved", e);
            return null;
        }
    }

    private static bool IsReadable(string picture)
    {
        try
        {
            using var stream = File.OpenRead(picture);
            var start = new byte[4];
            stream.ReadAtLeast(start, start.Length, throwOnEndOfStream: false);
            return start.AsSpan().SequenceEqual((ReadOnlySpan<byte>)[0x89, (byte)'P', (byte)'N', (byte)'G']) || start.AsSpan(0, 3).SequenceEqual((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>Folder with the description: "sce_sys" on PS4, PS5 and Vita, the parent of USRDIR on PS3 and of SYSDIR on PSP.</summary>
    private static string? InfoFolder(string executablePath)
    {
        var folder = Path.GetDirectoryName(executablePath);
        if (string.IsNullOrEmpty(folder))
            return null;

        var name = Path.GetFileName(folder);
        if (name.Equals("USRDIR", StringComparison.OrdinalIgnoreCase) || name.Equals("SYSDIR", StringComparison.OrdinalIgnoreCase))
            return Path.GetDirectoryName(folder);

        var system = Path.Combine(folder, SystemFolder);
        return Directory.Exists(system) ? system : null;
    }
}
