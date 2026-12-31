using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class ShowCaseZoomOverlayTokenRule : IControlTokenRule<GalleryLanguageToken, ShowCaseZoomOverlayToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<ShowCaseZoomOverlayToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.CardPadding        = new Thickness(
            global.UniformlyPaddingXL + global.UniformlyPaddingXS,
            global.UniformlyMarginXXL,
            global.UniformlyPaddingXL + global.UniformlyPaddingXS,
            global.UniformlyPaddingXL);
        token.HeaderMargin       = new Thickness(0, 0, 0, global.UniformlyMargin);
        token.TitleFontWeight    = global.FontWeightStrong;
        token.DescriptionMargin  = new Thickness(0, (global.UniformlyMarginXS + global.UniformlyMarginSM) / 2, 0, 0);
        token.ToolButtonSize = Math.Max(28, (global.ControlHeight + global.ControlHeightSM) / 2);
        token.ToolIconSize = Math.Min(global.FontSizeLG, token.ToolButtonSize);
    }
}
