using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Localization;

namespace OrbisPro.Shell;

/// <summary>A button with its meaning, shown at the bottom of a page. Clicking it works like pressing the button.</summary>
internal sealed class Hint(PadButton button, string textKey) : ObservableObject
{
    public PadButton Button { get; } = button;

    /// <summary>
    /// Key shown instead of the usual one, for example "Esc" while a text is typed. An empty name hides the hint
    /// while the keyboard is in use.
    /// </summary>
    public string? KeyName { get; init; }

    public string TextKey { get; set { if (Set(ref field, value)) Raise(nameof(Text)); } } = textKey;

    public string Text => Loc.T(TextKey);

    public bool IsVisible { get; set => Set(ref field, value); } = true;

    /// <summary>"Back" stands on the left side, everything else on the right.</summary>
    public bool IsLeft => Button == PadButton.Circle;

    public void RefreshText() => Raise(nameof(Text));
}
