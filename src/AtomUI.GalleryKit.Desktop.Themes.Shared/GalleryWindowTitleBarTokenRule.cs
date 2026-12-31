using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryWindowTitleBarTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryWindowTitleBarToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryWindowTitleBarToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.MenuFontWeight = FontWeight.Normal;
        token.MenuMargin     = new Thickness(OperatingSystem.IsMacOS() ? -7 : 0, 0, global.UniformlyMarginXS, 0);
    }
}
