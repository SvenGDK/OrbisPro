using System.IO;
using OrbisPro.Localization;

namespace OrbisPro.Core;

internal static class DriveSpace
{
    /// <exception cref="IOException">The drive does not have enough space.</exception>
    public static void Check(string folder, long needed)
    {
        // Windows does not know the space of folders in the network.
        if (Path.GetPathRoot(Path.GetFullPath(folder)) is not { Length: > 0 } root || root.StartsWith(@"\\", StringComparison.Ordinal))
            return;

        var free = new DriveInfo(root).AvailableFreeSpace;
        if (free < needed)
            throw new IOException(Loc.F("Task.DriveFull", root, Format.Size(needed), Format.Size(free)));
    }
}
