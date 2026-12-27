using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace OrbisPro.Controls;

/// <summary>Rotating dots that show a running task.</summary>
internal sealed class Spinner : FrameworkElement
{
    private const int Dots = 8;
    private readonly RotateTransform _rotation = new();

    public Spinner()
    {
        // Turns clockwise on mirrored pages too.
        FlowDirection = FlowDirection.LeftToRight;
        RenderTransformOrigin = new Point(0.5, 0.5);
        RenderTransform = _rotation;
        IsVisibleChanged += (_, _) => Animate();
        Loaded += (_, _) => Animate();
        Unloaded += (_, _) => _rotation.BeginAnimation(RotateTransform.AngleProperty, null);
    }

    protected override void OnRender(DrawingContext context)
    {
        var size = Math.Min(ActualWidth, ActualHeight);
        var center = new Point(ActualWidth / 2, ActualHeight / 2);
        for (var i = 0; i < Dots; i++)
        {
            var angle = Math.PI * 2 * i / Dots;
            var brush = new SolidColorBrush(Colors.White) { Opacity = 0.2 + 0.8 * i / (Dots - 1) };
            brush.Freeze();
            var position = new Point(center.X + Math.Cos(angle) * size * 0.4, center.Y + Math.Sin(angle) * size * 0.4);
            context.DrawEllipse(brush, null, position, size * 0.07, size * 0.07);
        }
    }

    private void Animate() =>
        _rotation.BeginAnimation(RotateTransform.AngleProperty, IsVisible
            ? new DoubleAnimation(0, 360, TimeSpan.FromSeconds(1.1)) { RepeatBehavior = RepeatBehavior.Forever }
            : null);
}
