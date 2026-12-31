using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Presentation of the source frame shared by the inline reader and the source drawer.
/// </summary>
[ControlDesignToken]
public sealed partial class GalleryShowCaseSourceToken : AbstractControlDesignToken
{
    /// <summary>
    /// Outer corner radii of the clipped source frame.
    /// </summary>
    public partial CornerRadius FrameCornerRadius { get; set; }

    /// <summary>
    /// Space after the copy action in the source tab strip.
    /// </summary>
    public partial double HeaderEndPadding { get; set; }

    /// <summary>
    /// Space around the copy action next to the source tabs.
    /// </summary>
    public partial Thickness CopyButtonMargin { get; set; }

    /// <summary>
    /// Inset between the source frame and the drawer body.
    /// </summary>
    public partial Thickness DrawerPadding { get; set; }
}
