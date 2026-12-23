using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>Hosts a single gallery dialog above the workspace, independently of the current page inset.</summary>
public class GalleryOverlay : UserControl
{
    private Visual? _owner;
    private TopLevel? _root;
    private OverlayLayer? _layer;
    private InputElement? _previous;

    /// <summary>Shows the dialog in its owner's window and scopes keyboard navigation to the dialog.</summary>
    public void Open(Visual owner, Control initialFocus)
    {
        var root = TopLevel.GetTopLevel(owner);
        var layer = OverlayLayer.GetOverlayLayer(owner);
        if (root is null || layer is null || _owner is not null || layer.Children.OfType<GalleryOverlay>().Any())
        {
            return;
        }
        _root = root;
        _owner = owner;
        _layer = layer;
        _previous = root.FocusManager?.GetFocusedElement() as InputElement;
        KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Cycle);
        root.SizeChanged += HandleSizeChanged;
        owner.DetachedFromVisualTree += HandleOwnerDetached;
        UpdateExtent(root.ClientSize);
        layer.Children.Add(this);
        if (root.Content is Control workspace)
        {
            workspace.Classes.Add("gallery-modal");
        }
        initialFocus.Focus();
    }

    private void HandleSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        UpdateExtent(e.NewSize);
    }

    private void UpdateExtent(Size size)
    {
        Width = size.Width;
        Height = size.Height;
    }

    private void HandleOwnerDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        Close();
    }

    /// <summary>Closes the dialog and returns focus to its originating element when still attached.</summary>
    public void Close()
    {
        if (_owner is null || _root is null)
        {
            return;
        }
        _root.SizeChanged -= HandleSizeChanged;
        _owner.DetachedFromVisualTree -= HandleOwnerDetached;
        if (_root.Content is Control workspace)
        {
            workspace.Classes.Remove("gallery-modal");
        }
        _root = null;
        _owner = null;
        _layer?.Children.Remove(this);
        _layer = null;
        if (_previous?.IsAttachedToVisualTree() == true)
        {
            _previous.Focus();
        }
        _previous = null;
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape && !e.Handled)
        {
            Close();
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }

    /// <summary>Closes the dialog from a dismiss or confirmation button.</summary>
    protected void HandleDismiss(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
