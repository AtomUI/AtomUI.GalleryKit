using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryInstallCommandTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryInstallCommandToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryInstallCommandToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        token.CommandHeight = global.ControlHeight + global.UniformlyPaddingLG + global.SizeUnit * 0.75;
        token.CommandPadding = new Thickness(global.UniformlyPadding, global.UniformlyPaddingSM + global.SizeUnit * 0.375);
        token.CommandLineHeight = global.FontSizeSM * 1.75;
    }
}
