using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Media;
using OrbisPro.Emulators;
using OrbisPro.Localization;

namespace OrbisPro.Tasks;

/// <summary>Installs system software with Vita3K, which works without a window and reports its progress as text.</summary>
internal sealed partial class FirmwareTask : BackgroundTask
{
    /// <summary>From here on, Vita3K replaces the installed files.</summary>
    private const int CopyPhase = 70;

    /// <summary>Vita3K unpacks every package into the same folder, so two installations would destroy each other.</summary>
    private static readonly SemaphoreSlim OneAtATime = new(1, 1);

    private readonly Vita3K _emulator;
    private readonly VitaPackage _package;
    private readonly ProcessStartInfo _start;
    private readonly long _size;
    private int _percent;

    /// <param name="file">Path of the downloaded package.</param>
    /// <exception cref="LaunchException">Vita3K is not installed.</exception>
    public FirmwareTask(string title, ImageSource? picture, Vita3K emulator, VitaPackage package, string file) : base(title, picture)
    {
        _emulator = emulator;
        _package = package;
        _size = new FileInfo(file).Length;
        _start = emulator.CreateFirmwareStart(file);
        _start.RedirectStandardOutput = true;
        _start.StandardOutputEncoding = Encoding.UTF8;
    }

    protected override async Task WorkAsync(CancellationToken stop)
    {
        await OneAtATime.WaitAsync(stop);
        var wasInstalled = _emulator.HasPackage(_package);
        try
        {
            await InstallAsync(stop);
        }
        catch
        {
            // An unfinished installation would count as complete.
            if (!wasInstalled || _percent >= CopyPhase)
            {
                foreach (var folder in _emulator.FoldersOf(_package))
                    DeleteQuietly(folder);
            }

            throw;
        }
        finally
        {
            DeleteQuietly(_emulator.PackageFolder);
            OneAtATime.Release();
        }
    }

    private async Task InstallAsync(CancellationToken stop)
    {
        using var process = Process.Start(_start) ?? throw new InvalidOperationException();
        try
        {
            while (await process.StandardOutput.ReadLineAsync(stop) is { } line)
            {
                if (Percent().Match(line) is not { Success: true } percent)
                    continue;

                _percent = int.Parse(percent.Groups[1].Value, CultureInfo.InvariantCulture);
                Report(_size * _percent / 100, _size);
            }

            await process.WaitForExitAsync(stop);
        }
        catch (OperationCanceledException)
        {
            process.Kill();
            await process.WaitForExitAsync(CancellationToken.None);
            throw;
        }

        // Vita3K does not report every error, so the files are checked too.
        if (process.ExitCode != 0 || !_emulator.HasPackage(_package))
            throw new InvalidDataException(Loc.T("Firmware.Failed"));
    }

    [GeneratedRegex(@"progress: (\d{1,3})%")]
    private static partial Regex Percent();
}
