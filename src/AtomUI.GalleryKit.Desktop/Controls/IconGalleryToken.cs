using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Spacing used by the icon browser toolbar.
/// </summary>
[ControlDesignToken]
public sealed partial class IconGalleryToken : AbstractControlDesignToken
{
    /// <summary>
    /// Outer inset of the search box above the tile grid.
    /// </summary>
    public partial Thickness SearchMargin { get; set; }
}
