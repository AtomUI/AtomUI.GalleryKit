using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;

namespace AtomUI.GalleryKit.Desktop.Controls;

internal sealed class SemanticPartAdorner : Control
{
    private static readonly ImmutablePen PrimaryPen = new(0xFFFAAD14, 2);
    private static readonly ImmutablePen SecondaryPen = new(0xD9FAAD14, 1);

    private readonly ImmutablePen _pen;

    private SemanticPartAdorner(bool isPrimary)
    {
        _pen             = isPrimary ? PrimaryPen : SecondaryPen;
        Focusable        = false;
        IsHitTestVisible = false;
        Margin           = new Thickness(-_pen.Thickness);

        // Allow the stroke to extend beyond the inspected part. The hosting layer owns the outer clip.
        AdornerLayer.SetIsClipEnabled(this, false);
    }

    internal static SemanticPartAdorner Create(Visual target, bool isPrimary)
    {
        ArgumentNullException.ThrowIfNull(target);
        var adorner = new SemanticPartAdorner(isPrimary);
        AdornerLayer.SetAdornedElement(adorner, target);
        return adorner;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (this.GetVisualParent() is not AdornerLayer layer ||
            layer.TransformToVisual(this) is not { } transform)
        {
            return;
        }

        // A part can fill the stage or the entire popup. Keep the whole stroke inside that surface,
        // even when the negative margin would put the outer edge beyond it.
        var surface = new Rect(layer.Bounds.Size).TransformToAABB(transform);
        var marker = new Rect(Bounds.Size).Intersect(surface).Deflate(_pen.Thickness / 2);
        if (marker.Width >= 1 && marker.Height >= 1)
        {
            context.DrawRectangle(null, _pen, marker);
        }
    }
}
