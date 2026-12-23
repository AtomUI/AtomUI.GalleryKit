using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.TokenRules;

/// <summary>
/// The Generic view of <see cref="ShowCasePanelToken" />.
/// </summary>
[ControlTokenRule]
internal sealed class GenericShowCasePanelTokenRule : IControlTokenRule<LanguageDesignToken, ShowCasePanelToken>
{
    public void Apply(in TokenEvaluationContext<LanguageDesignToken> context, ControlTokenTarget<ShowCasePanelToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.ContentMargin = new Thickness(global.SizeUnit * 6);
        token.MinItemWidth  = global.SizeUnit * 90;
        token.IndexPickerMargin = new Thickness(0, 0, 0, global.SizeUnit * 3);
        token.IndexPadding = new Thickness(global.SizeUnit * 4, 0, 0, 0);
        token.MaxColumns    = 2;
        token.ColumnGap     = global.SizeUnit * 4;
        token.RowGap        = global.SizeUnit * 4;
    }
}
