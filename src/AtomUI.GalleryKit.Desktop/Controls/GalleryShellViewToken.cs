using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Insets and navigation actions used by a Gallery shell.
/// </summary>
[ControlDesignToken]
public sealed partial class GalleryShellViewToken : AbstractControlDesignToken
{
    /// <summary>
    /// Expanded brand header margin above the sidebar.
    /// </summary>
    public partial Thickness BrandHeaderMargin { get; set; }

    /// <summary>
    /// Inset of the brand from the sidebar edge.
    /// </summary>
    public partial Thickness BrandContentMargin { get; set; }

    /// <summary>
    /// Inset of the sidebar action when expanded.
    /// </summary>
    public partial Thickness HeaderActionMargin { get; set; }

    /// <summary>
    /// Padding inside the sidebar footer.
    /// </summary>
    public partial Thickness FooterPadding { get; set; }

    /// <summary>
    /// Hit area of the navigation action in the window title bar.
    /// </summary>
    public partial double NavigationToggleSize { get; set; }
}
