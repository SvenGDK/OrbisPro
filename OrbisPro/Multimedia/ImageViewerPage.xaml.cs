using System.IO;
using System.Windows;
using System.Windows.Input;
using OrbisPro.Core;
using OrbisPro.Input;
using OrbisPro.Localization;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Multimedia;

/// <summary>Shows the pictures of a folder.</summary>
internal sealed partial class ImageViewerPage : OrbisPage
{
    private const double ZoomStep = 1.25;
    private const double MaximumZoom = 8;
    private const double PanStep = 120;

    private readonly IReadOnlyList<string> _files;
    private int _index;
    private int _request;

    /// <param name="index">Picture that is shown first.</param>
    public ImageViewerPage(IReadOnlyList<string> files, int index)
    {
        InitializeComponent();
        _files = files;
        _index = Math.Clamp(index, 0, files.Count - 1);
        SetHints(new Hint(PadButton.Circle, "Hint.Back"), new Hint(PadButton.L1, "Viewer.ZoomOut"), new Hint(PadButton.R1, "Viewer.ZoomIn"),
            new Hint(PadButton.Square, "Viewer.Rotate"), new Hint(PadButton.Cross, "Viewer.HideBars"));
    }

    public override bool IsFullWindow => true;

    public override bool IsMirrored => false;

    public override void OnOpened() => Show();

    public override bool OnButton(PadButton button, bool repeat)
    {
        switch (button)
        {
            case PadButton.Left or PadButton.Right or PadButton.Up or PadButton.Down:
                if (Zoom.ScaleX > 1)
                    Pan(button);
                else if (button is PadButton.Left or PadButton.Right)
                    Move(button == PadButton.Left != Loc.IsRightToLeft ? -1 : 1);
                return true;
            case PadButton.R1 or PadButton.R2 or PadButton.ScrollUp:
                SetZoom(Zoom.ScaleX * ZoomStep);
                return true;
            case PadButton.L1 or PadButton.L2 or PadButton.ScrollDown:
                SetZoom(Zoom.ScaleX / ZoomStep);
                return true;
            case PadButton.Square when !repeat:
                Rotation.Angle = (Rotation.Angle + 90) % 360;
                UpdateLayout();
                LimitOffset();
                return true;
            case PadButton.Cross when !repeat:
                ToggleBars();
                return true;
            case PadButton.Circle when !repeat:
                SoundService.Play(UiSound.Back);
                Shell.Close(this);
                return true;
            default:
                return false;
        }
    }

    private void Move(int step)
    {
        var index = _index + step;
        if (index < 0 || index >= _files.Count)
            return;

        _index = index;
        SoundService.Play(UiSound.Move);
        Show();
    }

    private async void Show()
    {
        var request = ++_request;
        var file = _files[_index];
        Heading.Text = Path.GetFileName(file);
        Position.Text = $"{_index + 1} / {_files.Count}";
        Message.Text = string.Empty;
        Waiting.Visibility = Visibility.Visible;

        var (picture, angle) = await Task.Run(() => (Images.FromFile(file), Images.ReadRotation(file)));
        if (request != _request)
            return;

        Waiting.Visibility = Visibility.Collapsed;
        SetZoom(1);
        Rotation.Angle = angle;
        Picture.Source = picture;
        if (picture is null)
            Message.Text = Loc.T("Viewer.Failed");
        else
            Anim.Fade(Picture, 1, 200, 0);
    }

    private void SetZoom(double zoom)
    {
        zoom = Math.Clamp(zoom, 1, MaximumZoom);
        Zoom.ScaleX = Zoom.ScaleY = zoom;
        LimitOffset();
    }

    private void Pan(PadButton button)
    {
        Offset.X += button switch { PadButton.Left => PanStep, PadButton.Right => -PanStep, _ => 0 };
        Offset.Y += button switch { PadButton.Up => PanStep, PadButton.Down => -PanStep, _ => 0 };
        LimitOffset();
    }

    /// <summary>The edge of the picture never leaves the opposite edge of the screen.</summary>
    private void LimitOffset()
    {
        var x = Math.Max(0, (View.ActualWidth * Zoom.ScaleX - Host.ActualWidth) / 2);
        var y = Math.Max(0, (View.ActualHeight * Zoom.ScaleY - Host.ActualHeight) / 2);
        Offset.X = Math.Clamp(Offset.X, -x, x);
        Offset.Y = Math.Clamp(Offset.Y, -y, y);
    }

    private void OnClicked(object sender, MouseButtonEventArgs e) => ToggleBars();

    private void ToggleBars() => Bars.Visibility = Bars.IsVisible ? Visibility.Collapsed : Visibility.Visible;
}
