using OrbisPro.Core;

namespace OrbisPro.Services;

internal static class FolderSize
{
    public static (long Size, int Files) Measure(string folder, CancellationToken stop)
    {
        long size = 0;
        var files = 0;
        foreach (var file in FolderWalk.Files(folder))
        {
            if (stop.IsCancellationRequested)
                break;

            size += file.Length;
            files++;
        }

        return (size, files);
    }
}
