using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryStickyTabsHostTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryStickyTabsHostToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryStickyTabsHostToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.StickyContentPadding = new Thickness((global.UniformlyPaddingLG + global.UniformlyPaddingXL) / 2, 0);
        token.StickyBackground     = new SolidColorBrush(global.ColorBgLayout);
        token.StickyBorderBrush    = new SolidColorBrush(global.ColorBorderSecondary);
    }
}
