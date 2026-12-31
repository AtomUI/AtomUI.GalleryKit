using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryCodeViewerTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryCodeViewerToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryCodeViewerToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        var inset = global.UniformlyPaddingSM;
        token.EditorPadding = new Thickness(inset, inset, 0, inset);
        token.LineNumbersMargin = new Thickness(global.UniformlyMarginXS, 0, global.UniformlyMarginXXS, 0);
        token.CodeFontSize = Math.Max(1, global.FontSize - 1);

        var line = global.LineWidth;
        var radius = global.BorderRadius;
        token.SearchBorderThickness = new Thickness(line, 0, line, line);
        token.SearchCornerRadius = new CornerRadius(0, 0, radius.BottomRight, radius.BottomLeft);
        token.SearchMargin = new Thickness(0, 0, global.UniformlyMargin + 2 * line, 0);
        token.SearchPadding = new Thickness((global.UniformlyPaddingXS + inset) / 2);
        var gap = global.UniformlyMarginSM / 2;
        token.SearchExpanderMargin = new Thickness(0, 0, gap, 0);
        token.SearchRowMargin = new Thickness(0, gap, 0, 0);
        token.SearchOptionSpacing = global.UniformlyMarginXXS / 2;
        token.SearchInputWidth = 265;
        token.SearchMessageFontSize = Math.Max(1, global.FontSizeSM - 1);
    }
}
