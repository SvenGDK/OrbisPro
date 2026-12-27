using System.IO;
using System.Windows;
using Microsoft.Web.WebView2.Core;
using OrbisPro.Localization;
using OrbisPro.Services;

namespace OrbisPro.Tasks;

/// <summary>A download of the web browser. The browser engine does the work, and this task shows it in the list of downloads.</summary>
internal sealed class WebDownloadTask : BackgroundTask
{
    private readonly CoreWebView2DownloadOperation _download;
    private readonly TaskCompletionSource<bool> _ended = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private bool _isAbandoned;

    /// <summary>Must be called on the interface thread, like everything that belongs to the browser engine.</summary>
    public WebDownloadTask(CoreWebView2DownloadOperation download, string file)
        : base(Path.GetFileName(file), Images.ForExtension(Path.GetExtension(file)))
    {
        _download = download;
        File = file;
        Detail = file;
        download.BytesReceivedChanged += (_, _) => Report(download.BytesReceived, (long)(download.TotalBytesToReceive ?? 0));
        download.StateChanged += (_, _) =>
        {
            if (download.State != CoreWebView2DownloadState.InProgress)
                _ended.TrySetResult(download.State == CoreWebView2DownloadState.Completed);
        };
    }

    public string File { get; }

    /// <summary>
    /// Ends the task but not the download. After a lost connection, the browser engine continues with a new download of the
    /// same file and never reports the end of the old one.
    /// </summary>
    public void Abandon()
    {
        _isAbandoned = true;
        Cancel();
    }

    protected override async Task WorkAsync(CancellationToken stop)
    {
        var dispatcher = Application.Current.Dispatcher;
        await using var cancellation = stop.Register(() => dispatcher.BeginInvoke(End));
        if (await _ended.Task)
            return;

        stop.ThrowIfCancellationRequested();
        throw new IOException(Loc.T("Browser.DownloadFailed"));

        void End()
        {
            if (!_isAbandoned && _download.State == CoreWebView2DownloadState.InProgress)
                _download.Cancel();
            _ended.TrySetResult(false);
        }
    }
}
