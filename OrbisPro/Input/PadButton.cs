namespace OrbisPro.Input;

/// <summary>Buttons of a PlayStation controller. Keyboard, mouse and every gamepad are translated to them.</summary>
internal enum PadButton
{
    None,
    Cross,
    Circle,
    Square,
    Triangle,
    L1,
    R1,
    L2,
    R2,
    L3,
    R3,
    Share,
    Options,
    PS,
    TouchPad,
    Up,
    Down,
    Left,
    Right,
    ScrollUp,
    ScrollDown,

    /// <summary>L1 and R1 together, or F1: reload the Home screen.</summary>
    Reload
}

internal enum ButtonSource
{
    Keyboard,
    Mouse,
    Gamepad
}
