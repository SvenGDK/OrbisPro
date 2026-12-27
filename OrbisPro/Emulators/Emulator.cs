using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;

namespace OrbisPro.Emulators;

/// <summary>A game cannot be started. The message is shown to the user.</summary>
internal class LaunchException(string message) : Exception(message);

/// <summary>The emulator for a game is not installed.</summary>
internal sealed class EmulatorMissingException(Emulator emulator) : LaunchException(Loc.F("Emulators.Missing", emulator.Name))
{
    public Emulator Emulator { get; } = emulator;
}

/// <summary>An emulator below System\Emulators: where it is, what it can play and how it is started.</summary>
internal abstract class Emulator
{
    /// <summary>Name used in the settings of OrbisPro and in messages.</summary>
    public abstract string Name { get; }

    /// <summary>Folder below System\Emulators.</summary>
    protected abstract string FolderName { get; }

    /// <summary>Possible file names of the program. The first existing one is used.</summary>
    protected abstract string[] ProgramNames { get; }

    /// <summary>Consoles that this emulator can play.</summary>
    public abstract string[] Platforms { get; }

    /// <summary>File types that this emulator can open, for example ".iso".</summary>
    public abstract string[] Extensions { get; }

    /// <summary>Website of the emulator.</summary>
    public abstract string Website { get; }

    /// <summary>Place from which OrbisPro downloads the emulator.</summary>
    public abstract EmulatorSource Source { get; }

    public string Folder => Path.Combine(AppPaths.Emulators, FolderName);

    /// <summary>Full path of the program, or null when the emulator is not installed.</summary>
    public string? Program => ProgramNames.Select(name => Path.Combine(Folder, name)).FirstOrDefault(File.Exists);

    public bool IsInstalled => Program is not null;

    /// <summary>True for an exit code that means an error. Windows itself uses the numbers from 0xC0000000 on.</summary>
    public virtual bool IsError(int exitCode) => (uint)exitCode >= 0xC0000000;

    /// <summary>Tells why the emulator has stopped with an error, or returns null when only the emulator itself knows it.</summary>
    public virtual string? FindReason() => null;

    /// <summary>Files from the package of the emulator that contain settings. An update does not replace them.</summary>
    protected virtual string[] UserFiles => [];

    /// <summary>True for programs that need the Visual C++ runtime from Microsoft.</summary>
    protected virtual bool NeedsVisualCpp => false;

    /// <summary>Key of a text that tells what the newest version changes for the user, or null.</summary>
    public virtual string? UpdateNote => null;

    /// <summary>True when a folder contains the program, for example after its package was unpacked.</summary>
    public bool HasProgramIn(string folder) => ProgramNames.Any(name => File.Exists(Path.Combine(folder, name)));

    public bool IsUserFile(string name) => UserFiles.Contains(name, StringComparer.OrdinalIgnoreCase);

    /// <summary>Runs after an installation. Some emulators only keep their data in their own folder when a file or folder asks for it.</summary>
    /// <param name="isNew">False after an update.</param>
    public virtual void PrepareInstallation(bool isNew)
    {
    }

    /// <summary>Program with the window for settings. Some emulators have a separate one, or none at all.</summary>
    protected virtual string? WindowProgram => Program;

    /// <summary>False for emulators that only work with a game and have no window for their own settings.</summary>
    public bool HasWindow => WindowProgram is not null;

    /// <summary>True when the emulator has no reliable fullscreen mode, so OrbisPro has to put its window over the screen.</summary>
    public virtual bool NeedsFillScreen => false;

    /// <summary>
    /// Folder into which the emulator copies a game at its first start, or null when it does not have to. Nothing is visible
    /// during this time.
    /// </summary>
    public virtual string? FindInstallationFolder(string file) => null;

    /// <summary>Creates the command for a game file.</summary>
    /// <exception cref="LaunchException">The emulator, its BIOS or its firmware is missing.</exception>
    public ProcessStartInfo CreateStart(string file, string platform)
    {
        var info = CreateChecked(platform);
        AddFile(info, file, platform);
        return info;
    }

    /// <summary>Creates the command for the disc in a drive.</summary>
    /// <param name="root">Root folder of the drive, for example "E:\".</param>
    /// <exception cref="LaunchException">The emulator, its BIOS or its firmware is missing.</exception>
    public ProcessStartInfo CreateDiscStart(string root, string platform)
    {
        var info = CreateChecked(platform);
        AddDisc(info, root, platform);
        return info;
    }

    /// <summary>Creates the command that opens the window of the emulator without a game.</summary>
    public ProcessStartInfo CreateWindowStart()
    {
        var info = CreateEmpty();
        info.FileName = WindowProgram ?? info.FileName;
        AddWindow(info);
        return info;
    }

    /// <summary>True when the emulator can read original discs of the console in a disc drive.</summary>
    public virtual bool CanReadDisc(string platform) => false;

    protected abstract void AddFile(ProcessStartInfo info, string file, string platform);

    protected virtual void AddDisc(ProcessStartInfo info, string root, string platform) => throw new NotSupportedException();

    protected virtual void AddWindow(ProcessStartInfo info)
    {
    }

    /// <summary>
    /// Explains which BIOS, firmware or version is missing for a console, or returns null when games can be started.
    /// </summary>
    public virtual string? FindProblem(string platform) => null;

    protected static string MissingBios(string emulator, string files, string folder) => Loc.F("Start.BiosMissing", emulator, files, folder);

    protected static void Add(ProcessStartInfo info, params string[] arguments)
    {
        foreach (var argument in arguments)
            info.ArgumentList.Add(argument);
    }

    /// <summary>For emulators that use the PS or Xbox button themselves. In a game started by OrbisPro it leads to the Home screen.</summary>
    protected static void HideHomeButton(ProcessStartInfo info) => info.Environment[GamepadMappings.Variable] = GamepadMappings.WithoutHomeButton();

    /// <summary>
    /// Emulators from the time before scaled displays draw outside of the screen when Windows scales their window.
    /// This Windows setting shows them the real resolution.
    /// </summary>
    protected static void IgnoreDisplayScaling(ProcessStartInfo info) => info.Environment["__COMPAT_LAYER"] = "HighDpiAware";

    /// <summary>Path for older emulators, which only understand characters of the Windows code page.</summary>
    protected static string AnsiPath(string path)
    {
        var ansi = Encoding.GetEncoding(0);
        return PlainPath(path, text => ansi.GetString(ansi.GetBytes(text)) == text);
    }

    /// <summary>Finds another path to the same file that only contains allowed characters.</summary>
    private static string PlainPath(string path, Func<string, bool> isAllowed)
    {
        if (isAllowed(path))
            return path;

        var buffer = new char[1024];
        var length = Native.GetShortPathName(path, buffer, buffer.Length);
        if (length > 0 && length < buffer.Length && new string(buffer, 0, length) is var shortPath && isAllowed(shortPath))
            return shortPath;

        // Many drives have no short names. A link to the folder also keeps the other files of a disc image reachable.
        var (folder, name) = (Path.GetDirectoryName(path)!, Path.GetFileName(path));
        try
        {
            if (isAllowed(name))
                return Path.Combine(LinkTo(folder, (link, target) => Directory.CreateSymbolicLink(link, target)), name);

            // The other files of the disc would be missing beside a link.
            if (DiscSheet.FilesIn(path).Count > 0)
                throw new LaunchException(Loc.F("Start.RenameFile", name));

            var plainName = string.Concat(name.Where(character => isAllowed(character.ToString())));
            return LinkTo(path, (link, target) => File.CreateSymbolicLink(link, target), plainName);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"{path} contains characters that the emulator does not understand, and a link could not be created", e);
            return path;
        }
    }

    /// <summary>Creates a link below System\Cache. The name depends on the target, because some emulators name their saved games after it.</summary>
    private static string LinkTo(string target, Action<string, string> create, string name = "")
    {
        var folder = Path.Combine(AppPaths.Cache, "Links");
        Directory.CreateDirectory(folder);
        var number = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(target)))[..12];
        var link = Path.Combine(folder, name.Length > 0 ? $"{number} {name}" : number);
        if (new FileInfo(link).LinkTarget is not null)
            return link;

        // Programs that copy the OrbisPro folder turn links into real files and folders.
        if (Directory.Exists(link))
            Directory.Delete(link, recursive: true);
        else
            File.Delete(link);
        create(link, target);
        return link;
    }

    /// <summary>Explains that the Visual C++ runtime is missing. Without it, Windows only shows the name of a missing file.</summary>
    public string? FindMissingRuntime() =>
        NeedsVisualCpp && !File.Exists(Path.Combine(Environment.SystemDirectory, "vcruntime140_1.dll"))
            ? Loc.F("Start.VisualCppMissing", Name, "https://aka.ms/vs/17/release/vc_redist.x64.exe")
            : null;

    private ProcessStartInfo CreateChecked(string platform)
    {
        var info = CreateEmpty();
        if (FindMissingRuntime() is { } missing)
            throw new LaunchException(missing);
        return FindProblem(platform) is { } problem ? throw new LaunchException(problem) : info;
    }

    private ProcessStartInfo CreateEmpty()
    {
        var program = Program ?? throw new EmulatorMissingException(this);

        // Only hides the text window of emulators that are console programs.
        return new ProcessStartInfo(program) { WorkingDirectory = Folder, UseShellExecute = false, CreateNoWindow = true };
    }
}
