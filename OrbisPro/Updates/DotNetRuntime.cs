using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Win32;

namespace OrbisPro.Updates;

/// <summary>Finds and installs the .NET Desktop Runtime that a version of OrbisPro needs.</summary>
internal static class DotNetRuntime
{
    private const string Name = "Microsoft.WindowsDesktop.App";
    private const string Settings = "OrbisPro.runtimeconfig.json";
    private const string LocationKey = @"SOFTWARE\dotnet\Setup\InstalledVersions\x64";

    /// <summary>Returns the version that is missing on this PC, or null when everything is there.</summary>
    /// <param name="programFolder">Folder with the files of OrbisPro.</param>
    public static Version? FindMissing(string programFolder)
    {
        var settings = Path.Combine(programFolder, Settings);
        if (!File.Exists(settings))
            return null;

        using var document = JsonDocument.Parse(File.ReadAllBytes(settings));
        if (!document.RootElement.GetProperty("runtimeOptions").TryGetProperty("frameworks", out var frameworks))
            return null;

        foreach (var framework in frameworks.EnumerateArray())
        {
            if (framework.GetProperty("name").GetString() == Name && Version.TryParse(framework.GetProperty("version").GetString(), out var version) && !IsInstalled(version))
                return version;
        }

        return null;
    }

    /// <summary>Address of the newest installer for a version. Microsoft keeps it up to date.</summary>
    public static string AddressOf(Version version) => $"https://aka.ms/dotnet/{version.Major}.{version.Minor}/windowsdesktop-runtime-win-x64.exe";

    /// <summary>Runs the downloaded installer of Microsoft without questions.</summary>
    /// <exception cref="InvalidDataException">The installer is damaged or not from a known company.</exception>
    /// <exception cref="Win32Exception">The installation failed.</exception>
    public static async Task InstallAsync(string installer, Version version)
    {
        if (!Signature.IsValid(installer))
            throw new InvalidDataException("The signature of the .NET installer is not valid.");

        using var process = Process.Start(new ProcessStartInfo(installer, "/install /quiet /norestart") { UseShellExecute = false })
                            ?? throw new InvalidOperationException("The .NET installer did not start.");
        await process.WaitForExitAsync();

        // The installer can ask for a restart of Windows and is complete nevertheless.
        if (!IsInstalled(version))
            throw new Win32Exception(process.ExitCode);
    }

    private static bool IsInstalled(Version needed)
    {
        foreach (var folder in Folders().Select(folder => Path.Combine(folder, "shared", Name)).Where(Directory.Exists))
        {
            // Preview versions have names such as "12.0.0-preview.1" and do not count.
            if (Directory.EnumerateDirectories(folder).Any(entry => Version.TryParse(Path.GetFileName(entry), out var version) && version.Major == needed.Major && version >= needed))
                return true;
        }

        return false;
    }

    private static IEnumerable<string> Folders()
    {
        using var machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
        using var key = machine.OpenSubKey(LocationKey);
        if (key?.GetValue("InstallLocation") is string { Length: > 0 } location)
        {
            yield return location;
            yield break;
        }

        // On PCs with an ARM processor, the main folder holds .NET for ARM. OrbisPro needs the one for x64.
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "dotnet");
        yield return RuntimeInformation.OSArchitecture == Architecture.Arm64 ? Path.Combine(folder, "x64") : folder;
    }
}
