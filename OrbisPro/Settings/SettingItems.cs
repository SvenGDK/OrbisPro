using System.Globalization;
using OrbisPro.Core;
using OrbisPro.Explorers;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Settings;

/// <summary>Opens another page or runs an action.</summary>
internal sealed class ActionSetting(string title, Func<Task> run, string description = "", string icon = "Setting.png", Func<string>? value = null)
    : SettingItem(title, description, icon)
{
    public override string Value => value?.Invoke() ?? string.Empty;

    public override string ActionKey => "Hint.Open";

    public override async Task ActivateAsync()
    {
        await run();
        Refresh();
    }

    /// <summary>Creates a row that opens a page.</summary>
    public static ActionSetting ForPage(string title, Func<OrbisPage> create, string description = "", string icon = "Setting.png") =>
        new(title, () =>
        {
            ShellWindow.Current.Open(create());
            return Task.CompletedTask;
        }, description, icon);
}

/// <summary>Only shows a value.</summary>
internal sealed class InfoSetting(string title, string value, string description = "", string icon = "Setting.png") : SettingItem(title, description, icon)
{
    private string _value = value;

    public override string Value => _value;

    public override string ActionKey => string.Empty;

    public override Task ActivateAsync() => Task.CompletedTask;

    public void Show(string text)
    {
        _value = text;
        Refresh();
    }
}

/// <summary>Can be on or off.</summary>
internal sealed class SwitchSetting(string title, Func<bool> get, Func<bool, Task> set, string description = "", string icon = "Setting.png")
    : SettingItem(title, description, icon)
{
    public SwitchSetting(string title, Func<bool> get, Action<bool> set, string description = "", string icon = "Setting.png")
        : this(title, get, value =>
        {
            set(value);
            return Task.CompletedTask;
        }, description, icon)
    {
    }

    public override bool IsSwitch => true;

    public override bool IsOn => get();

    public override string ActionKey => "Settings.Toggle";

    public override async Task ActivateAsync()
    {
        await set(!get());
        Refresh();
    }
}

/// <param name="Value">Text that is stored.</param>
/// <param name="Title">Text that is shown.</param>
internal sealed record SettingChoice(string Value, string Title);

/// <summary>One of several values.</summary>
internal sealed class ChoiceSetting(string title, Func<IReadOnlyList<SettingChoice>> choices, Func<string> get, Action<string> set, string description = "", string icon = "Setting.png")
    : SettingItem(title, description, icon)
{
    public override string Value
    {
        get
        {
            var current = get();
            return choices().FirstOrDefault(choice => Matches(choice.Value, current))?.Title ?? current;
        }
    }

    public override string ActionKey => "Settings.Change";

    public override async Task ActivateAsync()
    {
        var list = choices();
        var current = get();
        var selected = list.ToList().FindIndex(choice => Matches(choice.Value, current));
        var index = await ShellWindow.Current.ChooseAsync([.. list.Select(choice => choice.Title)], Math.Max(0, selected), Title);
        if (index < 0)
            return;

        set(list[index].Value);
        Refresh();
    }

    /// <summary>"1", "1.0" and "0x00000001" are the same choice, because emulators write numbers in different ways.</summary>
    private static bool Matches(string first, string second) =>
        first.Equals(second, StringComparison.OrdinalIgnoreCase) || NumberOf(first) is { } a && NumberOf(second) is { } b && a.Equals(b);

    private static double? NumberOf(string text) =>
        text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            ? long.TryParse(text.AsSpan(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var hexadecimal) ? hexadecimal : null
            : double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;
}

/// <summary>Number that changes with left and right, or by typing it.</summary>
/// <param name="decimals">Number of decimals that are stored.</param>
internal sealed class NumberSetting(
    string title, double minimum, double maximum, double step, string unit, int decimals, Func<double?> get, Action<double> set, string description = "", string icon = "Setting.png")
    : SettingItem(title, description, icon)
{
    public override string Value => get() is { } value
        ? Loc.Unit(value.ToString(decimals > 0 ? "0.##" : "0", CultureInfo.CurrentCulture), unit)
        : string.Empty;

    public override string ActionKey => "Settings.Change";

    public override bool Adjust(int direction)
    {
        var value = Math.Clamp((get() ?? minimum) + direction * step, minimum, maximum);
        set(Math.Round(value, Math.Max(decimals, 3)));
        SoundService.Play(UiSound.Move);
        Refresh();
        return true;
    }

    public override async Task ActivateAsync()
    {
        var shell = ShellWindow.Current;
        var old = get()?.ToString("0.###", CultureInfo.CurrentCulture) ?? string.Empty;
        var range = $"({TextDirection.Isolate($"{minimum.ToString(CultureInfo.CurrentCulture)} - {maximum.ToString(CultureInfo.CurrentCulture)}")})";
        if (await shell.AskTextAsync(Loc.Join(" ", Title, range), old, TextKind.Code) is not { } text)
            return;

        if (Format.ReadNumber(text) is { } number && number >= minimum && number <= maximum)
            set(number);
        else
            await shell.ShowMessageAsync(Title, Loc.F("Settings.NumberRange", minimum, maximum));
        Refresh();
    }
}

/// <summary>Free text.</summary>
/// <param name="description">Also explains what is wrong with a text that <paramref name="isValid"/> refuses.</param>
internal sealed class TextSetting(string title, Func<string> get, Action<string> set, string description = "", string icon = "Setting.png", Func<string, bool>? isValid = null)
    : SettingItem(title, description, icon)
{
    public override string Value => get();

    public override string ActionKey => "Settings.Change";

    public override async Task ActivateAsync()
    {
        var shell = ShellWindow.Current;
        if (await shell.AskTextAsync(Title, get()) is not { } text)
            return;

        if (isValid?.Invoke(text.Trim()) != false)
            set(text.Trim());
        else
            await shell.ShowMessageAsync(Title, Description);
        Refresh();
    }
}

/// <summary>Path of a file or folder, selected in the file browser.</summary>
/// <param name="filter">Files that can be selected, or null to select a folder.</param>
internal sealed class PathSetting(string title, Func<string> get, Action<string> set, Func<string, bool>? filter, string description = "", string icon = "Folder.png")
    : SettingItem(title, description, icon)
{
    public override string Value => get();

    public override string ActionKey => "Settings.Change";

    public override Task ActivateAsync()
    {
        var current = get();
        var start = filter is null ? current : System.IO.Path.GetDirectoryName(current);
        ShellWindow.Current.Open(new FileExplorerPage(filter is null ? ExplorerMode.PickFolder : ExplorerMode.PickFile, Title, path =>
        {
            set(path);
            Refresh();
        }, System.IO.Path.IsPathFullyQualified(start ?? string.Empty) ? start : null, filter));
        return Task.CompletedTask;
    }
}
