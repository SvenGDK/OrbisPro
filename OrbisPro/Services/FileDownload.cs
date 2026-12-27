using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using OrbisPro.Core;
using OrbisPro.Localization;

namespace OrbisPro.Services;

/// <summary>Downloads a file. Interrupted connections continue at the last position.</summary>
/// <param name="size">Size from the publisher in bytes, or 0 when it is unknown.</param>
/// <param name="report">Receives the loaded and the expected number of bytes. The second one is 0 when it is unknown.</param>
/// <param name="reconnecting">Called when the connection was lost, before the next attempt.</param>
internal sealed class FileDownload(string address, string target, long size, Action<long, long> report, Action reconnecting)
{
    private const int MaximumAttempts = 5;
    private const string UnfinishedEnding = ".part";
    private static readonly TimeSpan SilenceTimeout = TimeSpan.FromSeconds(45);

    /// <exception cref="InvalidDataException">The file has another size than expected.</exception>
    public async Task RunAsync(CancellationToken stop)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        var unfinished = target + UnfinishedEnding;
        File.Delete(unfinished);

        try
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    await DownloadAsync(unfinished, stop);
                    break;
                }
                catch (ConnectionLostException e) when (attempt < MaximumAttempts)
                {
                    Log.Warn($"Download of {Path.GetFileName(target)} was interrupted, attempt {attempt}", e);
                    reconnecting();
                    await Task.Delay(TimeSpan.FromSeconds(attempt * 2), stop);
                }
            }

            var length = new FileInfo(unfinished).Length;
            if (size > 0 && length != size)
                throw new InvalidDataException(Loc.F("Task.WrongSize", length, size));
            File.Move(unfinished, target, overwrite: true);
        }
        catch
        {
            DeleteUnfinished(unfinished);
            throw;
        }
    }

    /// <summary>The original error is more important than a failure here.</summary>
    private static void DeleteUnfinished(string file)
    {
        try
        {
            File.Delete(file);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log.Warn($"{file} could not be deleted", e);
        }
    }

    private async Task DownloadAsync(string file, CancellationToken stop)
    {
        var position = File.Exists(file) ? new FileInfo(file).Length : 0;
        using var request = new HttpRequestMessage(HttpMethod.Get, address);
        if (position > 0)
            request.Headers.Range = new RangeHeaderValue(position, null);

        using var response = await ReachAsync(async silence =>
        {
            var answer = await Http.Downloads.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, silence);
            return answer.EnsureSuccessStatusCode();
        }, stop);

        // Servers that cannot continue a download send the whole file again.
        if (response.StatusCode != HttpStatusCode.PartialContent)
            position = 0;

        var total = size > 0 ? size : response.Content.Headers.ContentLength is { } rest ? position + rest : 0;
        if (total > 0)
            DriveSpace.Check(Path.GetDirectoryName(file)!, total - position);

        await using var source = await ReachAsync(response.Content.ReadAsStreamAsync, stop);
        await using var target = new FileStream(file, position > 0 ? FileMode.Append : FileMode.Create, FileAccess.Write, FileShare.Read);
        var buffer = new byte[128 * 1024];
        int read;
        while ((read = await ReachAsync(silence => source.ReadAsync(buffer, silence).AsTask(), stop)) > 0)
        {
            await target.WriteAsync(buffer.AsMemory(0, read), stop);
            position += read;
            report(position, total);
        }

        // A closed connection also looks like the end of the file.
        if (total > 0 && position < total)
            throw new ConnectionLostException(Loc.T("Task.NoConnection"));
    }

    /// <summary>
    /// Runs one step of the connection. Its errors get their own type, because errors of the drive must not start
    /// another attempt.
    /// </summary>
    private static async Task<T> ReachAsync<T>(Func<CancellationToken, Task<T>> step, CancellationToken stop)
    {
        using var silence = CancellationTokenSource.CreateLinkedTokenSource(stop);
        silence.CancelAfter(SilenceTimeout);
        try
        {
            return await step(silence.Token);
        }
        catch (OperationCanceledException e) when (!stop.IsCancellationRequested)
        {
            throw new ConnectionLostException(Loc.T("Task.NoAnswer"), e);
        }
        catch (Exception e) when (Http.IsNetworkError(e) && !Http.IsRefused(e) && !stop.IsCancellationRequested)
        {
            throw new ConnectionLostException(Http.Describe(e), e);
        }
    }

    private sealed class ConnectionLostException(string message, Exception? inner = null) : Exception(message, inner);
}
