using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace OrbisPro.Updates;

/// <summary>Size of a download in bytes. The total size is 0 when the server does not tell it.</summary>
internal readonly record struct DownloadState(long Done, long Total);

/// <summary>The version file is already newer than the package. GitHub needs some minutes until both are up to date.</summary>
internal sealed class UpdateNotReadyException(Version? found, Version expected)
    : Exception($"The package contains version {found?.ToString() ?? "?"} instead of {expected}.");

/// <summary>Reads new versions from the main folder of the repository on GitHub.</summary>
internal sealed class UpdateSource(HttpClient client, string address = UpdateSource.Repository)
{
    private const string Repository = "https://github.com/SvenGDK/OrbisPro/raw/main/";

    /// <summary>Contains only the number of the newest version, for example "0.5.0".</summary>
    private const string VersionFile = "LatestBuild.txt";

    private const string PackageFile = "Update.zip";
    private const int MaximumAttempts = 5;
    private const int BufferSize = 128 * 1024;
    private static readonly TimeSpan ReadTimeout = TimeSpan.FromSeconds(30);

    /// <exception cref="HttpRequestException">GitHub cannot be reached.</exception>
    /// <exception cref="TimeoutException">GitHub does not answer.</exception>
    /// <exception cref="InvalidDataException">The answer is not a version.</exception>
    public async Task<Version> ReadVersionAsync(CancellationToken stop)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stop);
        timeout.CancelAfter(ReadTimeout);
        try
        {
            var text = await client.GetStringAsync(address + VersionFile, timeout.Token);
            return Version.TryParse(text.Trim(), out var version) ? Normalize(version) : throw new InvalidDataException($"{VersionFile} contains no version.");
        }
        catch (OperationCanceledException) when (!stop.IsCancellationRequested)
        {
            throw new TimeoutException();
        }
    }

    /// <summary>Reads the list of changes, or returns null when there is none for these versions.</summary>
    public async Task<string?> ReadChangesAsync(Version from, Version to, CancellationToken stop)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stop);
        timeout.CancelAfter(ReadTimeout);
        try
        {
            using var response = await client.GetAsync(address + Uri.EscapeDataString($"Changelog v{from} - v{to}.md"), timeout.Token);
            return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync(timeout.Token) : null;
        }
        catch (OperationCanceledException) when (!stop.IsCancellationRequested)
        {
            throw new TimeoutException();
        }
    }

    public Task DownloadPackageAsync(string target, IProgress<DownloadState> progress, CancellationToken stop) =>
        DownloadAsync(address + PackageFile, target, progress, stop);

    /// <summary>Downloads a file. After an interruption it continues where it stopped.</summary>
    public async Task DownloadAsync(string source, string target, IProgress<DownloadState> progress, CancellationToken stop)
    {
        await using var file = new FileStream(target, FileMode.Create, FileAccess.Write, FileShare.None);
        for (var attempt = 1;; attempt++)
        {
            try
            {
                await ReadAsync(source, file, progress, stop);
                return;
            }
            catch (OperationCanceledException) when (attempt == MaximumAttempts && !stop.IsCancellationRequested)
            {
                throw new TimeoutException();
            }
            catch (Exception e) when (attempt < MaximumAttempts && !stop.IsCancellationRequested && IsInterruption(e))
            {
                await Task.Delay(TimeSpan.FromSeconds(attempt), stop);
            }
        }
    }

    private async Task ReadAsync(string source, FileStream file, IProgress<DownloadState> progress, CancellationToken stop)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stop);
        timeout.CancelAfter(ReadTimeout);

        using var request = new HttpRequestMessage(HttpMethod.Get, source);
        if (file.Length > 0)
            request.Headers.Range = new RangeHeaderValue(file.Length, null);

        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
        if (response.StatusCode == HttpStatusCode.RequestedRangeNotSatisfiable)
        {
            // The file changed on the server, or it was complete already. It is downloaded again from the beginning.
            file.SetLength(0);
            throw new HttpIOException(HttpRequestError.ResponseEnded);
        }

        response.EnsureSuccessStatusCode();
        if (response.StatusCode != HttpStatusCode.PartialContent)
            file.SetLength(0);

        file.Seek(0, SeekOrigin.End);
        var total = response.Content.Headers.ContentLength is { } rest ? file.Length + rest : 0;
        await using var content = await response.Content.ReadAsStreamAsync(timeout.Token);
        var buffer = new byte[BufferSize];
        int read;
        while ((read = await ReadPartAsync(content, buffer, timeout.Token)) > 0)
        {
            await file.WriteAsync(buffer.AsMemory(0, read), stop);
            progress.Report(new DownloadState(file.Length, total));
            timeout.CancelAfter(ReadTimeout);
        }

        if (file.Length < total)
            throw new HttpIOException(HttpRequestError.ResponseEnded);
    }

    /// <summary>
    /// An encrypted connection reports its end only as a general error, which could also come from the drive.
    /// </summary>
    private static async ValueTask<int> ReadPartAsync(Stream content, Memory<byte> buffer, CancellationToken stop)
    {
        try
        {
            return await content.ReadAsync(buffer, stop);
        }
        catch (IOException e) when (e is not HttpIOException)
        {
            throw new HttpIOException(HttpRequestError.ResponseEnded, e.Message, e);
        }
    }

    /// <summary>True for errors that can be gone at the next attempt. A full drive or a missing file stays.</summary>
    private static bool IsInterruption(Exception e) => e switch
    {
        HttpRequestException { StatusCode: { } status } => status is HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests or >= HttpStatusCode.InternalServerError,
        HttpRequestException or HttpIOException or OperationCanceledException => true,
        _ => false
    };

    /// <summary>"0.5" and "0.5.0" are the same version.</summary>
    public static Version Normalize(Version version) => new(version.Major, version.Minor, Math.Max(0, version.Build));
}
