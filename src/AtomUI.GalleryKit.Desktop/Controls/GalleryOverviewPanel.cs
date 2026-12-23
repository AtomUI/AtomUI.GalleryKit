using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Lays out the first child (product artwork or fallback) and the remaining quick actions.
/// The artwork should preserve its intrinsic aspect ratio. Use <see cref="GalleryShortcut"/>
/// for actions that can omit their secondary description in a narrow column.
/// </summary>
public sealed class GalleryOverviewPanel : Panel
{
    /// <summary>Creates a brand area with a default maximum width of 1000 DIPs.</summary>
    public GalleryOverviewPanel()
    {
        MaxWidth = 1000;
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize) => Layout(availableSize.Width, false);

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        Layout(finalSize.Width, true);
        return finalSize;
    }

    // The divider belongs to the next visible shortcut, outside the hovered control template.
    internal void NotifyShortcutHoverChanged(GalleryShortcut shortcut)
    {
        var index = Children.IndexOf(shortcut);
        if (index < 0)
        {
            return;
        }

        for (var i = index + 1; i < Children.Count; i++)
        {
            if (!Children[i].IsVisible)
            {
                continue;
            }
            if (Children[i] is GalleryShortcut next)
            {
                next.Classes.Set("after-hover", shortcut.IsPointerOver);
            }
            break;
        }
    }

    private Size Layout(double width, bool arrange)
    {
        if (Children.Count == 0)
        {
            return default;
        }

        width = Math.Min(width, MaxWidth);
        var actions = Children.Skip(1).Where(action => action.IsVisible).ToArray();
        var banner = Children[0];
        var stack = width < 550 || actions.Length == 0 || !banner.IsVisible;
        var gap = stack ? 10 : width >= 740 ? Math.Clamp(width * 0.024, 16, 24) : 12;
        var share = width >= 740 ? 0.56 : width >= 665 ? 0.55 : 0.61;
        var artwork = banner.IsVisible ? Math.Min(580, width * (stack ? 1 : share)) : 0;
        banner.Measure(new Size(artwork, double.PositiveInfinity));
        var height = banner.DesiredSize.Height;
        if (actions.Length == 0)
        {
            if (arrange)
            {
                banner.Arrange(new Rect(0, 0, artwork, height));
            }
            return new Size(artwork, height);
        }

        var x = stack ? 0 : artwork + gap;
        var y = stack && height > 0 ? height + gap : 0;
        var horizontal = stack && width >= 120 * actions.Length + gap * (actions.Length - 1);
        const double laneGap = 6;
        var cell = horizontal ? (width - laneGap * (actions.Length - 1)) / actions.Length : Math.Max(0, width - x);
        var row = width < 665 ? 46d : width < 740 ? 54d : 56d;
        var isPreviousHovered = false;
        foreach (var action in actions)
        {
            if (action is GalleryShortcut shortcut)
            {
                shortcut.IsDescriptionVisible = width >= 665;
                shortcut.Classes.Set("compact", width < 740);
                shortcut.Classes.Set("inline", horizontal);
                shortcut.Classes.Set("following", action != actions[0]);
                shortcut.Classes.Set("after-hover", isPreviousHovered);
            }
            isPreviousHovered = action is GalleryShortcut { IsPointerOver: true };
            action.Measure(new Size(cell, double.PositiveInfinity));
            row = Math.Max(row, action.DesiredSize.Height);
        }

        const double spacing = 0;
        if (!stack)
        {
            row = Math.Max(row, (height - spacing * (actions.Length - 1)) / actions.Length);
        }
        if (arrange)
        {
            var offset = stack ? 0 : Math.Max(0, (row * actions.Length - height) / 2);
            banner.Arrange(new Rect(0, offset, artwork, height));
            for (var i = 0; i < actions.Length; i++)
            {
                var left = x + (horizontal ? i * (cell + laneGap) : 0);
                var top = y + (horizontal ? 0 : i * (row + spacing));
                actions[i].Arrange(new Rect(left, top, cell, row));
            }
        }
        var count = horizontal ? 1 : actions.Length;
        return new Size(width, Math.Max(height, y + row * count + spacing * (count - 1)));
    }
}

/// <summary>A keyboard-accessible navigation or learning action with a secondary description.</summary>
public sealed class GalleryShortcut : Button, IMotionAwareControl
{
    /// <summary>Identifies the motion preference for pointer feedback.</summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<GalleryShortcut>();

    /// <summary>Whether visual state changes use transitions.</summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsPointerOverProperty && Parent is GalleryOverviewPanel panel)
        {
            panel.NotifyShortcutHoverChanged(this);
        }
    }

    /// <summary>Identifies the optional icon.</summary>
    public static readonly StyledProperty<Control?> IconProperty =
        AvaloniaProperty.Register<GalleryShortcut, Control?>(nameof(Icon));

    /// <summary>Optional icon preceding the title.</summary>
    public Control? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Identifies the secondary action description.</summary>
    public static readonly StyledProperty<string?> DescriptionProperty =
        AvaloniaProperty.Register<GalleryShortcut, string?>(nameof(Description));

    /// <summary>Secondary information that can be omitted by the parent panel.</summary>
    public string? Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    internal static readonly StyledProperty<bool> IsDescriptionVisibleProperty =
        AvaloniaProperty.Register<GalleryShortcut, bool>(nameof(IsDescriptionVisible), true);

    internal bool IsDescriptionVisible
    {
        get => GetValue(IsDescriptionVisibleProperty);
        set => SetValue(IsDescriptionVisibleProperty, value);
    }
}

/// <summary>Selectable, wrapping command line with an action that copies the original string.</summary>
public sealed class GalleryInstallCommand : Avalonia.Controls.Primitives.TemplatedControl
{
    /// <summary>Identifies the optional localized label for the copy action.</summary>
    public static readonly StyledProperty<string?> CopyLabelProperty =
        AvaloniaProperty.Register<GalleryInstallCommand, string?>(nameof(CopyLabel));

    /// <summary>Page-specific wording for the copy action. The default follows the interface locale.</summary>
    public string? CopyLabel
    {
        get => GetValue(CopyLabelProperty);
        set => SetValue(CopyLabelProperty, value);
    }

    /// <summary>Identifies the unformatted command line or project file snippet.</summary>
    public static readonly StyledProperty<string?> TextProperty = GalleryCopyButton.TextProperty.AddOwner<GalleryInstallCommand>();

    /// <summary>Unformatted installation command or project file snippet.</summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }
}
