using AtomUI.Localization;
using System.ComponentModel;
using AtomUI.Controls;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Localization;
using AtomUI.GalleryKit.Desktop.Navigation;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LineEdit = AtomUI.Desktop.Controls.LineEdit;
using ResultList = AtomUI.Desktop.Controls.ListBox;
using SvgControl = Avalonia.Svg.Svg;

namespace AtomUI.GalleryKit.Desktop.Shell;

/// <summary>
/// Single navigation tree for adaptive desktop and browser shells. Uses the workspace router for
/// both catalog matches and menu entries. The caller owns the supplied view model.
/// </summary>
public sealed class GalleryNavigationView : TemplatedControl, IMotionAwareControl
{
    /// <summary>Identifies the backdrop used when the temporary navigation pane is open.</summary>
    public static readonly StyledProperty<IBrush?> OverlayBrushProperty =
        AvaloniaProperty.Register<GalleryNavigationView, IBrush?>(nameof(OverlayBrush));

    /// <summary>Brush covering the workspace while navigation is open above it.</summary>
    public IBrush? OverlayBrush
    {
        get => GetValue(OverlayBrushProperty);
        set => SetValue(OverlayBrushProperty, value);
    }

    /// <summary>Preferred width of the temporary navigation pane.</summary>
    public static readonly StyledProperty<double> OverlayWidthProperty =
        AvaloniaProperty.Register<GalleryNavigationView, double>(nameof(OverlayWidth), 196,
            validate: value => double.IsFinite(value) && value >= 168);

    /// <summary>Temporary navigation can be wider than the permanently allocated sidebar.</summary>
    public double OverlayWidth
    {
        get => GetValue(OverlayWidthProperty);
        set => SetValue(OverlayWidthProperty, value);
    }

    /// <summary>Identifies the switch for navigation state transitions.</summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<GalleryNavigationView>();

    /// <summary>Whether navigation rows animate changes to their background and foreground.</summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>Identifies the background of an unselected row under the pointer.</summary>
    public static readonly StyledProperty<IBrush?> HoverBackgroundProperty =
        AvaloniaProperty.Register<GalleryNavigationView, IBrush?>(nameof(HoverBackground));

    /// <summary>Background shared by hovered navigation entries and search results.</summary>
    public IBrush? HoverBackground
    {
        get => GetValue(HoverBackgroundProperty);
        set => SetValue(HoverBackgroundProperty, value);
    }

    /// <summary>Identifies the foreground of an unselected row under the pointer.</summary>
    public static readonly StyledProperty<IBrush?> HoverForegroundProperty =
        AvaloniaProperty.Register<GalleryNavigationView, IBrush?>(nameof(HoverForeground));

    /// <summary>Foreground shared by hovered navigation entries and search results.</summary>
    public IBrush? HoverForeground
    {
        get => GetValue(HoverForegroundProperty);
        set => SetValue(HoverForegroundProperty, value);
    }

    /// <summary>Identifies the selected navigation accent.</summary>
    public static readonly StyledProperty<IBrush?> SelectionBrushProperty =
        AvaloniaProperty.Register<GalleryNavigationView, IBrush?>(nameof(SelectionBrush));

    /// <summary>Product accent used only by the selected navigation row.</summary>
    public IBrush? SelectionBrush
    {
        get => GetValue(SelectionBrushProperty);
        set => SetValue(SelectionBrushProperty, value);
    }

    /// <summary>Identifies the selected row background.</summary>
    public static readonly StyledProperty<IBrush?> SelectionBackgroundProperty =
        AvaloniaProperty.Register<GalleryNavigationView, IBrush?>(nameof(SelectionBackground));

    /// <summary>Subtle accent surface behind the selected navigation row.</summary>
    public IBrush? SelectionBackground
    {
        get => GetValue(SelectionBackgroundProperty);
        set => SetValue(SelectionBackgroundProperty, value);
    }

    /// <summary>Identifies the <see cref="Footer"/> property.</summary>
    public static readonly StyledProperty<object?> FooterProperty =
        AvaloniaProperty.Register<GalleryNavigationView, object?>(nameof(Footer));

    /// <summary>Optional product action below the scrolling menu.</summary>
    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    private readonly GalleryKitConfiguration _configuration;
    private readonly GalleryNavigationViewModel _model;
    internal GalleryNavigationViewModel Navigation => _model;
    private readonly HashSet<EntityKey> _expanded;
    private readonly List<(GalleryNavigationNode Node, GalleryNavigationRow Row, EntityKey[] Parents)> _items = new();
    private GalleryAdaptiveWorkspace? _workspace;
    private ILanguageManager? _language;
    private TopLevel? _root;
    private LineEdit? _search;
    private StackPanel? _rows;
    private TextBlock? _resultCount;
    private ResultList? _matches;
    private Control? _noResults;
    private Control? _scroll;
    private Control? _rail;
    private Control? _searchAction;
    private Control? _version;
    private WrapPanel? _links;
    private Control? _wordmark;
    private IDisposable? _activation;
    private double _iconSlot;
    private GalleryNavigationSection? _section;

    /// <summary>Creates a navigation view using the committed product configuration.</summary>
    public GalleryNavigationView(GalleryKitConfiguration configuration, GalleryNavigationViewModel model)
    {
        _configuration = configuration;
        _model = model;
        _expanded = configuration.DefaultOpenKeys.ToHashSet();
        AddHandler(Button.ClickEvent, HandleClick);
        AddHandler(KeyDownEvent, HandleSearchKey, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, HandleMatchClick, RoutingStrategies.Bubble, true);
    }

    internal static Control Brand(object? source, bool compact, string name)
    {
        var control = source switch
        {
            Func<Control> factory => factory(),
            Control supplied => supplied,
            string path => (Control)new SvgControl(new Uri("https://atomui.net"))
            {
                Path = path, FlowDirection = FlowDirection.LeftToRight,
                Width = compact ? 28 : 138, Height = compact ? 28 : 33
            },
            _ when compact => Icon(AntDesignIconKind.MenuOutlined),
            _ => new TextBlock { Text = name, TextTrimming = TextTrimming.CharacterEllipsis }
        };
        AutomationProperties.SetName(control, name);
        return control;
    }

    internal static PathIcon Icon(AntDesignIconKind kind) =>
        (PathIcon)new AntDesignIconProvider(kind).ProvideValue(null!);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        UnhookSearch();
        base.OnApplyTemplate(e);
        var names = e.NameScope;
        _search = names.Get<LineEdit>("PART_Search");
        _resultCount = names.Get<TextBlock>("PART_ResultCount");
        _matches = names.Get<ResultList>("PART_Matches");
        _rows = names.Get<StackPanel>("PART_Rows");
        _scroll = names.Get<Control>("PART_Scroll");
        _noResults = names.Get<Control>("PART_NoResults");
        _rail = names.Get<Control>("PART_Rail");
        _searchAction = names.Get<Control>("PART_SearchAction");
        var branding = _configuration.Branding;
        var wordmark = names.Get<ContentPresenter>("PART_Wordmark");
        wordmark.Content = Brand(branding.Logo, false, branding.AppName);
        _wordmark = wordmark;
        names.Get<Button>("PART_Open").Content = Brand(branding.CompactLogo, true, branding.AppName);
        var version = names.Get<TextBlock>("PART_Version");
        version.Text = branding.VersionText;
        _version = version;
        _links?.Children.Clear();
        _links = names.Find<WrapPanel>("PART_Links");
        if (_links is not null)
        {
            foreach (var link in branding.Links)
            {
                _links.Children.Add(GalleryLinkButtonFactory.Create(link));
            }
        }
        names.Get<TextBlock>("PART_Shortcut").Text = OperatingSystem.IsMacOS() ? "⌘ K" : "Ctrl K";
        _items.Clear();
        _section = null;
        BuildRows(_configuration.NavigationNodes, []);
        _search.PropertyChanged += HandleSearchChanged;
        Refresh();
    }

    private void BuildRows(IReadOnlyList<GalleryNavigationNode> nodes, EntityKey[] parents)
    {
        foreach (var node in nodes)
        {
            if (parents.Length == 0 && !node.IsRoute && _section is null)
            {
                _section = new GalleryNavigationSection { Content = _model.Catalog.Components.Count };
                _rows!.Children.Add(_section);
            }
            var row = new GalleryNavigationRow { Tag = node, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch };
            row.Classes.Set("nested-page", parents.Length > 0 && node.IsRoute);
            if (parents.Length == 0)
            {
                row.IconContent = node.Icon switch
                {
                    Func<Control> create => create(),
                    PathIcon icon => icon,
                    _ => Icon(AntDesignIconKind.AppstoreOutlined)
                };
            }
            _items.Add((node, row, parents));
            _rows!.Children.Add(row);
            BuildRows(node.Children, [.. parents, node.Key]);
        }
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _workspace = this.FindAncestorOfType<GalleryAdaptiveWorkspace>();
        if (_workspace is not null)
        {
            _workspace.ModeChanged += HandleModeChanged;
        }
        _root = TopLevel.GetTopLevel(this);
        _root?.AddHandler(KeyDownEvent, HandleShortcut, RoutingStrategies.Tunnel);
        _language = Application.Current?.GetLanguageManager();
        if (_language is not null)
        {
            _language.LanguageChanged += HandleLanguageChanged;
        }
        _model.PropertyChanged += HandleNavigationChanged;
        _activation = _model.Activator.Activate();
        if (_search is not null)
        {
            UnhookSearch();
            _search.PropertyChanged += HandleSearchChanged;
        }
        Refresh();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _root?.RemoveHandler(KeyDownEvent, HandleShortcut);
        _root = null;
        if (_workspace is not null)
        {
            _workspace.ModeChanged -= HandleModeChanged;
            _workspace = null;
        }
        if (_language is not null)
        {
            _language.LanguageChanged -= HandleLanguageChanged;
            _language = null;
        }
        _model.PropertyChanged -= HandleNavigationChanged;
        _activation?.Dispose();
        _activation = null;
        UnhookSearch();
        base.OnDetachedFromVisualTree(e);
    }

    private void UnhookSearch()
    {
        if (_search is not null)
        {
            _search.PropertyChanged -= HandleSearchChanged;
        }
    }

    private void HandleLanguageChanged(object? sender, LanguageChangedEventArgs args)
    {
        Refresh();
    }

    private void HandleNavigationChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(GalleryNavigationViewModel.CurrentRoute) or nameof(GalleryNavigationViewModel.CurrentCategory))
        {
            Refresh();
            _workspace?.CloseOverlay();
        }
    }

    private void HandleModeChanged(object? sender, EventArgs e)
    {
        RefreshMode();
        UpdateMatches();
    }

    private void Refresh()
    {
        foreach (var (node, row, parents) in _items)
        {
            var entry = _model.Catalog.Find(node.Key);
            var label = entry?.DisplayName ??
                        (node.Header is IGalleryLocalizedText text ? text.Resolve() : node.Header)?.ToString() ?? node.Key.Value;
            if (row.Label != label)
            {
                row.Label = label;
                AutomationProperties.SetName(row, label);
                if (parents.Length > 0 && entry is not null)
                {
                    AtomUI.Desktop.Controls.ToolTip.SetTip(row, entry.TechnicalName == label
                        ? label : $"{label}\n{entry.TechnicalName}");
                }
            }
            var selected = (_model.CurrentCategory?.Key ?? _model.CurrentRoute) == node.Key;
            row.SetSelection(selected);
            if (selected)
            {
                _expanded.UnionWith(parents);
            }
        }
        RefreshMode();
        UpdateMatches();
    }

    private GalleryNavigationMode Mode => _workspace?.Mode ?? GalleryNavigationMode.Expanded;

    private void RefreshMode()
    {
        if (_search is null)
        {
            return;
        }
        var full = Mode == GalleryNavigationMode.Expanded;
        var labels = Mode >= GalleryNavigationMode.Compact;
        PseudoClasses.Set(":compact", !full);
        _search.IsVisible = full;
        _searchAction!.IsVisible = !full;
        if (_links is not null)
        {
            _links.Orientation = full ? Avalonia.Layout.Orientation.Horizontal : Avalonia.Layout.Orientation.Vertical;
        }
        _version!.IsVisible = full && !string.IsNullOrWhiteSpace(_configuration.Branding.VersionText);
        if (_section is not null)
        {
            _section.Classes.Set("rail", !full);
        }
        _wordmark!.IsVisible = full;
        _rail!.IsVisible = !full;
        foreach (var (node, row, parents) in _items)
        {
            row.IsVisible = parents.Length == 0 || (labels && parents.All(_expanded.Contains));
            row.IsLabelVisible = labels;
            row.Content = full && !node.IsRoute ? node.Children.Count : null;
            row.SetDisclosure(full && !node.IsRoute, _expanded.Contains(node.Key));
            row.Classes.Set("rail", !labels);
            row.Classes.Set("nested", parents.Length > 0);
            row.IconSlot = parents.Length > 0 ? 17 : labels ? 39 : Math.Max(0, _iconSlot - 28);
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var slot = Math.Clamp(availableSize.Width + 1, 0, 64);
        if (slot != _iconSlot)
        {
            _iconSlot = slot;
            _rail?.SetCurrentValue(WidthProperty, slot);
            _searchAction?.SetCurrentValue(WidthProperty, slot);
            RefreshMode();
        }
        return base.MeasureOverride(availableSize);
    }

    private void HandleClick(object? sender, RoutedEventArgs e)
    {
        if (e.Source == _searchAction)
        {
            FocusSearch();
        }
        else if (e.Source is Button { Name: "PART_Open" })
        {
            _workspace?.OpenOverlay();
        }
        else if (e.Source is GalleryNavigationRow { Tag: GalleryNavigationNode node })
        {
            if (node.IsRoute)
            {
                Navigate(node.Key);
            }
            else
            {
                if (Mode == GalleryNavigationMode.Icons && _model.Catalog.CategoryPageKey is null)
                {
                    _workspace?.OpenOverlay();
                    _expanded.Add(node.Key);
                }
                // An expanded group may be inactive after visiting another category or one of its pages.
                else if (_expanded.Add(node.Key) || Mode == GalleryNavigationMode.Icons ||
                         (_model.Catalog.CategoryPageKey is not null && _model.CurrentCategory != node))
                {
                    _model.OpenCategory(node);
                    if (_model.CurrentCategory == node)
                    {
                        _workspace?.CloseOverlay();
                    }
                }
                else
                {
                    _expanded.Remove(node.Key);
                }
                RefreshMode();
            }
        }
        else
        {
            return;
        }
        e.Handled = true;
    }

    private void Navigate(EntityKey key)
    {
        _search!.Text = string.Empty;
        _model.NavigateToCommand.Execute(key).Subscribe();
        _workspace?.CloseOverlay();
    }

    private void HandleSearchChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TextBox.TextProperty || e.Property == LineEdit.IsComposingProperty)
        {
            UpdateMatches();
        }
    }

    private void UpdateMatches()
    {
        if (_search is null || _search.IsComposing)
        {
            return;
        }
        var active = _search.IsVisible && !string.IsNullOrWhiteSpace(_search.Text);
        var matches = active ? _model.Catalog.Search(_search.Text) : [];
        PseudoClasses.Set(":searching", active);
        _resultCount!.Text = matches.Count.ToString();
        _matches!.ItemsSource = matches;
        _matches.SelectedIndex = matches.Count > 0 ? 0 : -1;
        _matches.IsVisible = active && matches.Count > 0;
        _scroll!.IsVisible = !active;
        _noResults!.IsVisible = active && matches.Count == 0;
    }

    private void HandleShortcut(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.K && e.KeyModifiers is KeyModifiers.Control or KeyModifiers.Meta &&
            !e.Handled && _search?.IsComposing != true)
        {
            FocusSearch();
            e.Handled = true;
        }
    }

    /// <summary>Focuses the search box, opening temporary navigation when required.</summary>
    public void FocusSearch()
    {
        _workspace?.OpenOverlay();
        Dispatcher.UIThread.Post(() =>
        {
            if (_search is { IsEffectivelyVisible: true } && this.IsAttachedToVisualTree())
            {
                _search.Focus();
                _search.SelectAll();
            }
        }, DispatcherPriority.Loaded);
    }

    private void HandleSearchKey(object? sender, KeyEventArgs e)
    {
        if (_search is null || _search.IsComposing || _matches is null ||
            (!_search.IsKeyboardFocusWithin && !_matches.IsKeyboardFocusWithin))
        {
            return;
        }
        if (e.Key == Key.Escape && !string.IsNullOrEmpty(_search.Text))
        {
            _search.Text = string.Empty;
            _search.Focus();
            e.Handled = true;
        }
        else if (_matches.IsVisible && e.Key is Key.Up or Key.Down)
        {
            _matches.SelectedIndex = Math.Clamp(_matches.SelectedIndex + (e.Key == Key.Down ? 1 : -1), 0, _matches.ItemCount - 1);
            _matches.ScrollIntoView(_matches.SelectedIndex);
            e.Handled = true;
        }
        else if (_matches.IsVisible && e.Key == Key.Enter && _matches.SelectedItem is GalleryCatalogEntry entry)
        {
            Navigate(entry.Key);
            e.Handled = true;
        }
    }

    private void HandleMatchClick(object? sender, PointerReleasedEventArgs e)
    {
        if (e.InitialPressMouseButton == MouseButton.Left && e.Source is Visual source &&
            source.FindAncestorOfType<ListBoxItem>(true) is { DataContext: GalleryCatalogEntry page } &&
            _matches?.IsVisualAncestorOf(source) == true)
        {
            Navigate(page.Key);
        }
    }
}
