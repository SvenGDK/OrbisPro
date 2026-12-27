using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Services;

namespace OrbisPro.Shell;

/// <summary>Dialogs and menus above the pages.</summary>
internal sealed partial class ShellWindow
{
    private const int OverlayFade = 160;

    private readonly List<Overlay> _overlays = [];

    public bool HasOverlay => _overlays.Count > 0;

    private Overlay? CurrentOverlay => _overlays.Count > 0 ? _overlays[^1] : null;

    /// <summary>Shows a message until the user closes it.</summary>
    public Task ShowMessageAsync(string title, string text)
    {
        SoundService.Play(UiSound.Message);
        return ShowOverlayAsync(new MessageDialog(title, text, null));
    }

    /// <summary>Asks a question. Returns true when the user confirms.</summary>
    /// <param name="confirmKey">Text key for the confirming button.</param>
    public async Task<bool> ConfirmAsync(string title, string text, string confirmKey = "Hint.Confirm", string cancelKey = "Hint.Cancel")
    {
        SoundService.Play(UiSound.Message);
        var dialog = new MessageDialog(title, text, confirmKey, cancelKey);
        await ShowOverlayAsync(dialog);
        return dialog.Confirmed;
    }

    /// <summary>Opens the menu on the right side. Returns the index of the chosen entry, or -1.</summary>
    public async Task<int> ChooseAsync(IReadOnlyList<string> entries, int selected = 0, string title = "")
    {
        if (entries.Count == 0)
            return -1;

        SoundService.Play(UiSound.Options);
        var menu = new SideMenu(entries, selected, title);
        await ShowOverlayAsync(menu);
        return menu.Choice;
    }

    /// <summary>Asks for a text. Returns null when the user cancels.</summary>
    public async Task<string?> AskTextAsync(string title, string text = "", TextKind kind = TextKind.Text)
    {
        SoundService.Play(UiSound.Options);
        var input = new TextInput(title, text, kind);
        await ShowOverlayAsync(input);
        return input.Result;
    }

    public async Task ShowOverlayAsync(Overlay overlay)
    {
        _overlays.Add(overlay);
        OverlayHost.Children.Add(overlay);

        // Otherwise a web page below would still receive the keys.
        Focus();
        Anim.Fade(overlay, 1, OverlayFade, 0);

        await overlay.Closed;

        _overlays.Remove(overlay);
        overlay.IsHitTestVisible = false;
        overlay.OnClosing();
        Anim.Fade(overlay, 0, OverlayFade, done: () => OverlayHost.Children.Remove(overlay));
        if (!HasOverlay)
            Focus();
    }

    /// <summary>Closes the open dialog or menu without an answer.</summary>
    public void CancelOverlay() => CurrentOverlay?.Cancel();

    private bool HandleOverlayButton(PadButton button, bool repeat)
    {
        if (CurrentOverlay is not { } overlay)
            return false;

        overlay.OnButton(button, repeat);
        return true;
    }

    private void DismissOverlays()
    {
        foreach (var overlay in _overlays.ToArray())
            overlay.Cancel();
    }
}
