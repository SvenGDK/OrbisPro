using System.Windows.Media;
using OrbisPro.Core;
using OrbisPro.Services;

namespace OrbisPro.Settings;

/// <summary>Row of a settings page.</summary>
internal abstract class SettingItem(string title, string description = "", string icon = "Setting.png") : ObservableObject
{
    public string Title { get; } = title;

    /// <summary>Explanation that appears while the row is selected.</summary>
    public string Description { get; } = description;

    public bool HasDescription => Description.Length > 0;

    public ImageSource? Icon { get; } = Images.Icon(icon);

    /// <summary>Current value as text.</summary>
    public virtual string Value => string.Empty;

    /// <summary>True for switches, which show a check box instead of a text.</summary>
    public virtual bool IsSwitch => false;

    public virtual bool IsOn => false;

    /// <summary>Text key of the hint for the confirming button.</summary>
    public abstract string ActionKey { get; }

    /// <summary>Runs when the user presses the confirming button.</summary>
    public abstract Task ActivateAsync();

    /// <summary>Runs when the user presses left or right. Returns false when the row does not use it.</summary>
    public virtual bool Adjust(int step) => false;

    /// <summary>Shows the current value again.</summary>
    public void Refresh()
    {
        Raise(nameof(Value));
        Raise(nameof(IsOn));
    }
}
