using System.Collections;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using OrbisPro.Input;
using OrbisPro.Shell;

namespace OrbisPro.Controls;

/// <summary>Button hints at the bottom of a page.</summary>
internal sealed class HintBar : Control
{
    public static readonly DependencyProperty HintsProperty =
        DependencyProperty.Register(nameof(Hints), typeof(IEnumerable), typeof(HintBar),
            new PropertyMetadata(null, static (sender, args) => ((HintBar)sender).OnHintsChanged(args)));

    private static readonly DependencyPropertyKey LeftKey =
        DependencyProperty.RegisterReadOnly(nameof(LeftHints), typeof(IReadOnlyList<Hint>), typeof(HintBar), new PropertyMetadata(null));

    private static readonly DependencyPropertyKey RightKey =
        DependencyProperty.RegisterReadOnly(nameof(RightHints), typeof(IReadOnlyList<Hint>), typeof(HintBar), new PropertyMetadata(null));

    public static readonly DependencyProperty LeftHintsProperty = LeftKey.DependencyProperty;
    public static readonly DependencyProperty RightHintsProperty = RightKey.DependencyProperty;

    static HintBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(HintBar), new FrameworkPropertyMetadata(typeof(HintBar)));
        FocusableProperty.OverrideMetadata(typeof(HintBar), new FrameworkPropertyMetadata(false));
    }

    public HintBar()
    {
        Loaded += (_, _) =>
        {
            ButtonGlyphs.Changed += OnDeviceChanged;
            Split();
        };
        Unloaded += (_, _) => ButtonGlyphs.Changed -= OnDeviceChanged;
    }

    public IEnumerable? Hints
    {
        get => (IEnumerable?)GetValue(HintsProperty);
        set => SetValue(HintsProperty, value);
    }

    public IReadOnlyList<Hint>? LeftHints => (IReadOnlyList<Hint>?)GetValue(LeftHintsProperty);

    public IReadOnlyList<Hint>? RightHints => (IReadOnlyList<Hint>?)GetValue(RightHintsProperty);

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        if ((e.OriginalSource as FrameworkElement)?.DataContext is Hint hint)
        {
            e.Handled = true;
            ShellWindow.Current.PressButton(hint.Button, ButtonSource.Mouse);
        }

        base.OnMouseLeftButtonUp(e);
    }

    private void OnHintsChanged(DependencyPropertyChangedEventArgs args)
    {
        if (args.OldValue is INotifyCollectionChanged old)
            old.CollectionChanged -= OnCollectionChanged;
        if (args.NewValue is INotifyCollectionChanged current)
            current.CollectionChanged += OnCollectionChanged;
        Split();
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => Split();

    // Raised on the gamepad thread.
    private void OnDeviceChanged() => Dispatcher.BeginInvoke(Split);

    private void Split()
    {
        var keyboard = ButtonGlyphs.Device == ButtonSource.Keyboard;
        var hints = Hints?.OfType<Hint>().Where(hint => !keyboard || hint.KeyName is not "").ToArray() ?? [];
        SetValue(LeftKey, hints.Where(hint => hint.IsLeft).ToArray());
        SetValue(RightKey, hints.Where(hint => !hint.IsLeft).ToArray());
    }
}
