using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.TokenRules;

/// <summary>
/// The Generic view of <see cref="GalleryNavigationViewToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class GenericGalleryNavigationViewTokenRule : IControlTokenRule<LanguageDesignToken, GalleryNavigationViewToken>
{
    public void Apply(in TokenEvaluationContext<LanguageDesignToken> context, ControlTokenTarget<GalleryNavigationViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var unit = global.SizeUnit;
        token.DividerWidth = new Thickness(0, 0, global.LineWidth, 0);
        token.LogoMargin = new Thickness(20, 0, 0, 9);
        token.SearchHeadingHeight = 29;
        token.SearchLabelMargin = new Thickness(unit * 2, 0);
        token.SearchMargin = new Thickness(13, 0, 13, 13);
        token.ActionMargin = new Thickness(0, 0, 0, 13);
        token.MessageMargin = new Thickness(unit * 3, unit * 2);
        token.FooterMargin = new Thickness(unit, 0, unit, unit);
        token.FooterSpacing = unit * 0.5;
        token.RowRadius = new CornerRadius(7);
        token.RowMargin = new Thickness(11, global.LineWidth);
        token.SectionDivider = new Thickness(0, global.LineWidth, 0, 0);
        token.SectionPadding = new Thickness(0, 10, 0, 0);
        token.ResourceSize = unit * 35.5;
        token.RowHeight = unit * 8.5;
        token.NestedRowMargin = new Thickness(29, 0, 11, 0);
        token.NestedSurfaceMargin = new Thickness(0, global.LineWidth);
        token.NestedRowHeight = unit * 8.25;
        token.NestedDivider = new Thickness(global.LineWidth, 0, 0, 0);
        token.TextMargin = new Thickness(0, 0, unit * 1.5, 0);
        token.DisclosureSize = 10;
        token.SuffixMargin = new Thickness(4, 0, 13, 0);
        token.MetaFontSize = 11;
        token.LabelFontSize = 13;
        token.RailActionSize = 44;
        token.FooterHeight = 68;
        token.SectionHeight = 36;
        token.RailSectionHeight = 21;
        token.SearchIconSize = 15;
        token.RailSearchIconSize = 18;
        token.SectionMargin = new Thickness(21, 11, 21, 0);
        token.RailSectionMargin = new Thickness(17, 20, 17, 0);
        token.RailRowMargin = new Thickness(14, 1, 13, 1);
        token.KeyPadding = new Thickness(5, 0);
        token.InputRadius = new CornerRadius(8);
        token.KeyRadius = new CornerRadius(4);
        token.KeyBorder = new Thickness(1);
        token.InlineDividerLength = 24;
        token.CopyHeight = 29;
        token.CommandHeight = 59;
        token.DividerMargin = new Thickness(56, 0, 10, 0);
        token.CompactDividerMargin = new Thickness(47, 0, 10, 0);
        token.CopyPadding = new Thickness(10, 0);
        token.CommandPadding = new Thickness(16, 13.5);
        token.ShortcutPadding = new Thickness(10, 4);
        token.CompactShortcutPadding = new Thickness(6, 3);
        token.ResourceMargin = new Thickness(10, 14);
        token.ResourceZoomPadding = new Thickness(unit * 1.25);
        token.ResourceSpacing = 7;
        token.ResourceRadius = new CornerRadius(13);
    }
}
