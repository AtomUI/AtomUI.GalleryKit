using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class SemanticPartPreviewTokenRule : IControlTokenRule<GalleryLanguageToken, SemanticPartPreviewToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<SemanticPartPreviewToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        var wide = global.UniformlyMarginLG;
        var compact = global.UniformlyMargin;
        token.InspectionMargin = new Thickness(wide, global.UniformlyMarginMD, wide, global.UniformlyMarginXL);
        token.CompactInspectionMargin = new Thickness(compact, compact, compact, wide);
        token.TitleMargin = new Thickness(0, 0, 0, global.UniformlyMarginSM);
        token.CompactTitleMargin = new Thickness(0, 0, 0, global.UniformlyMarginXS);
        token.HighlightBrush = new SolidColorBrush(global.ColorWarning);
        token.SecondaryHighlightBrush = new SolidColorBrush(global.ColorWarning, 0.85);
        token.HighlightThickness = global.LineWidth * 2;
        token.SecondaryHighlightThickness = global.LineWidth;
        token.DetailSpacing = (global.UniformlyMargin + global.UniformlyMarginSM) / 2;
        token.ItemSpacing = global.UniformlyMarginSM / 2;
        token.RowBorderThickness = new Thickness(0, 0, 0, global.LineWidth);
        token.OwnerFontSize = Math.Max(1, global.FontSizeSM - 1);
        token.ToolButtonSize = Math.Max(24, global.ControlHeightSM);
        token.ToolIconSize = Math.Min(global.FontSize, token.ToolButtonSize);
        token.CodeExampleHeight = 220;
    }
}
