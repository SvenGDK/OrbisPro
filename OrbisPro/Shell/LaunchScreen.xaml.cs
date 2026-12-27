using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Models;
using OrbisPro.Services;

namespace OrbisPro.Shell;

/// <summary>Black screen with the picture of a game until its window appears.</summary>
internal sealed partial class LaunchScreen : Overlay
{
    private readonly bool _isInstallation;

    /// <param name="isInstallation">The emulator copies the game first. The user can cancel this.</param>
    public LaunchScreen(LibraryItem item, bool isInstallation)
    {
        InitializeComponent();
        _isInstallation = isInstallation;
        Installation.Visibility = CancelHint.Visibility = isInstallation ? Visibility.Visible : Visibility.Collapsed;

        // The picture of a game that is not in the library has to be loaded first.
        Picture.SetBinding(Image.SourceProperty, new Binding(nameof(LibraryItem.Icon)) { Source = item });
        Heading.Text = item.Title;
        Loaded += (_, _) => Anim.Appear(Picture, 500);
    }

    public bool IsCancelled { get; private set; }

    /// <summary>A game usually appears in a moment, so there is nothing to choose.</summary>
    public override void OnButton(PadButton button, bool repeat)
    {
        if (!_isInstallation || IsCancelled || button != PadButton.Circle || repeat)
            return;

        IsCancelled = true;
        CancelHint.Visibility = Visibility.Collapsed;
        SoundService.Play(UiSound.Back);
    }
}
