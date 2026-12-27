using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace OrbisPro.Core;

/// <summary>Short animations used by the interface.</summary>
internal static class Anim
{
    private static readonly IEasingFunction Ease = CreateEase();

    /// <summary>Animates a value and keeps the end value. Starts from the current value when no start is given.</summary>
    public static void To(UIElement element, DependencyProperty property, double to, int milliseconds, double? from = null, Action? done = null)
    {
        if (milliseconds <= 0)
        {
            element.BeginAnimation(property, null);
            element.SetValue(property, to);
            done?.Invoke();
            return;
        }

        var animation = new DoubleAnimation(to, TimeSpan.FromMilliseconds(milliseconds)) { From = from, EasingFunction = Ease };
        if (done is not null)
            animation.Completed += (_, _) => done();
        element.BeginAnimation(property, animation, HandoffBehavior.SnapshotAndReplace);
    }

    public static void Fade(UIElement element, double to, int milliseconds, double? from = null, Action? done = null) =>
        To(element, UIElement.OpacityProperty, to, milliseconds, from, done);

    public static Task FadeAsync(UIElement element, double to, int milliseconds, double? from = null)
    {
        var done = new TaskCompletionSource();
        Fade(element, to, milliseconds, from, done.SetResult);
        return done.Task;
    }

    public static void MoveLeft(UIElement element, double to, int milliseconds, double? from = null, Action? done = null) =>
        To(element, Canvas.LeftProperty, to, milliseconds, from, done);

    /// <summary>The list grows from 90 to 100 percent while it fades in.</summary>
    public static void Appear(FrameworkElement element, int milliseconds = 220)
    {
        element.RenderTransformOrigin = new Point(0.5, 0.5);
        if (element.RenderTransform is not ScaleTransform { IsFrozen: false } scale)
            element.RenderTransform = scale = new ScaleTransform(1, 1);

        var grow = new DoubleAnimation(0.9, 1, TimeSpan.FromMilliseconds(milliseconds)) { EasingFunction = Ease };
        scale.BeginAnimation(ScaleTransform.ScaleXProperty, grow);
        scale.BeginAnimation(ScaleTransform.ScaleYProperty, grow);
        Fade(element, 1, milliseconds, 0);
    }

    private static CubicEase CreateEase()
    {
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        ease.Freeze();
        return ease;
    }
}
