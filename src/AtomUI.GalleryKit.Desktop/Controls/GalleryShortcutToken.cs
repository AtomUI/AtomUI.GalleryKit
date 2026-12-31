using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Presentation of an overview action in stacked, compact and inline arrangements.
/// </summary>
[ControlDesignToken]
public sealed partial class GalleryShortcutToken : AbstractControlDesignToken
{
    /// <summary>
    /// Padding of a regular shortcut.
    /// </summary>
    public partial Thickness ShortcutPadding { get; set; }

    /// <summary>
    /// Padding of a compact shortcut.
    /// </summary>
    public partial Thickness CompactShortcutPadding { get; set; }

    /// <summary>
    /// Indentation of a divider above a shortcut.
    /// </summary>
    public partial Thickness DividerMargin { get; set; }

    /// <summary>
    /// Indentation of a divider above a compact shortcut.
    /// </summary>
    public partial Thickness CompactDividerMargin { get; set; }

    /// <summary>
    /// Height of the divider between inline actions.
    /// </summary>
    public partial double InlineDividerLength { get; set; }

    /// <summary>
    /// Size of the disclosure icon.
    /// </summary>
    public partial double DisclosureSize { get; set; }

    /// <summary>
    /// Font size of a compact label.
    /// </summary>
    public partial double LabelFontSize { get; set; }

    /// <summary>
    /// Line height of the secondary text.
    /// </summary>
    public partial double DescriptionLineHeight { get; set; }

    /// <summary>
    /// Space between the label and the secondary text.
    /// </summary>
    public partial double DescriptionSpacing { get; set; }

    /// <summary>
    /// Gap between columns in compact mode.
    /// </summary>
    public partial double CompactColumnSpacing { get; set; }

    /// <summary>
    /// Gap between columns in inline mode.
    /// </summary>
    public partial double InlineColumnSpacing { get; set; }
}
