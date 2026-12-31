using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>Dimensions of the adaptive gallery navigation tree.</summary>
[ControlDesignToken]
public sealed partial class GalleryNavigationViewToken : AbstractControlDesignToken
{
    /// <summary>Divider width of the navigation view.</summary>
    public partial Thickness DividerWidth { get; set; }

    /// <summary>Logo margin of the navigation view.</summary>
    public partial Thickness LogoMargin { get; set; }

    /// <summary>Height of the filtered result count row.</summary>
    public partial double SearchHeadingHeight { get; set; }

    /// <summary>Inset of the filtered result heading.</summary>
    public partial Thickness SearchLabelMargin { get; set; }

    /// <summary>Search margin of the navigation view.</summary>
    public partial Thickness SearchMargin { get; set; }

    /// <summary>Action margin of the navigation view.</summary>
    public partial Thickness ActionMargin { get; set; }

    /// <summary>Message margin of the navigation view.</summary>
    public partial Thickness MessageMargin { get; set; }

    /// <summary>Footer margin of the navigation view.</summary>
    public partial Thickness FooterMargin { get; set; }

    /// <summary>Footer spacing of the navigation view.</summary>
    public partial double FooterSpacing { get; set; }

    /// <summary>Row radius of the navigation view.</summary>
    public partial CornerRadius RowRadius { get; set; }

    /// <summary>Row margin of the navigation view.</summary>
    public partial Thickness RowMargin { get; set; }

    /// <summary>Row height of the navigation view.</summary>
    public partial double RowHeight { get; set; }

    /// <summary>Inset of a child page beneath a navigation group.</summary>
    public partial Thickness NestedRowMargin { get; set; }

    /// <summary>Inset of the highlight within the full, clickable child row.</summary>
    public partial Thickness NestedSurfaceMargin { get; set; }

    /// <summary>Minimum height of a child page.</summary>
    public partial double NestedRowHeight { get; set; }

    /// <summary>Guide rule alongside an expanded group.</summary>
    public partial Thickness NestedDivider { get; set; }

    /// <summary>Text margin of the navigation view.</summary>
    public partial Thickness TextMargin { get; set; }

    /// <summary>Suffix margin of the navigation view.</summary>
    public partial Thickness SuffixMargin { get; set; }

    /// <summary>Side length of the expand and collapse indicators.</summary>
    public partial double DisclosureSize { get; set; }

    /// <summary>Top edge above navigation groups and settings.</summary>
    public partial Thickness SectionDivider { get; set; }

    /// <summary>Inner spacing following the group divider.</summary>
    public partial Thickness SectionPadding { get; set; }

    /// <summary>Side of a resource thumbnail, independent of the enlarged content.</summary>
    public partial double ResourceSize { get; set; }

    /// <summary>Meta font size for the gallery workspace.</summary>
    public partial double MetaFontSize { get; set; }

    /// <summary>Label font size for the gallery workspace.</summary>
    public partial double LabelFontSize { get; set; }

    /// <summary>Rail action size for the gallery workspace.</summary>
    public partial double RailActionSize { get; set; }

    /// <summary>Footer height for the gallery workspace.</summary>
    public partial double FooterHeight { get; set; }

    /// <summary>Section height for the gallery workspace.</summary>
    public partial double SectionHeight { get; set; }

    /// <summary>Rail section height for the gallery workspace.</summary>
    public partial double RailSectionHeight { get; set; }

    /// <summary>Size of the leading icon in the expanded search field.</summary>
    public partial double SearchIconSize { get; set; }

    /// <summary>Size of the standalone search icon on the navigation rail.</summary>
    public partial double RailSearchIconSize { get; set; }

    /// <summary>Section margin for the gallery workspace.</summary>
    public partial Thickness SectionMargin { get; set; }

    /// <summary>Rail section margin for the gallery workspace.</summary>
    public partial Thickness RailSectionMargin { get; set; }

    /// <summary>Rail row margin for the gallery workspace.</summary>
    public partial Thickness RailRowMargin { get; set; }

    /// <summary>Key padding for the gallery workspace.</summary>
    public partial Thickness KeyPadding { get; set; }

    /// <summary>Input radius for the gallery workspace.</summary>
    public partial CornerRadius InputRadius { get; set; }

    /// <summary>Key radius for the gallery workspace.</summary>
    public partial CornerRadius KeyRadius { get; set; }

    /// <summary>Key border for the gallery workspace.</summary>
    public partial Thickness KeyBorder { get; set; }

    /// <summary>Inline divider length for the gallery workspace.</summary>
    public partial double InlineDividerLength { get; set; }

    /// <summary>Copy height for the gallery workspace.</summary>
    public partial double CopyHeight { get; set; }

    /// <summary>Command height for the gallery workspace.</summary>
    public partial double CommandHeight { get; set; }

    /// <summary>Divider margin for the gallery workspace.</summary>
    public partial Thickness DividerMargin { get; set; }

    /// <summary>Compact divider margin for the gallery workspace.</summary>
    public partial Thickness CompactDividerMargin { get; set; }

    /// <summary>Copy padding for the gallery workspace.</summary>
    public partial Thickness CopyPadding { get; set; }

    /// <summary>Command padding for the gallery workspace.</summary>
    public partial Thickness CommandPadding { get; set; }

    /// <summary>Shortcut padding for the gallery workspace.</summary>
    public partial Thickness ShortcutPadding { get; set; }

    /// <summary>Compact shortcut padding for the gallery workspace.</summary>
    public partial Thickness CompactShortcutPadding { get; set; }

    /// <summary>Resource margin for the gallery workspace.</summary>
    public partial Thickness ResourceMargin { get; set; }

    /// <summary>Inset around the zoom icon on a resource thumbnail.</summary>
    public partial Thickness ResourceZoomPadding { get; set; }

    /// <summary>Resource spacing for the gallery workspace.</summary>
    public partial double ResourceSpacing { get; set; }

    /// <summary>Resource radius for the gallery workspace.</summary>
    public partial CornerRadius ResourceRadius { get; set; }

    /// <summary>Trailing space reserved for a two-line navigation label.</summary>
    public partial Thickness WrappedLabelMargin { get; set; }

    /// <summary>Line height of a two-line navigation label.</summary>
    public partial double WrappedLabelLineHeight { get; set; }

    /// <summary>Icon column in an expanded top-level row.</summary>
    public partial double TreeIconWidth { get; set; }

    /// <summary>Icon column in an expanded nested row.</summary>
    public partial double TreeNestedIconWidth { get; set; }
}
