using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Spacing between the active showcase and its reading surfaces.
/// </summary>
[ControlDesignToken]
public sealed partial class ShowCaseExplorerToken : AbstractControlDesignToken
{
    /// <summary>
    /// Margin around the inline source panel in focus mode.
    /// </summary>
    public partial Thickness FocusSourceMargin { get; set; }

    /// <summary>Inset around the list of examples in an expanded index.</summary>
    public partial Thickness IndexPadding { get; set; }

    /// <summary>Gap below the index picker in a narrow layout.</summary>
    public partial Thickness IndexPickerMargin { get; set; }

    /// <summary>Thickness of the selection indicator in the index.</summary>
    public partial Thickness IndexIndicatorThickness { get; set; }

    /// <summary>Maximum height of the inline source viewer in focus mode.</summary>
    public partial double FocusSourceMaxHeight { get; set; }

    /// <summary>Maximum height of the permanent example index.</summary>
    public partial double IndexMaxHeight { get; set; }
}
