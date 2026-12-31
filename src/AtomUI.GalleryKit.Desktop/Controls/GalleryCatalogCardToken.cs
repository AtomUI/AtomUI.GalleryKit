using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Appearance of a catalog entry and its caption.
/// </summary>
[ControlDesignToken]
public sealed partial class GalleryCatalogCardToken : AbstractControlDesignToken
{
    /// <summary>
    /// Corner radii of the entire card.
    /// </summary>
    public partial CornerRadius CardCornerRadius { get; set; }

    /// <summary>
    /// Inset of the caption beneath the artwork.
    /// </summary>
    public partial Thickness CaptionPadding { get; set; }

    /// <summary>Minimum height reserved for small controls in the catalog.</summary>
    public partial double PreviewMinHeight { get; set; }
}
