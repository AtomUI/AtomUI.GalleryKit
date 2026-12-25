using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.SourceCode;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>Visual role of a card when browsing a showcase page.</summary>
public enum ShowCaseItemPresentation
{
    /// <summary>Preview above the title and description (default).</summary>
    PreviewFirst,
    /// <summary>Title and description above the preview except in focus mode.</summary>
    DescriptionFirst,
    /// <summary>Full-width preview followed by its title and description.</summary>
    Lead
}

/// <summary>
/// Column span of a <see cref="ShowCaseItem" /> in <see cref="ShowCaseMasonryPanel" />.
/// </summary>
public enum ShowCaseItemSpan
{
    /// <summary>
    /// The item uses one column when its MinColumnWidth fits. This is the default value.
    /// </summary>
    Auto,
    /// <summary>
    /// The item takes the full width of the masonry grid, like <see cref="ShowCaseItem.IsOccupyEntireRow" />.
    /// </summary>
    Full
}

/// <summary>
/// How <see cref="ShowCaseZoomStagePanel" /> lays out the content of a zoomed <see cref="ShowCaseItem" />.
/// </summary>
public enum ShowCaseZoomContentLayout
{
    /// <summary>
    /// The content is measured with the width of the stage and centered at its desired size. This is the
    /// default value.
    /// </summary>
    Natural,
    /// <summary>
    /// The content is measured with the whole slot of the stage and arranged in that slot; its own size and
    /// alignment constraints still apply.
    /// </summary>
    Stretch
}

/// <summary>
/// Card with a preview, title, description and optional source and zoom actions.
/// <see cref="ShowCasePanel"/> chooses the layout and schedules deferred content creation.
/// </summary>
[PseudoClasses(":description-first")]
public class ShowCaseItem : ContentControl
{
    /// <summary>Identifies the <see cref="Presentation"/> property.</summary>
    public static readonly StyledProperty<ShowCaseItemPresentation> PresentationProperty =
        AvaloniaProperty.Register<ShowCaseItem, ShowCaseItemPresentation>(nameof(Presentation));

    /// <summary>Identifies the <see cref="IsSourceCodeEnabled"/> property.</summary>
    public static readonly StyledProperty<bool> IsSourceCodeEnabledProperty =
        AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsSourceCodeEnabled), true);

    /// <summary>Card order and role in browse mode. Focus mode always shows the preview first.</summary>
    public ShowCaseItemPresentation Presentation
    {
        get => GetValue(PresentationProperty);
        set => SetValue(PresentationProperty, value);
    }

    /// <summary>Allows source actions when configured by the application. Defaults to true.</summary>
    public bool IsSourceCodeEnabled
    {
        get => GetValue(IsSourceCodeEnabledProperty);
        set => SetValue(IsSourceCodeEnabledProperty, value);
    }

    private const string ShowSourceButtonPart = "PART_ShowSourceButton";
    private const string ZoomButtonPart        = "PART_ZoomButton";

    /// <summary>
    /// Identifies the <see cref="SourceCodeRequested" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<ShowCaseSourceCodeRequestedEventArgs> SourceCodeRequestedEvent =
        RoutedEvent.Register<ShowCaseItem, ShowCaseSourceCodeRequestedEventArgs>(
            nameof(SourceCodeRequested),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Identifies the <see cref="ZoomRequested" /> routed event.
    /// </summary>
    public static readonly RoutedEvent<ShowCaseZoomRequestedEventArgs> ZoomRequestedEvent =
        RoutedEvent.Register<ShowCaseItem, ShowCaseZoomRequestedEventArgs>(
            nameof(ZoomRequested),
            RoutingStrategies.Bubble);

    /// <summary>
    /// Identifies the <see cref="Title" /> property.
    /// </summary>
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<ShowCaseItem, string>(nameof(Title));

    /// <summary>
    /// Identifies the <see cref="IsZoomEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsZoomEnabledProperty =
        AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsZoomEnabled), true);

    /// <summary>
    /// Identifies the <see cref="ZoomContentLayout" /> property.
    /// </summary>
    public static readonly StyledProperty<ShowCaseZoomContentLayout> ZoomContentLayoutProperty =
        AvaloniaProperty.Register<ShowCaseItem, ShowCaseZoomContentLayout>(nameof(ZoomContentLayout));

    /// <summary>
    /// Identifies the <see cref="Description" /> property.
    /// </summary>
    public static readonly StyledProperty<string> DescriptionProperty =
        AvaloniaProperty.Register<ShowCaseItem, string>(nameof(Description));

    /// <summary>
    /// Identifies the <see cref="IsOccupyEntireRow" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsOccupyEntireRowProperty =
        AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsOccupyEntireRow));

    /// <summary>
    /// Identifies the <see cref="Span" /> property.
    /// </summary>
    public static readonly StyledProperty<ShowCaseItemSpan> SpanProperty =
        AvaloniaProperty.Register<ShowCaseItem, ShowCaseItemSpan>(nameof(Span));

    /// <summary>
    /// Identifies the <see cref="MinColumnWidth" /> property.
    /// </summary>
    public static readonly StyledProperty<double> MinColumnWidthProperty =
        AvaloniaProperty.Register<ShowCaseItem, double>(nameof(MinColumnWidth),
            validate: static value => double.IsFinite(value) && value >= 0);

    internal static readonly StyledProperty<bool> IsFakeProperty =
        AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsFake), false);

    /// <summary>
    /// Identifies the <see cref="IsDeferredContentEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDeferredContentEnabledProperty =
        AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsDeferredContentEnabled), false);

    /// <summary>
    /// Identifies the <see cref="DeferredContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> DeferredContentTemplateProperty =
        AvaloniaProperty.Register<ShowCaseItem, IDataTemplate?>(nameof(DeferredContentTemplate));

    /// <summary>
    /// Identifies the <see cref="DeferredContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> DeferredContentProperty =
        AvaloniaProperty.Register<ShowCaseItem, object?>(nameof(DeferredContent));

    /// <summary>
    /// Identifies the <see cref="DeferredPlaceholderHeight" /> property.
    /// </summary>
    public static readonly StyledProperty<double> DeferredPlaceholderHeightProperty =
        AvaloniaProperty.Register<ShowCaseItem, double>(nameof(DeferredPlaceholderHeight), 160);

    /// <summary>
    /// Identifies the <see cref="IsDeferredContentReleaseEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDeferredContentReleaseEnabledProperty =
        AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsDeferredContentReleaseEnabled), true);

    /// <summary>
    /// Identifies the <see cref="BadgeText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> BadgeTextProperty =
        AvaloniaProperty.Register<ShowCaseItem, string?>(nameof(BadgeText));

    /// <summary>
    /// Identifies the <see cref="BadgeColor" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> BadgeColorProperty =
        AvaloniaProperty.Register<ShowCaseItem, string?>(nameof(BadgeColor));

    /// <summary>
    /// Identifies the <see cref="SourceKey" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> SourceKeyProperty =
        AvaloniaProperty.Register<ShowCaseItem, string?>(nameof(SourceKey));

    /// <summary>
    /// Identifies the <see cref="IsDeferredContentMaterialized" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDeferredContentMaterializedProperty =
        AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsDeferredContentMaterialized), false);

    internal static readonly StyledProperty<bool> IsCodeActionVisibleProperty =
        AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsCodeActionVisible), false);

    internal static readonly StyledProperty<bool> IsZoomActionVisibleProperty =
        AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsZoomActionVisible), false);

    internal static readonly StyledProperty<bool> IsDeferredPlaceholderVisibleProperty =
        AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsDeferredPlaceholderVisible), false);

    internal static readonly StyledProperty<bool> IsBadgeVisibleProperty =
        AvaloniaProperty.Register<ShowCaseItem, bool>(nameof(IsBadgeVisible), false);

    internal static readonly StyledProperty<double> ReservedPreviewHeightProperty =
        AvaloniaProperty.Register<ShowCaseItem, double>(nameof(ReservedPreviewHeight), double.NaN);

    // Content (or the zoom stage) owns the preview. An identity check must not keep
    // the old control tree alive after the application supplies a replacement.
    private WeakReference<Control>? _materializedContent;
    private double? _reservedCardHeight;
    // Set when the user acts inside the built content. Its state (selection, input, expansion) lives in the
    // content and cannot be rebuilt from the template, so the content is kept until the page goes away.
    private bool _hasContentInteraction;
    private bool _isZoomed;
    private bool _isFocusPresentation;

    internal event EventHandler? AvailabilityChanged;

    /// <summary>Identifies the read-only <see cref="IsZoomed"/> property.</summary>
    public static readonly DirectProperty<ShowCaseItem, bool> IsZoomedProperty =
        AvaloniaProperty.RegisterDirect<ShowCaseItem, bool>(nameof(IsZoomed), item => item.IsZoomed);

    /// <summary>
    /// True while the zoom host owns the preview. Set before the preview enters the stage
    /// and reset before it returns to the card. A rejected request never changes this value.
    /// </summary>
    public bool IsZoomed => _isZoomed;

    internal void SetZoomed(bool value)
    {
        // Input on the stage no longer routes through the original card.
        _hasContentInteraction |= value;
        SetAndRaise(IsZoomedProperty, ref _isZoomed, value);
    }

    internal void SetFocusPresentation(bool value)
    {
        _isFocusPresentation = value;
        UpdatePresentation();
    }

    private void UpdatePresentation()
    {
        PseudoClasses.Set(":description-first", !_isFocusPresentation && Presentation == ShowCaseItemPresentation.DescriptionFirst);
    }

    /// <summary>
    /// Raised when the show-source button is clicked and the source snippet of the item can be identified. That
    /// needs a named <see cref="ShowCasePanel" /> with the item as a direct child and a showcase view above it.
    /// The arguments carry the snippet key and the <see cref="Title" />. The event bubbles up from the item;
    /// the click is marked handled afterwards.
    /// </summary>
    public event EventHandler<ShowCaseSourceCodeRequestedEventArgs> SourceCodeRequested
    {
        add => AddHandler(SourceCodeRequestedEvent, value);
        remove => RemoveHandler(SourceCodeRequestedEvent, value);
    }

    /// <summary>
    /// Raised when the zoom button is clicked while <see cref="IsZoomEnabled" /> is <see langword="true" /> and
    /// zoom is enabled in the Gallery configuration. The deferred content is built first. The arguments carry
    /// this item, its <see cref="Title" /> and its <see cref="Description" />. The event bubbles up from the
    /// item; the click is marked handled afterwards.
    /// </summary>
    public event EventHandler<ShowCaseZoomRequestedEventArgs> ZoomRequested
    {
        add => AddHandler(ZoomRequestedEvent, value);
        remove => RemoveHandler(ZoomRequestedEvent, value);
    }

    public ShowCaseItem()
    {
        AddHandler(Button.ClickEvent, HandleButtonClick);
        // Tunnel with handled events too: a control in the example may handle the press or key itself.
        AddHandler(PointerPressedEvent, HandleContentInput, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(KeyDownEvent, HandleContentInput, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(TextInputEvent, HandleContentInput, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(GotFocusEvent, HandleContentInput, RoutingStrategies.Bubble, handledEventsToo: true);
        UpdateCodeActionVisibility();
        UpdateZoomActionVisibility();
    }

    /// <summary>
    /// The title shown at the left of the button row, below the content. It is also carried by
    /// <see cref="SourceCodeRequested" /> and <see cref="ZoomRequested" />. The default is
    /// <see langword="null" />.
    /// </summary>
    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// The description shown as wrapped text below the button row. It is also carried by
    /// <see cref="ZoomRequested" />. The default is <see langword="null" />.
    /// </summary>
    public string Description
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> makes <see cref="ShowCaseMasonryPanel" /> give the item the full width of the
    /// grid instead of one column. This has the same effect as <see cref="Span" /> set to
    /// <see cref="ShowCaseItemSpan.Full" />. The default is <see langword="false" />.
    /// </summary>
    public bool IsOccupyEntireRow
    {
        get => GetValue(IsOccupyEntireRowProperty);
        set => SetValue(IsOccupyEntireRowProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> shows the zoom button and lets a click on it raise <see cref="ZoomRequested" />.
    /// The button is hidden when zoom is disabled in the Gallery configuration as well. The default is
    /// <see langword="true" />.
    /// </summary>
    public bool IsZoomEnabled
    {
        get => GetValue(IsZoomEnabledProperty);
        set => SetValue(IsZoomEnabledProperty, value);
    }

    /// <summary>
    /// How the zoom stage lays out the content of the item while it is zoomed; see
    /// <see cref="ShowCaseZoomContentLayout" />. The zoom overlay forwards the value to
    /// <see cref="ShowCaseZoomStagePanel" />. The default is <see cref="ShowCaseZoomContentLayout.Natural" />.
    /// </summary>
    public ShowCaseZoomContentLayout ZoomContentLayout
    {
        get => GetValue(ZoomContentLayoutProperty);
        set => SetValue(ZoomContentLayoutProperty, value);
    }

    /// <summary>
    /// Column span of the item in <see cref="ShowCaseMasonryPanel" />. The default is
    /// <see cref="ShowCaseItemSpan.Auto" />, subject to <see cref="MinColumnWidth" />; <see cref="ShowCaseItemSpan.Full" /> gives the item
    /// the full width of the grid, like <see cref="IsOccupyEntireRow" />.
    /// </summary>
    public ShowCaseItemSpan Span
    {
        get => GetValue(SpanProperty);
        set => SetValue(SpanProperty, value);
    }

    /// <summary>
    /// Smallest column slot in DIPs that can display this whole card, including its insets.
    /// Below this width the card spans the row. Zero follows the panel's column sizing.
    /// Unlike MinWidth, this hint never makes a narrow viewport overflow.
    /// </summary>
    public double MinColumnWidth
    {
        get => GetValue(MinColumnWidthProperty);
        set => SetValue(MinColumnWidthProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> renders the item without card chrome: the card loses its background, border and
    /// shadow, and the title and the zoom button are hidden. The content, the show-source button and the
    /// description are kept. The default is <see langword="false" />.
    /// </summary>
    public bool IsFake
    {
        get => GetValue(IsFakeProperty);
        set => SetValue(IsFakeProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> keeps the content of the item unbuilt until <see cref="ShowCasePanel" /> brings
    /// the item near the viewport, a zoom is requested or <see cref="MaterializeDeferredContent" /> is called.
    /// This needs <see cref="DeferredContentTemplate" />; until then a skeleton placeholder of
    /// <see cref="DeferredPlaceholderHeight" /> is shown instead of the content. Deferred loading is skipped
    /// when <c>GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled</c> is <see langword="true" />. The
    /// default is <see langword="false" />.
    /// </summary>
    public bool IsDeferredContentEnabled
    {
        get => GetValue(IsDeferredContentEnabledProperty);
        set => SetValue(IsDeferredContentEnabledProperty, value);
    }

    /// <summary>
    /// The template that builds the deferred content. It takes effect only while
    /// <see cref="IsDeferredContentEnabled" /> is <see langword="true" />. The default is
    /// <see langword="null" />: nothing is built and no placeholder is shown.
    /// </summary>
    public IDataTemplate? DeferredContentTemplate
    {
        get => GetValue(DeferredContentTemplateProperty);
        set => SetValue(DeferredContentTemplateProperty, value);
    }

    /// <summary>
    /// The data given to <see cref="DeferredContentTemplate" /> when the deferred content is built. When it is
    /// <see langword="null" />, the <c>DataContext</c> of the item is used instead and the built content follows
    /// later changes of that <c>DataContext</c>. The default is <see langword="null" />.
    /// </summary>
    public object? DeferredContent
    {
        get => GetValue(DeferredContentProperty);
        set => SetValue(DeferredContentProperty, value);
    }

    /// <summary>
    /// The minimum height, in device-independent units, of the skeleton placeholder shown while the deferred
    /// content is not built yet. The theme sets it from the <c>DeferredPlaceholderHeight</c> token of the item;
    /// the registration default is 160.
    /// </summary>
    public double DeferredPlaceholderHeight
    {
        get => GetValue(DeferredPlaceholderHeightProperty);
        set => SetValue(DeferredPlaceholderHeightProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> lets a <see cref="ShowCasePanel" /> whose
    /// <see cref="ShowCasePanel.IsDeferredContentReleaseEnabled" /> is <see langword="true" /> release the built
    /// deferred content again when the item moves far from the viewport.
    /// The content is rebuilt from <see cref="DeferredContentTemplate" /> when the item comes near the viewport
    /// again. Set it to <see langword="false" /> for an example whose state cannot be rebuilt from its template and
    /// its data, such as one that code-behind configures only once. Content the user has pressed, typed into,
    /// focused or zoomed is kept in any case. The default is <see langword="true" />.
    /// </summary>
    public bool IsDeferredContentReleaseEnabled
    {
        get => GetValue(IsDeferredContentReleaseEnabledProperty);
        set => SetValue(IsDeferredContentReleaseEnabledProperty, value);
    }

    /// <summary>
    /// The text of the ribbon badge on the card, typically a version such as <c>v6.0.8</c>.
    /// <see langword="null" />, empty or white space hides the badge. The default is <see langword="null" />.
    /// </summary>
    public string? BadgeText
    {
        get => GetValue(BadgeTextProperty);
        set => SetValue(BadgeTextProperty, value);
    }

    /// <summary>
    /// The color of the ribbon badge, forwarded to the badge as its ribbon color. The default is
    /// <see langword="null" />, which leaves the color to the ribbon badge itself.
    /// </summary>
    public string? BadgeColor
    {
        get => GetValue(BadgeColorProperty);
        set => SetValue(BadgeColorProperty, value);
    }

    /// <summary>
    /// Selects the source snippet group to show for this item when it has several. The key matches a group
    /// that declares the same key; <see langword="null" /> (the default) or an empty value matches a group
    /// that declares none.
    /// </summary>
    public string? SourceKey
    {
        get => GetValue(SourceKeyProperty);
        set => SetValue(SourceKeyProperty, value);
    }

    /// <summary>
    /// <see langword="true" /> while the deferred content is built and assigned to
    /// <see cref="ContentControl.Content" />; <see langword="false" /> while the content is still deferred, after
    /// <see cref="ShowCasePanel" /> has released it again, or when deferred content is not enabled.
    /// <see cref="MaterializeDeferredContent" /> sets it; the setter is private.
    /// </summary>
    public bool IsDeferredContentMaterialized
    {
        get => GetValue(IsDeferredContentMaterializedProperty);
        private set => SetValue(IsDeferredContentMaterializedProperty, value);
    }

    internal bool IsCodeActionVisible
    {
        get => GetValue(IsCodeActionVisibleProperty);
        set => SetValue(IsCodeActionVisibleProperty, value);
    }

    internal bool IsZoomActionVisible
    {
        get => GetValue(IsZoomActionVisibleProperty);
        set => SetValue(IsZoomActionVisibleProperty, value);
    }

    internal bool IsDeferredPlaceholderVisible
    {
        get => GetValue(IsDeferredPlaceholderVisibleProperty);
        set => SetValue(IsDeferredPlaceholderVisibleProperty, value);
    }

    internal bool IsBadgeVisible
    {
        get => GetValue(IsBadgeVisibleProperty);
        set => SetValue(IsBadgeVisibleProperty, value);
    }

    internal double ReservedPreviewHeight => GetValue(ReservedPreviewHeightProperty);

    /// <summary>
    /// Builds the deferred content from <see cref="DeferredContentTemplate" /> and assigns it to
    /// <see cref="ContentControl.Content" /> with <c>SetCurrentValue</c>. The template gets
    /// <see cref="DeferredContent" /> as data, or the <c>DataContext</c> of the item when that is
    /// <see langword="null" />; when the data is not <see langword="null" />, a built <c>StyledElement</c>
    /// gets it as its <c>DataContext</c>. <see cref="IsDeferredContentMaterialized" /> becomes
    /// <see langword="true" />. Nothing happens when the item is already materialized, when
    /// <see cref="IsDeferredContentEnabled" /> is <see langword="false" /> or when
    /// <see cref="DeferredContentTemplate" /> is <see langword="null" />.
    /// </summary>
    public void MaterializeDeferredContent()
    {
        if (IsDeferredContentMaterialized ||
            !IsDeferredContentEnabled ||
            DeferredContentTemplate is null)
        {
            return;
        }

        var data    = DeferredContent ?? DataContext;
        var content = DeferredContentTemplate.Build(data);
        if (data is not null && content is StyledElement styledElement)
        {
            styledElement.DataContext = data;
        }

        _materializedContent = content is null ? null : new WeakReference<Control>(content);
        ClearPreviewReservation();
        SetCurrentValue(ContentProperty, content);
        IsDeferredContentMaterialized = true;
    }

    /// <summary>
    /// Whether the built deferred content can be released: the item and its panel allow it, the content is the
    /// instance the template built and is in place, and the user has not acted inside it and does not hold the
    /// keyboard focus in it.
    /// </summary>
    internal bool CanReleaseDeferredContent =>
        IsDeferredContentMaterialized &&
        IsDeferredContentEnabled &&
        IsDeferredContentReleaseEnabled &&
        DeferredContentTemplate is not null &&
        !_hasContentInteraction &&
        IsTemplateContent &&
        !IsKeyboardFocusWithin;

    /// <summary>
    /// Removes the built deferred content so that it can be collected and shows the placeholder again at the
    /// current height of the card. <see cref="MaterializeDeferredContent" /> builds a new instance later. Returns
    /// <see langword="false" /> and keeps the content when <see cref="CanReleaseDeferredContent" /> is
    /// <see langword="false" />.
    /// </summary>
    internal bool ReleaseDeferredContent()
    {
        if (!CanReleaseDeferredContent)
        {
            return false;
        }

        _materializedContent = null;
        VacatePreview();
        IsDeferredContentMaterialized = false;
        return true;
    }

    private bool IsTemplateContent =>
        _materializedContent is not null && _materializedContent.TryGetTarget(out var preview) &&
        ReferenceEquals(preview, Content);

    // Both zoom and deferred release remove Content. Reserve the actual slot before
    // that change can shrink the scroll extent or substitute a taller skeleton.
    internal void VacatePreview()
    {
        if (Bounds.Height > 0)
        {
            if (Presenter is { IsArrangeValid: true } presenter)
            {
                SetValue(ReservedPreviewHeightProperty, presenter.Bounds.Height);
            }
            _reservedCardHeight = Bounds.Height;
        }
        SetCurrentValue(ContentProperty, null);
    }

    private void ClearPreviewReservation()
    {
        if (_reservedCardHeight is not null)
        {
            _reservedCardHeight = null;
            ClearValue(ReservedPreviewHeightProperty);
            InvalidateMeasure();
        }
    }

    /// <summary>Preserves the previous card height while the preview slot is vacant.</summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        return _reservedCardHeight is { } height
            ? size.WithHeight(Math.Min(height, availableSize.Height))
            : size;
    }

    /// <summary>
    /// Called when the <c>DataContext</c> of the item changes. The base member is called first, then the new
    /// value is forwarded to the materialized deferred content when that content was built without
    /// <see cref="DeferredContent" /> and is a <c>StyledElement</c>. Overrides must call the base member.
    /// </summary>
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (IsTemplateContent &&
            DeferredContent is null &&
            Content is StyledElement styledElement)
        {
            styledElement.DataContext = DataContext;
        }
    }

    /// <summary>
    /// Called when the item is attached to a visual tree. The base member is called first, then the visibility
    /// of the zoom and show-source buttons is updated from the current Gallery configuration. Overrides must
    /// call the base member.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateCodeActionVisibility();
        UpdateZoomActionVisibility();
    }

    /// <summary>
    /// Called when a property of the item changes. The base member is called first. A change of
    /// <see cref="IsDeferredContentEnabled" />, <see cref="DeferredContentTemplate" /> or
    /// <see cref="IsDeferredContentMaterialized" /> then builds the deferred content at once when
    /// <c>GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled</c> is <see langword="true" /> and updates
    /// the placeholder visibility; a change of <see cref="BadgeText" /> updates the badge visibility; a change
    /// of <see cref="IsZoomEnabled" /> updates the zoom button visibility. Overrides must call the base member.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty && Content is not null)
        {
            ClearPreviewReservation();
        }
        if (change.Property == IsDeferredContentEnabledProperty ||
            change.Property == DeferredContentTemplateProperty ||
            change.Property == IsDeferredContentMaterializedProperty)
        {
            MaterializeDeferredContentIfDiagnosticsDisabled();
            UpdateDeferredPlaceholderVisibility();
        }

        if (change.Property == BadgeTextProperty)
        {
            UpdateBadgeVisibility();
        }

        if (change.Property == IsVisibleProperty)
        {
            AvailabilityChanged?.Invoke(this, EventArgs.Empty);
            if (IsVisible)
            {
                this.FindAncestorOfType<ShowCasePanel>()?.OnItemShown(this);
            }
        }
        else if (change.Property == PresentationProperty)
        {
            UpdatePresentation();
        }
        else if (change.Property == IsSourceCodeEnabledProperty)
        {
            UpdateCodeActionVisibility();
        }
        else if (change.Property == IsZoomEnabledProperty)
        {
            UpdateZoomActionVisibility();
        }
    }

    private void MaterializeDeferredContentIfDiagnosticsDisabled()
    {
        if (GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled)
        {
            MaterializeDeferredContent();
        }
    }

    private void UpdateDeferredPlaceholderVisibility()
    {
        IsDeferredPlaceholderVisible =
            IsDeferredContentEnabled &&
            !GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled &&
            DeferredContentTemplate is not null &&
            !IsDeferredContentMaterialized;
    }

    private void UpdateBadgeVisibility()
    {
        IsBadgeVisible = !string.IsNullOrWhiteSpace(BadgeText);
    }

    private void UpdateCodeActionVisibility()
    {
        IsCodeActionVisible = IsSourceCodeEnabled &&
                              GalleryKitConfigurationProvider.Current?.SourceCodeDisplay.CanShowSourceCode == true &&
                              !string.IsNullOrWhiteSpace(this.FindAncestorOfType<ShowCasePanel>()?.Name) &&
                              ResolveViewTypeName() is not null;
    }

    private void UpdateZoomActionVisibility()
    {
        IsZoomActionVisible = IsZoomEnabled &&
                              (GalleryKitConfigurationProvider.Current?.ShowCaseZoom.IsEnabled ?? true);
    }

    private void HandleButtonClick(object? sender, RoutedEventArgs e)
    {
        if (e.Source is not Button button)
        {
            return;
        }

        if (button.Name == ZoomButtonPart)
        {
            HandleZoomButtonClick(button, e);
            return;
        }

        if (button.Name == ShowSourceButtonPart)
        {
            e.Handled = RequestSource();
        }
    }

    private void HandleContentInput(object? sender, RoutedEventArgs e)
    {
        if (!_hasContentInteraction &&
            IsTemplateContent && Content is Visual content &&
            e.Source is Visual source &&
            (ReferenceEquals(source, content) || content.IsVisualAncestorOf(source)))
        {
            _hasContentInteraction = true;
        }
    }

    private void HandleZoomButtonClick(Button button, RoutedEventArgs e)
    {
        if (!IsZoomEnabled ||
            (GalleryKitConfigurationProvider.Current?.ShowCaseZoom.IsEnabled ?? true) != true)
        {
            return;
        }

        MaterializeDeferredContent();
        // Input in the zoom stage does not route through the card, so a zoomed example counts as used.
        _hasContentInteraction = true;
        RaiseEvent(new ShowCaseZoomRequestedEventArgs(
            ZoomRequestedEvent, this, Title, Description));
        e.Handled = true;
    }

    internal bool RequestSource()
    {
        if (!IsSourceCodeEnabled || !TryCreateSnippetKey(out var key))
        {
            return false;
        }

        RaiseEvent(new ShowCaseSourceCodeRequestedEventArgs(SourceCodeRequestedEvent, key, Title));
        return true;
    }

    internal bool TryCreateSnippetKey(out ShowCaseCodeSnippetKey key)
    {
        key = default;
        var panel = this.FindAncestorOfType<ShowCasePanel>();
        if (panel is null || string.IsNullOrWhiteSpace(panel.Name))
        {
            return false;
        }

        // The generator numbers declarations, including cards filtered out of the index.
        var itemIndex = 0;
        var position = 0;
        while (position < panel.Children.Count && !ReferenceEquals(panel.Children[position], this))
        {
            if (panel.Children[position++] is ShowCaseItem)
            {
                itemIndex++;
            }
        }

        if (position == panel.Children.Count)
        {
            return false;
        }

        var viewTypeName = ResolveViewTypeName();
        if (string.IsNullOrWhiteSpace(viewTypeName))
        {
            return false;
        }

        key = new ShowCaseCodeSnippetKey(viewTypeName, panel.Name!, itemIndex, SourceKey);
        return true;
    }

    private string? ResolveViewTypeName()
    {
        for (var parent = this.GetVisualParent(); parent is not null; parent = parent.GetVisualParent())
        {
            if (parent is UserControl && parent.GetType().Namespace?.Contains(".ShowCases.", StringComparison.Ordinal) == true)
            {
                return parent.GetType().FullName;
            }
        }

        return null;
    }
}
