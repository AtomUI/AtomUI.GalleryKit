using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryShowCaseHeaderTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryShowCaseHeaderToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryShowCaseHeaderToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        var side = (global.UniformlyMarginLG + global.UniformlyMarginXL) / 2;
        var tagGap = (global.UniformlyMarginXS + global.UniformlyMarginSM) / 2;
        token.HeaderMargin              = new Thickness(side, global.UniformlyMarginLG, side,
            (global.UniformlyMargin + global.UniformlyMarginMD) / 2);
        token.HeaderSpacing             = global.UniformlyMargin;
        token.SummarySpacing            = global.UniformlyMarginSM / 2;
        token.TitleFontSize             = global.FontSizeHeading2;
        token.TitleFontWeight           = global.FontWeightStrong;
        token.TagsMargin                = new Thickness(tagGap, 0, 0, 0);
        token.TagItemSpacing            = tagGap;
        token.TagLineSpacing            = global.UniformlyMarginSM / 2;
        token.SubtitleFontSize          = global.FontSizeLG;
        token.MetadataPadding           = new Thickness(global.UniformlyPadding, global.UniformlyPaddingXS);
        token.MetadataCornerRadius      = global.BorderRadiusLG;
        token.MetadataMinHeight         = global.SizeUnit * 12;
        token.MetadataLineSpacing       = global.UniformlyMarginXS;
        token.MetadataPairSpacing       = tagGap;
        token.MetadataLabelWidth        = global.SizeUnit * 21;
        token.MetadataValueWidth        = global.SizeUnit * 50;
        token.MetadataLineHeight        = Math.Max(global.FontSize * 1.5, global.UniformlyMarginMD + global.SizeUnit / 2);
        token.MetadataValueFontFamily   = global.FontFamily ?? FontFamily.Default;
        token.ValueFontWeight = FontWeight.Bold;
    }
}
