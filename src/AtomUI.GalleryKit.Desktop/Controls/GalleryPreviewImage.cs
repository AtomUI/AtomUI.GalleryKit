using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Presents a captured control at its original logical size, independently of the display scale.
/// The caller retains ownership of the bitmap for as long as the preview is in use.
/// </summary>
public sealed class GalleryPreviewImage : IImage
{
    private readonly Bitmap _bitmap;

    /// <summary>Creates a preview from a bitmap and its capture density in pixels per DIP.</summary>
    public GalleryPreviewImage(Bitmap bitmap, double captureScale)
    {
        ArgumentNullException.ThrowIfNull(bitmap);
        if (!double.IsFinite(captureScale) || captureScale <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(captureScale));
        }
        _bitmap = bitmap;
        Size = bitmap.PixelSize.ToSize(captureScale);
    }

    /// <summary>Gets the extent of the original capture in DIPs.</summary>
    public Size Size { get; }

    /// <inheritdoc />
    public void Draw(DrawingContext context, Rect sourceRect, Rect destRect)
    {
        // Bitmap.Draw uses the decoded bitmap's DIP space, which can differ from the capture density.
        var source = _bitmap.Size;
        var x = source.Width / Size.Width;
        var y = source.Height / Size.Height;
        ((IImage)_bitmap).Draw(context, new Rect(sourceRect.X * x, sourceRect.Y * y,
                                                 sourceRect.Width * x, sourceRect.Height * y), destRect);
    }
}
