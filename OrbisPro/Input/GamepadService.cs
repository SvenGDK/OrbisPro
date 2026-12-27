using OrbisPro.Config;
using OrbisPro.Core;
using SDL;
using static SDL.SDL3;

namespace OrbisPro.Input;

/// <summary>State of one gamepad, used by the input tester and the web browser pointer.</summary>
internal readonly record struct GamepadState(
    string Name, string Layout, int? BatteryPercent, bool Charging, IReadOnlySet<PadButton> Pressed,
    float LeftX, float LeftY, float RightX, float RightY, float LeftTrigger, float RightTrigger);

/// <summary>
/// Reads up to eight gamepads on its own thread. PlayStation 4 and 5, Xbox, Switch and Steam controllers work without
/// extra drivers, can be plugged in at any time, and are also read while a game is in the foreground.
/// </summary>
internal sealed unsafe class GamepadService : IDisposable
{
    public const int SlotCount = 8;

    private const float StickPress = 0.6f;
    private const float StickRelease = 0.4f;
    private const float TriggerPress = 0.5f;
    private const int RepeatDelay = 380;
    private const int RepeatInterval = 110;
    private const int FastRepeatInterval = 55;
    private const int FastRepeatAfter = 1800;

    /// <summary>Time to wait for the second button of a combination such as Share + Options.</summary>
    private const int ComboWindow = 110;

    private const int QuietStart = 3000;

    /// <summary>The battery level is part of the first data of a gamepad and changes slowly afterwards.</summary>
    private const int BatteryInterval = 15000, UnknownBatteryInterval = 1000;

    private static readonly (SDL_GamepadButton Sdl, PadButton Button)[] ButtonMap =
    [
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_SOUTH, PadButton.Cross),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_EAST, PadButton.Circle),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_WEST, PadButton.Square),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_NORTH, PadButton.Triangle),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_LEFT_SHOULDER, PadButton.L1),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_RIGHT_SHOULDER, PadButton.R1),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_LEFT_STICK, PadButton.L3),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_RIGHT_STICK, PadButton.R3),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_BACK, PadButton.Share),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_START, PadButton.Options),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_GUIDE, PadButton.PS),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_TOUCHPAD, PadButton.TouchPad),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_DPAD_UP, PadButton.Up),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_DPAD_DOWN, PadButton.Down),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_DPAD_LEFT, PadButton.Left),
        (SDL_GamepadButton.SDL_GAMEPAD_BUTTON_DPAD_RIGHT, PadButton.Right)
    ];

    private readonly Slot?[] _slots = new Slot?[SlotCount];
    private readonly Dictionary<SDL_JoystickID, Ps3Check> _ps3Checks = [];
    private readonly GamepadState?[] _states = new GamepadState?[SlotCount];
    private readonly Lock _gate = new();
    private readonly CancellationTokenSource _stop = new();
    private Thread? _thread;
    private long _reportAfter;

    /// <summary>Raised on the gamepad thread: button and whether it is an automatic repetition.</summary>
    public event Action<PadButton, bool>? ButtonPressed;

    /// <summary>
    /// Raised on the gamepad thread with the slot number after a gamepad was plugged in or removed.
    /// Gamepads that are found right after the start are not reported.
    /// </summary>
    public event Action<int, bool, string>? ConnectionChanged;

    /// <summary>Raised on the gamepad thread for a gamepad that sends nothing with the driver of Windows.</summary>
    public event Action<string>? DriverMissing;

    /// <summary>While a game runs, only the combination that returns to Home matters.</summary>
    public bool Background { get; set; }

    public bool AnyConnected
    {
        get
        {
            lock (_gate)
                return _states.Any(state => state is not null);
        }
    }

    public GamepadState? GetState(int slot)
    {
        lock (_gate)
            return _states[slot];
    }

    /// <summary>States of all connected gamepads.</summary>
    public IReadOnlyList<GamepadState> States
    {
        get
        {
            lock (_gate)
                return [.. _states.Where(state => state is not null).Select(state => state!.Value)];
        }
    }

    public void Start()
    {
        _thread = new Thread(Run) { IsBackground = true, Name = "Gamepads" };
        _thread.Start();
    }

    public void Dispose()
    {
        _stop.Cancel();
        _thread?.Join(TimeSpan.FromSeconds(1));
    }

    private void Run()
    {
        try
        {
            SDL_SetHint(SDL_HINT_JOYSTICK_ALLOW_BACKGROUND_EVENTS, "1"u8);
            SDL_SetHint("SDL_JOYSTICK_THREAD"u8, "1"u8);

            // PS3 controllers with the driver of Sony or with DsHidMini.
            SDL_SetHint("SDL_JOYSTICK_HIDAPI_PS3_SIXAXIS_DRIVER"u8, "1"u8);
            if (!SDL_Init(SDL_InitFlags.SDL_INIT_GAMEPAD))
            {
                Log.Error($"Gamepads are not available: {SDL_GetError()}");
                return;
            }

            _reportAfter = Environment.TickCount64 + QuietStart;
            while (!_stop.IsCancellationRequested)
            {
                SDL_UpdateGamepads();
                HandleConnections();

                var wait = 25;
                var now = Environment.TickCount64;
                for (var i = 0; i < SlotCount; i++)
                {
                    if (_slots[i] is not { } slot)
                        continue;

                    if (now >= slot.NextRead)
                    {
                        slot.NextRead = now + AppSettings.Current.GetPollingInterval(i);
                        Read(i, slot, now);
                    }

                    wait = Math.Min(wait, (int)Math.Max(1, slot.NextRead - now));
                }

                _stop.Token.WaitHandle.WaitOne(Background ? 40 : wait);
            }

            foreach (var slot in _slots)
            {
                if (slot is not null)
                    SDL_CloseGamepad(slot.Gamepad);
            }

            SDL_Quit();
        }
        catch (DllNotFoundException e)
        {
            Log.Error("SDL3.dll is missing, gamepads cannot be used", e);
        }
    }

    private void HandleConnections()
    {
        SDL_Event sdlEvent;
        while (SDL_PollEvent(&sdlEvent))
        {
            // The events only tell that something changed. The list below is the reliable source.
        }

        for (var i = 0; i < SlotCount; i++)
        {
            if (_slots[i] is { } slot && !SDL_GamepadConnected(slot.Gamepad))
            {
                SDL_CloseGamepad(slot.Gamepad);
                _slots[i] = null;
                lock (_gate)
                    _states[i] = null;
                Log.Info($"Gamepad {i + 1} disconnected: {slot.Name}");
                ReportConnection(i, false, slot.Name);
            }
        }

        using var ids = SDL_GetGamepads();
        if (ids is null)
            return;

        foreach (var removed in _ps3Checks.Keys.Where(id => !Contains(ids, id)).ToArray())
            _ps3Checks.Remove(removed);

        for (var n = 0; n < ids.Count; n++)
        {
            var id = ids[n];
            if (_slots.Any(slot => slot?.Id == id) || !IsReady(id))
                continue;

            var free = Array.IndexOf(_slots, null);
            if (free < 0)
                return;

            var gamepad = SDL_OpenGamepad(id);
            if (gamepad == null)
                continue;

            var name = SDL_GetGamepadName(gamepad) ?? "Gamepad";
            _slots[free] = new Slot(id, gamepad, name, LayoutOf(gamepad, name));
            Log.Info($"Gamepad {free + 1} connected: {name}");
            ReportConnection(free, true, name);
        }
    }

    private static bool Contains(SDLArray<SDL_JoystickID> ids, SDL_JoystickID id)
    {
        for (var n = 0; n < ids.Count; n++)
        {
            if (ids[n] == id)
                return true;
        }

        return false;
    }

    /// <summary>PS3 controllers are only used when they send data. All others are ready at once.</summary>
    private bool IsReady(SDL_JoystickID id)
    {
        if (!_ps3Checks.TryGetValue(id, out var check))
        {
            if (!Ps3Controller.UsesWindowsDriver(id))
                return true;
            _ps3Checks[id] = check = new Ps3Check(Ps3Controller.SendsDataAsync(id));
        }

        if (!check.SendsData.IsCompleted)
            return false;
        if (check.SendsData.Result)
        {
            Ps3Controller.SetButtons(id);
            return true;
        }

        var now = Environment.TickCount64;
        if (check.NextTry == 0)
        {
            check.NextTry = now + Ps3Check.Interval;

            // Some models start when their PS button is pressed, so the first attempt alone means nothing.
            if (++check.Failures == 2)
            {
                Log.Info("A PS3 controller sends no data. It needs the driver DsHidMini.");
                DriverMissing?.Invoke(SDL_GetGamepadNameForID(id) ?? "PS3 Controller");
            }
        }
        else if (now >= check.NextTry)
        {
            check.SendsData = Ps3Controller.SendsDataAsync(id);
            check.NextTry = 0;
        }

        return false;
    }

    private void ReportConnection(int slot, bool connected, string name)
    {
        if (Environment.TickCount64 >= _reportAfter)
            ConnectionChanged?.Invoke(slot, connected, name);
    }

    private void Read(int index, Slot slot, long now)
    {
        var pressed = new HashSet<PadButton>();
        foreach (var (sdl, button) in ButtonMap)
        {
            if (SDL_GetGamepadButton(slot.Gamepad, sdl))
                pressed.Add(slot.IsNintendo ? Swap(button) : button);
        }

        var leftX = Axis(slot, SDL_GamepadAxis.SDL_GAMEPAD_AXIS_LEFTX);
        var leftY = Axis(slot, SDL_GamepadAxis.SDL_GAMEPAD_AXIS_LEFTY);
        var rightX = Axis(slot, SDL_GamepadAxis.SDL_GAMEPAD_AXIS_RIGHTX);
        var rightY = Axis(slot, SDL_GamepadAxis.SDL_GAMEPAD_AXIS_RIGHTY);
        var leftTrigger = Axis(slot, SDL_GamepadAxis.SDL_GAMEPAD_AXIS_LEFT_TRIGGER);
        var rightTrigger = Axis(slot, SDL_GamepadAxis.SDL_GAMEPAD_AXIS_RIGHT_TRIGGER);

        if (leftTrigger > TriggerPress)
            pressed.Add(PadButton.L2);
        if (rightTrigger > TriggerPress)
            pressed.Add(PadButton.R2);

        if (now >= slot.NextBatteryCheck)
        {
            int percent;
            var power = SDL_GetGamepadPowerInfo(slot.Gamepad, &percent);
            slot.Charging = power is SDL_PowerState.SDL_POWERSTATE_CHARGING or SDL_PowerState.SDL_POWERSTATE_CHARGED;
            slot.Battery = percent >= 0 && power is not (SDL_PowerState.SDL_POWERSTATE_NO_BATTERY or SDL_PowerState.SDL_POWERSTATE_UNKNOWN or SDL_PowerState.SDL_POWERSTATE_ERROR)
                ? percent
                : null;
            slot.NextBatteryCheck = now + (slot.Battery is null ? UnknownBatteryInterval : BatteryInterval);
        }

        lock (_gate)
        {
            _states[index] = new GamepadState(slot.Name, slot.Layout, slot.Battery, slot.Charging,
                new HashSet<PadButton>(pressed), leftX, leftY, rightX, rightY, leftTrigger, rightTrigger);
        }

        // The left stick works like the directional buttons and the right stick scrolls.
        var direction = StickDirection(leftX, leftY, slot.StickDirection);
        slot.StickDirection = direction;
        if (direction != PadButton.None)
            pressed.Add(direction);

        slot.Scroll = StickDirection(0, rightY, slot.Scroll) switch
        {
            PadButton.Up => PadButton.Up,
            PadButton.Down => PadButton.Down,
            _ => PadButton.None
        };
        if (slot.Scroll != PadButton.None)
            pressed.Add(slot.Scroll == PadButton.Up ? PadButton.ScrollUp : PadButton.ScrollDown);

        RaiseButtons(slot, pressed, now);
    }

    private void RaiseButtons(Slot slot, HashSet<PadButton> pressed, long now)
    {
        // Combinations first. Both buttons stay silent until they are released.
        if (Combo(slot, pressed, PadButton.Share, PadButton.Options))
            Raise(slot, PadButton.PS, false);
        else if (Combo(slot, pressed, PadButton.L1, PadButton.R1))
            Raise(slot, PadButton.Reload, false);

        foreach (var button in pressed)
        {
            if (slot.Muted.Contains(button))
                continue;

            if (!slot.Held.TryGetValue(button, out var hold))
            {
                hold = new Hold(now);
                slot.Held[button] = hold;
                if (IsComboButton(button))
                    hold.Pending = true;
                else
                    Raise(slot, button, false);
                continue;
            }

            if (hold.Pending)
            {
                if (now - hold.Since >= ComboWindow)
                {
                    hold.Pending = false;
                    Raise(slot, button, false);
                }
            }
            else if (IsRepeating(button) && now >= hold.NextRepeat)
            {
                hold.NextRepeat = now + (now - hold.Since > FastRepeatAfter ? FastRepeatInterval : RepeatInterval);
                Raise(slot, button, true);
            }
        }

        foreach (var button in slot.Held.Keys.Where(button => !pressed.Contains(button)).ToArray())
        {
            // A quick tap on Share, Options, L1 or R1 ends before the combination time is over.
            if (slot.Held.Remove(button, out var hold) && hold.Pending && !slot.Muted.Contains(button))
                Raise(slot, button, false);
        }

        slot.Muted.RemoveWhere(button => !pressed.Contains(button));
    }

    private static bool Combo(Slot slot, HashSet<PadButton> pressed, PadButton first, PadButton second)
    {
        if (!pressed.Contains(first) || !pressed.Contains(second) || slot.Muted.Contains(first) || slot.Muted.Contains(second))
            return false;

        slot.Muted.Add(first);
        slot.Muted.Add(second);
        slot.Held.Remove(first);
        slot.Held.Remove(second);
        return true;
    }

    private void Raise(Slot slot, PadButton button, bool repeat)
    {
        if (Background && button != PadButton.PS)
            return;

        ButtonGlyphs.DetectedLayout = slot.Layout;
        ButtonPressed?.Invoke(button, repeat);
    }

    private static bool IsComboButton(PadButton button) =>
        button is PadButton.Share or PadButton.Options or PadButton.L1 or PadButton.R1;

    /// <summary>Square deletes characters. L1 and R1 move the cursor in a text or turn the pages of a list.</summary>
    private static bool IsRepeating(PadButton button) =>
        button is PadButton.Up or PadButton.Down or PadButton.Left or PadButton.Right or PadButton.ScrollUp or PadButton.ScrollDown
            or PadButton.Square or PadButton.L1 or PadButton.R1;

    private static PadButton StickDirection(float x, float y, PadButton previous)
    {
        var threshold = previous == PadButton.None ? StickPress : StickRelease;
        if (Math.Max(Math.Abs(x), Math.Abs(y)) < threshold)
            return PadButton.None;

        return Math.Abs(x) > Math.Abs(y)
            ? x < 0 ? PadButton.Left : PadButton.Right
            : y < 0 ? PadButton.Up : PadButton.Down;
    }

    /// <summary>On controllers from Nintendo, A and B, and X and Y, are at the opposite places.</summary>
    private static PadButton Swap(PadButton button) => button switch
    {
        PadButton.Cross => PadButton.Circle,
        PadButton.Circle => PadButton.Cross,
        PadButton.Square => PadButton.Triangle,
        PadButton.Triangle => PadButton.Square,
        _ => button
    };

    private static float Axis(Slot slot, SDL_GamepadAxis axis) =>
        Math.Clamp(SDL_GetGamepadAxis(slot.Gamepad, axis) / 32767f, -1f, 1f);

    private static string LayoutOf(SDL_Gamepad* gamepad, string name)
    {
        if (name.Contains("Steam Deck", StringComparison.OrdinalIgnoreCase))
            return "Steam Deck";
        if (name.Contains("ROG Ally", StringComparison.OrdinalIgnoreCase))
            return "ROG Ally";

        return SDL_GetGamepadType(gamepad) switch
        {
            SDL_GamepadType.SDL_GAMEPAD_TYPE_PS3 => "PS3",
            SDL_GamepadType.SDL_GAMEPAD_TYPE_PS4 => "PS4",
            SDL_GamepadType.SDL_GAMEPAD_TYPE_PS5 => "PS5",
            SDL_GamepadType.SDL_GAMEPAD_TYPE_STEAM => "Steam",

            // The built-in gamepad of the ROG Ally introduces itself as an Xbox 360 controller.
            SDL_GamepadType.SDL_GAMEPAD_TYPE_XBOX360 when DeviceModel.IsRogAlly => "ROG Ally",
            _ => "Xbox 360"
        };
    }

    private sealed class Slot(SDL_JoystickID id, SDL_Gamepad* gamepad, string name, string layout)
    {
        public SDL_JoystickID Id { get; } = id;
        public SDL_Gamepad* Gamepad { get; } = gamepad;
        public string Name { get; } = name;
        public string Layout { get; } = layout;
        public bool IsNintendo { get; } = SDL_GetGamepadType(gamepad) is SDL_GamepadType.SDL_GAMEPAD_TYPE_NINTENDO_SWITCH_PRO
            or SDL_GamepadType.SDL_GAMEPAD_TYPE_NINTENDO_SWITCH_JOYCON_LEFT or SDL_GamepadType.SDL_GAMEPAD_TYPE_NINTENDO_SWITCH_JOYCON_RIGHT
            or SDL_GamepadType.SDL_GAMEPAD_TYPE_NINTENDO_SWITCH_JOYCON_PAIR;
        public long NextRead { get; set; }
        public long NextBatteryCheck { get; set; }
        public int? Battery { get; set; }
        public bool Charging { get; set; }
        public PadButton StickDirection { get; set; }
        public PadButton Scroll { get; set; }
        public Dictionary<PadButton, Hold> Held { get; } = [];
        public HashSet<PadButton> Muted { get; } = [];
    }

    private sealed class Ps3Check(Task<bool> sendsData)
    {
        public const int Interval = 3000;

        public Task<bool> SendsData { get; set; } = sendsData;
        public long NextTry { get; set; }
        public int Failures { get; set; }
    }

    private sealed class Hold(long since)
    {
        public long Since { get; } = since;
        public long NextRepeat { get; set; } = since + RepeatDelay;
        public bool Pending { get; set; }
    }
}
