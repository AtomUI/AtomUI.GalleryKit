using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryShowCaseSourceTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryShowCaseSourceToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryShowCaseSourceToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        var radius = global.BorderRadiusLG;
        token.FrameCornerRadius = new CornerRadius(radius.TopLeft * 1.5, radius.TopRight * 1.5,
                                                    radius.BottomRight * 1.5, radius.BottomLeft * 1.5);
        token.HeaderEndPadding = (global.UniformlyPaddingXS + global.UniformlyPaddingSM) / 2;
        var vertical = global.UniformlyMarginXXS;
        token.CopyButtonMargin = new Thickness(global.UniformlyMarginSM / 2, vertical, 0, vertical);
        var line = global.LineWidth;
        token.DrawerPadding = new Thickness(global.UniformlyPaddingXS, line, line, line);
    }
}
