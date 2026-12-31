using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class IconGalleryTokenRule : IControlTokenRule<GalleryLanguageToken, IconGalleryToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<IconGalleryToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        token.SearchMargin = new Thickness((global.UniformlyMarginXS + global.UniformlyMarginSM) / 2);
    }
}
