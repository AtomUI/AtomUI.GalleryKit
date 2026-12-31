using Avalonia;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.GalleryKit.Desktop.Controls;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class IconInfoItemTokenRule : IControlTokenRule<GalleryLanguageToken, IconInfoItemToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<IconInfoItemToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.IconNameFontSize = Math.Max(1, global.FontSize - 1);
        token.NameMargin = new Thickness(0, global.UniformlyMarginMD, 0, 0);
        token.TileMargin = new Thickness((global.UniformlyMarginXS + global.UniformlyMarginSM) / 2);
        // Reference sizes stay comparable across densities and icon packs.
        token.TileSize = 150;
        token.PreviewSize = 48;
    }
}
