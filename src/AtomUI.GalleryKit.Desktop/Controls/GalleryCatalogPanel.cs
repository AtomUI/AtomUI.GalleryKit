using Avalonia;
using Avalonia.Controls;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Arranges visible catalog entries in declaration order. The available width allows
/// one to four columns at 576, 768 and 992 DIPs. Wide entries can reduce the count.
/// </summary>
public sealed class GalleryCatalogPanel : Panel
{
    private const int MaxColumns = 4;
    private readonly double[] _widths = new double[MaxColumns];
    private int _columns;
    private double _measuredWidth;

    /// <summary>Identifies the <see cref="Spacing"/> property.</summary>
    public static readonly StyledProperty<double> SpacingProperty =
        AvaloniaProperty.Register<GalleryCatalogPanel, double>(nameof(Spacing), 16,
            validate: static value => double.IsFinite(value) && value >= 0);

    /// <summary>Gap between adjacent cards on both axes, in DIPs. Defaults to 16.</summary>
    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    static GalleryCatalogPanel()
    {
        AffectsMeasure<GalleryCatalogPanel>(SpacingProperty);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) => MeasureGrid(availableSize.Width);

    private Size MeasureGrid(double width)
    {
        var spacing = Spacing;
        var visible = 0;
        foreach (var child in Children)
        {
            if (child.IsVisible)
            {
                child.Measure(Size.Infinity);
                visible++;
            }
        }

        if (visible == 0)
        {
            _columns = 0;
            return default;
        }

        _columns = width switch { >= 992 => 4, >= 768 => 3, >= 576 => 2, _ => 1 };
        var minimum = MeasureColumns(spacing);
        while (_columns > 1 && minimum > width)
        {
            _columns--;
            minimum = MeasureColumns(spacing);
        }

        _measuredWidth = double.IsFinite(width) ? width : minimum;
        DistributeWidth(_measuredWidth, spacing);
        var height = LayoutRows(spacing, arrange: false);
        return new Size(_measuredWidth, height);
    }

    // Probe natural widths once. Reducing the column count only reads DesiredSize.
    private double MeasureColumns(double spacing)
    {
        Array.Clear(_widths);
        var column = 0;
        foreach (var child in Children)
        {
            if (child.IsVisible)
            {
                _widths[column] = Math.Max(_widths[column], child.DesiredSize.Width);
                column = (column + 1) % _columns;
            }
        }

        var width = spacing * (_columns - 1);
        for (var i = 0; i < _columns; i++)
        {
            width += _widths[i];
        }
        return width;
    }

    private void DistributeWidth(double width, double spacing)
    {
        // Freeze only columns wider than their equal share. Keep all other cells uniform.
        Span<bool> fixedColumns = stackalloc bool[MaxColumns];
        fixedColumns.Clear();
        var remaining = Math.Max(0, width - spacing * (_columns - 1));
        for (var free = _columns; free > 0; free--)
        {
            var share = remaining / free;
            var widest = -1;
            for (var i = 0; i < _columns; i++)
            {
                if (!fixedColumns[i] && _widths[i] > share && (widest < 0 || _widths[i] > _widths[widest]))
                {
                    widest = i;
                }
            }
            if (widest < 0 || free == 1)
            {
                for (var i = 0; i < _columns; i++)
                {
                    if (!fixedColumns[i])
                    {
                        _widths[i] = share;
                    }
                }
                return;
            }

            fixedColumns[widest] = true;
            remaining -= _widths[widest];
        }
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (_columns > 0)
        {
            if (_measuredWidth != finalSize.Width)
            {
                MeasureGrid(finalSize.Width);
            }
            LayoutRows(Spacing, arrange: true);
        }
        return finalSize;
    }

    private double LayoutRows(double spacing, bool arrange)
    {
        var y = 0d;
        var start = 0;
        while (start < Children.Count)
        {
            var end = start;
            var column = 0;
            var height = 0d;
            while (end < Children.Count && column < _columns)
            {
                var child = Children[end++];
                if (!child.IsVisible)
                {
                    continue;
                }
                // Standard cards have a fixed-size illustration and a natural caption.
                // Reuse that measurement unless the caption needs a narrower constraint.
                if (!arrange && (child is not GalleryCatalogCard || child.DesiredSize.Width > _widths[column]))
                {
                    child.Measure(new Size(_widths[column], double.PositiveInfinity));
                }
                height = Math.Max(height, child.DesiredSize.Height);
                column++;
            }

            if (column == 0)
            {
                break;
            }

            if (start > 0)
            {
                y += spacing;
            }
            if (arrange)
            {
                var x = 0d;
                column = 0;
                for (var i = start; i < end; i++)
                {
                    if (Children[i].IsVisible)
                    {
                        var width = _widths[column++];
                        Children[i].Arrange(new Rect(x, y, width, height));
                        x += width + spacing;
                    }
                }
            }
            y += height;
            start = end;
        }
        return y;
    }
}
