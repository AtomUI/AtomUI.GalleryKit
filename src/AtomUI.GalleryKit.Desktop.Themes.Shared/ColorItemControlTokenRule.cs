using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.GalleryKit.Desktop.Controls;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class ColorItemControlTokenRule : IControlTokenRule<GalleryLanguageToken, ColorItemControlToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<ColorItemControlToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.HexFontSize = Math.Max(1, global.FontSizeSM - 2);
        token.HexOpacity = 0.8;
        token.SwatchHeight = 35;
    }
}
