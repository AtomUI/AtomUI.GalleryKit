using Avalonia;
using Avalonia.Controls;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>Provides the common inset and reading width of a scrollable gallery page.</summary>
public sealed class GalleryPageFrame : Decorator
{
    private const double ReadingWidth = 1000;
    private const double MaxInset = 38;

    static GalleryPageFrame()
    {
        // Preserve the standalone layout when no Gallery theme is installed.
        PaddingProperty.OverrideDefaultValue<GalleryPageFrame>(new Thickness(0, 21, 11, 32));
    }

    private Rect GetRegion(double width, double height)
    {
        var inset = Math.Round(Math.Clamp(width * 0.0325, 15, MaxInset) * 2) / 2;
        var available = Math.Max(0, width - Padding.Left - Padding.Right);
        var contentWidth = Math.Clamp(available - inset * 2, 0, ReadingWidth);
        return new Rect(Padding.Left + (available - contentWidth) / 2, Padding.Top, contentWidth, height);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var width = Math.Min(availableSize.Width, double.MaxValue);
        var region = GetRegion(width, 0);
        PseudoClasses.Set(":compact", width < 640);
        PseudoClasses.Set(":narrow", width < 576);
        PseudoClasses.Set(":medium", width >= 768 && width < 992);
        PseudoClasses.Set(":wide", width >= 992);
        Child?.Measure(new Size(region.Width, double.PositiveInfinity));
        var height = Child?.DesiredSize.Height ?? 0;
        var limit = ReadingWidth + MaxInset * 2 + Padding.Left + Padding.Right;
        return new Size(Math.Min(width, limit), Padding.Top + height + Padding.Bottom);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        Child?.Arrange(GetRegion(finalSize.Width, Math.Max(0, finalSize.Height - Padding.Top - Padding.Bottom)));
        return finalSize;
    }
}

/// <summary>Arranges tiles in rows with equal or content-aware column widths.</summary>
public sealed class GalleryTilePanel : Panel
{
    /// <summary>Identifies the requested column count.</summary>
    public static readonly StyledProperty<int> ColumnsProperty =
        AvaloniaProperty.Register<GalleryTilePanel, int>(nameof(Columns), 2, validate: value => value > 0);

    /// <summary>Identifies the spacing between neighboring tiles.</summary>
    public static readonly StyledProperty<double> SpacingProperty =
        AvaloniaProperty.Register<GalleryTilePanel, double>(nameof(Spacing), 12, validate: value => value >= 0 && double.IsFinite(value));

    /// <summary>Identifies whether columns accommodate the natural width of their contents.</summary>
    public static readonly StyledProperty<bool> IsAutoFitEnabledProperty =
        AvaloniaProperty.Register<GalleryTilePanel, bool>(nameof(IsAutoFitEnabled));

    private double[] _minimumWidths = [];
    private int _columnCount;

    /// <summary>
    /// Gets or sets whether to reserve each column's widest natural size and reduce the column
    /// count when necessary. The default is equal columns with a fixed count.
    /// </summary>
    public bool IsAutoFitEnabled
    {
        get => GetValue(IsAutoFitEnabledProperty);
        set => SetValue(IsAutoFitEnabledProperty, value);
    }

    /// <summary>Requested number of columns, or the upper limit when auto-fit is enabled.</summary>
    public int Columns
    {
        get => GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    /// <summary>Gap between adjacent rows and columns, in DIPs.</summary>
    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    static GalleryTilePanel()
    {
        AffectsMeasure<GalleryTilePanel>(ColumnsProperty, SpacingProperty, IsAutoFitEnabledProperty);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var width = Math.Min(availableSize.Width, 1000);
        var fit = IsAutoFitEnabled && Columns > 1;
        _columnCount = fit ? FitColumns(width) : Columns;
        return Layout(width, arrange: false, measuredAtNaturalSize: fit);
    }

    private int FitColumns(double width)
    {
        var visible = 0;
        foreach (var child in Children)
        {
            if (child.IsVisible)
            {
                child.Measure(Size.Infinity);
                visible++;
            }
        }

        var limit = Math.Min(Columns, visible);
        if (_minimumWidths.Length < limit)
        {
            _minimumWidths = new double[limit];
        }
        for (var count = limit; count > 1; count--)
        {
            var remaining = width - Spacing * (count - 1);
            Array.Clear(_minimumWidths, 0, count);
            var index = 0;
            foreach (var child in Children)
            {
                if (!child.IsVisible)
                {
                    continue;
                }
                var column = index++ % count;
                var minimum = child.DesiredSize.Width;
                if (minimum > _minimumWidths[column])
                {
                    remaining -= minimum - _minimumWidths[column];
                    _minimumWidths[column] = minimum;
                }
            }
            if (remaining >= 0)
            {
                return count;
            }
        }
        return 1;
    }

    private double GetColumnShare(double space, int columns)
    {
        var share = space / columns;
        if (!IsAutoFitEnabled || columns == 1)
        {
            return share;
        }

        // Each pass locks at least one more wide column or reaches a stable equal share.
        var locked = 0;
        while (true)
        {
            var available = space;
            var count = 0;
            for (var i = 0; i < columns; i++)
            {
                if (_minimumWidths[i] > share)
                {
                    available -= _minimumWidths[i];
                    count++;
                }
            }
            if (count == locked || count == columns)
            {
                return share;
            }
            locked = count;
            share = available / (columns - count);
        }
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        Layout(finalSize.Width, true);
        return finalSize;
    }

    private Size Layout(double width, bool arrange, bool measuredAtNaturalSize = false)
    {
        var columns = Math.Max(1, _columnCount);
        var spacing = Spacing;
        var share = GetColumnShare(Math.Max(0, width - spacing * (columns - 1)), columns);
        double CellWidth(int column) => IsAutoFitEnabled && columns > 1 ? Math.Max(share, _minimumWidths[column]) : share;
        var y = 0d;
        var row = 0d;
        var first = 0;
        var count = 0;
        for (var index = 0; index < Children.Count; index++)
        {
            var child = Children[index];
            if (child.IsVisible)
            {
                // FitColumns already measured each tile. Keep that constraint stable across resizes
                // so Avalonia can reuse the measure until the content changes or has to wrap.
                if (!arrange && (!measuredAtNaturalSize || child.DesiredSize.Width > CellWidth(count)))
                {
                    child.Measure(new Size(CellWidth(count), double.PositiveInfinity));
                }
                row = Math.Max(row, child.DesiredSize.Height);
                count++;
            }
            if (count == 0 || (count < columns && index + 1 < Children.Count))
            {
                continue;
            }
            if (y > 0)
            {
                y += spacing;
            }
            if (arrange)
            {
                var x = 0d;
                var column = 0;
                for (var i = first; i <= index; i++)
                {
                    if (Children[i].IsVisible)
                    {
                        var columnWidth = CellWidth(column++);
                        Children[i].Arrange(new Rect(x, y, columnWidth, row));
                        x += columnWidth + spacing;
                    }
                }
            }
            y += row;
            first = index + 1;
            count = 0;
            row = 0;
        }
        return new Size(width, y);
    }
}
