using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class ShowCaseItemTokenRule : IControlTokenRule<GalleryLanguageToken, ShowCaseItemToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<ShowCaseItemToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.CardPadding       = global.PaddingMD;
        token.CardCornerRadius  = global.BorderRadiusLG;
        token.CardShadow        = global.BoxShadowsTertiary;
        token.PreviewMargin     = new Thickness(0, 0, 0, global.UniformlyMarginXL);
        token.BadgePreviewMargin = new Thickness(0, global.UniformlyMargin, 0, global.UniformlyMarginXL);
        token.DescriptionMargin = new Thickness(0, (global.UniformlyMarginXS + global.UniformlyMarginSM) / 2, 0, 0);
        token.TitleFontWeight   = global.FontWeightStrong;
        token.DeferredPlaceholderHeight       = global.SizeUnit * 40;
        token.DeferredPlaceholderCornerRadius = global.BorderRadius;
        token.ToolButtonSize = Math.Max(28, (global.ControlHeight + global.ControlHeightSM) / 2);
        token.ToolIconSize = Math.Min(global.FontSizeLG, token.ToolButtonSize);
    }
}
