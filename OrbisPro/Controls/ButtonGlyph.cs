using System.Windows;
using System.Windows.Controls;
using OrbisPro.Input;

namespace OrbisPro.Controls;

/// <summary>Picture of a button. Follows the device in use and the selected button layout.</summary>
internal sealed class ButtonGlyph : Image
{
    public static readonly DependencyProperty ButtonProperty =
        DependencyProperty.Register(nameof(Button), typeof(PadButton), typeof(ButtonGlyph),
            new PropertyMetadata(PadButton.None, static (sender, _) => ((ButtonGlyph)sender).Refresh()));

    public static readonly DependencyProperty KeyNameProperty =
        DependencyProperty.Register(nameof(KeyName), typeof(string), typeof(ButtonGlyph),
            new PropertyMetadata(null, static (sender, _) => ((ButtonGlyph)sender).Refresh()));

    public ButtonGlyph()
    {
        Width = 48;
        Height = 48;
        Loaded += (_, _) =>
        {
            ButtonGlyphs.Changed += OnGlyphsChanged;
            Refresh();
        };
        Unloaded += (_, _) => ButtonGlyphs.Changed -= OnGlyphsChanged;
    }

    public PadButton Button
    {
        get => (PadButton)GetValue(ButtonProperty);
        set => SetValue(ButtonProperty, value);
    }

    /// <summary>Keyboard key shown instead of the usual one for this button.</summary>
    public string? KeyName
    {
        get => (string?)GetValue(KeyNameProperty);
        set => SetValue(KeyNameProperty, value);
    }

    // Raised on the gamepad thread.
    private void OnGlyphsChanged() => Dispatcher.BeginInvoke(Refresh);

    private void Refresh() => Source = ButtonGlyphs.Get(Button, KeyName);
}
