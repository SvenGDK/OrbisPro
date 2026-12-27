using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace OrbisPro.Localization;

/// <summary>
/// Writing direction of single texts. Pages have the direction of their language, but an English title keeps its own direction
/// on an Arabic page: its brackets stay at the right place, and a long title is cut at its end.
/// </summary>
internal static class TextDirection
{
    /// <summary>The style "Text" binds it to the text of the TextBlock.</summary>
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.RegisterAttached("Text", typeof(string), typeof(TextDirection), new PropertyMetadata(null, OnTextChanged));

    /// <summary>The style "Text" binds it to the direction of the pages.</summary>
    public static readonly DependencyProperty PageProperty =
        DependencyProperty.RegisterAttached("Page", typeof(FlowDirection), typeof(TextDirection), new PropertyMetadata(FlowDirection.LeftToRight, OnPageChanged));

    /// <summary>Alignment of the TextBlock before it was changed here.</summary>
    private static readonly DependencyProperty AlignmentProperty =
        DependencyProperty.RegisterAttached("Alignment", typeof(TextAlignment?), typeof(TextDirection), new PropertyMetadata(null));

    public static string? GetText(DependencyObject element) => (string?)element.GetValue(TextProperty);

    public static void SetText(DependencyObject element, string? value) => element.SetValue(TextProperty, value);

    public static FlowDirection GetPage(DependencyObject element) => (FlowDirection)element.GetValue(PageProperty);

    public static void SetPage(DependencyObject element, FlowDirection value) => element.SetValue(PageProperty, value);

    /// <summary>
    /// Direction of a text. A text with letters of the page's direction follows the page. Numbers, paths and names in other
    /// letters have their own direction.
    /// </summary>
    public static FlowDirection Of(string text)
    {
        // The folders of a path always follow from left to right.
        if (text.StartsWith(@"\\", StringComparison.Ordinal) || text.IndexOf(@":\", StringComparison.Ordinal) == 1)
            return FlowDirection.LeftToRight;

        var hasRightToLeft = text.Any(IsRightToLeft);
        return hasRightToLeft && (Loc.IsRightToLeft || !text.Any(IsLeftToRight)) ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
    }

    /// <summary>Keeps the order of a name or number that is put into a sentence, if its direction can differ from the sentence.</summary>
    public static string Isolate(string text)
    {
        if (!Loc.IsRightToLeft && !text.Any(IsRightToLeft))
            return text;

        return string.Join('\n', text.Split('\n').Select(line =>
        {
            var isRightToLeft = IsRightToLeft(line.FirstOrDefault(character => IsRightToLeft(character) || IsLeftToRight(character)));
            return line.Length == 0 || isRightToLeft && Loc.IsRightToLeft ? line : MixedText.Keep(line, isRightToLeft);
        }));
    }

    private static bool IsRightToLeft(char character) =>
        character is MixedText.RightToLeftMark or >= '\u0590' and <= '\u08FF' or >= '\uFB1D' and <= '\uFDFF' or >= '\uFE70' and <= '\uFEFC';

    private static bool IsLeftToRight(char character) => char.IsLetter(character) && !IsRightToLeft(character);

    private static void OnTextChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var block = (TextBlock)sender;
        if (block.IsLoaded)
            Apply(block);
        else
            WaitForLayout(block);
    }

    private static void OnPageChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        // The pages around the text change at the same time.
        var block = (TextBlock)sender;
        if (block.IsLoaded)
            block.Dispatcher.BeginInvoke(DispatcherPriority.Render, () => Apply(block));
        else
            WaitForLayout(block);
    }

    /// <summary>The alignment of a new TextBlock is only known after its creation.</summary>
    private static void WaitForLayout(TextBlock block)
    {
        block.Loaded -= OnLoaded;
        block.Loaded += OnLoaded;
    }

    private static void OnLoaded(object sender, RoutedEventArgs e)
    {
        var block = (TextBlock)sender;
        block.Loaded -= OnLoaded;
        Apply(block);
    }

    private static void Apply(TextBlock block)
    {
        var direction = Of(block.Text);
        var around = VisualTreeHelper.GetParent(block) is FrameworkElement parent ? parent.FlowDirection : Loc.Instance.Direction;
        if (block.GetValue(AlignmentProperty) is not TextAlignment alignment)
        {
            if (direction == around && direction == block.FlowDirection)
                return;

            alignment = block.TextAlignment;
            block.SetValue(AlignmentProperty, alignment);
        }

        block.FlowDirection = direction;
        block.TextAlignment = direction == around
            ? alignment
            : alignment switch
            {
                TextAlignment.Left => TextAlignment.Right,
                TextAlignment.Right => TextAlignment.Left,
                _ => alignment
            };
    }
}
