using System.Windows;
using System.Windows.Controls;
using OrbisPro.Shell;

namespace OrbisPro.Controls;

/// <summary>Title, separators and button hints around the content of a page.</summary>
internal sealed class PageFrame : ContentControl
{
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(PageFrame), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty HintsProperty =
        DependencyProperty.Register(nameof(Hints), typeof(IEnumerable<Hint>), typeof(PageFrame));

    static PageFrame()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(PageFrame), new FrameworkPropertyMetadata(typeof(PageFrame)));
        FocusableProperty.OverrideMetadata(typeof(PageFrame), new FrameworkPropertyMetadata(false));
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public IEnumerable<Hint>? Hints
    {
        get => (IEnumerable<Hint>?)GetValue(HintsProperty);
        set => SetValue(HintsProperty, value);
    }
}
