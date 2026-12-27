using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Win32;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>
/// Finds installed games. Game stores are asked first because they know the exact names. After that the folders
/// "Program Files", "Program Files (x86)" and "Games" are searched for files that are typical for games.
/// </summary>
internal static partial class GameScanner
{
    private const int MaximumDepth = 8;

    /// <summary>Files next to a program that show that it is a game.</summary>
    private static readonly HashSet<string> Markers = new(StringComparer.OrdinalIgnoreCase)
    {
        "steam_api.dll", "steam_api64.dll", "d3d8.dll", "ddraw.dll", "denuvo.dll", "embree.2.14.0.dll", "gdfbinary.dll", "microsoftgame.config",
        "mtlx.dll", "nvtt_64.dll", "nvngx_dlss.dll", "unityplayer.dll", "eossdk-win64-shipping.dll", "eossdk-win32-shipping.dll",
        "galaxy64.dll", "galaxy.dll", "bink2w64.dll", "binkw32.dll", "fmod_event.dll", "fmodex.dll"
    };

    /// <summary>These also belong to normal programs, so they only count inside a folder named "Games".</summary>
    private static readonly HashSet<string> WeakMarkers = new(StringComparer.OrdinalIgnoreCase) { "d3dcompiler_47.dll", "dxcompiler.dll" };

    /// <summary>Folders with thousands of files that never contain games.</summary>
    private static readonly HashSet<string> SkippedFolders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Windows Kits", "Microsoft Visual Studio", "Microsoft SDKs", "Common Files", "dotnet", "Reference Assemblies", "MSBuild", "Microsoft Office",
        "WindowsApps", "ModifiableWindowsApps", "Windows Defender", "Android", "Git", "nodejs", "Python", "Docker", "NVIDIA Corporation", "Microsoft"
    };

    /// <summary>Entries of the Steam library that are not games.</summary>
    private static readonly string[] SteamTools = ["Steamworks", "Proton", "Steam Linux Runtime", "Steam Controller Configs"];

    /// <param name="drives">Root folders of the drives to search, for example "C:\".</param>
    /// <param name="found">Called for every game as soon as it is found.</param>
    /// <param name="progress">Receives the folder that is searched at the moment.</param>
    public static void Scan(IReadOnlyCollection<string> drives, Action<FoundProgram> found, IProgress<string> progress, CancellationToken stop)
    {
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var folders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var (source, read) in ((string, Func<IEnumerable<StoreGame>>)[])
                 [
                     ("Steam", ReadSteam), ("Epic Games", ReadEpic), ("GOG", ReadGog), ("Ubisoft Connect", ReadUbisoft), ("Xbox", () => ReadXbox(drives))
                 ])
        {
            stop.ThrowIfCancellationRequested();
            progress.Report(source);
            foreach (var game in Safe(read, source))
            {
                if (!IsOnDrive(game.Folder, drives) || !Directory.Exists(game.Folder))
                    continue;

                // The folder is done, even when no program was found in it.
                folders.Add(Path.TrimEndingDirectorySeparator(game.Folder));
                if ((game.Program ?? ProgramFilter.FindMainProgram(game.Folder, game.Name)) is { } program && File.Exists(program))
                    Report(new FoundProgram(game.Name, program, game.IconPath));
            }
        }

        foreach (var launcher in Launchers(drives))
            Report(launcher);

        foreach (var drive in drives)
        {
            foreach (var (folder, isGameFolder) in ((string, bool)[])[("Program Files (x86)", false), ("Program Files", false), ("Games", true)])
            {
                if (Directory.Exists(Path.Combine(drive, folder)))
                    SearchFolder(Path.Combine(drive, folder), isGameFolder, 0);
            }
        }

        void Report(FoundProgram game)
        {
            if (paths.Add(game.Path))
                found(game);
        }

        void SearchFolder(string folder, bool isGameFolder, int depth)
        {
            stop.ThrowIfCancellationRequested();
            if (folders.Contains(folder) || SkippedFolders.Contains(Path.GetFileName(folder)))
                return;

            if (depth <= 2)
                progress.Report(folder);

            string[] files, subfolders;
            try
            {
                (files, subfolders) = FolderWalk.Entries(folder);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                return;
            }

            var names = files.Select(Path.GetFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var isGame = names.Any(name => Markers.Contains(name!) || isGameFolder && WeakMarkers.Contains(name!))
                         || Directory.Exists(Path.Combine(folder, "Engine", "Binaries", "ThirdParty"));
            if (isGame && ChooseProgram(folder, files) is { } program)
            {
                Report(new FoundProgram(ProgramFilter.NameOf(program, NameFromFolder(folder)), program));
                return;
            }

            if (depth < MaximumDepth)
            {
                foreach (var subfolder in subfolders)
                    SearchFolder(subfolder, isGameFolder, depth + 1);
            }
        }
    }

    /// <param name="Program">Known start file, or null to search for it.</param>
    private sealed record StoreGame(string Name, string Folder, string? Program = null, string IconPath = "");

    #region Stores

    private static IEnumerable<StoreGame> ReadSteam()
    {
        using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam");
        if (key?.GetValue("InstallPath") is not string steam)
            yield break;

        var libraries = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { steam };
        var list = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
        if (File.Exists(list))
        {
            foreach (Match match in SteamLibraryPath().Matches(File.ReadAllText(list)))
                libraries.Add(match.Groups[1].Value.Replace(@"\\", @"\", StringComparison.Ordinal));
        }

        foreach (var library in libraries.Select(library => Path.Combine(library, "steamapps")).Where(Directory.Exists))
        {
            foreach (var manifest in Directory.EnumerateFiles(library, "appmanifest_*.acf"))
            {
                var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (Match match in SteamValue().Matches(File.ReadAllText(manifest)))
                    values.TryAdd(match.Groups[1].Value, match.Groups[2].Value);

                if (values.TryGetValue("name", out var name) && values.TryGetValue("installdir", out var folder)
                    && !SteamTools.Any(tool => name.StartsWith(tool, StringComparison.OrdinalIgnoreCase)))
                    yield return new StoreGame(name, Path.Combine(library, "common", folder));
            }
        }
    }

    private static IEnumerable<StoreGame> ReadEpic()
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Epic", "EpicGamesLauncher", "Data", "Manifests");
        if (!Directory.Exists(folder))
            yield break;

        foreach (var file in Directory.EnumerateFiles(folder, "*.item"))
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(file));
            var root = manifest.RootElement;
            var name = Text(root, "DisplayName");
            var location = Text(root, "InstallLocation");
            var program = Text(root, "LaunchExecutable");
            if (name.Length > 0 && location.Length > 0 && program.Length > 0)
                yield return new StoreGame(name, location, Path.GetFullPath(Path.Combine(location, program)));
        }

        static string Text(JsonElement element, string key) =>
            element.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString()! : string.Empty;
    }

    private static IEnumerable<StoreGame> ReadGog()
    {
        using var games = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\GOG.com\Games");
        foreach (var id in games?.GetSubKeyNames() ?? [])
        {
            using var game = games!.OpenSubKey(id);

            // Add-ons have no program of their own.
            if (game?.GetValue("gameName") is string name && game.GetValue("path") is string folder && game.GetValue("exe") is string { Length: > 0 } program)
                yield return new StoreGame(name, folder, program);
        }
    }

    private static IEnumerable<StoreGame> ReadUbisoft()
    {
        using var games = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Ubisoft\Launcher\Installs");
        foreach (var id in games?.GetSubKeyNames() ?? [])
        {
            using var game = games!.OpenSubKey(id);
            if (game?.GetValue("InstallDir") is string { Length: > 0 } path)
            {
                var folder = Path.GetFullPath(path);
                yield return new StoreGame(Path.GetFileName(Path.TrimEndingDirectorySeparator(folder)), folder);
            }
        }
    }

    private static IEnumerable<StoreGame> ReadXbox(IReadOnlyCollection<string> drives)
    {
        foreach (var library in drives.Select(drive => Path.Combine(drive, "XboxGames")).Where(Directory.Exists))
        {
            foreach (var folder in Directory.EnumerateDirectories(library).Select(folder => Path.Combine(folder, "Content")))
            {
                var config = Path.Combine(folder, "MicrosoftGame.config");
                if (!File.Exists(config))
                    continue;

                var name = Path.GetFileName(Path.GetDirectoryName(folder)!);
                var icon = string.Empty;
                string? program = null;
                try
                {
                    var document = XDocument.Load(config);
                    var visuals = document.Descendants("ShellVisuals").FirstOrDefault();
                    if (visuals?.Attribute("DefaultDisplayName")?.Value is { Length: > 0 } title && !title.StartsWith("ms-resource", StringComparison.Ordinal))
                        name = title;
                    if (visuals?.Attribute("Square480x480Logo")?.Value is { Length: > 0 } logo)
                        icon = Path.Combine(folder, logo);
                    program = document.Descendants("Executable")
                        .Where(entry => entry.Attribute("IsDevOnly")?.Value != "true" && entry.Attribute("TargetDeviceFamily")?.Value is null or "PC")
                        .Select(entry => entry.Attribute("Name")?.Value).FirstOrDefault(value => value is not null);
                }
                catch (XmlException e)
                {
                    Log.Warn($"{config} could not be read", e);
                }

                // Add-ons lie in the same folder but have no program.
                if (program is null)
                    continue;

                // Windows only starts these games through the helper that belongs to them.
                var helper = Path.Combine(folder, "gamelaunchhelper.exe");
                var start = File.Exists(helper) ? helper : Path.Combine(folder, program);
                yield return new StoreGame(name, folder, start, File.Exists(icon) ? icon : string.Empty);
            }
        }
    }

    private static IEnumerable<FoundProgram> Launchers(IReadOnlyCollection<string> drives)
    {
        var data = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        (string Name, string Path)[] onDrives =
        [
            ("Steam", @"Program Files (x86)\Steam\steam.exe"),
            ("Battle.net", @"Program Files (x86)\Battle.net\Battle.net Launcher.exe"),
            ("Epic Games Launcher", @"Program Files (x86)\Epic Games\Launcher\Portal\Binaries\Win64\EpicGamesLauncher.exe"),
            ("Epic Games Launcher", @"Program Files\Epic Games\Launcher\Portal\Binaries\Win64\EpicGamesLauncher.exe"),
            ("GOG Galaxy", @"Program Files (x86)\GOG Galaxy\GalaxyClient.exe"),
            ("Ubisoft Connect", @"Program Files (x86)\Ubisoft\Ubisoft Game Launcher\UbisoftConnect.exe"),
            ("EA app", @"Program Files\Electronic Arts\EA Desktop\EA Desktop\EALauncher.exe"),
            ("Heroic Games Launcher", @"Program Files\Heroic\Heroic.exe")
        ];

        var launchers = drives.SelectMany(drive => onDrives.Select(launcher => (launcher.Name, Path: Path.Combine(drive, launcher.Path))))
            .Append((Name: "REDlauncher", Path: Path.Combine(data, "REDEngine", "REDlauncher", "REDlauncher.exe")));

        // Steam can be installed in any folder.
        using var steam = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam");
        if (steam?.GetValue("InstallPath") is string folder && IsOnDrive(folder, drives))
            launchers = launchers.Prepend((Name: "Steam", Path: Path.Combine(folder, "steam.exe")));

        return [.. launchers.Where(launcher => File.Exists(launcher.Path)).Select(launcher => new FoundProgram(launcher.Name, launcher.Path))];
    }

    private static List<StoreGame> Safe(Func<IEnumerable<StoreGame>> read, string source)
    {
        var games = new List<StoreGame>();
        try
        {
            foreach (var game in read())
                games.Add(game);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException or JsonException or ArgumentException)
        {
            // One damaged file must not hide the games found so far.
            Log.Warn($"The games of {source} could not be read completely", e);
        }

        return games;
    }

    #endregion

    private static bool IsOnDrive(string path, IReadOnlyCollection<string> drives) =>
        drives.Any(drive => path.StartsWith(drive, StringComparison.OrdinalIgnoreCase));

    private static string? ChooseProgram(string folder, string[] files)
    {
        var programs = files.Where(file => file.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && !ProgramFilter.IsHelper(file)).ToArray();
        return programs.Length switch
        {
            0 => null,
            1 => programs[0],
            _ => programs.FirstOrDefault(file => GameAssets.IsKnownProgram(Path.GetFileName(file)))
                 ?? programs.Where(file => !file.Contains("launcher", StringComparison.OrdinalIgnoreCase)).DefaultIfEmpty(programs[0]).MaxBy(file => new FileInfo(file).Length)
        };
    }

    /// <summary>Skips technical folders: "Witcher 3\bin\x64" belongs to "Witcher 3".</summary>
    private static string NameFromFolder(string folder)
    {
        string[] technical = ["bin", "binaries", "win64", "win32", "x64", "x86", "x64_dx12", "release", "retail", "game", "system"];
        var current = folder;
        while (Path.GetDirectoryName(current) is { } parent && technical.Contains(Path.GetFileName(current), StringComparer.OrdinalIgnoreCase))
            current = parent;
        return Path.GetFileName(current);
    }

    [GeneratedRegex("\"path\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase)]
    private static partial Regex SteamLibraryPath();

    [GeneratedRegex("\"(name|installdir)\"\\s+\"([^\"]*)\"", RegexOptions.IgnoreCase)]
    private static partial Regex SteamValue();
}
