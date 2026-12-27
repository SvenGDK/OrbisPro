using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using OrbisPro.Input;
using OrbisPro.Localization;

namespace OrbisPro.Shell;

/// <summary>
/// Base class of all pages. Pages are designed for 1920 x 1080 units and the shell scales them to the screen.
/// </summary>
internal abstract class OrbisPage : UserControl
{
    public static readonly DependencyProperty HintsProperty =
        DependencyProperty.Register(nameof(Hints), typeof(ObservableCollection<Hint>), typeof(OrbisPage));

    protected OrbisPage()
    {
        Focusable = false;
        Hints = [];
    }

    public ObservableCollection<Hint> Hints
    {
        get => (ObservableCollection<Hint>)GetValue(HintsProperty);
        private init => SetValue(HintsProperty, value);
    }

    protected static ShellWindow Shell => ShellWindow.Current;

    /// <summary>While a task runs, the shell sends no buttons to the page. Dialogs opened by the task still work.</summary>
    public bool IsBusy { get; private set; }

    /// <summary>True after the page was removed. Work that ends later must not show messages or start anything.</summary>
    public bool IsClosed { get; private set; }

    /// <summary>True for pages that fill the window without scaling, such as the media player.</summary>
    public virtual bool IsFullWindow => false;

    /// <summary>
    /// True for pages that Arabic and Hebrew mirror. Left and Right change their places there, so that Left always leads to the
    /// previous entry.
    /// </summary>
    public virtual bool IsMirrored => Loc.IsRightToLeft;

    /// <summary>True for pages that handle mouse clicks and the wheel on their own.</summary>
    public virtual bool UsesMouse => false;

    /// <summary>True while typed letters belong to a control on the page and must not work as buttons.</summary>
    public virtual bool IsTyping => false;

    /// <summary>Keys that keep working as buttons while the user types.</summary>
    public virtual bool IsButtonKey(Key key) => key is Key.Escape or Key.F1 or Key.F2;

    /// <summary>True for a page that also shows the PS button of a gamepad, which leads to Home everywhere else.</summary>
    public virtual bool ShowsEveryButton => false;

    /// <summary>The page is visible for the first time.</summary>
    public virtual void OnOpened()
    {
    }

    /// <summary>The page above this one was closed.</summary>
    public virtual void OnReturned()
    {
    }

    /// <summary>The page was removed. Stop everything that still runs.</summary>
    protected virtual void OnClosed()
    {
    }

    /// <summary>Called by the shell when it removes the page.</summary>
    public void EndUse()
    {
        IsClosed = true;
        OnClosed();
    }

    /// <summary>Handles a button. Returns false when the page does not use it.</summary>
    /// <param name="repeat">The button is held down.</param>
    public abstract bool OnButton(PadButton button, bool repeat);

    /// <summary>Runs a task and ignores further buttons until it ends.</summary>
    protected async void Run(Func<Task> task)
    {
        if (IsBusy)
            return;

        IsBusy = true;
        try
        {
            await task();
        }
        finally
        {
            IsBusy = false;
        }
    }

    protected void SetHints(params Hint[] hints)
    {
        Hints.Clear();
        foreach (var hint in hints)
            Hints.Add(hint);
    }

    protected Hint? FindHint(PadButton button) => Hints.FirstOrDefault(hint => hint.Button == button);

    /// <summary>Changes the text of a hint, or hides it when the key is null.</summary>
    protected void UpdateHint(PadButton button, string? textKey)
    {
        if (FindHint(button) is not { } hint)
            return;

        hint.IsVisible = textKey is not null;
        if (textKey is not null)
            hint.TextKey = textKey;
    }
}
