using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryCopyButtonTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryCopyButtonToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryCopyButtonToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        token.CopyHeight = Math.Max(global.ControlHeightSM, global.ControlHeight - global.SizeUnit * 0.75);
        token.CopyPadding = new Thickness((global.UniformlyPaddingXS + global.UniformlyPaddingSM) / 2, 0);
    }
}
