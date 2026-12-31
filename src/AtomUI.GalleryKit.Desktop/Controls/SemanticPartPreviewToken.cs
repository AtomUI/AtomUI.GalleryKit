using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Insets and annotations of the semantic part inspector.
/// </summary>
[ControlDesignToken]
public sealed partial class SemanticPartPreviewToken : AbstractControlDesignToken
{
    /// <summary>
    /// Outer margin when the preview and inspector fit side by side.
    /// </summary>
    public partial Thickness InspectionMargin { get; set; }

    /// <summary>
    /// Outer margin when the inspector is below the preview.
    /// </summary>
    public partial Thickness CompactInspectionMargin { get; set; }

    /// <summary>
    /// Gap below the preview title in the wide layout.
    /// </summary>
    public partial Thickness TitleMargin { get; set; }

    /// <summary>
    /// Gap below the preview title in the stacked layout.
    /// </summary>
    public partial Thickness CompactTitleMargin { get; set; }

    /// <summary>
    /// Stroke used to identify the primary matching part.
    /// </summary>
    public partial IBrush? HighlightBrush { get; set; }

    /// <summary>
    /// Stroke used for additional matching parts.
    /// </summary>
    public partial IBrush? SecondaryHighlightBrush { get; set; }

    /// <summary>
    /// Width of the primary outline.
    /// </summary>
    public partial double HighlightThickness { get; set; }

    /// <summary>
    /// Width of each additional outline.
    /// </summary>
    public partial double SecondaryHighlightThickness { get; set; }

    /// <summary>Gap between sections in the information and code panels.</summary>
    public partial double DetailSpacing { get; set; }

    /// <summary>Space between related labels and tags.</summary>
    public partial double ItemSpacing { get; set; }

    /// <summary>Bottom separator on each semantic row.</summary>
    public partial Thickness RowBorderThickness { get; set; }

    /// <summary>Size of secondary owner names in a multi-control preview.</summary>
    public partial double OwnerFontSize { get; set; }

    /// <summary>Edge length of the square action buttons.</summary>
    public partial double ToolButtonSize { get; set; }

    /// <summary>Size of the glyph inside an action button.</summary>
    public partial double ToolIconSize { get; set; }

    /// <summary>Height of the scrollable styling example in the inspector.</summary>
    public partial double CodeExampleHeight { get; set; }
}
