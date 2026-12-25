using AtomUI.GalleryKit.Desktop.Configuration;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Shows the Gallery page content with the showcase zoom overlay layered on top of it. The content of a
/// <see cref="ShowCaseItem" /> that raises its zoom request moves into the overlay, and returns to the item
/// when the overlay closes, when the item leaves the visual tree or when this host is detached. A request is
/// ignored while another item is zoomed, or when zoom is disabled in the gallery configuration.
/// </summary>
public sealed class ShowCaseZoomOverlayHost : UserControl
{
    /// <summary>
    /// Identifies the <see cref="PageContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> PageContentProperty =
        AvaloniaProperty.Register<ShowCaseZoomOverlayHost, object?>(nameof(PageContent));

    private readonly ContentPresenter _contentPresenter;
    private readonly ShowCaseZoomOverlay _overlay;
    private ShowCaseItem? _zoomedItem;
    private Control? _zoomedContent;
    private bool _isTransferring;
    private bool _returnPending;
    private InputElement? _previousFocus;
    private GalleryStickyTabsHost? _suppressedStickyHost;

    public ShowCaseZoomOverlayHost()
    {
        AddHandler(ShowCaseItem.ZoomRequestedEvent, HandleZoomRequested);

        _contentPresenter = new ContentPresenter();
        _overlay = new ShowCaseZoomOverlay();
        _overlay.CloseRequested += HandleOverlayCloseRequested;

        Content = new Grid
        {
            Children =
            {
                _contentPresenter,
                _overlay
            }
        };
    }

    /// <summary>
    /// The content shown beneath the zoom overlay. This host handles the zoom requests that a
    /// <see cref="ShowCaseItem" /> inside it raises. <see langword="null" /> shows no content.
    /// </summary>
    public object? PageContent
    {
        get => GetValue(PageContentProperty);
        set => SetValue(PageContentProperty, value);
    }

    /// <summary>
    /// Called when this host is detached. Before the base call it puts the content of a zoomed item back into
    /// the item, so that the item is not left empty.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        RestoreZoomedItem();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Called when a property of this host changes. Passes <see cref="PageContent" /> to the presenter beneath the
    /// overlay and leaves every other change to the base call.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == PageContentProperty)
        {
            _contentPresenter.Content = PageContent;
        }
    }

    private void HandleZoomRequested(object? sender, ShowCaseZoomRequestedEventArgs e)
    {
        var item = e.Item;
        if (_zoomedItem is not null || _isTransferring || !item.IsZoomEnabled || !item.IsEffectivelyVisible ||
            !this.IsVisualAncestorOf(item) || GalleryKitConfigurationProvider.Current?.ShowCaseZoom.IsEnabled == false)
        {
            return;
        }

        _isTransferring = true;
        try
        {
            _overlay.ApplyTemplate();
            if (!_overlay.HasStage)
            {
                return;
            }

            item.MaterializeDeferredContent();
            if (item.Content is not Control content || !this.IsVisualAncestorOf(item))
            {
                return;
            }

            _previousFocus = TopLevel.GetTopLevel(item)?.FocusManager?.GetFocusedElement() as InputElement;
            _zoomedItem = item;
            _zoomedContent = content;
            item.DetachedFromVisualTree += HandleZoomedItemDetached;
            item.AvailabilityChanged += HandleItemVisibilityChanged;
            item.VacatePreview();

            // Keep the page's styles, resources and inherited data context. A plain
            // stage panel claims a logical parent only if the child has none yet.
            ((ISetLogicalParent)content).SetParent(item);
            _overlay.Title = e.Title;
            _overlay.Description = e.Description;
            _overlay.DataContext = item.DataContext;
            _overlay.SourceItem = item;

            if (item.FindAncestorOfType<GalleryStickyTabsHost>() is { IsStickyElevationSuppressed: false } sticky)
            {
                _suppressedStickyHost = sticky;
                sticky.SetCurrentValue(GalleryStickyTabsHost.IsStickyElevationSuppressedProperty, true);
            }

            item.SetZoomed(true);
            if (!_returnPending)
            {
                _overlay.StageContent = content;
                _overlay.IsOpen = true;
                e.Handled = !_returnPending;
            }
        }
        finally
        {
            // Template and binding callbacks can synchronously navigate away or throw.
            // Roll back after the current parent change has finished.
            _isTransferring = false;
            if (_returnPending || !e.Handled)
            {
                RestoreZoomedItem();
            }
        }
    }

    private void HandleItemVisibilityChanged(object? sender, EventArgs e)
    {
        if (_zoomedItem is { IsVisible: false })
        {
            RestoreZoomedItem();
        }
    }

    private void HandleOverlayCloseRequested(object? sender, EventArgs e)
    {
        RestoreZoomedItem(restoreFocus: true);
    }

    private void HandleZoomedItemDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        RestoreZoomedItem();
    }

    private void RestoreZoomedItem(bool restoreFocus = false)
    {
        if (_zoomedItem is not { } item || _zoomedContent is not { } content)
        {
            return;
        }

        if (_isTransferring)
        {
            _returnPending = true;
            return;
        }

        _isTransferring = true;
        _returnPending = false;
        _zoomedItem = null;
        _zoomedContent = null;
        var previousFocus = _previousFocus;
        _previousFocus = null;
        item.DetachedFromVisualTree -= HandleZoomedItemDetached;
        item.AvailabilityChanged -= HandleItemVisibilityChanged;

        try
        {
            ClearOverlay();
            item.SetZoomed(false);
        }
        finally
        {
            try
            {
                ReturnContent(item, content);
            }
            finally
            {
                _isTransferring = false;
            }
        }

        if (restoreFocus && previousFocus?.IsAttachedToVisualTree() == true)
        {
            previousFocus.Focus();
        }
    }

    private void ClearOverlay()
    {
        _overlay.IsOpen = false;
        _overlay.StageContent = null;
        _overlay.SourceItem = null;
        _overlay.Title = null;
        _overlay.Description = null;
        _overlay.DataContext = null;
        _suppressedStickyHost?.SetCurrentValue(GalleryStickyTabsHost.IsStickyElevationSuppressedProperty, false);
        _suppressedStickyHost = null;
    }

    private static void ReturnContent(ShowCaseItem item, Control content)
    {
        if (ReferenceEquals(content.Parent, item))
        {
            ((ISetLogicalParent)content).SetParent(null);
        }

        // A binding may have supplied a new preview while the old one was away.
        if (item.Content is null)
        {
            item.SetCurrentValue(ContentControl.ContentProperty, content);
        }
    }
}
