using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Dimensions of a copy action with a custom label.
/// </summary>
[ControlDesignToken]
public sealed partial class GalleryCopyButtonToken : AbstractControlDesignToken
{
    /// <summary>
    /// Height of the labeled action.
    /// </summary>
    public partial double CopyHeight { get; set; }

    /// <summary>
    /// Horizontal inset for a custom label.
    /// </summary>
    public partial Thickness CopyPadding { get; set; }
}
