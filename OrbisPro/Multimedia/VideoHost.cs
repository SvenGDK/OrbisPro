using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace OrbisPro.Multimedia;

/// <summary>Window inside the page into which VLC draws the video.</summary>
internal sealed partial class VideoHost : HwndHost
{
    private const uint Child = 0x40000000;
    private const uint Visible = 0x10000000;
    private const uint ClipChildren = 0x02000000;
    private const uint BlackRectangle = 0x4;

    protected override HandleRef BuildWindowCore(HandleRef hwndParent) =>
        new(this, CreateWindowEx(0, "static", string.Empty, Child | Visible | ClipChildren | BlackRectangle, 0, 0, 1, 1, hwndParent.Handle, 0, 0, 0));

    protected override void DestroyWindowCore(HandleRef hwnd) => DestroyWindow(hwnd.Handle);

    [LibraryImport("user32.dll", EntryPoint = "CreateWindowExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint CreateWindowEx(
        uint extendedStyle, string className, string name, uint style, int x, int y, int width, int height, nint parent, nint menu, nint instance, nint parameter);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DestroyWindow(nint window);
}
