using System.Windows.Media;
using OrbisPro.Config;
using OrbisPro.Services;

namespace OrbisPro.Input;

/// <summary>Finds the picture for a button, matching the device in use and the button layout from the settings.</summary>
internal static class ButtonGlyphs
{
    public const string Automatic = "Auto";

    public static readonly string[] Layouts =
        [Automatic, "PS3", "PS4", "PS5", "PS Vita", "Steam", "Steam Deck", "Xbox 360", "ROG Ally"];

    private static ButtonSource _device = ButtonSource.Keyboard;
    private static string _detectedLayout = "PS4";

    /// <summary>Raised when the pictures must be loaded again.</summary>
    public static event Action? Changed;

    public static ButtonSource Device
    {
        get => _device;
        set
        {
            // The mouse shows the keyboard keys.
            if (value == ButtonSource.Mouse)
                value = ButtonSource.Keyboard;
            if (_device == value)
                return;
            _device = value;
            Changed?.Invoke();
        }
    }

    /// <summary>Layout of the gamepad that was used last. Only applies while the setting is "Auto".</summary>
    public static string DetectedLayout
    {
        get => _detectedLayout;
        set
        {
            if (_detectedLayout == value)
                return;
            _detectedLayout = value;
            Changed?.Invoke();
        }
    }

    public static void Refresh() => Changed?.Invoke();

    /// <param name="keyName">Key to show instead of the usual one, for example "Esc". An empty name stands for no key.</param>
    public static ImageSource? Get(PadButton button, string? keyName = null)
    {
        var path = _device != ButtonSource.Keyboard ? GamepadPath(button)
            : keyName switch { null => KeyboardPath(button), "" => null, _ => $"Keys/{keyName}_Key_Dark.png" };
        return path is null ? null : Images.Icon(path);
    }

    private static string? KeyboardPath(PadButton button)
    {
        var key = button switch
        {
            PadButton.Cross => "X",
            PadButton.Circle => "C",
            PadButton.Triangle => "A",
            PadButton.Square => "S",
            PadButton.Options => "F2",
            PadButton.Share => "O",
            PadButton.PS => "Home",
            PadButton.Reload => "F1",
            PadButton.L1 or PadButton.L2 => "Page_Up",
            PadButton.R1 or PadButton.R2 => "Page_Down",
            PadButton.Up => "Arrow_Up",
            PadButton.Down => "Arrow_Down",
            PadButton.Left => "Arrow_Left",
            PadButton.Right => "Arrow_Right",
            _ => null
        };
        return key is null ? null : $"Keys/{key}_Key_Dark.png";
    }

    private static string? GamepadPath(PadButton button)
    {
        var layout = AppSettings.Current.ButtonLayout;
        if (layout == Automatic || !Layouts.Contains(layout))
            layout = _detectedLayout;

        return layout switch
        {
            "PS3" => PlayStation("PS3/PS3", button, "Start", "Select"),
            "PS5" => PlayStation("PS5/PS5", button, "Options", "Share"),
            "PS Vita" => button switch
            {
                PadButton.L1 or PadButton.L2 => "Buttons/PSV/Vita_Bumpter_Left.png",
                PadButton.R1 or PadButton.R2 => "Buttons/PSV/Vita_Bumper_Right.png",
                PadButton.PS => "Buttons/PSV/Vita_Power.png",
                _ => PlayStation("PSV/Vita", button, "Start", "Select")
            },
            "Steam" => Xbox("Steam/Steam", button, "Start", "Back", "LB", "RB", "LT", "RT", "Left_Track"),
            "Steam Deck" => Xbox("SteamDeck/SteamDeck", button, "Menu", "Inventory", "L1", "R1", "L2", "R2", "Dpad"),
            "Xbox 360" => Xbox("Xbox360/360", button, "Start", "Back", "LB", "RB", "LT", "RT", "Dpad"),
            "ROG Ally" => button switch
            {
                PadButton.Cross => "Buttons/ROGAlly/rog_a.png",
                PadButton.Circle => "Buttons/ROGAlly/rog_b.png",
                PadButton.Square => "Buttons/ROGAlly/rog_x.png",
                PadButton.Triangle => "Buttons/ROGAlly/rog_y.png",
                PadButton.Options => "Buttons/ROGAlly/rog_options.png",
                _ => Xbox("Xbox360/360", button, "Start", "Back", "LB", "RB", "LT", "RT", "Dpad")
            },
            _ => PlayStation("PS4/PS4", button, "Options", "Share")
        };
    }

    private static string? PlayStation(string prefix, PadButton button, string options, string share)
    {
        var name = button switch
        {
            PadButton.Cross => "Cross",
            PadButton.Circle => "Circle",
            PadButton.Square => "Square",
            PadButton.Triangle => "Triangle",
            PadButton.Options => options,
            PadButton.Share => share,
            PadButton.L1 or PadButton.R1 or PadButton.L2 or PadButton.R2 => button.ToString(),
            _ => Direction(button, "Dpad")
        };
        return name is null ? null : $"Buttons/{prefix}_{name}.png";
    }

    private static string? Xbox(string prefix, PadButton button, string options, string share, string l1, string r1, string l2, string r2, string dpad)
    {
        var name = button switch
        {
            PadButton.Cross => "A",
            PadButton.Circle => "B",
            PadButton.Square => "X",
            PadButton.Triangle => "Y",
            PadButton.Options => options,
            PadButton.Share => share,
            PadButton.L1 => l1,
            PadButton.R1 => r1,
            PadButton.L2 => l2,
            PadButton.R2 => r2,
            _ => Direction(button, dpad)
        };
        return name is null ? null : $"Buttons/{prefix}_{name}.png";
    }

    private static string? Direction(PadButton button, string dpad) =>
        button is PadButton.Up or PadButton.Down or PadButton.Left or PadButton.Right ? $"{dpad}_{button}" : null;
}
