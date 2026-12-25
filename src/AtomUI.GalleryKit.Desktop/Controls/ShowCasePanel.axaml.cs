using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Metadata;
using Avalonia.Threading;
using AvaloniaControlList = Avalonia.Controls.Controls;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Placement of cards in a <see cref="ShowCasePanel" />.
/// </summary>
public enum ShowCaseLayoutMode
{
    /// <summary>Keep cards in stable columns, initially filling the shortest column.</summary>
    Masonry,
    /// <summary>Fill each row in declaration order and align cards to the tallest card in the row.</summary>
    Rows
}

/// <summary>
/// Lays out its <see cref="ShowCaseItem" /> children using <see cref="ShowCaseMasonryPanel" />,
/// inside a scroll viewer while <see cref="IsScrollEnabled" /> is <see langword="true" />, and materializes the
/// deferred content of the items when they are mounted or, with <see cref="IsDeferredLoadingEnabled" />, as they
/// scroll into view.
/// </summary>
/// <remarks>
/// The <c>ShowCaseCodeSnippetCatalogGenerator</c> source generator skips a panel that sets neither <c>Name</c>
/// nor <c>x:Name</c> and reports warning ATOMUIGEN101.
/// </remarks>
public class ShowCasePanel : TemplatedControl
{
    /// <summary>Identifies the <see cref="LayoutMode" /> property.</summary>
    public static readonly StyledProperty<ShowCaseLayoutMode> LayoutModeProperty =
        ShowCaseMasonryPanel.LayoutModeProperty.AddOwner<ShowCasePanel>();

    /// <summary>
    /// Identifies the <see cref="MinItemWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MinItemWidthProperty =
        AvaloniaProperty.Register<ShowCasePanel, double>(nameof(MinItemWidth), 320);

    /// <summary>
    /// Identifies the <see cref="MaxColumns" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MaxColumnsProperty =
        AvaloniaProperty.Register<ShowCasePanel, int>(nameof(MaxColumns), 2);

    /// <summary>
    /// Identifies the <see cref="ColumnGap" /> property.
    /// </summary>
    public static readonly StyledProperty<double> ColumnGapProperty =
        AvaloniaProperty.Register<ShowCasePanel, double>(nameof(ColumnGap), 16);

    /// <summary>
    /// Identifies the <see cref="RowGap" /> property.
    /// </summary>
    public static readonly StyledProperty<double> RowGapProperty =
        AvaloniaProperty.Register<ShowCasePanel, double>(nameof(RowGap), 16);

    /// <summary>
    /// Identifies the <see cref="ContentMargin" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> ContentMarginProperty =
        AvaloniaProperty.Register<ShowCasePanel, Thickness>(nameof(ContentMargin));

    /// <summary>
    /// Identifies the <see cref="IsScrollEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsScrollEnabledProperty =
        AvaloniaProperty.Register<ShowCasePanel, bool>(nameof(IsScrollEnabled), true);

    /// <summary>
    /// Identifies the <see cref="IsDeferredLoadingEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDeferredLoadingEnabledProperty =
        AvaloniaProperty.Register<ShowCasePanel, bool>(nameof(IsDeferredLoadingEnabled), false);

    /// <summary>
    /// Identifies the <see cref="InitialDeferredLoadItemCount" /> property.
    /// </summary>
    public static readonly StyledProperty<int> InitialDeferredLoadItemCountProperty =
        AvaloniaProperty.Register<ShowCasePanel, int>(nameof(InitialDeferredLoadItemCount), 4);

    /// <summary>
    /// Identifies the <see cref="DeferredLoadBatchSize" /> property.
    /// </summary>
    public static readonly StyledProperty<int> DeferredLoadBatchSizeProperty =
        AvaloniaProperty.Register<ShowCasePanel, int>(nameof(DeferredLoadBatchSize), 2);

    /// <summary>
    /// Identifies the <see cref="DeferredLoadViewportBuffer" /> property.
    /// </summary>
    public static readonly StyledProperty<double> DeferredLoadViewportBufferProperty =
        AvaloniaProperty.Register<ShowCasePanel, double>(nameof(DeferredLoadViewportBuffer), 600);

    /// <summary>
    /// Identifies the <see cref="IsDeferredContentReleaseEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDeferredContentReleaseEnabledProperty =
        AvaloniaProperty.Register<ShowCasePanel, bool>(nameof(IsDeferredContentReleaseEnabled), false);

    /// <summary>
    /// Identifies the <see cref="DeferredReleaseViewportBuffer" /> property.
    /// </summary>
    public static readonly StyledProperty<double> DeferredReleaseViewportBufferProperty =
        AvaloniaProperty.Register<ShowCasePanel, double>(nameof(DeferredReleaseViewportBuffer), 1600);

    /// <summary>
    /// The items to display. They are the XAML content of the panel, and only items that are
    /// <see cref="ShowCaseItem" /> instances are mounted into the layout; other elements are ignored. Add all items
    /// before the template is applied: the panel does not watch the list for changes.
    /// </summary>
    [Content]
    public AvaloniaControlList Children { get; } = new();

    /// <summary>
    /// Selects stable masonry columns (the default) or aligned rows. Both respect full-width cards.
    /// </summary>
    public ShowCaseLayoutMode LayoutMode
    {
        get => GetValue(LayoutModeProperty);
        set => SetValue(LayoutModeProperty, value);
    }

    /// <summary>
    /// The minimum width of a column of items in DIPs. The layout uses as many columns as fit into the available
    /// width at this width, up to <see cref="MaxColumns" />. The theme takes the value from the
    /// <c>MinItemWidth</c> token of <c>ShowCasePanelToken</c>; without a theme it is 320.
    /// </summary>
    public double MinItemWidth
    {
        get => GetValue(MinItemWidthProperty);
        set => SetValue(MinItemWidthProperty, value);
    }

    /// <summary>
    /// The largest number of columns the layout uses, however wide the available area is; narrower areas get as many
    /// columns of <see cref="MinItemWidth" /> as fit. The theme takes the value from the <c>MaxColumns</c> token of
    /// <c>ShowCasePanelToken</c>; without a theme it is 2.
    /// </summary>
    public int MaxColumns
    {
        get => GetValue(MaxColumnsProperty);
        set => SetValue(MaxColumnsProperty, value);
    }

    /// <summary>
    /// The horizontal space between adjacent columns of items in DIPs. The theme takes the value from the
    /// <c>ColumnGap</c> token of <c>ShowCasePanelToken</c>; without a theme it is 16.
    /// </summary>
    public double ColumnGap
    {
        get => GetValue(ColumnGapProperty);
        set => SetValue(ColumnGapProperty, value);
    }

    /// <summary>
    /// The vertical space in DIPs between an item and the item above it. The theme takes the value from the
    /// <c>RowGap</c> token of <c>ShowCasePanelToken</c>; without a theme it is 16.
    /// </summary>
    public double RowGap
    {
        get => GetValue(RowGapProperty);
        set => SetValue(RowGapProperty, value);
    }

    /// <summary>
    /// The margin around the item layout. It adds no space between items; use <see cref="ColumnGap" /> and
    /// <see cref="RowGap" /> for that. The theme takes the value from the <c>ContentMargin</c> token of
    /// <c>ShowCasePanelToken</c>; without a theme it is 0.
    /// </summary>
    public Thickness ContentMargin
    {
        get => GetValue(ContentMarginProperty);
        set => SetValue(ContentMarginProperty, value);
    }

    /// <summary>
    /// Whether the item layout is wrapped in a vertical scroll viewer. With <see langword="false" /> the layout is
    /// the content of the panel itself and does not scroll, while the panel still measures at the full height of the
    /// layout. The default is <see langword="true" />.
    /// </summary>
    public bool IsScrollEnabled
    {
        get => GetValue(IsScrollEnabledProperty);
        set => SetValue(IsScrollEnabledProperty, value);
    }

    /// <summary>
    /// Whether items with deferred content (<c>IsDeferredContentEnabled</c> is <see langword="true" /> and
    /// <c>DeferredContentTemplate</c> is set on a <see cref="ShowCaseItem" />) stay unmaterialized until they count
    /// among the first <see cref="InitialDeferredLoadItemCount" /> such items or enter the viewport, expanded by
    /// <see cref="DeferredLoadViewportBuffer" />. Deferred loading is in effect only while this property is
    /// <see langword="true" /> and <c>GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled</c> is
    /// <see langword="false" />; otherwise every item is materialized when it is mounted. Changing this property
    /// applies at once: turning it on materializes the initial items and the viewport, and turning it off
    /// materializes all remaining deferred content. The default is <see langword="false" />.
    /// </summary>
    public bool IsDeferredLoadingEnabled
    {
        get => GetValue(IsDeferredLoadingEnabledProperty);
        set => SetValue(IsDeferredLoadingEnabledProperty, value);
    }

    /// <summary>
    /// The number of items with deferred content, counted from the start of <see cref="Children" />, that are
    /// materialized without waiting for the viewport while deferred loading is in effect. A value below 1
    /// materializes none of them. Raising the value materializes more items at once; lowering it leaves materialized
    /// items as they are. The default is 4.
    /// </summary>
    public int InitialDeferredLoadItemCount
    {
        get => GetValue(InitialDeferredLoadItemCountProperty);
        set => SetValue(InitialDeferredLoadItemCountProperty, value);
    }

    /// <summary>
    /// The largest number of items with deferred content that one viewport pass materializes. When more of them
    /// lie inside the viewport, another pass is queued. A value below 1 is treated as 1. The value is used only
    /// while deferred loading is in effect; changing it requests a viewport pass. The default is 2.
    /// </summary>
    public int DeferredLoadBatchSize
    {
        get => GetValue(DeferredLoadBatchSizeProperty);
        set => SetValue(DeferredLoadBatchSizeProperty, value);
    }

    /// <summary>
    /// The distance in DIPs by which the viewport is enlarged on every side when the panel decides which items
    /// with deferred content to materialize, so that items beyond the visible area count as in view. A negative
    /// value is treated as 0. The value is used only while deferred loading is in effect; changing it requests a
    /// viewport pass. The default is 600.
    /// </summary>
    public double DeferredLoadViewportBuffer
    {
        get => GetValue(DeferredLoadViewportBufferProperty);
        set => SetValue(DeferredLoadViewportBufferProperty, value);
    }

    /// <summary>
    /// Whether items release their built deferred content again once they lie farther than
    /// <see cref="DeferredReleaseViewportBuffer" /> from the viewport, so that a long page keeps only the examples
    /// around the reading position alive. A released item shows its placeholder at the height it had and builds new
    /// content from its template when it comes near the viewport again. Items keep their content while the user has
    /// pressed, typed into, focused or zoomed it, while <see cref="ShowCaseItem.IsDeferredContentReleaseEnabled" />
    /// is <see langword="false" />, while one item is focused, and until the viewport first moves after the panel is
    /// attached. Release is in effect only while deferred loading is in effect. Turn it on only when every example
    /// can be rebuilt from its template and data, including what code-behind sets up when the content attaches.
    /// The default is <see langword="false" />.
    /// </summary>
    public bool IsDeferredContentReleaseEnabled
    {
        get => GetValue(IsDeferredContentReleaseEnabledProperty);
        set => SetValue(IsDeferredContentReleaseEnabledProperty, value);
    }

    /// <summary>
    /// The distance in DIPs by which the viewport is enlarged on every side when the panel decides which items
    /// release their deferred content: only items wholly outside the enlarged area are released. A value below
    /// <see cref="DeferredLoadViewportBuffer" /> is treated as that buffer, so an item is never released inside the
    /// area where it would be built again. Changing the value requests a viewport pass. The default is 1600.
    /// </summary>
    public double DeferredReleaseViewportBuffer
    {
        get => GetValue(DeferredReleaseViewportBufferProperty);
        set => SetValue(DeferredReleaseViewportBufferProperty, value);
    }

    internal const string MainPanelPart = "PART_MainPanel";
    private const int BrowserInitialShowCaseItemCount = 4;
    private static readonly TimeSpan s_browserProgressiveMountInterval = TimeSpan.FromMilliseconds(650);

    private ShowCaseMasonryPanel? _layoutPanel;
    private ShowCaseItem? _focusedItem;
    private DispatcherTimer? _progressiveMountTimer;
    private int _nextProgressiveMountIndex;
    private int _mountedPrefixLength;
    private Rect? _lastEffectiveViewport;
    // The first viewport seen after attaching. Nothing is released before the viewport has moved away from it once,
    // so the initial items are not built and dropped again before the user scrolls.
    private Rect? _initialEffectiveViewport;
    private bool _hasEffectiveViewportMoved;
    private bool _deferredViewportMaterializationQueued;
    private bool _isEffectiveViewportSubscribed;
    private bool _isAttachedToVisualTree;

    /// <summary>
    /// Empties the layout panel of the previously applied template, calls the base method and then mounts the items
    /// into <c>PART_MainPanel</c>. A focused explorer mounts only its selection. Otherwise the panel mounts
    /// cards all at once, or on the browser, while deferred loading is not disabled
    /// globally, the first four and then one per timer tick. It then materializes all deferred content, or only
    /// the initial items and the viewport when deferred loading is in effect. An override must call this member,
    /// since it is what mounts the items.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        StopProgressiveMountTimer();
        UpdateEffectiveViewportSubscription(false);
        _layoutPanel?.Children.Clear();

        base.OnApplyTemplate(e);
        if (_layoutPanel is null)
        {
            // Declarations belong to the page even while the visual layout hosts only
            // one card. Keep inherited bindings alive for filtering and index titles.
            LogicalChildren.AddRange(Children.OfType<ShowCaseItem>());
        }
        _layoutPanel = e.NameScope.Get<ShowCaseMasonryPanel>(MainPanelPart);
        UpdateEffectiveViewportSubscription();
        MountItems();
    }

    internal void SetFocusedItem(ShowCaseItem? item)
    {
        if (ReferenceEquals(_focusedItem, item))
        {
            return;
        }

        _focusedItem?.SetFocusPresentation(false);
        _focusedItem = item;
        item?.SetFocusPresentation(true);
        StopProgressiveMountTimer();
        MountItems();
    }

    private void MountItems()
    {
        if (_layoutPanel is null)
        {
            return;
        }

        // Keep Children in declaration order for source lookup, even when the browser
        // has not yet reached the chosen card in its progressive mount pass.
        _layoutPanel.IsSingleColumn = _focusedItem != null;
        if (_focusedItem != null)
        {
            _nextProgressiveMountIndex = Children.Count;
            // Keep the selected visual attached. Detaching a live editor can discard
            // its composition, focus and transient state even if the instance survives.
            var mounted = _layoutPanel.Children;
            var index = mounted.IndexOf(_focusedItem);
            if (index < 0)
            {
                mounted.Clear();
                mounted.Add(_focusedItem);
            }
            else
            {
                mounted.RemoveRange(index + 1, mounted.Count - index - 1);
                mounted.RemoveRange(0, index);
            }
            _focusedItem.MaterializeDeferredContent();
            return;
        }

        if (OperatingSystem.IsBrowser() && !GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled)
        {
            _nextProgressiveMountIndex = MountShowCaseItems(0, BrowserInitialShowCaseItemCount);
            StartProgressiveMountTimer();
        }
        else
        {
            _nextProgressiveMountIndex = MountShowCaseItems(0, Children.Count);
        }

        if (IsDeferredLoadingEffectivelyEnabled)
        {
            MaterializeInitialDeferredContent();
            QueueDeferredViewportMaterialization();
        }
    }

    /// <summary>
    /// Subscribes to the effective viewport while deferred loading is in effect and to the global switch that
    /// disables deferred loading, and materializes all deferred content when that switch is on. The base method
    /// is called first.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttachedToVisualTree = true;
        GalleryShowCaseRuntimeOptions.DeferredLoadingDisabledChanged += HandleDeferredLoadingDisabledChanged;
        UpdateEffectiveViewportSubscription();
        if (GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled)
        {
            MaterializeAllDeferredContent();
        }
    }

    /// <summary>
    /// Unsubscribes from the effective viewport and from the global switch, stops the progressive mount timer and
    /// forgets the last viewport, so that no deferred content is materialized while the panel is detached. The
    /// base method is called last.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _isAttachedToVisualTree = false;
        GalleryShowCaseRuntimeOptions.DeferredLoadingDisabledChanged -= HandleDeferredLoadingDisabledChanged;
        UpdateEffectiveViewportSubscription(false);
        StopProgressiveMountTimer();
        base.OnDetachedFromVisualTree(e);
    }

    /// <summary>
    /// When <see cref="IsDeferredLoadingEnabled" /> changes, it updates the viewport subscription and materializes
    /// all deferred content, or the initial items and the viewport, according to the new effective state. A
    /// change of <see cref="InitialDeferredLoadItemCount" /> materializes up to the new count, and a change of
    /// <see cref="DeferredLoadBatchSize" /> or <see cref="DeferredLoadViewportBuffer" /> requests a viewport pass.
    /// The base method is called first.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsDeferredLoadingEnabledProperty)
        {
            UpdateEffectiveViewportSubscription();
            if (IsDeferredLoadingEffectivelyEnabled)
            {
                MaterializeInitialDeferredContent();
                QueueDeferredViewportMaterialization();
            }
            else
            {
                MaterializeAllDeferredContent();
            }
        }
        else if (change.Property == InitialDeferredLoadItemCountProperty)
        {
            MaterializeInitialDeferredContent();
        }
        else if (change.Property == DeferredLoadBatchSizeProperty ||
                 change.Property == DeferredLoadViewportBufferProperty ||
                 change.Property == DeferredReleaseViewportBufferProperty ||
                 change.Property == IsDeferredContentReleaseEnabledProperty)
        {
            QueueDeferredViewportMaterialization();
        }
    }

    /// <summary>
    /// Restarts the progressive mount timer on the browser when the layout panel exists, items are still unmounted
    /// and no timer is running. The base method is called last and does the measurement.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        if (OperatingSystem.IsBrowser() &&
            _layoutPanel is not null &&
            _progressiveMountTimer is null &&
            _nextProgressiveMountIndex < Children.Count)
        {
            StartProgressiveMountTimer();
        }

        return base.MeasureOverride(availableSize);
    }

    private int MountShowCaseItems(int startIndex, int maxCount)
    {
        if (_layoutPanel is null || maxCount <= 0)
        {
            return startIndex;
        }

        // A focused item may already be mounted beyond the browser's current batch.
        // Insert its predecessors before it and leave the retained item in place.
        var mounted = _layoutPanel.Children;
        var position = startIndex == 0 ? 0 : _mountedPrefixLength;
        var mountedCount = 0;
        var index        = startIndex;
        while (index < Children.Count && mountedCount < maxCount)
        {
            if (Children[index] is ShowCaseItem item)
            {
                if (position == mounted.Count || !ReferenceEquals(mounted[position], item))
                {
                    mounted.Insert(position, item);
                }
                position++;
                if (item.IsVisible && !IsDeferredLoadingEffectivelyEnabled)
                {
                    item.MaterializeDeferredContent();
                }
                mountedCount++;
            }

            index++;
        }

        _mountedPrefixLength = position;
        return index;
    }

    internal void OnItemShown(ShowCaseItem item)
    {
        if (!IsDeferredLoadingEffectivelyEnabled)
        {
            item.MaterializeDeferredContent();
        }
        else
        {
            QueueDeferredViewportMaterialization();
        }
    }

    private void StartProgressiveMountTimer()
    {
        if (_nextProgressiveMountIndex >= Children.Count)
        {
            return;
        }

        _progressiveMountTimer = new DispatcherTimer(
            s_browserProgressiveMountInterval,
            DispatcherPriority.SystemIdle,
            Dispatcher);
        _progressiveMountTimer.Tick += HandleProgressiveMountTimerTick;
        _progressiveMountTimer.Start();
    }

    private void HandleProgressiveMountTimerTick(object? sender, EventArgs e)
    {
        if (!IsEffectivelyVisible)
        {
            StopProgressiveMountTimer();
            return;
        }

        _nextProgressiveMountIndex = MountShowCaseItems(_nextProgressiveMountIndex, 1);
        if (_nextProgressiveMountIndex >= Children.Count)
        {
            StopProgressiveMountTimer();
        }
    }

    private void StopProgressiveMountTimer()
    {
        if (_progressiveMountTimer is null)
        {
            return;
        }

        _progressiveMountTimer.Stop();
        _progressiveMountTimer.Tick -= HandleProgressiveMountTimerTick;
        _progressiveMountTimer = null;
    }

    private void UpdateEffectiveViewportSubscription(bool? shouldSubscribe = null)
    {
        var subscribe = shouldSubscribe ?? (IsDeferredLoadingEffectivelyEnabled && _isAttachedToVisualTree);
        if (_layoutPanel is null || subscribe == _isEffectiveViewportSubscribed)
        {
            return;
        }

        if (subscribe)
        {
            // The layout panel is inside either scroll host. Its viewport and the
            // card bounds share coordinates even when the outer control stays still.
            _layoutPanel.EffectiveViewportChanged += HandleEffectiveViewportChanged;
            _layoutPanel.SizeChanged += HandleLayoutSizeChanged;
        }
        else
        {
            _layoutPanel.EffectiveViewportChanged -= HandleEffectiveViewportChanged;
            _layoutPanel.SizeChanged -= HandleLayoutSizeChanged;
            _lastEffectiveViewport = null;
            _initialEffectiveViewport = null;
            _hasEffectiveViewportMoved = false;
        }

        _isEffectiveViewportSubscribed = subscribe;
    }

    private void HandleLayoutSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        // A shorter materialized preview can draw another card into a stationary viewport.
        QueueDeferredViewportMaterialization();
    }

    private void HandleEffectiveViewportChanged(object? sender, EffectiveViewportChangedEventArgs e)
    {
        _lastEffectiveViewport     =   e.EffectiveViewport;
        _initialEffectiveViewport  ??= e.EffectiveViewport;
        _hasEffectiveViewportMoved |=  e.EffectiveViewport != _initialEffectiveViewport;
        QueueDeferredViewportMaterialization();
    }

    private void MaterializeAllDeferredContent()
    {
        if (_focusedItem != null)
        {
            _focusedItem.MaterializeDeferredContent();
            return;
        }

        foreach (var child in Children)
        {
            if (child is ShowCaseItem { IsVisible: true } item)
            {
                item.MaterializeDeferredContent();
            }
        }
    }

    private void MaterializeInitialDeferredContent()
    {
        if (_focusedItem != null || !IsDeferredLoadingEffectivelyEnabled)
        {
            return;
        }

        var remainingCount = Math.Max(0, InitialDeferredLoadItemCount);
        foreach (var child in Children)
        {
            if (remainingCount <= 0)
            {
                return;
            }

            if (child is ShowCaseItem { IsVisible: true, IsDeferredContentEnabled: true, DeferredContentTemplate: not null } item)
            {
                item.MaterializeDeferredContent();
                remainingCount--;
            }
        }
    }

    private void QueueDeferredViewportMaterialization()
    {
        if (_focusedItem is not null || !IsDeferredLoadingEffectivelyEnabled ||
            _deferredViewportMaterializationQueued ||
            !_isAttachedToVisualTree)
        {
            return;
        }

        _deferredViewportMaterializationQueued = true;
        Dispatcher.UIThread.Post(() =>
        {
            _deferredViewportMaterializationQueued = false;
            MaterializeDeferredContentInViewport();
        }, DispatcherPriority.Loaded);
    }

    private void MaterializeDeferredContentInViewport()
    {
        if (!_isAttachedToVisualTree || _focusedItem is not null || !IsDeferredLoadingEffectivelyEnabled ||
            _layoutPanel is null ||
            _lastEffectiveViewport is not { } viewport)
        {
            return;
        }

        var expandedViewport = ExpandViewport(viewport);
        var remainingCount   = Math.Max(1, DeferredLoadBatchSize);
        var hasMoreInViewport = false;

        foreach (var child in _layoutPanel.Children)
        {
            if (child is not ShowCaseItem { IsVisible: true } item ||
                item.IsDeferredContentMaterialized ||
                !item.IsDeferredContentEnabled ||
                item.DeferredContentTemplate is null ||
                !expandedViewport.Intersects(item.Bounds))
            {
                continue;
            }

            if (remainingCount <= 0)
            {
                hasMoreInViewport = true;
                break;
            }

            item.MaterializeDeferredContent();
            remainingCount--;
        }

        if (ReleaseDeferredContentOutsideViewport(viewport))
        {
            hasMoreInViewport = true;
        }

        if (hasMoreInViewport)
        {
            QueueDeferredViewportMaterialization();
        }
    }

    // Releases at most one batch of built content that lies outside the release area. Returns whether more
    // items wait to be released.
    private bool ReleaseDeferredContentOutsideViewport(Rect viewport)
    {
        if (!IsDeferredContentReleaseEnabled ||
            _focusedItem != null ||
            _layoutPanel is null ||
            !_hasEffectiveViewportMoved)
        {
            return false;
        }

        var releaseViewport = ExpandViewport(viewport, Math.Max(DeferredReleaseViewportBuffer, DeferredLoadViewportBuffer));
        var remainingCount  = Math.Max(1, DeferredLoadBatchSize);
        foreach (var child in _layoutPanel.Children)
        {
            if (child is not ShowCaseItem { CanReleaseDeferredContent: true } item ||
                releaseViewport.Intersects(item.Bounds))
            {
                continue;
            }

            if (remainingCount <= 0)
            {
                return true;
            }

            if (item.ReleaseDeferredContent())
            {
                remainingCount--;
            }
        }

        return false;
    }

    private Rect ExpandViewport(Rect viewport)
    {
        return ExpandViewport(viewport, DeferredLoadViewportBuffer);
    }

    private static Rect ExpandViewport(Rect viewport, double distance)
    {
        var buffer = Math.Max(0, distance);
        return new Rect(
            viewport.X - buffer,
            viewport.Y - buffer,
            viewport.Width + buffer * 2,
            viewport.Height + buffer * 2);
    }

    private bool IsDeferredLoadingEffectivelyEnabled =>
        IsDeferredLoadingEnabled && !GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled;

    private void HandleDeferredLoadingDisabledChanged(object? sender, EventArgs e)
    {
        UpdateEffectiveViewportSubscription();
        if (IsDeferredLoadingEffectivelyEnabled)
        {
            MaterializeInitialDeferredContent();
            QueueDeferredViewportMaterialization();
        }
        else
        {
            StopProgressiveMountTimer();
            _nextProgressiveMountIndex = MountShowCaseItems(_nextProgressiveMountIndex, Children.Count);
            MaterializeAllDeferredContent();
        }
    }

    internal virtual void NotifyAboutToActive()
    {
    }

    internal virtual void NotifyActivated()
    {
    }

    internal virtual void NotifyAboutToDeactivated()
    {
    }

    internal virtual void NotifyDeactivated()
    {
    }
}
