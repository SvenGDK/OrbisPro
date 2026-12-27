using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using OrbisPro.Controls;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Settings;

/// <summary>Shows all buttons, sticks and triggers of the connected gamepads.</summary>
internal sealed partial class GamepadTesterPage : OrbisPage
{
    private const double StickRange = 95;
    private static readonly TimeSpan CloseTime = TimeSpan.FromSeconds(1);

    private static readonly PadButton[] ShownButtons =
    [
        PadButton.Cross, PadButton.Circle, PadButton.Square, PadButton.Triangle, PadButton.Up, PadButton.Down, PadButton.Left, PadButton.Right,
        PadButton.L1, PadButton.R1, PadButton.L2, PadButton.R2, PadButton.L3, PadButton.R3, PadButton.Share, PadButton.Options, PadButton.PS, PadButton.TouchPad
    ];

    private readonly DispatcherTimer _timer = new(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) };
    private readonly Dictionary<PadButton, Border> _buttons = [];
    private int _slot;
    private DateTime? _closeSince;

    public GamepadTesterPage()
    {
        InitializeComponent();
        foreach (var button in ShownButtons)
            Buttons.Children.Add(CreateButton(button));
        _timer.Tick += (_, _) => Update();
        SetHints(new Hint(PadButton.Circle, "Hint.Close") { KeyName = "Esc" });
    }

    public override bool ShowsEveryButton => true;

    public override bool IsMirrored => false;

    public override void OnOpened() => _timer.Start();

    protected override void OnClosed() => _timer.Stop();

    /// <summary>Buttons of the gamepad are only shown. The keyboard and the mouse close the page.</summary>
    public override bool OnButton(PadButton button, bool repeat)
    {
        if (ButtonGlyphs.Device == ButtonSource.Gamepad)
            return true;

        if (button == PadButton.Circle && !repeat)
            Close();
        return true;
    }

    private void Close()
    {
        SoundService.Play(UiSound.Back);
        Shell.Close(this);
    }

    /// <summary>L1, Share and other names are the same in every language.</summary>
    private static string NameOf(PadButton button) => button is PadButton.Cross or PadButton.Circle or PadButton.Square or PadButton.Triangle
        or PadButton.Up or PadButton.Down or PadButton.Left or PadButton.Right or PadButton.TouchPad ? Loc.T($"Button.{button}") : button.ToString();

    private Border CreateButton(PadButton button)
    {
        var picture = new ButtonGlyph { Button = button, Width = 60, Height = 60 };
        var text = new TextBlock { Text = NameOf(button), Style = (Style)FindResource("SmallText"), FontSize = 17, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.Wrap };
        var border = new Border
        {
            Width = 102,
            Height = 112,
            Margin = new Thickness(4),
            Background = (Brush)FindResource("PanelLightBrush"),
            BorderBrush = Brushes.Transparent,
            BorderThickness = new Thickness(3),
            Child = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = { picture, text } }
        };
        _buttons[button] = border;
        return border;
    }

    private void Update()
    {
        // The gamepad that is in use is shown.
        var states = Enumerable.Range(0, GamepadService.SlotCount).Select(Shell.Gamepads.GetState).ToArray();
        for (var i = 0; i < states.Length; i++)
        {
            if (states[i] is { Pressed.Count: > 0 })
                _slot = i;
        }

        if (states[_slot] is null)
            _slot = Math.Max(0, Array.FindIndex(states, state => state is not null));
        if (states[_slot] is not { } gamepad)
        {
            Panel.Visibility = Visibility.Collapsed;
            EmptyText.Visibility = Visibility.Visible;
            return;
        }

        Panel.Visibility = Visibility.Visible;
        EmptyText.Visibility = Visibility.Collapsed;
        NameText.Text = $"{_slot + 1}: {gamepad.Name}";
        BatteryText.Text = gamepad.BatteryPercent is { } percent ? Loc.F(gamepad.Charging ? "Tester.Charging" : "Tester.Battery", Loc.Percent(percent)) : string.Empty;

        foreach (var (button, border) in _buttons)
        {
            var isPressed = gamepad.Pressed.Contains(button);
            border.BorderBrush = isPressed ? Brushes.White : Brushes.Transparent;
            border.Background = isPressed ? (Brush)FindResource("AccentBrush") : (Brush)FindResource("PanelLightBrush");
        }

        LeftTrigger.Value = gamepad.LeftTrigger;
        RightTrigger.Value = gamepad.RightTrigger;
        ShowStick(LeftStick, LeftText, gamepad.LeftX, gamepad.LeftY, gamepad.Pressed.Contains(PadButton.L3));
        ShowStick(RightStick, RightText, gamepad.RightX, gamepad.RightY, gamepad.Pressed.Contains(PadButton.R3));

        // Every single button is needed for the test, so a combination closes the page.
        if (!gamepad.Pressed.Contains(PadButton.Circle) || !gamepad.Pressed.Contains(PadButton.Square))
            _closeSince = null;
        else if (_closeSince is null)
            _closeSince = DateTime.UtcNow;
        else if (DateTime.UtcNow - _closeSince > CloseTime)
            Close();
    }

    private void ShowStick(Ellipse stick, TextBlock text, float x, float y, bool isPressed)
    {
        Canvas.SetLeft(stick, StickRange + x * StickRange);
        Canvas.SetTop(stick, StickRange + y * StickRange);
        stick.Fill = isPressed ? (Brush)FindResource("AccentBrush") : Brushes.White;
        text.Text = string.Create(CultureInfo.CurrentCulture, $"X {x:0.00}   Y {y:0.00}");
    }
}
