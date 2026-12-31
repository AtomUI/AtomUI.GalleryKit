using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Controls how the Gallery resolves theme overrides shared by earlier versions of the toolkit.
/// </summary>
public sealed class GalleryTheme : AvaloniaObject
{
    /// <summary>
    /// Identifies the inherited option to use each Gallery control's own token scope.
    /// </summary>
    public static readonly AttachedProperty<bool> IsTokenIsolationEnabledProperty =
        AvaloniaProperty.RegisterAttached<GalleryTheme, StyledElement, bool>("IsTokenIsolationEnabled", inherits: true);

    /// <summary>
    /// Gets whether the element uses independent Gallery token scopes.
    /// The default is false to preserve configurations written for GalleryKit 6.4.1.
    /// </summary>
    public static bool GetIsTokenIsolationEnabled(StyledElement element) =>
        element.GetValue(IsTokenIsolationEnabledProperty);

    /// <summary>
    /// Enables independent control overrides for a subtree. For example, the catalog card then
    /// reads its own background instead of the showcase item's background.
    /// </summary>
    public static void SetIsTokenIsolationEnabled(StyledElement element, bool value) =>
        element.SetValue(IsTokenIsolationEnabledProperty, value);

    private GalleryTheme()
    {
    }
}
