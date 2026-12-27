using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace OrbisPro.Services;

/// <summary>Reads the target of a Windows shortcut (.lnk).</summary>
internal static class ShortcutFile
{
    private const int MaximumPath = 1024;

    /// <summary>Returns null for shortcuts without a file, for example to Control Panel pages.</summary>
    public static string? ReadTarget(string path)
    {
        var link = (IShellLink)new ShellLink();
        try
        {
            ((IPersistFile)link).Load(path, 0);
            var target = new StringBuilder(MaximumPath);
            link.GetPath(target, target.Capacity, 0, 0);
            return target.Length > 0 ? Environment.ExpandEnvironmentVariables(target.ToString()) : null;
        }
        catch (Exception e) when (e is COMException or IOException or UnauthorizedAccessException)
        {
            return null;
        }
        finally
        {
            Marshal.FinalReleaseComObject(link);
        }
    }

    [ComImport, Guid("00021401-0000-0000-C000-000000000046")]
    private class ShellLink;

    /// <summary>Only the first method is used, so the others are not declared.</summary>
    [ComImport, Guid("000214F9-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellLink
    {
        void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder path, int length, nint findData, uint flags);
    }
}
