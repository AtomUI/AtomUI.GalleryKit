using AtomUI.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.Icons.AntDesign;
using Avalonia.Automation;
using Avalonia.Controls;

namespace AtomUI.GalleryKit.Desktop.Shell;

internal static class GalleryLinkButtonFactory
{
    internal static HyperLinkButton Create(GalleryLink link)
    {
        var icon = link.Icon switch
        {
            PathIcon supplied => supplied,
            Func<PathIcon> factory => factory(),
            _ => GalleryNavigationView.Icon(AntDesignIconKind.LinkOutlined)
        };
        var button = new HyperLinkButton
        {
            Width = 40,
            Height = 40,
            IconWidth = 22,
            IconHeight = 22,
            Icon = icon,
            NavigateUri = new Uri(link.Uri)
        };
        var label = string.IsNullOrWhiteSpace(link.ToolTip) ? link.Key.Value : link.ToolTip;
        AutomationProperties.SetName(button, label);
        AtomUI.Desktop.Controls.ToolTip.SetTip(button, label);
        return button;
    }
}
