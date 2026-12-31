using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryCatalogCardTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryCatalogCardToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryCatalogCardToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        token.CardCornerRadius = global.BorderRadiusLG;
        var side = (global.UniformlyPaddingSM + global.UniformlyPaddingXS) / 2;
        token.CaptionPadding = new Thickness(side, global.UniformlyPaddingXXS);
        token.PreviewMinHeight = 124;
    }
}
