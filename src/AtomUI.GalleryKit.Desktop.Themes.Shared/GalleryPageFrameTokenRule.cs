using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryPageFrameTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryPageFrameToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryPageFrameToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        var gutter = Math.Max(0, global.UniformlyPaddingSM - global.LineWidth);
        token.PagePadding = new Thickness(0, global.UniformlyPaddingMD + global.LineWidth, gutter,
                                          global.UniformlyPaddingXL);
    }
}
