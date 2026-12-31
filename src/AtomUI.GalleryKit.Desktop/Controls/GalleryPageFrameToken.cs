using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Insets of a scrollable gallery page.
/// </summary>
[ControlDesignToken]
public sealed partial class GalleryPageFrameToken : AbstractControlDesignToken
{
    /// <summary>
    /// Vertical page spacing and the trailing gutter for the overlay scroll bar.
    /// </summary>
    public partial Thickness PagePadding { get; set; }
}
