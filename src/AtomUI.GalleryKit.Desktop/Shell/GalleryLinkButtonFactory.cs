using System.Reactive.Disposables;
using AtomUI.Data;
using AtomUI.Desktop.Controls;
using AtomUI.Theme.Resources;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.Icons.AntDesign;
using Avalonia.Automation;
using Avalonia.Data;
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
            Icon = icon,
            NavigateUri = new Uri(link.Uri)
        };
        // The same link can live in the navigation rail or the shell footer.
        // Attach in the actual presentation scope and release on retemplate as well as on window close.
        var bindings = new CompositeDisposable();
        button.AttachedToVisualTree += (_, _) =>
        {
            bindings.Add(TokenResourceBinder.CreateGlobalTokenBinding(button, Control.WidthProperty, SharedTokenKey.ControlHeightLG));
            bindings.Add(TokenResourceBinder.CreateGlobalTokenBinding(button, Control.HeightProperty, SharedTokenKey.ControlHeightLG));
            // The icon-only HyperLinkButton theme also sets both icon dimensions with a trigger.
            bindings.Add(TokenResourceBinder.CreateGlobalTokenBinding(button, HyperLinkButton.IconWidthProperty, SharedTokenKey.ControlHeightLG,
                priority: BindingPriority.StyleTrigger, converter: LinkIconSize));
            bindings.Add(TokenResourceBinder.CreateGlobalTokenBinding(button, HyperLinkButton.IconHeightProperty, SharedTokenKey.ControlHeightLG,
                priority: BindingPriority.StyleTrigger, converter: LinkIconSize));
        };
        button.DetachedFromVisualTree += (_, _) => bindings.Clear();
        var label = string.IsNullOrWhiteSpace(link.ToolTip) ? link.Key.Value : link.ToolTip;
        AutomationProperties.SetName(button, label);
        AtomUI.Desktop.Controls.ToolTip.SetTip(button, label);
        return button;

        static object? LinkIconSize(object? value) => value is double size ? size * 0.55 : value;
    }
}
