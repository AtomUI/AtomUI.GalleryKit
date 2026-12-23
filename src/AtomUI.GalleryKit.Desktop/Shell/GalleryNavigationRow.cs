using Avalonia;
using Avalonia.Controls;

namespace AtomUI.GalleryKit.Desktop.Shell;

internal sealed class GalleryNavigationRow : Button
{
    internal static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<GalleryNavigationRow, string?>(nameof(Label));
    internal static readonly StyledProperty<object?> IconContentProperty =
        AvaloniaProperty.Register<GalleryNavigationRow, object?>(nameof(IconContent));
    internal static readonly StyledProperty<double> IconSlotProperty =
        AvaloniaProperty.Register<GalleryNavigationRow, double>(nameof(IconSlot));
    internal static readonly StyledProperty<bool> IsLabelVisibleProperty =
        AvaloniaProperty.Register<GalleryNavigationRow, bool>(nameof(IsLabelVisible));

    internal string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    internal object? IconContent
    {
        get => GetValue(IconContentProperty);
        set => SetValue(IconContentProperty, value);
    }

    internal double IconSlot
    {
        get => GetValue(IconSlotProperty);
        set => SetValue(IconSlotProperty, value);
    }

    internal bool IsLabelVisible
    {
        get => GetValue(IsLabelVisibleProperty);
        set => SetValue(IsLabelVisibleProperty, value);
    }

    internal static readonly StyledProperty<bool> IsCollapsedProperty =
        AvaloniaProperty.Register<GalleryNavigationRow, bool>(nameof(IsCollapsed));
    internal static readonly StyledProperty<bool> IsExpandedProperty =
        AvaloniaProperty.Register<GalleryNavigationRow, bool>(nameof(IsExpanded));

    internal bool IsCollapsed => GetValue(IsCollapsedProperty);
    internal bool IsExpanded => GetValue(IsExpandedProperty);

    internal void SetDisclosure(bool visible, bool expanded)
    {
        SetValue(IsCollapsedProperty, visible && !expanded);
        SetValue(IsExpandedProperty, visible && expanded);
    }

    internal void SetSelection(bool selected)
    {
        PseudoClasses.Set(":selected", selected);
    }
}

internal sealed class GalleryNavigationSection : ContentControl
{
}
