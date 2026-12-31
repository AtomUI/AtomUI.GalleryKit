using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.GalleryKit.Desktop.Shell;

/// <summary>Presentation of the single navigation tree at the current allocation.</summary>
public enum GalleryNavigationMode
{
    /// <summary>The toolbar opens temporary navigation.</summary>
    Hidden,
    /// <summary>Only the icon rail is visible.</summary>
    Icons,
    /// <summary>One-line labels fit next to the icons.</summary>
    Compact,
    /// <summary>The full wordmark and search field are available.</summary>
    Expanded
}

internal sealed class GalleryAdaptiveWorkspace : Panel
{
    private const double RailStart = 608;
    internal const double RailWidth = 64;
    private readonly AdaptivePane _icons = new() { GrowthRange = new PaneGrowthRange(RailStart, RailStart + RailWidth) };
    private readonly AdaptivePane _labels = new() { GrowthRange = new PaneGrowthRange(811, 943) };
    private readonly AdaptivePane _page = new();
    private readonly AdaptiveLayout _allocation = new();
    private readonly Border _mask = new() { IsVisible = false };
    private readonly Control _navigation;
    private InputElement? _previous;
    private TopLevel? _root;

    internal double NavigationWidth => _page.Bounds.X;
    internal GalleryNavigationMode Mode { get; private set; }
    internal bool IsOverlayOpen => _mask.IsVisible;
    internal bool IsManuallyCollapsed => !_labels.IsVisible;
    internal Control? Toggle { get; set; }
    internal event EventHandler? ModeChanged;

    internal GalleryAdaptiveWorkspace(Control navigation, Control content)
    {
        _navigation = navigation;
        _page.Content = content;
        _allocation.Children.AddRange([_icons, _labels, _page]);
        Children.AddRange([_allocation, _mask, navigation]);
        _mask.PointerPressed += HandleMaskPressed;
        KeyboardNavigation.SetTabNavigation(navigation, KeyboardNavigationMode.Local);
        ClipToBounds = true;
    }

    internal Border Mask => _mask;

    internal void ToggleNavigation()
    {
        if (IsOverlayOpen)
        {
            CloseOverlay();
        }
        else if (IsManuallyCollapsed)
        {
            SetLabelsVisible(true);
            if (Bounds.Width < 843)
            {
                OpenOverlay();
            }
        }
        else if (Mode == GalleryNavigationMode.Expanded)
        {
            SetLabelsVisible(false);
        }
        else
        {
            OpenOverlay();
        }
    }

    private void SetLabelsVisible(bool visible)
    {
        _labels.IsVisible = visible;
        // The allocation can move its page edge without changing its desired size.
        // Arrange its sibling navigation against that same edge in this layout pass.
        InvalidateArrange();
    }

    internal void OpenOverlay()
    {
        if (IsOverlayOpen || Mode == GalleryNavigationMode.Expanded)
        {
            return;
        }

        _previous = _root?.FocusManager?.GetFocusedElement() as InputElement;
        _mask.IsVisible = true;
        _allocation.IsHitTestVisible = false;
        KeyboardNavigation.SetTabNavigation(_navigation, KeyboardNavigationMode.Cycle);
        InvalidateArrange();
        Dispatcher.UIThread.Post(() =>
        {
            if (IsOverlayOpen && _navigation.IsAttachedToVisualTree() && !_navigation.IsKeyboardFocusWithin)
            {
                _navigation.GetVisualDescendants().OfType<Control>()
                           .FirstOrDefault(c => c.Focusable && c.IsEffectivelyEnabled && c.IsEffectivelyVisible)?.Focus();
            }
        }, DispatcherPriority.Loaded);
    }

    internal void CloseOverlay(bool restoreFocus = true)
    {
        if (!IsOverlayOpen)
        {
            return;
        }
        _mask.IsVisible = false;
        _allocation.IsHitTestVisible = true;
        KeyboardNavigation.SetTabNavigation(_navigation, KeyboardNavigationMode.Local);
        InvalidateArrange();
        var target = _previous;
        _previous = null;
        if (restoreFocus)
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (!IsOverlayOpen && this.IsAttachedToVisualTree() &&
                    (target?.IsAttachedToVisualTree() != true || !target.IsEffectivelyVisible || !target.Focus()))
                {
                    Toggle?.Focus();
                }
            }, DispatcherPriority.Loaded);
        }
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        _allocation.Measure(availableSize);
        _mask.Measure(availableSize);
        return _allocation.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        // Read this pass's shared, pixel-rounded edge. The two allocation panes never own separate menus.
        _allocation.Arrange(new Rect(finalSize));
        _mask.Arrange(new Rect(finalSize));
        var overlayWidth = (_navigation as GalleryNavigationView)?.OverlayWidth ?? 196;
        var width = IsOverlayOpen ? Math.Min(finalSize.Width, overlayWidth) : NavigationWidth;
        var next = width switch
        {
            < 44 => GalleryNavigationMode.Hidden,
            < 96 => GalleryNavigationMode.Icons,
            < 168 => GalleryNavigationMode.Compact,
            _ => GalleryNavigationMode.Expanded
        };
        if (Mode != next)
        {
            if (_navigation.IsKeyboardFocusWithin && next < Mode && !IsOverlayOpen)
            {
                Toggle?.Focus();
            }
            Mode = next;
            ModeChanged?.Invoke(this, EventArgs.Empty);
        }
        _navigation.IsVisible = next != GalleryNavigationMode.Hidden;
        if (_navigation.IsVisible)
        {
            var slot = new Size(width, finalSize.Height);
            _navigation.Measure(slot);
            _navigation.Arrange(new Rect(slot));
        }
        return finalSize;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _root = TopLevel.GetTopLevel(this);
        _root?.AddHandler(KeyDownEvent, HandleKeyDown, RoutingStrategies.Bubble);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _root?.RemoveHandler(KeyDownEvent, HandleKeyDown);
        _root = null;
        CloseOverlay(false);
        base.OnDetachedFromVisualTree(e);
    }

    private void HandleMaskPressed(object? sender, PointerPressedEventArgs e)
    {
        CloseOverlay();
        e.Handled = true;
    }

    private void HandleKeyDown(object? sender, KeyEventArgs e)
    {
        if (IsOverlayOpen && e.Key == Key.Escape && !e.Handled)
        {
            e.Handled = true;
            CloseOverlay();
        }
    }
}
