using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryShellViewTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryShellViewToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryShellViewToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        token.BrandHeaderMargin = new Thickness(0, global.UniformlyMarginMD, 0, global.UniformlyMargin);
        token.BrandContentMargin = new Thickness(global.UniformlyMarginLG, 0, 0, 0);
        token.HeaderActionMargin = new Thickness(0, 0, global.UniformlyMarginXXS, 0);
        token.FooterPadding = new Thickness(global.UniformlyPadding, global.UniformlyPaddingSM);
        token.NavigationToggleSize = (global.ControlHeight + global.ControlHeightSM) / 2;
    }
}
