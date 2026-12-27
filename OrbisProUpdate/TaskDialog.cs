using System.Runtime.InteropServices;

namespace OrbisPro.Updater;

/// <summary>What the progress window shows.</summary>
/// <param name="Percent">Progress from 0 to 100, or null while the duration is unknown.</param>
internal sealed record Progress(string Heading, string Text, double? Percent = null, bool CanCancel = true);

/// <summary>Windows of the updater. They use the task dialog of Windows.</summary>
internal static unsafe partial class TaskDialog
{
    private const int CancelButton = 2, FirstButton = 100;

    private static readonly Lock Gate = new();
    private static Progress _progress = new(string.Empty, string.Empty);
    private static Progress? _shown;
    private static CancellationTokenSource? _stop;
    private static Task? _work;

    /// <summary>Shows a message and returns the number of the chosen button, or -1 when the window was closed.</summary>
    public static int Show(string heading, string text, bool isError, params ReadOnlySpan<string> buttons)
    {
        var choice = Open(heading, text, isError ? Flags.None : Flags.OwnIcon, isError, buttons, FirstButton, null);
        return choice >= FirstButton ? choice - FirstButton : -1;
    }

    /// <summary>Shows a progress window until the work ends. Closing the window cancels the work.</summary>
    public static void Run(Func<CancellationToken, Task> work)
    {
        using var stop = new CancellationTokenSource();
        _stop = stop;
        _shown = null;
        _work = Task.Run(() => work(stop.Token));
        var start = _progress;
        Open(start.Heading, start.Text, Flags.OwnIcon | Flags.ProgressBar | Flags.Timer | Flags.CanBeMinimized | Flags.CanBeClosed, false, [Texts.Cancel], CancelButton, &OnMessage);

        // The window can also fail to open. The work still has to end first.
        _work.GetAwaiter().GetResult();
    }

    public static void Report(Progress progress)
    {
        lock (Gate)
            _progress = progress;
    }

    private static int Open(string heading, string text, Flags flags, bool isError, ReadOnlySpan<string> texts, int firstNumber, delegate* unmanaged<nint, uint, nint, nint, nint, int> onMessage)
    {
        const ushort errorIcon = 0xFFFE;
        var buttons = stackalloc Button[texts.Length];
        for (var i = 0; i < texts.Length; i++)
            buttons[i] = new Button { Number = firstNumber + i, Text = (char*)Marshal.StringToHGlobalUni(texts[i]) };

        try
        {
            fixed (char* title = Texts.Title, headingText = heading, contentText = text)
            {
                var settings = new Settings
                {
                    Size = (uint)sizeof(Settings), Flags = flags | Flags.CanBeClosed | (Texts.IsRightToLeft ? Flags.RightToLeft : Flags.None), Title = title, Heading = headingText, Content = contentText,
                    Icon = isError ? errorIcon : LoadIcon(GetModuleHandle(null), ApplicationIcon),
                    ButtonCount = (uint)texts.Length, Buttons = buttons, DefaultButton = firstNumber, OnMessage = onMessage, Width = 260
                };
                var error = TaskDialogIndirect(&settings, out var chosen, null, null);
                Marshal.ThrowExceptionForHR(error);
                return chosen;
            }
        }
        finally
        {
            for (var i = 0; i < texts.Length; i++)
                Marshal.FreeHGlobal((nint)buttons[i].Text);
        }
    }

    /// <summary>Called by Windows. The timer runs five times per second.</summary>
    [UnmanagedCallersOnly]
    private static int OnMessage(nint window, uint message, nint value, nint text, nint data)
    {
        const uint created = 0, buttonClicked = 2, timer = 4;
        const int stayOpen = 1;
        switch (message)
        {
            case created:
                SetForegroundWindow(window);
                Update(window);
                break;
            case timer when _work is { IsCompleted: true }:
                SendMessage(window, ClickButton, CancelButton, 0);
                break;
            case timer:
                Update(window);
                break;
            case buttonClicked when _work is { IsCompleted: false }:
                if (_shown is { CanCancel: true })
                    _stop?.Cancel();
                return stayOpen;
        }

        return 0;
    }

    private static void Update(nint window)
    {
        Progress progress;
        lock (Gate)
            progress = _progress;
        if (progress == _shown)
            return;

        const nint content = 0, heading = 3;
        SetText(window, heading, progress.Heading);
        SetText(window, content, progress.Text);

        var isUnknown = progress.Percent is null;
        if (_shown is null || isUnknown != _shown.Percent is null)
        {
            SendMessage(window, UseMarquee, isUnknown ? 1 : 0, 0);
            SendMessage(window, SetMarquee, isUnknown ? 1 : 0, 0);
        }

        if (progress.Percent is { } percent)
            SendMessage(window, SetPosition, (nint)Math.Round(percent), 0);
        SendMessage(window, EnableButton, CancelButton, progress.CanCancel ? 1 : 0);
        _shown = progress;
    }

    private static void SetText(nint window, nint element, string text)
    {
        fixed (char* pointer = text)
            SendMessage(window, SetElementText, element, (nint)pointer);
    }

    #region Windows

    private const int ApplicationIcon = 32512;
    private const uint ClickButton = 0x400 + 102, UseMarquee = 0x400 + 103, SetPosition = 0x400 + 106, SetMarquee = 0x400 + 107, SetElementText = 0x400 + 108, EnableButton = 0x400 + 111;

    [Flags]
    private enum Flags
    {
        None = 0,
        OwnIcon = 0x2,
        CanBeClosed = 0x8,
        ProgressBar = 0x200,
        Timer = 0x800,
        RightToLeft = 0x2000,
        CanBeMinimized = 0x8000
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct Button
    {
        public int Number;
        public char* Text;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct Settings
    {
        public uint Size;
        public nint Parent;
        public nint Module;
        public Flags Flags;
        public int CommonButtons;
        public char* Title;
        public nint Icon;
        public char* Heading;
        public char* Content;
        public uint ButtonCount;
        public Button* Buttons;
        public int DefaultButton;
        public uint RadioButtonCount;
        public Button* RadioButtons;
        public int DefaultRadioButton;
        public char* VerificationText;
        public char* MoreText;
        public char* MoreButton;
        public char* LessButton;
        public nint FooterIcon;
        public char* Footer;
        public delegate* unmanaged<nint, uint, nint, nint, nint, int> OnMessage;
        public nint Data;
        public uint Width;
    }

    [LibraryImport("comctl32.dll")]
    private static partial int TaskDialogIndirect(Settings* settings, out int button, int* radioButton, int* verification);

    [LibraryImport("kernel32.dll", EntryPoint = "GetModuleHandleW")]
    private static partial nint GetModuleHandle(char* name);

    [LibraryImport("user32.dll", EntryPoint = "LoadIconW")]
    private static partial nint LoadIcon(nint module, nint name);

    [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
    private static partial nint SendMessage(nint window, uint message, nint value, nint text);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetForegroundWindow(nint window);

    #endregion
}
