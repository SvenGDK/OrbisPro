using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using OrbisPro.Input;
using OrbisPro.Services;
using OrbisPro.Shell;

namespace OrbisPro.Controls;

/// <summary>
/// List or grid with a white selection border. Moves with buttons, selects on mouse hover and reports clicks.
/// </summary>
internal sealed class OrbisList : ListBox
{
    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(OrbisList), new PropertyMetadata(true));

    private int _clicks;

    /// <summary>Distance between the selection border and the item bounds. Tiles use it to skip their outer gap.</summary>
    public static readonly DependencyProperty SelectionMarginProperty =
        DependencyProperty.Register(nameof(SelectionMargin), typeof(Thickness), typeof(OrbisList), new PropertyMetadata(default(Thickness)));

    static OrbisList()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(OrbisList), new FrameworkPropertyMetadata(typeof(OrbisList)));
        FocusableProperty.OverrideMetadata(typeof(OrbisList), new FrameworkPropertyMetadata(false));
        IsTextSearchEnabledProperty.OverrideMetadata(typeof(OrbisList), new FrameworkPropertyMetadata(false));
    }

    /// <summary>The selection border is only visible in the active list of a page.</summary>
    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public Thickness SelectionMargin
    {
        get => (Thickness)GetValue(SelectionMarginProperty);
        set => SetValue(SelectionMarginProperty, value);
    }

    /// <summary>The user clicked an item. It is selected already.</summary>
    public event Action<OrbisList>? ItemClicked;

    /// <summary>The mouse moved to an item of a list that was not active.</summary>
    public event Action<OrbisList>? Activated;

    private TilePanel? Tiles => field ??= FindPanel(this);

    /// <summary>
    /// Moves the selection. Returns false when the button does not apply or the selection is at the edge,
    /// so the page can continue in another area.
    /// </summary>
    public bool Navigate(PadButton button)
    {
        var count = Items.Count;
        if (count == 0)
            return false;

        var index = Math.Max(0, SelectedIndex);
        var columns = Tiles?.Columns ?? 1;
        var page = Tiles is { } tiles ? tiles.VisibleRows * columns : 7;
        var isLastRow = index / columns == (count - 1) / columns;

        var target = button switch
        {
            PadButton.Up or PadButton.ScrollUp => index - columns,
            PadButton.Down or PadButton.ScrollDown when !isLastRow => Math.Min(index + columns, count - 1),
            PadButton.Left when columns > 1 && index % columns > 0 => index - 1,
            PadButton.Right when columns > 1 && index % columns < columns - 1 => index + 1,
            PadButton.L1 or PadButton.L2 => Math.Max(0, index - page),
            PadButton.R1 or PadButton.R2 => Math.Min(count - 1, index + page),
            _ => -1
        };

        if (target < 0 || target >= count || target == SelectedIndex)
            return false;

        Select(target);
        SoundService.Play(UiSound.Move);
        return true;
    }

    /// <summary>Selects an item and scrolls to it.</summary>
    public void Select(int index)
    {
        if (Items.Count == 0)
            return;

        SelectedIndex = Math.Clamp(index, 0, Items.Count - 1);
        if (Tiles is { } tiles)
            tiles.ShowIndex(SelectedIndex);
        else
            ScrollIntoView(SelectedItem);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        // Lists scroll below a resting mouse pointer. Only a real movement selects an item.
        if (!ShellWindow.Current.IsPointerMoving || ItemAt(e.OriginalSource) is not { } index || index == SelectedIndex && IsActive)
            return;

        var wasActive = IsActive;
        SelectedIndex = index;
        if (!wasActive)
            Activated?.Invoke(this);
        SoundService.Play(UiSound.Move);
    }

    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        _clicks = e.ClickCount;
        base.OnPreviewMouseLeftButtonDown(e);
    }

    protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        // The first click can open another page or folder. The second one of a double-click must not open an entry in it.
        if (_clicks > 1)
        {
            e.Handled = true;
        }
        else if (ItemAt(e.OriginalSource) is { } index)
        {
            SelectedIndex = index;
            if (!IsActive)
                Activated?.Invoke(this);
            e.Handled = true;
            ItemClicked?.Invoke(this);
        }

        base.OnPreviewMouseLeftButtonUp(e);
    }

    private int? ItemAt(object source)
    {
        var element = source as DependencyObject;
        while (element is not null and not ListBoxItem && !ReferenceEquals(element, this))
            element = element is Visual ? VisualTreeHelper.GetParent(element) : LogicalTreeHelper.GetParent(element);

        if (element is not ListBoxItem item || !ReferenceEquals(ItemsControlFromItemContainer(item), this))
            return null;

        var index = ItemContainerGenerator.IndexFromContainer(item);
        return index >= 0 ? index : null;
    }

    private static TilePanel? FindPanel(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is TilePanel panel)
                return panel;
            if (child is not ListBoxItem && FindPanel(child) is { } nested)
                return nested;
        }

        return null;
    }
}
