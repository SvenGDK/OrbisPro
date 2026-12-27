using System.Diagnostics;
using OrbisPro.Core;

namespace OrbisPro.Services;

/// <summary>A program with a visible window.</summary>
internal sealed record OpenWindow(nint Handle, uint ProcessId, string Title, string ProcessName, string? Path);

/// <summary>Lists, shows and closes the windows of other programs.</summary>
internal static class WindowList
{
    private const int Style = -16;
    private const long MinimizeBox = 0x00020000;
    private const long FrameAndTitle = 0x00CF0000;
    private const long Popup = 0x80000000;
    private const uint FrameChanged = 0x0020;
    private const int ExtendedStyle = -20;
    private const long ToolWindow = 0x80;
    private const uint Owner = 4;
    private const int CloakedAttribute = 14;
    private const int Restore = 9;
    private const uint CloseMessage = 0x0010;
    private static readonly TimeSpan CloseTimeout = TimeSpan.FromSeconds(3);

    /// <summary>Parts of Windows that show the desktop and the windows of apps from the Microsoft Store.</summary>
    private static readonly string[] Hosts = ["explorer", "ApplicationFrameHost"];

    /// <summary>Same selection as the taskbar: visible, titled, not a tool window and not hidden by Windows.</summary>
    public static IReadOnlyList<OpenWindow> Read()
    {
        var handles = new List<nint>();
        Native.EnumWindows((window, _) =>
        {
            if (Native.IsWindowVisible(window)
                && Native.GetWindow(window, Owner) == 0
                && (Native.GetWindowLongPtr(window, ExtendedStyle) & ToolWindow) == 0
                && (Native.DwmGetWindowAttribute(window, CloakedAttribute, out var cloaked, sizeof(int)) != 0 || cloaked == 0))
                handles.Add(window);
            return true;
        }, 0);

        var result = new List<OpenWindow>();
        foreach (var window in handles)
        {
            Native.GetWindowThreadProcessId(window, out var processId);
            if (processId == Environment.ProcessId || processId == 0)
                continue;

            var title = TitleOf(window);
            if (title.Length == 0 || title == "Program Manager")
                continue;

            var path = ProcessTree.PathOf(processId);
            var name = path is null ? string.Empty : System.IO.Path.GetFileNameWithoutExtension(path);
            result.Add(new OpenWindow(window, processId, title, name, path));
        }

        return result;
    }

    /// <summary>Brings a window to the front and restores it when it is minimised.</summary>
    public static void Show(nint window)
    {
        if (Native.IsIconic(window))
            Native.ShowWindow(window, Restore);
        Native.SetForegroundWindow(window);
    }

    /// <summary>
    /// Removes frame, title and menu of a window and puts it over the whole screen. Messages and windows that were changed
    /// before stay as they are.
    /// </summary>
    public static void FillScreen(nint window)
    {
        var style = Native.GetWindowLongPtr(window, Style);
        if ((style & MinimizeBox) == 0 || Native.IsIconic(window))
            return;

        Native.SetMenu(window, 0);
        Native.SetWindowLongPtr(window, Style, (nint)((style & ~FrameAndTitle) | Popup));
        Native.SetWindowPos(window, 0, 0, 0, Native.GetSystemMetrics(0), Native.GetSystemMetrics(1), FrameChanged);
    }

    /// <summary>Main window of one of the processes, or 0.</summary>
    public static nint FindFor(IReadOnlySet<uint> processes) =>
        Read().FirstOrDefault(window => processes.Contains(window.ProcessId))?.Handle ?? 0;

    /// <summary>Asks a window to close, like its button in the title bar.</summary>
    public static void RequestClose(OpenWindow window) => Native.PostMessage(window.Handle, CloseMessage, 0, 0);

    /// <summary>
    /// Closes a window. The program is only ended when the window does not react and is the last one of the program.
    /// </summary>
    public static async Task CloseAsync(OpenWindow window)
    {
        RequestClose(window);
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < CloseTimeout)
        {
            await Task.Delay(100);
            if (!Native.IsWindowVisible(window.Handle))
                return;
        }

        if (Hosts.Contains(window.ProcessName, StringComparer.OrdinalIgnoreCase)
            || (await Task.Run(Read)).Any(other => other.ProcessId == window.ProcessId && other.Handle != window.Handle))
            return;

        try
        {
            using var process = Process.GetProcessById((int)window.ProcessId);
            process.Kill(entireProcessTree: true);
        }
        catch (Exception e) when (e is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            Log.Warn($"\"{window.Title}\" could not be closed", e);
        }
    }

    private static string TitleOf(nint window)
    {
        var buffer = new char[256];
        var length = Native.GetWindowText(window, buffer, buffer.Length);
        return new string(buffer, 0, length).Trim();
    }
}
