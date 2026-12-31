using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class ShowCasePanelTokenRule : IControlTokenRule<GalleryLanguageToken, ShowCasePanelToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<ShowCasePanelToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.ContentMargin = global.MarginLG;
        token.MinItemWidth  = global.SizeUnit * 90;
        token.IndexPickerMargin = new Thickness(0, 0, 0, global.UniformlyMarginSM);
        token.IndexPadding = new Thickness(global.UniformlyMargin, 0, 0, 0);
        token.MaxColumns    = 2;
        token.ColumnGap     = global.UniformlyMargin;
        token.RowGap        = global.UniformlyMargin;
    }
}
