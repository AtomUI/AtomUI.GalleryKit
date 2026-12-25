using AtomUI.Controls;
using AtomUI.GalleryKit.Desktop.Configuration;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Metadata;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Shows an entire showcase panel or a single example with a local index. In focus mode
/// the index moves above the example when a right pane would crowd the preview.
/// </summary>
public class ShowCaseExplorer : TemplatedControl
{
    /// <summary>Identifies the <see cref="Examples" /> property.</summary>
    public static readonly StyledProperty<ShowCasePanel?> ExamplesProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, ShowCasePanel?>(nameof(Examples));

    /// <summary>Identifies the <see cref="IsFocusMode" /> property.</summary>
    public static readonly StyledProperty<bool> IsFocusModeProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, bool>(nameof(IsFocusMode));

    /// <summary>Identifies the <see cref="SelectedIndex" /> property.</summary>
    public static readonly StyledProperty<int> SelectedIndexProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, int>(nameof(SelectedIndex), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="SelectedItem" /> property.</summary>
    public static readonly DirectProperty<ShowCaseExplorer, ShowCaseItem?> SelectedItemProperty =
        AvaloniaProperty.RegisterDirect<ShowCaseExplorer, ShowCaseItem?>(nameof(SelectedItem), owner => owner.SelectedItem);

    /// <summary>Identifies the <see cref="MinPreviewWidth" /> property.</summary>
    public static readonly StyledProperty<double> MinPreviewWidthProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, double>(nameof(MinPreviewWidth), DefaultPreviewWidth,
            validate: static value => double.IsFinite(value) && value > 0 && value + MaxIndexWidth > value);

    /// <summary>Identifies the <see cref="FocusFooter" /> property.</summary>
    public static readonly StyledProperty<object?> FocusFooterProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, object?>(nameof(FocusFooter));

    /// <summary>
    /// The named panel containing the original cards. Populate it before the template is applied.
    /// </summary>
    [Content]
    public ShowCasePanel? Examples
    {
        get => GetValue(ExamplesProperty);
        set => SetValue(ExamplesProperty, value);
    }

    /// <summary>
    /// Whether to show only the selected example at full width. The default is false.
    /// </summary>
    public bool IsFocusMode
    {
        get => GetValue(IsFocusModeProperty);
        set => SetValue(IsFocusModeProperty, value);
    }

    /// <summary>
    /// Zero-based declaration index among all showcase items, including hidden items.
    /// A hidden target selects the next visible item, or the preceding one if there is
    /// no successor. An invalid index falls back to the first visible item. Defaults to zero.
    /// </summary>
    public int SelectedIndex
    {
        get => GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    /// <summary>The selected original card, or null when there are no examples.</summary>
    public ShowCaseItem? SelectedItem => _selectedItem;

    /// <summary>
    /// Width reserved for the focus preview, including the panel margin, before allocating
    /// any space to the index. Defaults to 520 DIPs. A smaller host still fits the preview.
    /// </summary>
    public double MinPreviewWidth
    {
        get => GetValue(MinPreviewWidthProperty);
        set => SetValue(MinPreviewWidthProperty, value);
    }

    /// <summary>Optional content below the focused example, such as a source viewer.</summary>
    public object? FocusFooter
    {
        get => GetValue(FocusFooterProperty);
        set => SetValue(FocusFooterProperty, value);
    }

    /// <summary>Identifies the <see cref="ExampleCount"/> property.</summary>
    public static readonly DirectProperty<ShowCaseExplorer, int> ExampleCountProperty =
        AvaloniaProperty.RegisterDirect<ShowCaseExplorer, int>(nameof(ExampleCount), owner => owner.ExampleCount);

    /// <summary>Number of visible examples in declaration order.</summary>
    public int ExampleCount => _exampleCount;

    /// <summary>Identifies the <see cref="IsFocusSourceEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsFocusSourceEnabledProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, bool>(nameof(IsFocusSourceEnabled));

    /// <summary>
    /// Show the selected example's registered source above <see cref="FocusFooter"/> in focus mode.
    /// Off by default. Hidden when there is no matching snippet.
    /// </summary>
    public bool IsFocusSourceEnabled
    {
        get => GetValue(IsFocusSourceEnabledProperty);
        set => SetValue(IsFocusSourceEnabledProperty, value);
    }

    private const double DefaultPreviewWidth = 520;
    private const double MinIndexWidth = 168;
    private const double MaxIndexWidth = 200;

    internal static readonly StyledProperty<ShowCaseIndexEntry[]> EntriesProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, ShowCaseIndexEntry[]>(nameof(Entries), []);

    internal static readonly StyledProperty<int> VisibleSelectedIndexProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, int>(nameof(VisibleSelectedIndex), -1);

    internal int VisibleSelectedIndex
    {
        get => GetValue(VisibleSelectedIndexProperty);
        set => SetValue(VisibleSelectedIndexProperty, value);
    }

    internal static readonly StyledProperty<PaneGrowthRange?> IndexRangeProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, PaneGrowthRange?>(nameof(IndexRange),
            new PaneGrowthRange(DefaultPreviewWidth, DefaultPreviewWidth + MaxIndexWidth));

    internal static readonly StyledProperty<bool> IsIndexVisibleProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, bool>(nameof(IsIndexVisible));

    internal static readonly StyledProperty<bool> IsPickerVisibleProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, bool>(nameof(IsPickerVisible));

    internal ShowCaseIndexEntry[] Entries => GetValue(EntriesProperty);
    internal PaneGrowthRange? IndexRange => GetValue(IndexRangeProperty);
    internal bool IsIndexVisible => GetValue(IsIndexVisibleProperty);
    internal bool IsPickerVisible => GetValue(IsPickerVisibleProperty);

    internal static readonly StyledProperty<GalleryShowCaseCodeDrawerContent?> FocusSourceProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, GalleryShowCaseCodeDrawerContent?>(nameof(FocusSource));

    internal GalleryShowCaseCodeDrawerContent? FocusSource => GetValue(FocusSourceProperty);

    private ShowCaseItem? _selectedItem;
    private ShowCaseItem? _sourceItem;
    private int _exampleCount;
    private bool _isRebuilding;
    private int _declarationCount;
    private double? _browseOffset;
    private bool _hasFocusSelectionChanged;
    private bool _isAttached;

    /// <summary>Creates an explorer that follows interactions with the original cards.</summary>
    public ShowCaseExplorer()
    {
        AddHandler(PointerPressedEvent, HandleCardInput, RoutingStrategies.Tunnel);
        AddHandler(KeyDownEvent, HandleCardInput, RoutingStrategies.Tunnel);
        AddHandler(RequestBringIntoViewEvent, HandleIndexBringIntoView);
    }

    static ShowCaseExplorer()
    {
        AffectsMeasure<ShowCaseExplorer>(MinPreviewWidthProperty, IsFocusModeProperty, ExamplesProperty);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ExamplesProperty)
        {
            CancelPositionRestore();
            var previous = change.GetOldValue<ShowCasePanel?>();
            ObserveItems(previous, false);
            previous?.SetFocusedItem(null);
            if (_isAttached)
            {
                ObserveItems(Examples, true);
            }
            if (IsInitialized)
            {
                RebuildIndex();
            }
        }
        else if (change.Property == IsFocusModeProperty || change.Property == SelectedIndexProperty)
        {
            if (!_isRebuilding)
            {
                if (change.Property == IsFocusModeProperty && _isAttached)
                {
                    TrackReadingPosition();
                }
                UpdateSelection();
            }
        }
        else if (change.Property == VisibleSelectedIndexProperty && !_isRebuilding)
        {
            if (VisibleSelectedIndex >= 0 && VisibleSelectedIndex < Entries.Length)
            {
                SetCurrentValue(SelectedIndexProperty, Entries[VisibleSelectedIndex].DeclarationIndex);
            }
        }
        else if (change.Property == IsFocusSourceEnabledProperty)
        {
            UpdateSource();
        }
        else if (change.Property == MinPreviewWidthProperty)
        {
            SetValue(IndexRangeProperty, new PaneGrowthRange(MinPreviewWidth, MinPreviewWidth + MaxIndexWidth));
        }
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        // AXAML may assign the panel before populating its Children collection.
        RebuildIndex();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        ObserveItems(Examples, true);
        RebuildIndex();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _isAttached = false;
        CancelPositionRestore();
        ObserveItems(Examples, false);
        UpdateSource();
        base.OnDetachedFromVisualTree(e);
    }

    private void TrackReadingPosition()
    {
        LayoutUpdated -= ApplyReadingPosition;
        var viewer = SelectedItem?.FindAncestorOfType<ScrollViewer>();
        if (IsFocusMode)
        {
            _browseOffset ??= viewer?.Offset.Y;
            return;
        }

        // Undo only an actual clamp. A valid offset, including a newer reading
        // position chosen in focus mode, already belongs to the scroll viewer.
        if (_hasFocusSelectionChanged ||
            (viewer is not null && _browseOffset > viewer.ScrollBarMaximum.Y &&
             viewer.Offset.Y >= viewer.ScrollBarMaximum.Y))
        {
            LayoutUpdated += ApplyReadingPosition;
        }
        else
        {
            _browseOffset = null;
        }
    }

    private void ApplyReadingPosition(object? sender, EventArgs e)
    {
        LayoutUpdated -= ApplyReadingPosition;
        var navigate = _hasFocusSelectionChanged;
        var offset = _browseOffset;
        if (!IsFocusMode)
        {
            _hasFocusSelectionChanged = false;
            _browseOffset = null;
        }

        if (SelectedItem?.FindAncestorOfType<ScrollViewer>() is not { } viewer)
        {
            return;
        }

        // Bringing an entire tall card into view can leave its start off screen.
        // Use its newly arranged top and the height of the actual toolbar slot.
        if (navigate && SelectedItem.TranslatePoint(default, viewer) is { } top)
        {
            var inset = (viewer.TemplatedParent as GalleryStickyTabsHost)?.StickyHeight ?? 0;
            offset = viewer.Offset.Y + top.Y - inset;
        }
        if (offset is { } y)
        {
            viewer.SetCurrentValue(ScrollViewer.OffsetProperty, new Vector(viewer.Offset.X, y));
        }
    }

    private void CancelPositionRestore()
    {
        LayoutUpdated -= ApplyReadingPosition;
        _hasFocusSelectionChanged = false;
        _browseOffset = null;
    }

    private void ObserveItems(ShowCasePanel? panel, bool subscribe)
    {
        if (panel is null)
        {
            return;
        }

        foreach (var child in panel.Children)
        {
            if (child is ShowCaseItem item)
            {
                if (subscribe)
                {
                    item.AvailabilityChanged += HandleAvailabilityChanged;
                }
                else
                {
                    item.AvailabilityChanged -= HandleAvailabilityChanged;
                }
            }
        }
    }

    private void HandleAvailabilityChanged(object? sender, EventArgs e) => RebuildIndex();

    private void RebuildIndex()
    {
        var entries = new List<ShowCaseIndexEntry>();
        _declarationCount = 0;
        if (Examples is { } panel)
        {
            foreach (var child in panel.Children)
            {
                if (child is not ShowCaseItem item)
                {
                    continue;
                }
                if (item.IsVisible)
                {
                    entries.Add(new ShowCaseIndexEntry(item, entries.Count + 1, _declarationCount));
                }
                _declarationCount++;
            }
        }

        if (!entries.SequenceEqual(Entries))
        {
            // Replacing ItemsSource can transiently clear both two-way selectors.
            // Only the declaration index is authoritative during that transition.
            _isRebuilding = true;
            try
            {
                SetValue(EntriesProperty, entries.ToArray());
                SetAndRaise(ExampleCountProperty, ref _exampleCount, entries.Count);
            }
            finally
            {
                _isRebuilding = false;
            }
            InvalidateMeasure();
        }
        UpdateSelection();
    }

    private void HandleIndexBringIntoView(object? sender, RequestBringIntoViewEventArgs e)
    {
        // The list has already had a chance to scroll its own selected row. Its
        // automatic selection must not move the outer reader on a mode change.
        if (e.TargetObject?.FindAncestorOfType<AtomUI.Desktop.Controls.ListBox>(includeSelf: true) is
            { Name: "PART_IndexList", IsKeyboardFocusWithin: false } list && ReferenceEquals(list.TemplatedParent, this))
        {
            e.Handled = true;
        }
    }

    private void HandleCardInput(object? sender, RoutedEventArgs e)
    {
        if (IsFocusMode || e is KeyEventArgs { Key: Key.Tab } || e.Source is not Visual source ||
            source.FindAncestorOfType<ShowCaseItem>(includeSelf: true) is not { } item ||
            ReferenceEquals(item, SelectedItem))
        {
            return;
        }

        foreach (var entry in Entries)
        {
            if (ReferenceEquals(entry.Item, item))
            {
                SetCurrentValue(SelectedIndexProperty, entry.DeclarationIndex);
                return;
            }
        }
    }

    private void UpdateSelection()
    {
        var entries = Entries;
        var visibleIndex = -1;
        if (entries.Length > 0)
        {
            var target = SelectedIndex >= 0 && SelectedIndex < _declarationCount ? SelectedIndex : 0;
            visibleIndex = 0;
            while (visibleIndex < entries.Length - 1 && entries[visibleIndex].DeclarationIndex < target)
            {
                visibleIndex++;
            }

            var declarationIndex = entries[visibleIndex].DeclarationIndex;
            if (SelectedIndex != declarationIndex)
            {
                SetCurrentValue(SelectedIndexProperty, declarationIndex);
                return;
            }
        }

        VisibleSelectedIndex = visibleIndex;
        var item = visibleIndex < 0 ? null : entries[visibleIndex].Item;
        if (_isAttached && IsFocusMode && SelectedItem is not null && item is not null &&
            !ReferenceEquals(SelectedItem, item))
        {
            _hasFocusSelectionChanged = true;
            _browseOffset = null;
            LayoutUpdated -= ApplyReadingPosition;
            LayoutUpdated += ApplyReadingPosition;
        }
        SetAndRaise(SelectedItemProperty, ref _selectedItem, item);
        Examples?.SetFocusedItem(IsFocusMode ? item : null);
        UpdateSource();
    }

    private void UpdateSource(bool clear = false)
    {
        // Keep at most the last selected viewer while the footer is hidden. Switching
        // modes with the same card must not rebuild the editor or requery its source.
        var item = !clear && _isAttached && IsFocusSourceEnabled && (IsFocusMode || ReferenceEquals(_sourceItem, SelectedItem))
            ? SelectedItem : null;
        if (ReferenceEquals(item, _sourceItem))
        {
            return;
        }

        if (_sourceItem is not null)
        {
            _sourceItem.PropertyChanged -= HandleSourcePropertyChanged;
            _sourceItem.AttachedToVisualTree -= HandleSourceItemAttached;
        }
        _sourceItem = item;
        if (item is not null)
        {
            item.PropertyChanged += HandleSourcePropertyChanged;
            if (!item.IsAttachedToVisualTree())
            {
                item.AttachedToVisualTree += HandleSourceItemAttached;
            }
        }
        RefreshSource();
    }

    private void HandleSourceItemAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (_sourceItem is not null)
        {
            _sourceItem.AttachedToVisualTree -= HandleSourceItemAttached;
            RefreshSource();
        }
    }

    private void HandleSourcePropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == ShowCaseItem.SourceKeyProperty || e.Property == ShowCaseItem.IsSourceCodeEnabledProperty)
        {
            if (!IsFocusMode)
            {
                UpdateSource(clear: true);
                return;
            }
            RefreshSource();
        }
    }

    private void RefreshSource()
    {
        var previous = FocusSource;
        SetValue(FocusSourceProperty, null);
        previous?.Dispose();

        if (_sourceItem is { IsSourceCodeEnabled: true } item && item.IsAttachedToVisualTree() &&
            GalleryKitConfigurationProvider.Current?.SourceCodeDisplay is { CanShowSourceCode: true, SnippetProvider: { } provider } &&
            item.TryCreateSnippetKey(out var key) &&
            provider.TryGetSnippetGroup(key, out var group) && group is { Snippets.Count: > 0 })
        {
            SetValue(FocusSourceProperty, new GalleryShowCaseCodeDrawerContent(group, key));
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var showIndex = IsFocusMode && Entries.Length > 1;
        // A closed AdaptivePane still reserves its growth interval. Remove the entire
        // slot below the readable threshold so the preview gets every available DIP.
        var side = showIndex && availableSize.Width >= MinPreviewWidth + MinIndexWidth;
        if (IsPickerVisible != (showIndex && !side))
        {
            SetValue(IsPickerVisibleProperty, showIndex && !side);
        }

        if (IsIndexVisible != side)
        {
            SetValue(IsIndexVisibleProperty, side);
        }

        return base.MeasureOverride(availableSize);
    }
}

// Passing controls directly as list items would reparent them out of their showcase panel.
internal sealed record ShowCaseIndexEntry(ShowCaseItem Item, int Number, int DeclarationIndex);
