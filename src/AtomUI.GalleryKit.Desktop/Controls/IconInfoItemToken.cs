using Avalonia;
using AtomUI.Theme.DesignTokens;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Design values for the name displayed with an icon in the Gallery.
/// </summary>
[ControlDesignToken]
public sealed partial class IconInfoItemToken : AbstractControlDesignToken
{
    /// <summary>
    /// Font size of the icon name shown with the icon in an item of the icon gallery.
    /// </summary>
    public partial double IconNameFontSize { get; set; }

    /// <summary>Space above the icon name.</summary>
    public partial Thickness NameMargin { get; set; }

    /// <summary>Gap around an icon reference tile.</summary>
    public partial Thickness TileMargin { get; set; }

    /// <summary>Edge length of a reference tile, including the icon name.</summary>
    public partial double TileSize { get; set; }

    /// <summary>Edge length of the icon preview.</summary>
    public partial double PreviewSize { get; set; }
}
