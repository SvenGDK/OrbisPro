using System.Collections.ObjectModel;
using OrbisPro.Input;
using OrbisPro.Services;

namespace OrbisPro.Shell;

/// <summary>Message or question that covers the page.</summary>
internal sealed partial class MessageDialog : Overlay
{
    private readonly bool _isQuestion;

    /// <param name="confirmKey">Text key for the confirming button, or null for a message.</param>
    /// <param name="cancelKey">Text key for the button that changes nothing.</param>
    public MessageDialog(string title, string text, string? confirmKey, string cancelKey = "Hint.Cancel")
    {
        InitializeComponent();
        _isQuestion = confirmKey is not null;
        Frame.Title = title;
        Message.Text = text;
        Frame.Hints = confirmKey is null
            ? new ObservableCollection<Hint> { new(PadButton.Circle, "Hint.Close") }
            : new ObservableCollection<Hint> { new(PadButton.Circle, cancelKey), new(PadButton.Cross, confirmKey) };
    }

    public bool Confirmed { get; private set; }

    public override void OnButton(PadButton button, bool repeat)
    {
        switch (button)
        {
            case PadButton.Up or PadButton.ScrollUp:
                Scroller.ScrollToVerticalOffset(Scroller.VerticalOffset - 80);
                break;
            case PadButton.Down or PadButton.ScrollDown:
                Scroller.ScrollToVerticalOffset(Scroller.VerticalOffset + 80);
                break;
            case PadButton.Cross when !repeat:
                Confirmed = _isQuestion;
                SoundService.Play(_isQuestion ? UiSound.Select : UiSound.Back);
                Close();
                break;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Close();
                break;
        }
    }
}
