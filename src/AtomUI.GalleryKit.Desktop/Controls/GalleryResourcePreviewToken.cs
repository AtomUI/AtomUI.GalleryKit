using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Dimensions and typography of a resource preview and its zoom indicator.
/// </summary>
[ControlDesignToken]
public sealed partial class GalleryResourcePreviewToken : AbstractControlDesignToken
{
    /// <summary>
    /// Maximum preview height before scaling down.
    /// </summary>
    public partial double ResourceSize { get; set; }

    /// <summary>
    /// Insets around the resource and its label.
    /// </summary>
    public partial Thickness ResourceMargin { get; set; }

    /// <summary>
    /// Space between the resource and its label.
    /// </summary>
    public partial double ResourceSpacing { get; set; }

    /// <summary>
    /// Inset of the zoom indicator.
    /// </summary>
    public partial Thickness ResourceZoomPadding { get; set; }

    /// <summary>
    /// Radii of the card surface.
    /// </summary>
    public partial CornerRadius ResourceRadius { get; set; }

    /// <summary>
    /// Radii of the zoom indicator.
    /// </summary>
    public partial CornerRadius IndicatorRadius { get; set; }

    /// <summary>
    /// Size of the resource title.
    /// </summary>
    public partial double LabelFontSize { get; set; }

    /// <summary>
    /// Line height of the resource title.
    /// </summary>
    public partial double TitleLineHeight { get; set; }

    /// <summary>
    /// Line height of the description.
    /// </summary>
    public partial double DescriptionLineHeight { get; set; }

    /// <summary>
    /// Transparent starting layers for the hover transition.
    /// </summary>
    public partial BoxShadows RestShadow { get; set; }

    /// <summary>
    /// Shadow while the pointer is over an interactive preview.
    /// </summary>
    public partial BoxShadows HoverShadow { get; set; }
}
