using AtomUI.GalleryKit.Desktop.Controls.DesignTokens;
using Shouldly;
using Xunit;

namespace AtomUI.GalleryKit.Desktop.Tests.Controls;

public class GalleryTokenCompatibilityTests
{
    // Consumers compiled against 6.4.1 can have the numeric value inlined in C# and compiled AXAML.
    // Append-only additions are fine. Reordering requires a versioned migration.
    [Fact]
    public void Published_Own_Token_Keys_Keep_Their_Slots()
    {
        CheckSlots<ColorItemControlTokenKey>(
            "HexFontSize", "HexOpacity");
        CheckSlots<GalleryNavigationViewTokenKey>(
            "ActionMargin", "CommandHeight", "CommandPadding", "CompactDividerMargin", "CompactShortcutPadding",
            "CopyHeight", "CopyPadding", "DisclosureSize", "DividerMargin", "DividerWidth", "FooterHeight",
            "FooterMargin", "FooterSpacing", "InlineDividerLength", "InputRadius", "KeyBorder", "KeyPadding",
            "KeyRadius", "LabelFontSize", "LogoMargin", "MessageMargin", "MetaFontSize", "NestedDivider",
            "NestedRowHeight", "NestedRowMargin", "NestedSurfaceMargin", "RailActionSize", "RailRowMargin",
            "RailSearchIconSize", "RailSectionHeight", "RailSectionMargin", "ResourceMargin", "ResourceRadius",
            "ResourceSize", "ResourceSpacing", "ResourceZoomPadding", "RowHeight", "RowMargin", "RowRadius",
            "SearchHeadingHeight", "SearchIconSize", "SearchLabelMargin", "SearchMargin", "SectionDivider",
            "SectionHeight", "SectionMargin", "SectionPadding", "ShortcutPadding", "SuffixMargin",
            "TextMargin");
        CheckSlots<GalleryShowCaseHeaderTokenKey>(
            "HeaderMargin", "HeaderSpacing", "MetadataCornerRadius", "MetadataLabelWidth", "MetadataLineHeight",
            "MetadataLineSpacing", "MetadataMinHeight", "MetadataPadding", "MetadataPairSpacing",
            "MetadataValueFontFamily", "MetadataValueWidth", "SubtitleFontSize", "SummarySpacing",
            "TagItemSpacing", "TagLineSpacing", "TagsMargin", "TitleFontSize", "TitleFontWeight");
        CheckSlots<GalleryStickyTabsHostTokenKey>(
            "StickyBackground", "StickyBorderBrush", "StickyContentPadding");
        CheckSlots<GalleryWindowTitleBarTokenKey>(
            "MenuFontWeight", "MenuMargin");
        CheckSlots<IconInfoItemTokenKey>(
            "IconNameFontSize");
        CheckSlots<ShowCaseItemTokenKey>(
            "BadgePreviewMargin", "CardCornerRadius", "CardPadding", "CardShadow",
            "DeferredPlaceholderCornerRadius", "DeferredPlaceholderHeight", "DescriptionMargin",
            "PreviewMargin", "TitleFontWeight");
        CheckSlots<ShowCasePanelTokenKey>(
            "ColumnGap", "ContentMargin", "IndexPadding", "IndexPickerMargin", "MaxColumns", "MinItemWidth",
            "RowGap");
        CheckSlots<ShowCaseZoomOverlayTokenKey>(
            "CardPadding", "DescriptionMargin", "HeaderMargin", "TitleFontWeight");

        static void CheckSlots<TKey>(params string[] names) where TKey : struct, Enum
        {
            for (var i = 0; i < names.Length; i++)
            {
                Enum.GetName(typeof(TKey), -1 - i).ShouldBe(names[i], typeof(TKey).Name);
            }
        }
    }
}
