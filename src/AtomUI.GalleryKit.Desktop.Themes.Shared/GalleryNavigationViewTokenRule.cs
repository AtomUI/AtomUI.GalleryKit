using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryNavigationViewTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryNavigationViewToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryNavigationViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var unit = global.SizeUnit;
        var line = global.LineWidth;
        var tiny = global.UniformlyMarginXXS;
        var small = global.UniformlyMarginXS;
        var inset = global.UniformlyMarginSM;
        var edge = Math.Max(0, inset - line);
        var action = (small + inset) / 2;
        var radii = global.BorderRadiusLG;
        var rowHeight = Math.Max(global.ControlHeight + unit / 2, global.FontSize * 2);
        token.DividerWidth = new Thickness(0, 0, global.LineWidth, 0);
        token.LogoMargin = new Thickness(global.UniformlyMarginMD, 0, 0, small + line);
        token.SearchHeadingHeight = Math.Max(global.ControlHeightSM, global.ControlHeight - unit * 0.75);
        token.SearchLabelMargin = new Thickness(small, 0);
        token.SearchMargin = new Thickness(inset + line, 0, inset + line, inset + line);
        token.ActionMargin = new Thickness(0, 0, 0, inset + line);
        token.MessageMargin = new Thickness(inset, small);
        token.FooterMargin = new Thickness(tiny, 0, tiny, tiny);
        token.FooterSpacing = tiny / 2;
        token.RowRadius = new CornerRadius(Math.Max(0, radii.TopLeft - line), Math.Max(0, radii.TopRight - line),
                                           Math.Max(0, radii.BottomRight - line), Math.Max(0, radii.BottomLeft - line));
        token.RowMargin = new Thickness(edge, line);
        token.SectionDivider = new Thickness(0, global.LineWidth, 0, 0);
        token.SectionPadding = new Thickness(0, action, 0, 0);
        token.ResourceSize = unit * 35.5;
        token.RowHeight = rowHeight;
        token.NestedRowMargin = new Thickness(global.UniformlyMarginLG + tiny + line, 0, edge, 0);
        token.NestedSurfaceMargin = new Thickness(0, global.LineWidth);
        token.NestedRowHeight = Math.Max(rowHeight - unit / 4, 2 * (global.FontSize + unit / 2) + line);
        token.NestedDivider = new Thickness(global.LineWidth, 0, 0, 0);
        token.TextMargin = new Thickness(0, 0, inset / 2, 0);
        token.DisclosureSize = Math.Max(1, global.FontSizeSM - unit / 2);
        token.SuffixMargin = new Thickness(tiny, 0, inset + line, 0);
        token.MetaFontSize = Math.Max(1, global.FontSizeSM - 1);
        token.LabelFontSize = Math.Max(1, global.FontSize - 1);
        token.RailActionSize = global.ControlHeightLG + unit;
        token.FooterHeight = rowHeight * 2;
        token.SectionHeight = global.ControlHeight + unit;
        token.RailSectionHeight = global.UniformlyMarginMD + line;
        token.SearchIconSize = global.FontSize + unit / 4;
        token.RailSearchIconSize = global.FontSizeLG + unit / 2;
        token.SectionMargin = new Thickness(global.UniformlyMarginMD + line, edge, global.UniformlyMarginMD + line, 0);
        token.RailSectionMargin = new Thickness(global.UniformlyMargin + line, global.UniformlyMarginMD, global.UniformlyMargin + line, 0);
        token.RailRowMargin = new Thickness(inset + 2 * line, line, inset + line, line);
        token.KeyPadding = new Thickness(global.UniformlyPaddingXXS + line, 0);
        token.InputRadius = global.BorderRadiusLG;
        token.KeyRadius = global.BorderRadiusSM;
        token.KeyBorder = global.BorderThickness;
        token.InlineDividerLength = global.UniformlyMarginLG;
        token.CopyHeight = Math.Max(global.ControlHeightSM, global.ControlHeight - unit * 0.75);
        token.CommandHeight = global.ControlHeight + global.UniformlyPaddingLG + unit * 0.75;
        token.DividerMargin = new Thickness(global.ControlHeightLG + global.UniformlyMargin, 0, action, 0);
        token.CompactDividerMargin = new Thickness(global.ControlHeightLG + Math.Max(0, small - line), 0, action, 0);
        token.CopyPadding = new Thickness(action, 0);
        token.CommandPadding = new Thickness(global.UniformlyPadding, global.UniformlyPaddingSM + unit * 0.375);
        token.ShortcutPadding = new Thickness(action, tiny);
        token.CompactShortcutPadding = new Thickness(inset / 2, tiny * 0.75);
        token.ResourceMargin = new Thickness(action, (global.UniformlyMargin + inset) / 2);
        token.ResourceZoomPadding = new Thickness(global.UniformlyPaddingXXS + line);
        token.ResourceSpacing = Math.Max(0, small - line);
        token.ResourceRadius = new CornerRadius(radii.TopLeft + unit * 1.25, radii.TopRight + unit * 1.25,
                                                radii.BottomRight + unit * 1.25, radii.BottomLeft + unit * 1.25);
        token.WrappedLabelMargin = new Thickness(0, 0, (global.UniformlyMarginXS + global.UniformlyMarginSM) / 2, 0);
        token.WrappedLabelLineHeight = Math.Max(1, global.FontSize + global.SizeUnit / 2);
        token.TreeIconWidth = Math.Max(0, global.ControlHeightLG - global.LineWidth);
        token.TreeNestedIconWidth = global.FontSizeLG + global.LineWidth;
    }
}
