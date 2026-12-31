using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.GalleryKit.Desktop.Themes.Rules;

[ControlTokenRule]
internal sealed class GalleryResourcePreviewTokenRule : IControlTokenRule<GalleryLanguageToken, GalleryResourcePreviewToken>
{
    public void Apply(in TokenEvaluationContext<GalleryLanguageToken> context, ControlTokenTarget<GalleryResourcePreviewToken> target)
    {
        var global = target.Global;
        var token = target.Own;
        var unit = global.SizeUnit;
        var line = global.LineWidth;
        var radii = global.BorderRadiusLG;
        token.ResourceSize = unit * 35.5;
        token.ResourceMargin = new Thickness((global.UniformlyMarginXS + global.UniformlyMarginSM) / 2,
                                             (global.UniformlyMargin + global.UniformlyMarginSM) / 2);
        token.ResourceSpacing = Math.Max(0, global.UniformlyMarginXS - line);
        token.ResourceZoomPadding = new Thickness(global.UniformlyPaddingXXS + line);
        token.ResourceRadius = new CornerRadius(radii.TopLeft + unit * 1.25, radii.TopRight + unit * 1.25,
                                                radii.BottomRight + unit * 1.25, radii.BottomLeft + unit * 1.25);
        token.IndicatorRadius = new CornerRadius(Math.Max(0, radii.TopLeft - line), Math.Max(0, radii.TopRight - line),
                                                 Math.Max(0, radii.BottomRight - line), Math.Max(0, radii.BottomLeft - line));
        token.LabelFontSize = Math.Max(1, global.FontSize - 1);
        token.TitleLineHeight = token.LabelFontSize + unit * 1.5;
        token.DescriptionLineHeight = global.FontSizeSM * 1.5;

        // Keep the two subtle layers aligned so the hover transition can interpolate both.
        var shadows = global.BoxShadowsTertiary;
        var tint = shadows.Count > 0 ? shadows[0].Color : Colors.Transparent;
        var rest = new BoxShadow { Color = Color.FromArgb(0, tint.R, tint.G, tint.B) };
        var hover = Color.FromArgb((byte)Math.Round(tint.A * 0.75), tint.R, tint.G, tint.B);
        token.RestShadow = new BoxShadows(rest, [rest]);
        token.HoverShadow = new BoxShadows(
            new BoxShadow { OffsetY = unit * 0.75, Blur = unit * 1.75, Color = hover },
            [new BoxShadow { OffsetY = unit / 4, Blur = unit / 2, Color = hover }]);
    }
}
