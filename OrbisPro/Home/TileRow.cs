using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using OrbisPro.Core;
using OrbisPro.Services;

namespace OrbisPro.Home;

/// <summary>
/// Row of tiles with a large selected tile at a fixed place. Only tiles near the visible area exist, so the row
/// stays fast with any number of games.
/// </summary>
internal sealed class TileRow : Canvas
{
    public const double SelectedSize = 330;
    public const double TileSize = 200;

    private const double SelectedLeft = 285;
    private const double NextLeft = 630;
    private const double Step = 210;
    private const int TilesBefore = 7;
    private const int TilesAfter = 11;
    private const int MoveTime = 190;

    private readonly Dictionary<int, HomeTile> _tiles = [];
    private int _clicks;
    private readonly Border _frame;
    private readonly Border _strip;
    private readonly TextBlock _action;
    private IReadOnlyList<HomeEntry> _entries = [];

    public TileRow()
    {
        Width = 1920;
        Height = 420;

        _action = new TextBlock
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            FontSize = 32,
            Style = (Style)Application.Current.FindResource("Text")
        };
        _strip = new Border { Width = SelectedSize, Height = 72, Background = new SolidColorBrush(Color.FromArgb(0xB3, 0, 0, 0)), Child = _action, IsHitTestVisible = false };
        _frame = new Border { Width = 340, Height = 412, BorderBrush = Brushes.White, BorderThickness = new Thickness(3), IsHitTestVisible = false };

        // The same border blurred below the sharp one gives the glow of the original.
        var glow = new Border { Width = 340, Height = 412, BorderBrush = Brushes.White, BorderThickness = new Thickness(4), IsHitTestVisible = false, Effect = new BlurEffect { Radius = 9 } };
        glow.SetBinding(VisibilityProperty, new System.Windows.Data.Binding(nameof(Visibility)) { Source = _frame });
        Place(glow, SelectedLeft - 5, -5, 9);
        Place(_strip, SelectedLeft, SelectedSize, 10);
        Place(_frame, SelectedLeft - 5, -5, 11);
    }

    /// <summary>The user clicked a tile. Tells whether it was selected before.</summary>
    public event Action<int, bool>? TileClicked;

    public int SelectedIndex { get; private set; }

    public HomeEntry? Selected => SelectedIndex < _entries.Count ? _entries[SelectedIndex] : null;

    public int Count => _entries.Count;

    /// <summary>Text below the selected tile, for example "Start".</summary>
    public string Action
    {
        get => _action.Text;
        set => _action.Text = value;
    }

    /// <summary>Without selection all tiles have the same size, as in the preview of a folder.</summary>
    public bool HasSelection
    {
        get;
        set
        {
            field = value;
            _frame.Visibility = _strip.Visibility = value && _entries.Count > 0 ? Visibility.Visible : Visibility.Hidden;
            Arrange(animate: true);
        }
    } = true;

    public void SetEntries(IReadOnlyList<HomeEntry> entries, int selected)
    {
        foreach (var tile in _tiles.Values)
            Children.Remove(tile);
        _tiles.Clear();

        _entries = entries;
        SelectedIndex = entries.Count == 0 ? 0 : Math.Clamp(selected, 0, entries.Count - 1);
        _frame.Visibility = _strip.Visibility = HasSelection && entries.Count > 0 ? Visibility.Visible : Visibility.Hidden;
        Arrange(animate: false);
    }

    /// <summary>Returns false at the end of the row.</summary>
    public bool Move(int step)
    {
        var target = SelectedIndex + step;
        if (target < 0 || target >= _entries.Count)
            return false;

        SelectedIndex = target;
        Arrange(animate: true);
        return true;
    }

    private void Arrange(bool animate)
    {
        var first = Math.Max(0, SelectedIndex - TilesBefore);
        var last = Math.Min(_entries.Count - 1, SelectedIndex + TilesAfter);

        foreach (var index in _tiles.Keys.Where(index => index < first || index > last).ToArray())
        {
            Children.Remove(_tiles[index]);
            _tiles.Remove(index);
        }

        for (var index = first; index <= last; index++)
        {
            var isNew = !_tiles.TryGetValue(index, out var tile);
            tile ??= CreateTile(index);

            var isLarge = index == SelectedIndex && HasSelection;
            var size = isLarge ? SelectedSize : TileSize;
            var left = LeftOf(index);
            SetZIndex(tile, isLarge ? 5 : 1);

            var time = animate && !isNew ? MoveTime : 0;
            Anim.To(tile, LeftProperty, left, time);
            Anim.To(tile, WidthProperty, size, time);
            Anim.To(tile, HeightProperty, size, time);
        }
    }

    private double LeftOf(int index)
    {
        var distance = index - SelectedIndex;
        if (!HasSelection)
            return SelectedLeft + distance * Step;
        return distance switch
        {
            0 => SelectedLeft,
            > 0 => NextLeft + (distance - 1) * Step,
            _ => SelectedLeft + distance * Step
        };
    }

    private HomeTile CreateTile(int index)
    {
        var tile = new HomeTile(_entries[index]);
        tile.MouseLeftButtonUp += OnTileClicked;
        _tiles[index] = tile;
        Children.Add(tile);
        return tile;
    }

    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        _clicks = e.ClickCount;
        base.OnPreviewMouseLeftButtonDown(e);
    }

    private void OnTileClicked(object sender, MouseButtonEventArgs e)
    {
        // The second click of a double-click does not count.
        if (_clicks > 1)
        {
            e.Handled = true;
            return;
        }

        if (_tiles.FirstOrDefault(pair => ReferenceEquals(pair.Value, sender)) is not { Value: not null } pair)
            return;

        e.Handled = true;
        var wasSelected = pair.Key == SelectedIndex;
        if (!wasSelected && HasSelection)
        {
            SelectedIndex = pair.Key;
            Arrange(animate: true);
            SoundService.Play(UiSound.Move);
        }

        TileClicked?.Invoke(pair.Key, wasSelected);
    }

    private void Place(UIElement element, double left, double top, int layer)
    {
        SetLeft(element, left);
        SetTop(element, top);
        SetZIndex(element, layer);
        Children.Add(element);
    }
}
