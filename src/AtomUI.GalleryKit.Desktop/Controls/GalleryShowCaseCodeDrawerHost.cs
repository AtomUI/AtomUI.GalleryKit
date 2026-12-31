using AtomUI.Controls.Primitives;
using AtomUI.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Controls.DesignTokens;
using AtomUI.Data;
using AtomUI.GalleryKit.Desktop.SourceCode;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Hosts the Gallery page content and a drawer on its right side that shows the source code of a showcase.
/// The drawer opens when a <see cref="ShowCaseItem.SourceCodeRequestedEvent" /> bubbles up from the page content
/// and source code display is allowed by the configuration; the request is then marked as handled. The drawer
/// closes and releases its content when the host is detached from the visual tree.
/// </summary>
public sealed class GalleryShowCaseCodeDrawerHost : UserControl
{
    /// <summary>
    /// Identifies the <see cref="PageContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> PageContentProperty =
        AvaloniaProperty.Register<GalleryShowCaseCodeDrawerHost, object?>(nameof(PageContent));

    private readonly GalleryKitConfiguration _configuration;
    private readonly ContentPresenter _contentPresenter;
    private readonly Drawer _drawer;
    private GalleryShowCaseSource? _drawerContent;
    private readonly Grid _layout;
    private InputElement? _previousFocus;
    private IDisposable? _drawerPaddingBinding;

    /// <summary>
    /// Creates the host. The drawer it owns opens on the right side of the page content.
    /// </summary>
    /// <param name="configuration">
    /// The Gallery configuration. Its <see cref="GalleryKitConfiguration.SourceCodeDisplay" /> decides whether source
    /// code can be shown and supplies the snippets for the drawer.
    /// </param>
    public GalleryShowCaseCodeDrawerHost(GalleryKitConfiguration configuration)
    {
        _configuration = configuration;
        _contentPresenter = new ContentPresenter();
        _drawer = new Drawer
        {
            Placement = AtomUI.Desktop.Controls.DrawerPlacement.Right,
            DialogSize = new Dimension(736),
            IsCloseButtonVisible = true,
            IsMaskDismissEnabled = true,
            Title = "Source Code"
        };

        AddHandler(ShowCaseItem.SourceCodeRequestedEvent, HandleSourceCodeRequested);
        _drawer.Closed += HandleDrawerClosed;

        _layout = new Grid
        {
            Children =
            {
                _contentPresenter,
                _drawer
            }
        };

        // A plain TopLevel may install its first adorner layer by reparenting the
        // entire page. Give the drawer a stable local layer so that opening source
        // cannot detach an active zoom preview or reset a live editor.
        Content = configuration.SourceCodeDisplay.CanShowSourceCode
            ? new Avalonia.Controls.Primitives.VisualLayerManager { Child = _layout }
            : _layout;
        AddHandler(KeyDownEvent, HandleDrawerKeyDown, RoutingStrategies.Tunnel | RoutingStrategies.Bubble);
    }

    /// <summary>
    /// The page content shown behind the drawer; <see langword="null" /> shows nothing.
    /// </summary>
    public object? PageContent
    {
        get => GetValue(PageContentProperty);
        set => SetValue(PageContentProperty, value);
    }

    /// <summary>
    /// Sets the local layout target for the drawer when this host is attached to a visual tree. The base
    /// method is called first.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _drawer.OpenOn = _layout;
    }

    /// <summary>
    /// Closes the drawer, releases its content and clears the control the drawer is opened on when the host is
    /// detached from a visual tree. The base method is called last.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _previousFocus = null;
        _drawer.IsOpen = false;
        ClearDrawerContent();
        _drawer.OpenOn = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// Shows the new <see cref="PageContent" /> in the content presenter when the property changes. The base method
    /// is called first.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == PageContentProperty)
        {
            _contentPresenter.Content = PageContent;
        }
    }

    private void HandleSourceCodeRequested(object? sender, ShowCaseSourceCodeRequestedEventArgs e)
    {
        if (!_configuration.SourceCodeDisplay.CanShowSourceCode ||
            _configuration.SourceCodeDisplay.SnippetProvider is null)
        {
            return;
        }

        if (!_drawer.IsOpen)
        {
            if (!_layout.IsAttachedToVisualTree() || ScopeAwareAdornerLayer.GetLayer(_layout) is null)
            {
                return;
            }

            _previousFocus = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() as InputElement;
        }

        var title = e.Title;
        if (_configuration.SourceCodeDisplay.SnippetProvider.TryGetSnippetGroup(e.Key, out var group))
        {
            title = string.IsNullOrWhiteSpace(title) ? group.Title : title;
            SetDrawerContent(new GalleryShowCaseSource(group, e.Key));
        }
        else
        {
            SetDrawerContent(new GalleryShowCaseSource(null, e.Key));
        }

        _drawer.Title = string.IsNullOrWhiteSpace(title) ? "Source Code" : title!;
        _drawer.IsOpen = true;
        e.Handled = true;
    }

    private void HandleDrawerKeyDown(object? sender, KeyEventArgs e)
    {
        if (!_drawer.IsOpen || e.Key != Key.Escape)
        {
            return;
        }

        // While the drawer opens, focus may still be on the zoom action below it.
        // Give a nested editor the first chance to close its own transient UI.
        if (e.Route == RoutingStrategies.Tunnel && _drawerContent?.IsKeyboardFocusWithin == true)
        {
            return;
        }
        e.Handled = true;
        _drawer.IsOpen = false;
    }

    private void HandleDrawerClosed(object? sender, EventArgs e)
    {
        ClearDrawerContent();

        var previousFocus = _previousFocus;
        _previousFocus = null;
        if (previousFocus?.IsAttachedToVisualTree() == true)
        {
            previousFocus.Focus();
        }
    }

    private void SetDrawerContent(GalleryShowCaseSource content)
    {
        ClearDrawerContent();
        _drawerContent = content;
        _drawer.Content = content;
        _drawerPaddingBinding = TokenResourceBinder.CreateControlTokenBinding(content, _drawer,
            Drawer.ContentPaddingProperty, GalleryShowCaseSourceTokenKey.DrawerPadding);
    }

    private void ClearDrawerContent()
    {
        _drawerPaddingBinding?.Dispose();
        _drawerPaddingBinding = null;
        _drawerContent?.Dispose();
        _drawerContent = null;
        _drawer.Content = null;
    }
}
