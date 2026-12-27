using System.Windows.Media;
using OrbisPro.Localization;
using OrbisPro.Services;

namespace OrbisPro.Tasks;

/// <summary>Downloads a file into a folder.</summary>
internal sealed class DownloadTask : BackgroundTask
{
    private readonly FileDownload _download;

    /// <param name="size">Size from the publisher in bytes, or 0 when it is unknown.</param>
    public DownloadTask(string title, ImageSource? picture, string address, string file, long size = 0) : base(title, picture)
    {
        _download = new FileDownload(address, file, size, Report, () => Status = Loc.T("Task.Reconnecting"));
        File = file;
        Detail = file;
    }

    /// <summary>Path of the finished file.</summary>
    public string File { get; }

    protected override Task WorkAsync(CancellationToken stop) => _download.RunAsync(stop);
}
