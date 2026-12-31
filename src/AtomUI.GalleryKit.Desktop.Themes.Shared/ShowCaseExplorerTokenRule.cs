using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class ShowCaseExplorerTokenRule : IControlTokenRule<GalleryLanguageToken, ShowCaseExplorerToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<ShowCaseExplorerToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        var gap = (global.UniformlyMarginSM + global.UniformlyMargin) / 2;
        token.FocusSourceMargin = new Thickness(0, gap, 0, 0);
        token.IndexPadding = new Thickness(global.UniformlyPadding, 0, 0, 0);
        token.IndexPickerMargin = new Thickness(0, 0, 0, global.UniformlyMarginSM);
        token.IndexIndicatorThickness = new Thickness(global.LineWidth, 0, 0, 0);
        // The index and inline source scroll independently of the page and of each other.
        token.FocusSourceMaxHeight = 480;
        token.IndexMaxHeight = 480;
    }
}
