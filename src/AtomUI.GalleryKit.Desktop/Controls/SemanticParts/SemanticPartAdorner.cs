using AtomUI.Data;
using AtomUI.GalleryKit.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.GalleryKit.Desktop.Controls;

internal sealed class SemanticPartAdorner : Control, IDisposable
{
    internal static readonly StyledProperty<IBrush?> StrokeProperty =
        AvaloniaProperty.Register<SemanticPartAdorner, IBrush?>(nameof(Stroke));

    internal static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<SemanticPartAdorner, double>(nameof(StrokeThickness));

    internal IBrush? Stroke => GetValue(StrokeProperty);
    internal double StrokeThickness => GetValue(StrokeThicknessProperty);

    private readonly IDisposable _brushBinding;
    private readonly IDisposable _widthBinding;
    private Pen? _pen;

    private SemanticPartAdorner(bool isPrimary, SemanticPartPreview? preview)
    {
        Focusable = false;
        IsHitTestVisible = false;
        // A popup has its own resource root. Keep the inspector as the source of both bindings.
        if (preview is not null)
        {
            _brushBinding = TokenResourceBinder.CreateControlTokenBinding(preview, this, StrokeProperty,
                isPrimary ? SemanticPartPreviewTokenKey.HighlightBrush : SemanticPartPreviewTokenKey.SecondaryHighlightBrush);
            _widthBinding = TokenResourceBinder.CreateControlTokenBinding(preview, this, StrokeThicknessProperty,
                isPrimary ? SemanticPartPreviewTokenKey.HighlightThickness : SemanticPartPreviewTokenKey.SecondaryHighlightThickness);
        }
        else
        {
            _brushBinding = TokenResourceBinder.CreateGlobalTokenBinding(this, StrokeProperty, SharedTokenKey.ColorWarning);
            _widthBinding = TokenResourceBinder.CreateGlobalTokenBinding(this, StrokeThicknessProperty, SharedTokenKey.LineWidth,
                converter: value => value is double width && isPrimary ? width * 2 : value);
        }
        AdornerLayer.SetIsClipEnabled(this, false);
    }

    internal static SemanticPartAdorner Create(Visual target, bool isPrimary, SemanticPartPreview? preview)
    {
        var adorner = new SemanticPartAdorner(isPrimary, preview);
        AdornerLayer.SetAdornedElement(adorner, target);
        return adorner;
    }

    public void Dispose()
    {
        _brushBinding.Dispose();
        _widthBinding.Dispose();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == StrokeProperty || change.Property == StrokeThicknessProperty)
        {
            var width = Math.Max(0, StrokeThickness);
            _pen = Stroke is { } stroke && width > 0 ? new Pen(stroke, width) : null;
            SetCurrentValue(MarginProperty, new Thickness(-width));
            InvalidateVisual();
        }
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (_pen is null || this.GetVisualParent() is not AdornerLayer layer ||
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
