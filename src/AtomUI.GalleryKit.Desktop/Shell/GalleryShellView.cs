using System.Reactive.Disposables;
using System.Reactive.Linq;
using AtomUI.Controls;
using AtomUI.Data;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Controls.DesignTokens;
using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Localization;
using AtomUI.Icons.AntDesign;
using Avalonia.Automation;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using ReactiveUI;
using ReactiveUI.Avalonia;
using DesktopSideNav = AtomUI.Desktop.Controls.SideNav;
using DesktopTag = AtomUI.Desktop.Controls.Tag;
using SvgControl = Avalonia.Svg.Svg;

namespace AtomUI.GalleryKit.Desktop.Shell;

/// <summary>
/// The page shell of a Gallery: a sidebar with brand header, navigation view and optional footer, a separator, and
/// the host that displays the routed views.
/// </summary>
/// <remarks>
/// The shell follows the media breakpoint of the media owner that encloses it: it collapses the sidebar navigation
/// at <see cref="MediaBreakPoint.Medium" /> and below, and expands it above. A manual collapse or expand by the user
/// suspends this until the breakpoint next switches between compact and not compact. The shell owns the width of the
/// sidebar and animates its changes; the navigation never sets its own width.
/// The layout is wrapped in a code drawer host and a zoom overlay host, so the source code drawer and the zoom
/// overlay cover the whole page.
/// </remarks>
public sealed class GalleryShellView : UserControl, IDisposable
{
    #region 内部属性定义

    internal static readonly StyledProperty<Thickness> BrandHeaderMarginProperty =
        AvaloniaProperty.Register<GalleryShellView, Thickness>(nameof(BrandHeaderMargin));

    internal static readonly StyledProperty<Thickness> HeaderActionMarginProperty =
        AvaloniaProperty.Register<GalleryShellView, Thickness>(nameof(HeaderActionMargin));

    internal Thickness BrandHeaderMargin => GetValue(BrandHeaderMarginProperty);
    internal Thickness HeaderActionMargin => GetValue(HeaderActionMarginProperty);

    internal static readonly StyledProperty<double> CollapsedSidebarHeaderSpacingProperty =
        AvaloniaProperty.Register<GalleryShellView, double>(nameof(CollapsedSidebarHeaderSpacing));

    internal double CollapsedSidebarHeaderSpacing
    {
        get => GetValue(CollapsedSidebarHeaderSpacingProperty);
        set => SetValue(CollapsedSidebarHeaderSpacingProperty, value);
    }

    internal static readonly StyledProperty<double> CollapsedSidebarWidthProperty =
        AvaloniaProperty.Register<GalleryShellView, double>(nameof(CollapsedSidebarWidth));

    internal double CollapsedSidebarWidth
    {
        get => GetValue(CollapsedSidebarWidthProperty);
        set => SetValue(CollapsedSidebarWidthProperty, value);
    }

    internal static readonly StyledProperty<TimeSpan> SidebarWidthMotionDurationProperty =
        AvaloniaProperty.Register<GalleryShellView, TimeSpan>(nameof(SidebarWidthMotionDuration));

    internal TimeSpan SidebarWidthMotionDuration
    {
        get => GetValue(SidebarWidthMotionDurationProperty);
        set => SetValue(SidebarWidthMotionDurationProperty, value);
    }

    #endregion

    private const MediaBreakPoint SidebarAutoCollapseBreakPoint = MediaBreakPoint.Medium;
    private readonly CompositeDisposable _themeBindings = new();
    private readonly CompositeDisposable _sidebarBindings = new();
    /// <summary>
    /// Native title bar or browser toolbar add-on for an adaptive navigation view.
    /// A legacy sidebar supplies its own toggle and leaves this null.
    /// </summary>
    public Control? NavigationToggle { get; }

    /// <summary>The navigation scope shared by product pages in an adaptive shell.</summary>
    public Navigation.GalleryNavigationViewModel? NavigationModel { get; }
    private readonly GalleryContentMediaBreakHost? _contentMediaBreakHost;
    private DesktopSideNav? _responsiveSidebarNav;
    private IMediaBreakAwareControl? _mediaOwner;
    private IDisposable? _mediaOwnerBreakPointBinding;
    private bool? _lastResponsiveSidebarCompact;
    private bool _hasManualSidebarCollapseOverride;
    private bool _isApplyingResponsiveSidebarState;
    private bool _isDisposed;

    /// <summary>
    /// The border that takes the width left of the sidebar and displays <see cref="RoutedViewHost" />.
    /// </summary>
    /// <remarks>
    /// When the shell was created with content media breakpoints enabled, a <c>GalleryContentMediaBreakHost</c> sits
    /// between the two and publishes the breakpoint of the content width.
    /// </remarks>
    public Border ContentHost { get; }

    /// <summary>
    /// Displays the view of the current routing state of the router, without a page transition.
    /// </summary>
    public RoutedViewHost RoutedViewHost { get; }

    /// <summary>
    /// Builds the shell layout around the given navigation view and router.
    /// </summary>
    /// <param name="configuration">
    /// Supplies the branding and the sidebar settings of the shell.
    /// </param>
    /// <param name="navigationView">
    /// Supply a <see cref="GalleryNavigationView"/> for a continuous two-pane sidebar and search.
    /// For legacy layouts the view is shown below the brand header of the sidebar. When it implements <see cref="IGallerySidebarNavHost" />
    /// with a side navigation, the collapsed state of that navigation collapses the sidebar, and the shell switches the
    /// sidebar between the configured width and the collapsed width of the navigation.
    /// </param>
    /// <param name="router">
    /// The routing state whose current view <see cref="RoutedViewHost" /> displays.
    /// </param>
    public GalleryShellView(GalleryKitConfiguration configuration,
                            Control navigationView,
                            RoutingState router)
        : this(configuration, navigationView, router, false)
    {
    }

    internal GalleryShellView(GalleryKitConfiguration configuration,
                              Control navigationView,
                              RoutingState router,
                              bool enableContentMediaBreakpoints)
    {
        RoutedViewHost = new RoutedViewHost
        {
            Name           = "RoutedViewHost",
            Router         = router,
            PageTransition = null,
            ClipToBounds   = true
        };

        Control content = RoutedViewHost;
        if (enableContentMediaBreakpoints)
        {
            _contentMediaBreakHost = new GalleryContentMediaBreakHost
            {
                Child = RoutedViewHost
            };
            content = _contentMediaBreakHost;
        }

        ContentHost = new Border
        {
            Child = content
        };
        BindToken(ContentHost, Border.BackgroundProperty,
                  navigationView is GalleryNavigationView ? SharedTokenKey.ColorBgContainer : SharedTokenKey.ColorBgLayout);
        Control rootLayout;
        if (navigationView is GalleryNavigationView navigation)
        {
            NavigationModel = navigation.Navigation;
            var adaptive = new GalleryAdaptiveWorkspace(navigation, ContentHost);
            // The mask is a sibling created by the adaptive workspace, outside the navigation template.
            _sidebarBindings.Add(adaptive.Mask.Bind(Border.BackgroundProperty,
                navigation.GetObservable(GalleryNavigationView.OverlayBrushProperty)));
            var toggle = new AtomUI.Desktop.Controls.Button
            {
                Name = "NavigationToggle",
                Padding = new Thickness(0),
                ButtonType = AtomUI.Desktop.Controls.ButtonType.Text
            };
            BindShellToken(toggle, WidthProperty, GalleryShellViewTokenKey.NavigationToggleSize);
            BindShellToken(toggle, HeightProperty, GalleryShellViewTokenKey.NavigationToggleSize);
            var mark = GalleryNavigationView.Brand(configuration.Branding.CompactLogo is Control
                ? null : configuration.Branding.CompactLogo, true, configuration.Branding.AppName);
            var menu = new Avalonia.Controls.Shapes.Path
            {
                Data = Geometry.Parse("M3 1H13Q14.5 1 14.5 2.5V12.5Q14.5 14 13 14H3Q1.5 14 1.5 12.5V2.5Q1.5 1 3 1Z M6 1V14"),
                Width = 16, Height = 15
            };
            // The glyph belongs to a platform add-on hosted outside the shell template.
            BindToken(menu, Avalonia.Controls.Shapes.Shape.StrokeThicknessProperty, SharedTokenKey.LineWidth);
            BindToken(menu, Avalonia.Controls.Shapes.Shape.StrokeProperty, SharedTokenKey.ColorTextSecondary);
            // The generated SVG starts with navigation rail dimensions. Only the title bar
            // copy uses the shell's compact size. Preserve values on product-supplied controls.
            if (configuration.Branding.CompactLogo is string)
            {
                mark.ClearValue(WidthProperty);
                mark.ClearValue(HeightProperty);
            }
            BindShellToken(mark, WidthProperty, SharedTokenKey.ControlHeightSM);
            BindShellToken(mark, HeightProperty, SharedTokenKey.ControlHeightSM);
            toggle.Content = mark;
            // The platform title bar hosts this instance outside the shell's template and resource scope.
            _sidebarBindings.Add(toggle.Bind(AutomationProperties.NameProperty,
                new DynamicResourceExtension(GalleryReadingLangResourceKind.Navigation)));
            void HandleModeChanged(object? sender, EventArgs e)
            {
                toggle.Content = adaptive.Mode == GalleryNavigationMode.Hidden ? mark : menu;
            }
            void HandleToggle(object? sender, RoutedEventArgs e)
            {
                adaptive.ToggleNavigation();
            }
            adaptive.ModeChanged += HandleModeChanged;
            toggle.Click += HandleToggle;
            _sidebarBindings.Add(Disposable.Create(() =>
            {
                adaptive.ModeChanged -= HandleModeChanged;
                toggle.Click -= HandleToggle;
            }));
            adaptive.Toggle = toggle;
            NavigationToggle = toggle;
            rootLayout = adaptive;
        }
        else
        {
            var sidebarHost = navigationView as IGallerySidebarNavHost;
            var sidebarNav  = sidebarHost?.SidebarNav;
            _responsiveSidebarNav = sidebarNav;

            var sidebar = new Border
            {
                Name         = "WorkspaceSidebar",
                ClipToBounds = sidebarNav is not null,
                Child        = CreateSidebar(configuration,
                                             navigationView,
                                             sidebarNav,
                                             sidebarHost?.SidebarHeaderAction)
            };
            BindToken(sidebar, Border.BackgroundProperty, SharedTokenKey.ColorBgContainer);
            if (sidebarNav is not null)
            {
                BindSidebarWidth(sidebar, sidebarNav, configuration.Shell.SidebarWidth);
            }

            Grid.SetColumn(ContentHost, 2);

            var separator = new Border
            {
                Name             = "WorkspaceNavigationSeparator",
                IsHitTestVisible = false
            };
            BindToken(separator, WidthProperty, SharedTokenKey.LineWidth);
            BindToken(separator, Border.BackgroundProperty, SharedTokenKey.ColorBorderSecondary);
            Grid.SetColumn(separator, 1);

            rootLayout = new Grid
            {
                Name = "WorkspaceRootLayout",
                ColumnDefinitions = sidebarNav is not null
                    ? new ColumnDefinitions("Auto,Auto,*")
                    : new ColumnDefinitions($"{configuration.Shell.SidebarWidth},Auto,*"),
                Children =
                {
                    sidebar,
                    separator,
                    ContentHost
                }
            };
            BindToken(rootLayout, Panel.BackgroundProperty, SharedTokenKey.ColorBgContainer);

        }

        Content = new GalleryShowCaseCodeDrawerHost(configuration)
        {
            PageContent = new ShowCaseZoomOverlayHost { PageContent = rootLayout }
        };
    }

    /// <summary>
    /// Releases the subscription to the media owner, the content media break host and the token and sidebar bindings.
    /// Calling it again does nothing.
    /// </summary>
    /// <remarks>
    /// Detaching the view from the visual tree disposes it. The token and sidebar bindings are not rebuilt when the
    /// view is attached again, so do not reuse a disposed view.
    /// </remarks>
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        DetachMediaOwner();
        _contentMediaBreakHost?.Dispose();
        _sidebarBindings.Dispose();
        _themeBindings.Dispose();
    }

    /// <summary>
    /// Calls the base member, then starts following the media owner that encloses the shell and applies the sidebar
    /// state for its breakpoint.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AttachMediaOwner(this.GetSelfAndVisualAncestors().OfType<IMediaBreakAwareControl>().FirstOrDefault()
                         ?? TopLevel.GetTopLevel(this) as IMediaBreakAwareControl);
    }

    /// <summary>
    /// Disposes the shell, then calls the base member.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Dispose();
        base.OnDetachedFromVisualTree(e);
    }

    private Grid CreateSidebar(GalleryKitConfiguration configuration,
                               Control navigationView,
                               DesktopSideNav? sidebarNav,
                               Control? sidebarHeaderAction)
    {
        var brandContent = new Border
        {
            Name                = "WorkspaceBrandContent",
            HorizontalAlignment = HorizontalAlignment.Left,
            Child               = CreateBrandContent(configuration.Branding)
        };
        BindShellToken(brandContent, MarginProperty, GalleryShellViewTokenKey.BrandContentMargin);
        var brandHeader = new Grid
        {
            Name   = "WorkspaceBrandHost",
            Children =
            {
                brandContent
            }
        };

        Border? sidebarHeaderActionHost = null;
        if (sidebarHeaderAction is not null)
        {
            sidebarHeaderActionHost = new Border
            {
                Name                = "WorkspaceSidebarHeaderActionHost",
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment   = VerticalAlignment.Center,
                Child               = sidebarHeaderAction
            };
            brandHeader.Children.Add(sidebarHeaderActionHost);
        }
        Grid.SetRow(brandHeader, 0);

        Grid.SetRow(navigationView, 1);

        var sidebar = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto,*,Auto"),
            Children =
            {
                brandHeader,
                navigationView
            }
        };

        var footer = CreateSidebarFooter(configuration);
        if (footer is not null)
        {
            Grid.SetRow(footer, 2);
            sidebar.Children.Add(footer);
        }

        BindSidebarPresentation(brandHeader,
                                brandContent,
                                sidebarHeaderActionHost,
                                footer,
                                sidebarNav,
                                configuration.Shell.CollapsedSidebarHeaderSpacing);

        return sidebar;
    }

    private void BindSidebarPresentation(Control brandHeader,
                                         Control brandContent,
                                         Border? sidebarHeaderActionHost,
                                         Control? footer,
                                         DesktopSideNav? sidebarNav,
                                         double? collapsedSidebarHeaderSpacing)
    {
        BindShellToken(this, BrandHeaderMarginProperty, GalleryShellViewTokenKey.BrandHeaderMargin);
        BindShellToken(this, HeaderActionMarginProperty, GalleryShellViewTokenKey.HeaderActionMargin);
        if (collapsedSidebarHeaderSpacing is { } spacing)
        {
            SetCurrentValue(CollapsedSidebarHeaderSpacingProperty, spacing);
        }
        else
        {
            BindToken(this, CollapsedSidebarHeaderSpacingProperty, SharedTokenKey.UniformlyMarginXXS);
        }

        void UpdatePresentation()
        {
            var isCollapsed = sidebarNav?.IsCollapsed == true;
            // Collapsed: keep the same gap between the header action and the first item as between items.
            brandHeader.SetCurrentValue(MarginProperty, isCollapsed
                ? new Thickness(BrandHeaderMargin.Left, BrandHeaderMargin.Top, BrandHeaderMargin.Right,
                    CollapsedSidebarHeaderSpacing)
                : BrandHeaderMargin);
            brandContent.IsVisible = !isCollapsed;
            if (footer is not null)
            {
                footer.IsVisible = !isCollapsed;
            }
            if (sidebarHeaderActionHost is not null)
            {
                sidebarHeaderActionHost.HorizontalAlignment = isCollapsed
                    ? HorizontalAlignment.Center
                    : HorizontalAlignment.Right;
                sidebarHeaderActionHost.SetCurrentValue(MarginProperty, isCollapsed
                    ? default
                    : HeaderActionMargin);
            }
        }

        _sidebarBindings.Add(this.GetObservable(BrandHeaderMarginProperty).Subscribe(_ => UpdatePresentation()));
        _sidebarBindings.Add(this.GetObservable(HeaderActionMarginProperty).Subscribe(_ => UpdatePresentation()));
        if (sidebarNav is null)
        {
            return;
        }
        _sidebarBindings.Add(this.GetObservable(CollapsedSidebarHeaderSpacingProperty)
                                 .Subscribe(_ => UpdatePresentation()));
        _sidebarBindings.Add(sidebarNav.GetObservable(DesktopSideNav.IsCollapsedProperty)
                                       .Subscribe(_ => UpdatePresentation()));

        var hasObservedInitialCollapsedState = false;
        _sidebarBindings.Add(sidebarNav.GetObservable(DesktopSideNav.IsCollapsedProperty)
                                       .Subscribe(_ =>
                                       {
                                           if (!hasObservedInitialCollapsedState)
                                           {
                                               hasObservedInitialCollapsedState = true;
                                               return;
                                           }

                                           if (!_isApplyingResponsiveSidebarState)
                                           {
                                               _hasManualSidebarCollapseOverride = true;
                                           }
                                       }));
    }

    private void BindSidebarWidth(Border sidebar, DesktopSideNav sidebarNav, double expandedWidth)
    {
        // The collapsed width and the motion duration are read in the scope of the navigation, as its own theme
        // would read them.
        _sidebarBindings.Add(TokenResourceBinder.CreateControlTokenBinding(sidebarNav,
                                                                           this,
                                                                           CollapsedSidebarWidthProperty,
                                                                           SideNavTokenKey.InlineCollapsedWidth));
        _sidebarBindings.Add(TokenResourceBinder.CreateControlTokenBinding(sidebarNav,
                                                                           this,
                                                                           SidebarWidthMotionDurationProperty,
                                                                           SharedTokenKey.MotionDurationMid));

        var width = sidebarNav.GetObservable(DesktopSideNav.IsCollapsedProperty)
                              .CombineLatest(this.GetObservable(CollapsedSidebarWidthProperty),
                                             (isCollapsed, collapsedWidth) =>
                                                 isCollapsed ? collapsedWidth : expandedWidth);
        _sidebarBindings.Add(sidebar.Bind(WidthProperty, width));

        void UpdateWidthMotion()
        {
            // Only a loaded sidebar animates, so the width that the first breakpoint applies is not animated.
            sidebar.Transitions = sidebar.IsLoaded && sidebarNav.IsMotionEnabled
                ? [
                    new DoubleTransition
                    {
                        Property = WidthProperty,
                        Duration = SidebarWidthMotionDuration,
                        Easing   = new CubicEaseOut()
                    }
                ]
                : null;
        }

        void HandleSidebarLoadedChanged(object? sender, RoutedEventArgs args) => UpdateWidthMotion();

        sidebar.Loaded   += HandleSidebarLoadedChanged;
        sidebar.Unloaded += HandleSidebarLoadedChanged;
        _sidebarBindings.Add(Disposable.Create(() =>
        {
            sidebar.Loaded   -= HandleSidebarLoadedChanged;
            sidebar.Unloaded -= HandleSidebarLoadedChanged;
        }));
        _sidebarBindings.Add(sidebarNav.GetObservable(DesktopSideNav.IsMotionEnabledProperty)
                                       .Subscribe(_ => UpdateWidthMotion()));
        _sidebarBindings.Add(this.GetObservable(SidebarWidthMotionDurationProperty)
                                 .Subscribe(_ => UpdateWidthMotion()));
    }

    private void AttachMediaOwner(IMediaBreakAwareControl? mediaOwner)
    {
        if (ReferenceEquals(_mediaOwner, mediaOwner))
        {
            if (_mediaOwner is not null)
            {
                ApplyResponsiveSidebarState(_mediaOwner.MediaBreakPoint);
            }

            return;
        }

        DetachMediaOwner();
        if (mediaOwner is null)
        {
            return;
        }

        _mediaOwner = mediaOwner;
        mediaOwner.MediaBreakPointChanged += HandleMediaBreakChanged;
        if (mediaOwner is AvaloniaObject mediaOwnerObject)
        {
            _mediaOwnerBreakPointBinding =
                mediaOwnerObject.GetObservable(MediaBreakAwareControlProperty.MediaBreakPointProperty)
                                .Subscribe(ApplyResponsiveSidebarState);
        }
        ApplyResponsiveSidebarState(mediaOwner.MediaBreakPoint);
    }

    private void DetachMediaOwner()
    {
        _mediaOwnerBreakPointBinding?.Dispose();
        _mediaOwnerBreakPointBinding = null;
        if (_mediaOwner is not null)
        {
            _mediaOwner.MediaBreakPointChanged -= HandleMediaBreakChanged;
        }

        _mediaOwner = null;
    }

    private void HandleMediaBreakChanged(object? sender, MediaBreakPointChangedEventArgs args)
    {
        ApplyResponsiveSidebarState(args.MediaBreakPoint);
    }

    private void ApplyResponsiveSidebarState(MediaBreakPoint mediaBreakPoint)
    {
        if (_responsiveSidebarNav is null)
        {
            return;
        }

        var isCompact = IsCompactSidebarBreakPoint(mediaBreakPoint);
        if (_lastResponsiveSidebarCompact.HasValue &&
            _lastResponsiveSidebarCompact.Value != isCompact)
        {
            _hasManualSidebarCollapseOverride = false;
        }

        _lastResponsiveSidebarCompact = isCompact;
        if (_hasManualSidebarCollapseOverride)
        {
            return;
        }

        SetResponsiveSidebarCollapsed(isCompact);
    }

    private void SetResponsiveSidebarCollapsed(bool isCollapsed)
    {
        if (_responsiveSidebarNav is null ||
            _responsiveSidebarNav.IsCollapsed == isCollapsed)
        {
            return;
        }

        _isApplyingResponsiveSidebarState = true;
        try
        {
            _responsiveSidebarNav.SetCurrentValue(DesktopSideNav.IsCollapsedProperty, isCollapsed);
        }
        finally
        {
            _isApplyingResponsiveSidebarState = false;
        }
    }

    private static bool IsCompactSidebarBreakPoint(MediaBreakPoint mediaBreakPoint)
    {
        return mediaBreakPoint <= SidebarAutoCollapseBreakPoint;
    }

    private Control CreateBrandContent(GalleryBrandingConfiguration branding)
    {
        var content = branding.Logo switch
        {
            Control control => control,
            string resourcePath => new SvgControl(new Uri("https://atomui.net"))
            {
                Path                = resourcePath,
                FlowDirection       = FlowDirection.LeftToRight,
                Width               = 190,
                Height              = 45,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment   = VerticalAlignment.Center
            },
            null => new TextBlock
            {
                Text         = branding.AppName,
                TextWrapping = TextWrapping.NoWrap
            },
            _ => new ContentControl
            {
                Content = branding.Logo
            }
        };
        if (branding.Logo is null)
        {
            BindShellToken(content, TextBlock.FontSizeProperty, SharedTokenKey.FontSizeHeading4);
            BindShellToken(content, TextBlock.FontWeightProperty, SharedTokenKey.FontWeightStrong);
        }
        return content;
    }

    private Border? CreateSidebarFooter(GalleryKitConfiguration configuration)
    {
        if (configuration.Branding.Links.Count == 0 &&
            string.IsNullOrWhiteSpace(configuration.Branding.VersionText) &&
            !configuration.Shell.IsFooterVisibleWhenEmpty)
        {
            return null;
        }

        var footerLayout = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto,*")
        };

        var linkButtons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing     = 0
        };
        foreach (var link in configuration.Branding.Links)
        {
            linkButtons.Children.Add(GalleryLinkButtonFactory.Create(link));
        }
        footerLayout.Children.Add(linkButtons);

        if (!string.IsNullOrWhiteSpace(configuration.Branding.VersionText))
        {
            var versionTag = new DesktopTag
            {
                Text                = configuration.Branding.VersionText,
                TagColor            = "Green",
                VerticalAlignment   = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            Grid.SetColumn(versionTag, 1);
            footerLayout.Children.Add(versionTag);
        }

        var footer = new Border
        {
            Name            = "WorkspaceSidebarFooter",
            Child           = footerLayout
        };
        BindShellToken(footer, Border.PaddingProperty, GalleryShellViewTokenKey.FooterPadding);
        // This footer is built outside a ControlTemplate, so its resource bindings belong to the shell.
        _themeBindings.Add(TokenResourceBinder.CreateGlobalTokenBinding(
            footer, Border.BorderThicknessProperty, SharedTokenKey.LineWidth,
            converter: static value => value is double width
                ? new Thickness(0, width, 0, 0)
                : AvaloniaProperty.UnsetValue));
        BindToken(footer, Border.BorderBrushProperty, SharedTokenKey.ColorBorderSecondary);
        return footer;
    }

    private void BindShellToken(AvaloniaObject target, AvaloniaProperty property, SharedTokenKey key)
    {
        _themeBindings.Add(TokenResourceBinder.CreateControlTokenBinding(this, target, property, key));
    }

    private void BindShellToken(AvaloniaObject target, AvaloniaProperty property, GalleryShellViewTokenKey key)
    {
        _themeBindings.Add(TokenResourceBinder.CreateControlTokenBinding(this, target, property, key));
    }

    private void BindToken(AvaloniaObject target, AvaloniaProperty property, SharedTokenKey tokenKind)
    {
        // Shell nodes are constructed in code and have no ControlTemplate/ControlTheme target.
        _themeBindings.Add(TokenResourceBinder.CreateGlobalTokenBinding(target, property, tokenKind));
    }
}
