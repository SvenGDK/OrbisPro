using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using OrbisPro.Input;
using OrbisPro.Services;

namespace OrbisPro.Shell;

/// <summary>Menu that slides in from the right side.</summary>
internal sealed partial class SideMenu : Overlay
{
    private const double PanelWidth = 560;
    private static readonly Duration SlideTime = TimeSpan.FromMilliseconds(260);

    public SideMenu(IReadOnlyList<string> entries, int selected, string title)
    {
        InitializeComponent();
        Heading.Text = title;
        Entries.ItemsSource = entries;
        Entries.ItemClicked += _ => Accept();
        Loaded += (_, _) =>
        {
            Entries.Select(Math.Max(0, selected));
            SlideTo(0);
        };
    }

    /// <summary>Index of the chosen entry, or -1.</summary>
    public int Choice { get; private set; } = -1;

    public override void OnButton(PadButton button, bool repeat)
    {
        if (Entries.Navigate(button) || repeat)
            return;

        switch (button)
        {
            case PadButton.Down:
                // Continue at the other end, as the menu is usually short.
                Entries.Select(0);
                SoundService.Play(UiSound.Move);
                break;
            case PadButton.Up:
                Entries.Select(Entries.Items.Count - 1);
                SoundService.Play(UiSound.Move);
                break;
            case PadButton.Cross:
                Accept();
                break;
            case PadButton.Circle or PadButton.Options or PadButton.Square:
                Cancel();
                break;
        }
    }

    public override void Cancel()
    {
        SoundService.Play(UiSound.CloseOptions);
        base.Cancel();
    }

    public override void OnClosing() => SlideTo(PanelWidth);

    private void Accept()
    {
        Choice = Entries.SelectedIndex;
        SoundService.Play(UiSound.Select);
        Close();
    }

    private void OnOutsideClicked(object sender, MouseButtonEventArgs e) => Cancel();

    private void SlideTo(double x) =>
        Slide.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(x, SlideTime) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
}
