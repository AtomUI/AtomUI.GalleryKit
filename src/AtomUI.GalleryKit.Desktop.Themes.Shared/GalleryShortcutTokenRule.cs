using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryShortcutTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryShortcutToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryShortcutToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        var small = global.UniformlyPaddingSM;
        var tiny = global.UniformlyPaddingXXS;
        var side = (global.UniformlyPaddingXS + small) / 2;
        token.ShortcutPadding = new Thickness(side, tiny);
        token.CompactShortcutPadding = new Thickness(small / 2, tiny * 0.75);
        token.DividerMargin = new Thickness(global.ControlHeightLG + global.UniformlyMargin, 0, side, 0);
        token.CompactDividerMargin = new Thickness(global.ControlHeightLG + Math.Max(0, global.UniformlyMarginXS - global.LineWidth), 0, side, 0);
        token.InlineDividerLength = global.UniformlyMarginLG;
        token.DisclosureSize = Math.Max(1, global.FontSizeSM - global.SizeUnit / 2);
        token.LabelFontSize = Math.Max(1, global.FontSize - 1);
        token.DescriptionLineHeight = global.FontSizeSM + global.SizeUnit * 1.25;
        token.DescriptionSpacing = global.UniformlyMarginXXS / 2;
        token.CompactColumnSpacing = global.UniformlyMarginSM * 0.75;
        token.InlineColumnSpacing = (global.UniformlyMarginXS + global.UniformlyMarginSM / 2) / 2;
    }
}
