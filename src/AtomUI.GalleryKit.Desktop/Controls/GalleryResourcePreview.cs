using AtomUI.Controls;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Displays a passive resource with a title and description. Its single activation target
/// reuses the workspace zoom host to show the original content at its natural size.
/// </summary>
public sealed class GalleryResourcePreview : ShowCaseItem, IMotionAwareControl
{
    /// <summary>Identifies the motion preference for pointer feedback.</summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<GalleryResourcePreview>();

    /// <summary>Whether visual state changes use transitions.</summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
}
