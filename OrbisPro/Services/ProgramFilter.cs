using System.Diagnostics;
using System.IO;
using System.Text;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>A program that can be added to the library.</summary>
internal sealed record FoundProgram(string Name, string Path, string IconPath = "");

/// <summary>Tells games and applications from the helper programs that are installed with them.</summary>
internal static class ProgramFilter
{
    private static readonly string[] HelperNames =
    [
        "crashhandler", "crashreport", "crashpad", "crashsender", "crashdump", "crashrpt", "crashupload", "report", "install", "setup", "unins", "redist", "prereq", "dotnet", "vcredist", "vc_redist", "dxwebsetup",
        "touchup", "cleanup", "activation", "easyanticheat", "battleye", "beservice", "webhelper", "cefprocess", "subprocess",
        "updater", "update", "patcher", "overlay", "helper", "service", "language", "selector", "diagnos", "feedback",
        "createdump", "ue3redist", "unrealcefsub", "ubisoftextension", "ubisoftgamelauncher", "uplay", "quicksfv", "nvgpu", "vulkaninfo"
    ];

    /// <summary>Product names that belong to the engine instead of the game.</summary>
    private static readonly string[] EngineNames = ["unreal", "unity", "bootstrap", "godot engine", "gamemaker", "electron", "microsoft®"];

    public static bool IsHelper(string path)
    {
        var name = Path.GetFileNameWithoutExtension(path);
        return HelperNames.Any(helper => name.Contains(helper, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Name for the library: the product name of the file, or a fallback when that is missing or generic.</summary>
    public static string NameOf(string path, string? fallback = null)
    {
        try
        {
            var product = FileVersionInfo.GetVersionInfo(path).ProductName?.Trim();
            if (product is { Length: > 1 } && !EngineNames.Any(engine => product.StartsWith(engine, StringComparison.OrdinalIgnoreCase)))
                return product;
        }
        catch (FileNotFoundException)
        {
            // Removed in the meantime.
        }

        return fallback is { Length: > 0 } ? fallback : Path.GetFileNameWithoutExtension(path);
    }

    /// <summary>
    /// Finds the program that starts a game. Names that resemble the title count most, then files close to the
    /// main folder, then large files.
    /// </summary>
    public static string? FindMainProgram(string folder, string title)
    {
        const int maximumDepth = 4;
        try
        {
            return FolderWalk.Files(folder, "*.exe", maximumDepth)
                .Where(file => (!IsHelper(file.FullName) || HasNameOf(title, file)) && !IsBelowHelperFolder(folder, file.FullName))
                .Select(file => (file.FullName, Score: Score(folder, title, file)))
                .OrderByDescending(entry => entry.Score)
                .Select(entry => entry.FullName)
                .FirstOrDefault();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Some titles contain a word that is typical for helper programs.</summary>
    private static bool HasNameOf(string title, FileInfo file) =>
        Letters(title) is { Length: > 3 } wanted && Letters(Path.GetFileNameWithoutExtension(file.Name)).StartsWith(wanted, StringComparison.Ordinal);

    private static double Score(string folder, string title, FileInfo file)
    {
        var name = Letters(Path.GetFileNameWithoutExtension(file.Name));
        var wanted = Letters(title);
        var score = 0d;

        if (GameAssets.IsKnownProgram(file.Name))
            score += 60;
        if (name.Length > 1 && wanted.Length > 1)
        {
            if (name == wanted)
                score += 60;
            else if (name.Contains(wanted, StringComparison.Ordinal) || wanted.Contains(name, StringComparison.Ordinal))
                score += 40;
            else if (name == Initials(title))
                score += 40;
        }

        var depth = Path.GetRelativePath(folder, file.FullName).Count(character => character == Path.DirectorySeparatorChar);
        score += Math.Max(0, 30 - depth * 8);
        score += Math.Log2(1 + file.Length / 1048576d) * 3;
        if (file.Name.Contains("launcher", StringComparison.OrdinalIgnoreCase))
            score -= 25;
        return score;
    }

    private static bool IsBelowHelperFolder(string root, string path)
    {
        var folder = Path.GetDirectoryName(Path.GetRelativePath(root, path)) ?? string.Empty;
        return folder.Split(Path.DirectorySeparatorChar).Any(part =>
            part.StartsWith('_') || part.StartsWith('.') || part.Equals("Engine", StringComparison.OrdinalIgnoreCase)
            || part.Contains("redist", StringComparison.OrdinalIgnoreCase) || part.Contains("support", StringComparison.OrdinalIgnoreCase)
            || part.Contains("install", StringComparison.OrdinalIgnoreCase) || part.Contains("tools", StringComparison.OrdinalIgnoreCase));
    }

    private static string Letters(string text)
    {
        var result = new StringBuilder(text.Length);
        foreach (var character in text.Where(char.IsLetterOrDigit))
            result.Append(char.ToLowerInvariant(character));
        return result.ToString();
    }

    /// <summary>"Grand Theft Auto V" becomes "gtav".</summary>
    private static string Initials(string title) =>
        string.Concat(title.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(word => char.ToLowerInvariant(word[0])));
}
