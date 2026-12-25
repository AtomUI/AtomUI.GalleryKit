using Avalonia;
using Avalonia.Controls;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Arranges showcase cards in stable masonry columns or aligned rows. Both modes resolve
/// <see cref="ShowCaseItem.MinColumnWidth" /> against the available column slot before
/// measuring any card content.
/// </summary>
public class ShowCaseMasonryPanel : Panel
{
    /// <summary>Identifies the <see cref="LayoutMode" /> property.</summary>
    public static readonly StyledProperty<ShowCaseLayoutMode> LayoutModeProperty =
        AvaloniaProperty.Register<ShowCaseMasonryPanel, ShowCaseLayoutMode>(nameof(LayoutMode));

    /// <summary>
    /// Identifies the <see cref="MinItemWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MinItemWidthProperty =
        AvaloniaProperty.Register<ShowCaseMasonryPanel, double>(nameof(MinItemWidth), 320);

    /// <summary>
    /// Identifies the <see cref="MaxColumns" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxColumnsProperty =
        AvaloniaProperty.Register<ShowCaseMasonryPanel, int>(nameof(MaxColumns), 2);

    /// <summary>
    /// Identifies the <see cref="ColumnGap" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ColumnGapProperty =
        AvaloniaProperty.Register<ShowCaseMasonryPanel, double>(nameof(ColumnGap), 16);

    /// <summary>
    /// Identifies the <see cref="RowGap" /> property.
    /// </summary>
    public static readonly StyledProperty<double> RowGapProperty =
        AvaloniaProperty.Register<ShowCaseMasonryPanel, double>(nameof(RowGap), 16);

    private Layout? _measuredLayout;
    private double _previousAvailableWidth = double.NaN;
    private double? _arrangedEffectiveWidth;
    private Assignment[]? _stableColumns;
    private int _stableColumnCount;

    internal bool IsSingleColumn
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                InvalidateMeasure();
            }
        }
    }

    /// <summary>
    /// Selects stable masonry columns (the default) or aligned rows. Both respect full-width cards.
    /// </summary>
    public ShowCaseLayoutMode LayoutMode
    {
        get => GetValue(LayoutModeProperty);
        set => SetValue(LayoutModeProperty, value);
    }

    /// <summary>
    /// The minimum width of a column in DIPs. The column count is the largest number up to
    /// <see cref="MaxColumns" /> for which that many columns of this width, with <see cref="ColumnGap" />
    /// between them, fit into the available width; the columns then share the available width equally.
    /// A value below 1 is treated as 1. When the available width is unbounded, the panel is as wide as
    /// <see cref="MaxColumns" /> such columns plus the gaps between them.
    /// </summary>
    public double MinItemWidth
    {
        get => GetValue(MinItemWidthProperty);
        set => SetValue(MinItemWidthProperty, value);
    }

    /// <summary>
    /// The largest number of columns the layout uses, however wide the available area is. A value below 1 is
    /// treated as 1. When the available width is unbounded, the panel takes the width of this many columns of
    /// <see cref="MinItemWidth" /> plus the gaps between them.
    /// </summary>
    public int MaxColumns
    {
        get => GetValue(MaxColumnsProperty);
        set => SetValue(MaxColumnsProperty, value);
    }

    /// <summary>
    /// The horizontal space between adjacent columns in DIPs. A negative value is treated as 0.
    /// </summary>
    public double ColumnGap
    {
        get => GetValue(ColumnGapProperty);
        set => SetValue(ColumnGapProperty, value);
    }

    /// <summary>
    /// The vertical space in DIPs between an item and the item above it in the same column, and between a
    /// full-width item and the items above and below it. A negative value is treated as 0.
    /// </summary>
    public double RowGap
    {
        get => GetValue(RowGapProperty);
        set => SetValue(RowGapProperty, value);
    }

    static ShowCaseMasonryPanel()
    {
        AffectsMeasure<ShowCaseMasonryPanel>(
            LayoutModeProperty,
            MinItemWidthProperty,
            MaxColumnsProperty,
            ColumnGapProperty,
            RowGapProperty);
        AffectsParentMeasure<ShowCaseMasonryPanel>(
            ShowCaseItem.PresentationProperty,
            ShowCaseItem.SpanProperty,
            ShowCaseItem.IsOccupyEntireRowProperty,
            ShowCaseItem.MinColumnWidthProperty);
    }

    /// <summary>
    /// Measures the visible children at the width of their column and returns the width and height of the
    /// masonry layout for the available width; the height is the tallest column, whatever the available height is.
    /// Column assignments from the last arrange pass are reused, and the layout is kept for
    /// <see cref="ArrangeOverride" /> to reuse when the final width and the child count are unchanged.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        if (_previousAvailableWidth != availableSize.Width)
        {
            _arrangedEffectiveWidth = null;
        }
        _previousAvailableWidth = availableSize.Width;
        // Ancestor layout rounding can give us a different final width even when the
        // measure constraint is unchanged. Reuse that width on the follow-up measure
        // so arrange-time child measurement does not invalidate us on every pass.
        var effectiveWidth = _arrangedEffectiveWidth ?? ResolveAvailableWidth(availableSize.Width);
        var layout = CalculateLayout(effectiveWidth);
        _measuredLayout = layout;
        return new Size(layout.Width, layout.Height);
    }

    /// <summary>
    /// Arranges the children at the rects of the masonry layout for <paramref name="finalSize" />, and returns
    /// <paramref name="finalSize" />. The layout of the preceding measure is reused when the child count and
    /// the width are unchanged; otherwise the children are measured again at the final width. Records the
    /// column of each item for the next layout pass.
    /// </summary>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var effectiveWidth = ResolveAvailableWidth(finalSize.Width);
        _arrangedEffectiveWidth = effectiveWidth;
        // The viewport can impose a finite width after an unbounded measure.
        var layout = _measuredLayout is { } measured &&
                     measured.Rects.Length == Children.Count && measured.Width == effectiveWidth
            ? measured
            : CalculateLayout(effectiveWidth);
        _measuredLayout = null;

        for (var i = 0; i < Children.Count; i++)
        {
            Children[i].Arrange(layout.Rects[i]);
        }

        _stableColumns = layout.Columns;
        _stableColumnCount = layout.ColumnCount;
        return finalSize;
    }

    /// <summary>
    /// Called when this panel is detached. Before the base call it discards the cached layout, the remembered
    /// widths and the column assignments, so that the next attach lays the children out afresh.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _measuredLayout = null;
        _previousAvailableWidth = double.NaN;
        _arrangedEffectiveWidth = null;
        _stableColumns = null;
        base.OnDetachedFromVisualTree(e);
    }

    private Layout CalculateLayout(double width)
    {
        var count = IsSingleColumn ? 1 : CalculateColumnCount(width);
        var gap   = Math.Max(0, ColumnGap);
        var grid  = new GridMetrics(width, count, (width - gap * (count - 1)) / count, gap, Math.Max(0, RowGap));
        return LayoutMode == ShowCaseLayoutMode.Rows ? CalculateRows(grid) : CalculateMasonry(grid);
    }

    private Layout CalculateRows(GridMetrics grid)
    {
        var rects = new Rect[Children.Count];
        var bottom = 0d;
        var start = 0;
        while (start < Children.Count)
        {
            if (!Children[start].IsVisible)
            {
                start++;
                continue;
            }

            // Gather the row before measuring. A single card before a full span or at the end
            // can use the whole row without first constructing a narrow version of the demo.
            var end = start + 1;
            var count = 1;
            if (!IsFullSpan(Children[start], grid.ColumnWidth))
            {
                while (end < Children.Count && count < grid.Columns)
                {
                    if (Children[end].IsVisible)
                    {
                        if (IsFullSpan(Children[end], grid.ColumnWidth))
                        {
                            break;
                        }

                        count++;
                    }

                    end++;
                }
            }

            var width = count == 1 ? grid.Width : grid.ColumnWidth;
            var height = 0d;
            for (var i = start; i < end; i++)
            {
                if (Children[i].IsVisible)
                {
                    Children[i].Measure(new Size(width, double.PositiveInfinity));
                    height = Math.Max(height, Children[i].DesiredSize.Height);
                }
            }

            var y = bottom > 0 ? bottom + grid.RowGap : 0;
            var x = 0d;
            for (var i = start; i < end; i++)
            {
                if (Children[i].IsVisible)
                {
                    rects[i] = new Rect(x, y, width, height);
                    x += width + grid.ColumnGap;
                }
            }

            bottom = y + height;
            start = end;
        }

        return new Layout(grid.Width, bottom, grid.Columns, rects, null);
    }

    private Layout CalculateMasonry(GridMetrics grid)
    {
        var heights = new double[grid.Columns];
        var rects = new Rect[Children.Count];
        var columns = new Assignment[Children.Count];
        var previous = _stableColumnCount == grid.Columns ? _stableColumns : null;

        for (var i = 0; i < Children.Count; i++)
        {
            var child = Children[i];
            var isFull = child.IsVisible && IsFullSpan(child, grid.ColumnWidth);
            // Heights may change after deferred loading. Reuse placements only up to the
            // first structural change, since a new or removed full row resets every column.
            if (previous != null && (i >= previous.Length ||
                previous[i].Item != (child.IsVisible ? child : null) || previous[i].IsFull != isFull))
            {
                previous = null;
            }

            if (!child.IsVisible)
            {
                continue;
            }

            var width = isFull ? grid.Width : grid.ColumnWidth;
            child.Measure(new Size(width, double.PositiveInfinity));
            var column = isFull ? 0 : previous?[i].Column ?? IndexOfShortestColumn(heights);
            var top = isFull ? Max(heights) : heights[column];
            var y = top > 0 ? top + grid.RowGap : 0;
            var rect = new Rect(column * (grid.ColumnWidth + grid.ColumnGap), y, width, child.DesiredSize.Height);
            rects[i] = rect;
            columns[i] = new Assignment(child, column, isFull);
            if (isFull)
            {
                Array.Fill(heights, rect.Bottom);
            }
            else
            {
                heights[column] = rect.Bottom;
            }
        }

        return new Layout(grid.Width, Max(heights), grid.Columns, rects, columns);
    }

    private double ResolveAvailableWidth(double availableWidth)
    {
        if (!double.IsInfinity(availableWidth))
        {
            return Math.Max(0, availableWidth);
        }

        var maxColumns   = IsSingleColumn ? 1 : Math.Max(1, MaxColumns);
        var minItemWidth = Math.Max(1, MinItemWidth);
        return minItemWidth * maxColumns + Math.Max(0, ColumnGap) * (maxColumns - 1);
    }

    private int CalculateColumnCount(double width)
    {
        var maxColumns   = Math.Max(1, MaxColumns);
        var minItemWidth = Math.Max(1, MinItemWidth);
        var columnGap    = Math.Max(0, ColumnGap);
        var columnCount  = (int)Math.Floor((width + columnGap) / (minItemWidth + columnGap));
        return Math.Clamp(columnCount, 1, maxColumns);
    }

    private static bool IsFullSpan(Control child, double columnWidth)
    {
        return child is ShowCaseItem item &&
               (item.Presentation == ShowCaseItemPresentation.Lead || item.Span == ShowCaseItemSpan.Full ||
                item.IsOccupyEntireRow || item.MinColumnWidth > columnWidth);
    }

    private static int IndexOfShortestColumn(double[] columnHeights)
    {
        var columnIndex = 0;
        var minHeight   = columnHeights[0];
        for (var i = 1; i < columnHeights.Length; i++)
        {
            if (columnHeights[i] < minHeight)
            {
                columnIndex = i;
                minHeight   = columnHeights[i];
            }
        }

        return columnIndex;
    }

    private static double Max(double[] values)
    {
        var max = 0d;
        foreach (var value in values)
        {
            max = Math.Max(max, value);
        }

        return max;
    }

    private readonly record struct GridMetrics(
        double Width, int Columns, double ColumnWidth, double ColumnGap, double RowGap);

    private readonly record struct Assignment(Control? Item, int Column, bool IsFull);

    private readonly record struct Layout(
        double Width, double Height, int ColumnCount, Rect[] Rects, Assignment[]? Columns);
}
