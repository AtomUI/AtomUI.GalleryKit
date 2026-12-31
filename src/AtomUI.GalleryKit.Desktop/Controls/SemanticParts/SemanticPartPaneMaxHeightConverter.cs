using System.Globalization;
using Avalonia.Data.Converters;

namespace AtomUI.GalleryKit.Desktop.Controls;

// Kept for existing custom templates. The built-in template receives the net height directly from layout.
internal sealed class SemanticPartPaneMaxHeightConverter : IValueConverter
{
    private const double OriginalVerticalInsets = 54;

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var insets = parameter is double height ? height : OriginalVerticalInsets;
        return value is double bound && double.IsFinite(bound)
            ? Math.Max(0, bound - insets)
            : SemanticPartPreviewLayoutPanel.PaneMaxHeightProperty.GetDefaultValue(
                typeof(SemanticPartPreviewLayoutPanel));
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return Avalonia.Data.BindingOperations.DoNothing;
    }
}
