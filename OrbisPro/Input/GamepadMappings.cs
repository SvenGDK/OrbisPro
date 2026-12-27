using System.Text.RegularExpressions;
using SDL;
using static SDL.SDL3;

namespace OrbisPro.Input;

/// <summary>Button assignments of the connected gamepads for emulators that also use SDL.</summary>
internal static partial class GamepadMappings
{
    /// <summary>Name of the environment variable from which SDL reads assignments.</summary>
    public const string Variable = "SDL_GAMECONTROLLERCONFIG";

    /// <summary>
    /// Assignments without the PS or Xbox button. It leads to the Home screen of OrbisPro, but some emulators would also
    /// pause the game or open their menu with it.
    /// </summary>
    public static string WithoutHomeButton()
    {
        using var ids = SDL_GetGamepads();
        var lines = new List<string>();

        // Assignments that the user has set up in Windows. The later ones count for a connected gamepad.
        if (Environment.GetEnvironmentVariable(Variable) is { Length: > 0 } own)
            lines.Add(own);

        for (var n = 0; n < (ids?.Count ?? 0); n++)
        {
            if (SDL_GetGamepadMappingForID(ids![n]) is { Length: > 0 } mapping)
                lines.Add(HomeButton().Replace(mapping, string.Empty));
        }

        return string.Join('\n', lines.Distinct());
    }

    [GeneratedRegex("(?<=,)guide:[^,]*,")]
    private static partial Regex HomeButton();
}
