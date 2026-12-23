using AtomUI.Controls;
using Avalonia;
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
    private const double DefaultPreviewWidth = 520;
    private const double MinIndexWidth = 168;
    private const double MaxIndexWidth = 200;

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
    /// Zero-based position among the panel's showcase items. The default is zero.
    /// Invalid positions fall back to the first item.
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

    internal static readonly StyledProperty<ShowCaseIndexEntry[]> EntriesProperty =
        AvaloniaProperty.Register<ShowCaseExplorer, ShowCaseIndexEntry[]>(nameof(Entries), []);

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

    private ShowCaseItem? _selectedItem;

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
            change.GetOldValue<ShowCasePanel?>()?.SetFocusedItem(null);
            if (IsInitialized)
            {
                RebuildIndex();
            }
        }
        else if (change.Property == IsFocusModeProperty || change.Property == SelectedIndexProperty)
        {
            UpdateSelection();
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

    private void RebuildIndex()
    {
        var entries = Examples?.Children.OfType<ShowCaseItem>()
            .Select((item, index) => new ShowCaseIndexEntry(item, index + 1)).ToArray();
        SetValue(EntriesProperty, entries ?? []);
        UpdateSelection();
    }

    private void UpdateSelection()
    {
        if (Entries.Length > 0 && (SelectedIndex < 0 || SelectedIndex >= Entries.Length))
        {
            SetCurrentValue(SelectedIndexProperty, 0);
            return;
        }

        var item = Entries.Length > 0 ? Entries[SelectedIndex].Item : null;
        SetAndRaise(SelectedItemProperty, ref _selectedItem, item);
        Examples?.SetFocusedItem(IsFocusMode ? item : null);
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
internal sealed record ShowCaseIndexEntry(ShowCaseItem Item, int Number);
