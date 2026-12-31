using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Presentation of an installation command and its copy action.
/// </summary>
[ControlDesignToken]
public sealed partial class GalleryInstallCommandToken : AbstractControlDesignToken
{
    /// <summary>
    /// Minimum height of the command surface.
    /// </summary>
    public partial double CommandHeight { get; set; }

    /// <summary>
    /// Space around the installation command.
    /// </summary>
    public partial Thickness CommandPadding { get; set; }

    /// <summary>
    /// Line height of the command text.
    /// </summary>
    public partial double CommandLineHeight { get; set; }
}
