using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Typography, gutter and search chrome for the read-only code editor.
/// </summary>
[ControlDesignToken]
public sealed partial class GalleryCodeViewerToken : AbstractControlDesignToken
{
    /// <summary>
    /// Inset around the editor, with the scroll bar flush against the trailing edge.
    /// </summary>
    public partial Thickness EditorPadding { get; set; }

    /// <summary>
    /// Horizontal insets of the line number column.
    /// </summary>
    public partial Thickness LineNumbersMargin { get; set; }

    /// <summary>
    /// Font size of the monospaced source text.
    /// </summary>
    public partial double CodeFontSize { get; set; }

    /// <summary>
    /// Sides of the search panel that are separated from the editor.
    /// </summary>
    public partial Thickness SearchBorderThickness { get; set; }

    /// <summary>
    /// Lower corners of the search panel attached to the top edge.
    /// </summary>
    public partial CornerRadius SearchCornerRadius { get; set; }

    /// <summary>
    /// Space reserved for the vertical scroll bar alongside the search panel.
    /// </summary>
    public partial Thickness SearchMargin { get; set; }

    /// <summary>
    /// Padding around the search and replace controls.
    /// </summary>
    public partial Thickness SearchPadding { get; set; }

    /// <summary>
    /// Gap after the replace expander.
    /// </summary>
    public partial Thickness SearchExpanderMargin { get; set; }

    /// <summary>
    /// Gap above an additional search row.
    /// </summary>
    public partial Thickness SearchRowMargin { get; set; }

    /// <summary>
    /// Gap between the matching options.
    /// </summary>
    public partial double SearchOptionSpacing { get; set; }

    /// <summary>
    /// Preferred width of the search and replace inputs.
    /// </summary>
    public partial double SearchInputWidth { get; set; }

    /// <summary>
    /// Font size of the search result message.
    /// </summary>
    public partial double SearchMessageFontSize { get; set; }
}
