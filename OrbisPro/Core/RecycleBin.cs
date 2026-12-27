using System.IO;

namespace OrbisPro.Core;

internal static class RecycleBin
{
    private const uint Delete = 3;
    private const ushort Silent = 0x0004;
    private const ushort NoConfirmation = 0x0010;
    private const ushort AllowUndo = 0x0040;
    private const ushort NoErrorUi = 0x0400;
    private const ushort WarnBeforePermanentDelete = 0x4000;

    /// <summary>
    /// Moves a file or folder to the Recycle Bin. Drives without a Recycle Bin (network, some USB sticks) make
    /// Windows ask before anything is deleted for good.
    /// </summary>
    public static void MoveTo(string path)
    {
        if (!File.Exists(path) && !Directory.Exists(path))
            throw new FileNotFoundException(null, path);

        var operation = new Native.FileOperation
        {
            Function = Delete,
            From = path + '\0' + '\0',
            Flags = Silent | NoConfirmation | AllowUndo | NoErrorUi | WarnBeforePermanentDelete
        };

        var result = Native.SHFileOperation(ref operation);
        if (result != 0 || operation.AnyOperationsAborted)
            throw new IOException($"Windows could not delete \"{path}\" (code 0x{result:X}).");
    }
}
