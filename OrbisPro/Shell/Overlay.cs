using System.Windows.Controls;
using System.Windows.Input;
using OrbisPro.Input;

namespace OrbisPro.Shell;

/// <summary>Dialog or menu above the pages. Receives all buttons until it closes.</summary>
internal abstract class Overlay : UserControl
{
    private readonly TaskCompletionSource _closed = new();

    protected Overlay() => Focusable = false;

    /// <summary>Ends when the overlay closes.</summary>
    public Task Closed => _closed.Task;

    /// <summary>True while the physical keyboard types text. Keys then arrive in <see cref="OnKey"/>.</summary>
    public virtual bool IsTyping => false;

    public abstract void OnButton(PadButton button, bool repeat);

    /// <summary>Returns true when the key was used and must not reach the text field.</summary>
    public virtual bool OnKey(Key key) => false;

    /// <summary>Starts the closing animation.</summary>
    public virtual void OnClosing()
    {
    }

    /// <summary>Closes the overlay. The caller continues with the values stored in it.</summary>
    public void Close() => _closed.TrySetResult();

    /// <summary>Closes the overlay without an answer.</summary>
    public virtual void Cancel() => Close();
}
