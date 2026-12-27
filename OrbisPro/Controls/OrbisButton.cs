using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Controls;

/// <summary>Button with a white border while it is selected. Pages decide which button is selected.</summary>
internal sealed class OrbisButton : ContentControl
{
    public static readonly DependencyProperty IsSelectedProperty =
        DependencyProperty.Register(nameof(IsSelected), typeof(bool), typeof(OrbisButton), new PropertyMetadata(false));

    static OrbisButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(OrbisButton), new FrameworkPropertyMetadata(typeof(OrbisButton)));
        FocusableProperty.OverrideMetadata(typeof(OrbisButton), new FrameworkPropertyMetadata(false));
    }

    public bool IsSelected
    {
        get => (bool)GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public event Action<OrbisButton>? Clicked;

    public event Action<OrbisButton>? Hovered;

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (IsSelected || Hovered is null || !ShellWindow.Current.IsPointerMoving)
            return;

        SoundService.Play(UiSound.Move);
        Hovered.Invoke(this);
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);
        e.Handled = true;
        Clicked?.Invoke(this);
    }
}

/// <summary>Moves the selection through a fixed group of buttons.</summary>
internal sealed class ButtonGroup
{
    private readonly OrbisButton[] _buttons;

    public ButtonGroup(Action<OrbisButton> clicked, params OrbisButton[] buttons)
    {
        _buttons = buttons;
        foreach (var button in buttons)
        {
            button.Hovered += Select;
            button.Clicked += sender =>
            {
                Select(sender);
                clicked(sender);
            };
        }

        if (buttons.Length > 0)
            buttons[0].IsSelected = true;
    }

    public OrbisButton Selected => _buttons.FirstOrDefault(button => button.IsSelected) ?? _buttons[0];

    public void Select(OrbisButton button)
    {
        foreach (var other in _buttons)
            other.IsSelected = ReferenceEquals(other, button);
    }

    /// <summary>Moves to the next visible button and starts again at the other end.</summary>
    public void Move(int step)
    {
        var visible = _buttons.Where(button => button.Visibility == Visibility.Visible).ToArray();
        if (visible.Length < 2)
            return;

        var index = Array.IndexOf(visible, Selected);
        Select(visible[(index + step + visible.Length) % visible.Length]);
        SoundService.Play(UiSound.Move);
    }
}
