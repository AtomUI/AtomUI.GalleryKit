using AtomUI.Controls;
using AtomUI.GalleryKit.Desktop.Controls.DesignTokens;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia.Threading;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Navigation;
using AtomUI.GalleryKit.Desktop.Routing;
using AtomUI.GalleryKit.Desktop.Shell;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using Avalonia;
using ReactiveUI;
using Shouldly;
using DesktopToolTip = AtomUI.Desktop.Controls.ToolTip;

namespace AtomUI.GalleryKit.Desktop.Tests.Configuration;

public class GalleryKitFoundationTests
{
    [AvaloniaFact]
    public void Navigation_Toggle_Uses_The_Shell_Scope_Even_Outside_The_Template()
    {
        var config = CreateNavigationConfiguration(new Dictionary<EntityKey, int>(), _ => { });
        using var workspace = new GalleryWorkspaceViewModel(config);
        var navigation = new GalleryNavigationView(config, workspace.Navigation);
        var shell = new GalleryShellView(config, navigation, new RoutingState());
        var toggle = shell.NavigationToggle.ShouldBeOfType<AtomUI.Desktop.Controls.Button>();
        var mark = toggle.Content.ShouldBeAssignableTo<Control>()!;
        var scope = new ThemeConfigProvider { Child = shell };
        var window = new Window { Content = scope, Width = 620, Height = 450 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            toggle.Width.ShouldBe(28);
            mark.Width.ShouldBe(24);
            scope.Config = new ThemeConfigBuilder()
                .WithControl(GalleryShellViewTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("NavigationToggleSize", "38").WithToken("ControlHeightSM", "30").Build()).Build();
            Dispatcher.UIThread.RunJobs();
            toggle.Width.ShouldBe(38);
            mark.Width.ShouldBe(30);
            scope.Config = null;
            Dispatcher.UIThread.RunJobs();
            toggle.Width.ShouldBe(28);
            mark.Width.ShouldBe(24);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Shell_Footer_And_Brand_Follow_The_Local_Scope_And_Revert_Together()
    {
        var config = CreateNavigationConfiguration(new Dictionary<EntityKey, int>(), options =>
            options.Branding.Links.Add(new GalleryLink("Guide", "https://atomui.net/")));
        var shell = new GalleryShellView(config, new Border(), new RoutingState());
        var scope = new ThemeConfigProvider { Child = shell };
        var window = new Window { Width = 1100, Height = 620, Content = scope };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var borders = shell.GetVisualDescendants().OfType<Border>().ToArray();
            var separator = borders.Single(control => control.Name == "WorkspaceNavigationSeparator");
            var footer = borders.Single(control => control.Name == "WorkspaceSidebarFooter");
            var brand = borders.Single(control => control.Name == "WorkspaceBrandContent");
            var link = footer.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.HyperLinkButton>().Single();
            CheckDefaults();
            scope.Config = new ThemeConfigBuilder()
                .WithToken("LineWidth", "3")
                .WithToken("ControlHeightLG", "60")
                .WithControl(GalleryShellViewTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("BrandContentMargin", "17,0,0,0")
                    .WithToken("FooterPadding", "9").Build()).Build();
            Dispatcher.UIThread.RunJobs();
            separator.Width.ShouldBe(3);
            footer.BorderThickness.ShouldBe(new Thickness(0, 3, 0, 0));
            footer.Padding.ShouldBe(new Thickness(9));
            brand.Margin.Left.ShouldBe(17);
            link.Width.ShouldBe(60);
            link.IconWidth.ShouldBe(33);
            scope.Config = null;
            Dispatcher.UIThread.RunJobs();
            CheckDefaults();

            void CheckDefaults()
            {
                separator.Width.ShouldBe(1);
                footer.BorderThickness.ShouldBe(new Thickness(0, 1, 0, 0));
                footer.Padding.ShouldBe(new Thickness(16, 12));
                brand.Margin.Left.ShouldBe(24);
                link.Width.ShouldBe(40);
                link.IconWidth.ShouldBe(22);
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Nested_page_labels_keep_their_suffix_and_row_positions_on_selection()
    {
        var options = new GalleryKitOptions();
        options.Navigation.DefaultRoute = "Picker";
        options.Navigation.DefaultOpenKeys.Add("Entry");
        options.Navigation.AddGroup("Entry", "Data Entry")
               .AddPage("Picker", "Calendar Picker")
               .AddPage("Inline", "Calendar Picker View")
               .AddPage("Loading", "Carregamento com pontos")
               .AddPage("End", "End");
        options.Catalog.Describe("Inline", "CalendarPickerView");
        foreach (var key in new[] { "Picker", "Inline", "Loading", "End" })
        {
            options.Routes.Map(key, screen => new TestRouteViewModel(screen), () => new TestRouteView());
        }
        var config = options.BuildConfiguration();
        using var model = new GalleryNavigationViewModel(new TestScreen(), config);
        var sidebar = new GalleryNavigationView(config, model);
        var shell = new GalleryAdaptiveWorkspace(sidebar, new Border());
        var window = new AtomUI.Desktop.Controls.Window { Width = 1300, Height = 900, Content = shell };
        try
        {
            window.Show();
            Flush();
            sidebar.Bounds.Width.ShouldBe(196);
            var rows = sidebar.GetVisualDescendants().OfType<GalleryNavigationRow>().ToArray();
            var inline = rows.Single(row => row.Label == "Calendar Picker View");
            var loading = rows.Single(row => row.Label == "Carregamento com pontos");
            Label(inline).Bounds.Width.ShouldBeGreaterThanOrEqualTo(126);
            DesktopToolTip.GetTip(inline).ShouldBe("Calendar Picker View\nCalendarPickerView");
            DesktopToolTip.GetTip(rows.Single(row => row.Label == "End")).ShouldBe("End");
            DesktopToolTip.GetTip(rows.Single(row => row.Label == "Data Entry")).ShouldBeNull();
            var positions = rows.Select(row => row.Bounds).ToArray();
            inline.Focus(NavigationMethod.Tab);
            Flush();
            DesktopToolTip.GetIsOpen(inline).ShouldBeTrue();
            loading.Focus(NavigationMethod.Tab);
            Flush();
            DesktopToolTip.GetIsOpen(inline).ShouldBeFalse();
            Click(inline);
            model.CurrentRoute?.Value.ShouldBe("Inline");
            rows.Select(row => row.Bounds).ShouldBe(positions);
            shell.Width = 900;
            Flush();
            Label(loading).TextLayout.TextLines.Count.ShouldBe(2);
            positions = rows.Select(row => row.Bounds).ToArray();
            Click(loading);
            model.CurrentRoute?.Value.ShouldBe("Loading");
            rows.Select(row => row.Bounds).ShouldBe(positions);
        }
        finally
        {
            window.Close();
        }

        TextBlock Label(GalleryNavigationRow row) =>
            row.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Text == row.Label);

        void Flush()
        {
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        }

        void Click(GalleryNavigationRow row)
        {
            var center = row.TranslatePoint(new Rect(row.Bounds.Size).Center, window)!.Value;
            window.MouseMove(center);
            window.MouseDown(center, MouseButton.Left);
            window.MouseUp(center, MouseButton.Left);
            Flush();
        }
    }

    [AvaloniaFact]
    public void Expanded_category_can_be_selected_again_after_switching_groups_or_visiting_a_detail()
    {
        var options = new GalleryKitOptions();
        options.Navigation.DefaultRoute = "Index";
        options.Navigation.AddPage("Index", "Index");
        options.Navigation.AddGroup("General", "General").AddPage("Button", "Button");
        options.Navigation.AddGroup("Layout", "Layout").AddPage("Grid", "Grid");
        options.Catalog.CategoryPageKey = "Index";
        foreach (var key in new[] { "Index", "Button", "Grid" })
        {
            options.Routes.Map(key, screen => new TestRouteViewModel(screen), () => new TestRouteView());
        }
        var config = options.BuildConfiguration();
        using var model = new GalleryNavigationViewModel(new TestScreen(), config);
        var sidebar = new GalleryNavigationView(config, model);
        var window = new Window
        {
            Width = 1300, Height = 900, Content = new GalleryAdaptiveWorkspace(sidebar, new Border())
        };
        try
        {
            window.Show();
            Click("General");
            model.CurrentCategory?.Key.Value.ShouldBe("General");
            Click("Layout");
            model.CurrentCategory?.Key.Value.ShouldBe("Layout");
            Click("General");
            model.CurrentCategory?.Key.Value.ShouldBe("General");
            Click("Button");
            model.CurrentRoute?.Value.ShouldBe("Button");
            Click("General");
            model.CurrentRoute?.Value.ShouldBe("Index");
            model.CurrentCategory?.Key.Value.ShouldBe("General");
            Click("General");
            Row("Button").IsVisible.ShouldBeFalse();
            Click("General");
            Row("Button").IsVisible.ShouldBeTrue();
        }
        finally
        {
            window.Close();
        }

        GalleryNavigationRow Row(string label) =>
            sidebar.GetVisualDescendants().OfType<GalleryNavigationRow>().Single(row => row.Label == label);

        void Click(string label)
        {
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            var row = Row(label);
            var center = row.TranslatePoint(new Point(row.Bounds.Width / 2, row.Bounds.Height / 2), window)!.Value;
            window.MouseMove(center);
            window.MouseDown(center, MouseButton.Left);
            window.MouseUp(center, MouseButton.Left);
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        }
    }

    [AvaloniaFact]
    public void Search_Ranks_Aliases_Once_And_Restores_Catalog_Only_On_Explicit_Return()
    {
        var options = new GalleryKitOptions();
        options.Navigation.AddPage("Index", "图鉴").AddGroup("Layout", "布局")
               .AddPage("Data", "数据表格").AddPage("Grid", "栅格布局").AddPage("Row", "行");
        options.Navigation.DefaultRoute = "Index";
        foreach (var key in new[] { "Index", "Data", "Grid", "Row" })
        {
            options.Routes.Map(key, screen => new TestRouteViewModel(screen), () => new TestRouteView());
        }
        var names = new[] { "Grid", "格線", "Grid layout" };
        options.Catalog.Describe("Data", "DataGrid");
        options.Catalog.Describe("Grid", "Grid", names);
        options.Catalog.Describe("Row", "Row", ["Grid row"]);
        var configuration = options.BuildConfiguration();
        names[1] = "changed";
        configuration.Catalog.Search(" grid ").Select(x => x.DisplayName).ShouldBe(["栅格布局", "行", "数据表格"]);
        configuration.Catalog.Search("格線").Single().Key.Value.ShouldBe("Grid");
        configuration.Catalog.Components.Count.ShouldBe(3);
        using var model = new GalleryNavigationViewModel(new TestScreen(), configuration);
        model.NavigateToCommand.Execute("Index").Subscribe();
        var anchor = new GalleryCatalogAnchor("Index", "Grid", "Layout", "grid", false, -10);
        model.OpenFromCatalog(anchor);
        model.CurrentRoute!.Value.Value.ShouldBe("Grid");
        model.ReturnToCatalog("Index");
        model.TakeReturnLocation("Index").ShouldBe(anchor);
        model.TakeReturnLocation("Index").ShouldBeNull();
        model.OpenFromCatalog(anchor);
        model.NavigateToCommand.Execute("Index").Subscribe();
        model.TakeReturnLocation("Index").ShouldBeNull();
        options.Catalog.Describe("Layout", "Invalid");
        Should.Throw<GalleryConfigurationException>(() => options.BuildConfiguration());
    }

    [AvaloniaFact]
    public void Navigation_And_Title_Tools_Share_The_Registered_Workspace()
    {
        var config = CreateNavigationConfiguration(new Dictionary<EntityKey, int>(), options =>
        {
            options.Branding.VersionText = "6.4";
            options.Branding.Links.Add(new GalleryLink("Guide", "https://atomui.net/", ToolTip: "Guide"));
            options.Branding.Links.Add(new GalleryLink("Docs", "https://atomui.net/docs"));
        });
        using var workspace = new GalleryWorkspaceViewModel(config);
        var navigation = new GalleryNavigationView(config, workspace.Navigation);
        var title = new GalleryWindowTitleBar();
        title.UseWorkspaceTools(config, workspace);
        var shell = new GalleryAdaptiveWorkspace(navigation, new Border());
        var root = new DockPanel();
        DockPanel.SetDock(title, Dock.Top);
        root.Children.Add(title);
        root.Children.Add(shell);
        var window = new AtomUI.Desktop.Controls.Window { Content = root, Width = 1100, Height = 620 };
        try
        {
            window.Show();
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            var links = navigation.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.HyperLinkButton>().ToArray();
            links.Length.ShouldBe(2);
            links[0].Bounds.Right.ShouldBeLessThanOrEqualTo(links[1].Bounds.Left);
            shell.Width = 761;
            title.Width = 761;
            window.UpdateLayout();
            links[0].Bounds.Bottom.ShouldBeLessThanOrEqualTo(links[1].Bounds.Top);
            var button = title.RightAddOn.ShouldBeOfType<AtomUI.Desktop.Controls.IconButton>();
            var menu = button.Flyout.ShouldBeOfType<AtomUI.Desktop.Controls.MenuFlyout>();
            menu.Items.Count.ShouldBe(0);
            menu.ShowAt(button);
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            var groups = menu.Items.OfType<AtomUI.Desktop.Controls.MenuItem>().ToArray();
            var languages = groups.Single(group => group.Header?.ToString() == "Interface language");
            languages.Items.Count.ShouldBe(3);
            menu.Hide();
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Adaptive_Navigation_Search_Opens_One_Menu_And_Uses_The_Workspace_Router()
    {
        var config = CreateNavigationConfiguration(new Dictionary<EntityKey, int>());
        using var model = new GalleryNavigationViewModel(new TestScreen(), config);
        var navigation = new GalleryNavigationView(config, model);
        var page = new Border();
        var shell = new GalleryAdaptiveWorkspace(navigation, page);
        var window = new Window { Width = 1100, Height = 760, Content = shell };
        try
        {
            window.Show();
            Flush();
            model.CurrentRoute!.Value.Value.ShouldBe("Overview");
            var search = navigation.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.LineEdit>().Single();
            var results = navigation.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.ListBox>().Single();
            var row = navigation.GetVisualDescendants().OfType<GalleryNavigationRow>().First();
            row.Label.ShouldBe("Overview");
            shell.Width = 761;
            Flush();
            row.IsLabelVisible.ShouldBeFalse();
            var left = row.TranslatePoint(default, shell)!.Value.X;
            shell.Width = 812;
            Flush();
            row.TranslatePoint(default, shell)!.Value.X.ShouldBe(left);
            shell.Width = 540;
            Flush();
            shell.Mode.ShouldBe(GalleryNavigationMode.Hidden);
            window.KeyPress(Key.K, RawInputModifiers.Control, PhysicalKey.K, null);
            Flush();
            page.Bounds.Width.ShouldBe(540);
            shell.IsOverlayOpen.ShouldBeTrue();
            search.IsFocused.ShouldBeTrue();
            search.Text = "but";
            Flush();
            results.ItemCount.ShouldBe(1);
            window.KeyPress(Key.Enter, RawInputModifiers.None, PhysicalKey.Enter, null);
            Flush();
            shell.IsOverlayOpen.ShouldBeFalse();
            model.CurrentRoute!.Value.Value.ShouldBe("Button");
            shell.Width = 1010;
            Flush();
            search.IsEffectivelyVisible.ShouldBeTrue();
            search.Text.ShouldBe(string.Empty);
            row.ShouldBeSameAs(navigation.GetVisualDescendants().OfType<GalleryNavigationRow>().First());
        }
        finally
        {
            window.Close();
        }

        void Flush()
        {
            window.UpdateLayout();
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
        }
    }

    [AvaloniaFact]
    public void Shell_Rejects_Nonfinite_And_Nonpositive_Sizes_And_Duplicate_Link_Keys()
    {
        var options = new GalleryKitOptions();
        options.Navigation.DefaultRoute = "Overview";
        options.Navigation.AddPage("Overview", "Overview");
        options.Routes.Map("Overview", screen => new TestRouteViewModel(screen), () => new TestRouteView());
        foreach (var value in new[] { double.NaN, double.PositiveInfinity, 0, -1 })
        {
            options.Shell.SidebarWidth = value;
            Should.Throw<GalleryConfigurationException>(() => options.BuildConfiguration());
            options.Shell.SidebarWidth = 196;
            options.Shell.InitialDesktopWindowSize = new Size(value, 720);
            Should.Throw<GalleryConfigurationException>(() => options.BuildConfiguration());
            options.Shell.InitialDesktopWindowSize = new Size(1280, 900);
            options.Shell.MinDesktopWindowSize = new Size(520, value);
            Should.Throw<GalleryConfigurationException>(() => options.BuildConfiguration());
            options.Shell.MinDesktopWindowSize = new Size(520, 500);
        }
        options.Branding.Links.Add(new GalleryLink("docs", "https://example.org"));
        options.Branding.Links.Add(new GalleryLink("docs", "https://example.org/other"));
        Should.Throw<GalleryConfigurationException>(() => options.BuildConfiguration());
    }

    [AvaloniaFact]
    public void Route_Registry_Creates_ViewModel_And_Rejects_Duplicate_Routes()
    {
        var registry = new GalleryRouteRegistry();
        registry.Map("Overview", screen => new TestRouteViewModel(screen), () => new TestRouteView());

        var viewModel = registry.CreateViewModel("Overview", new TestScreen());

        viewModel.ShouldBeOfType<TestRouteViewModel>();
        registry.ContainsRoute("Overview").ShouldBeTrue();
        Should.Throw<GalleryConfigurationException>(() =>
            registry.Map("Overview", screen => new TestRouteViewModel(screen), () => new TestRouteView()))
            .Message.ShouldContain("Overview");
    }

    [AvaloniaFact]
    public void Configuration_Requires_Default_Route_To_Be_Registered_Page()
    {
        var missingRouteOptions = new GalleryKitOptions();
        missingRouteOptions.Navigation.DefaultRoute = "Overview";
        missingRouteOptions.Navigation.AddPage("Overview", "Overview");

        Should.Throw<GalleryConfigurationException>(() => missingRouteOptions.BuildConfiguration())
              .Message.ShouldContain("Overview");

        var groupRouteOptions = new GalleryKitOptions();
        groupRouteOptions.Navigation.DefaultRoute = "Components";
        groupRouteOptions.Navigation.AddGroup("Components", "Components");
        groupRouteOptions.Routes.Map("Components", screen => new TestRouteViewModel(screen), () => new TestRouteView());

        Should.Throw<GalleryConfigurationException>(() => groupRouteOptions.BuildConfiguration())
              .Message.ShouldContain("Components");

        var validOptions = new GalleryKitOptions();
        validOptions.Navigation.DefaultRoute = "Overview";
        validOptions.Navigation.AddPage("Overview", "Overview");
        validOptions.Routes.Map("Overview", screen => new TestRouteViewModel(screen), () => new TestRouteView());

        var configuration = validOptions.BuildConfiguration();

        configuration.DefaultRoute.ShouldBe(new EntityKey("Overview"));
        configuration.NavigationNodes.Count.ShouldBe(1);
        configuration.Routes.ContainsRoute("Overview").ShouldBeTrue();
    }

    [AvaloniaFact]
    public void Configuration_Creates_ReadOnly_Route_Snapshot()
    {
        var options = new GalleryKitOptions();
        options.Navigation.DefaultRoute = "Overview";
        options.Navigation.AddPage("Overview", "Overview");
        options.Routes.Map("Overview", screen => new TestRouteViewModel(screen), () => new TestRouteView());

        var configuration = options.BuildConfiguration();

        options.Routes.Map("Button", screen => new TestRouteViewModel(screen), () => new TestRouteView());

        configuration.Routes.ContainsRoute("Overview").ShouldBeTrue();
        configuration.Routes.ContainsRoute("Button").ShouldBeFalse();
        Should.Throw<GalleryConfigurationException>(() =>
            configuration.Routes.Map("Card", screen => new TestRouteViewModel(screen), () => new TestRouteView()))
            .Message.ShouldContain("read-only");
        Should.Throw<NotSupportedException>(() =>
            ((IList<GalleryRouteDescriptor>)configuration.Routes.Routes).Clear());
        configuration.Routes.ContainsRoute("Overview").ShouldBeTrue();
    }

    [AvaloniaFact]
    public void Configuration_Requires_Default_Open_Keys_To_Be_Registered_Groups()
    {
        var missingOpenKeyOptions = new GalleryKitOptions();
        missingOpenKeyOptions.Navigation.DefaultRoute = "Overview";
        missingOpenKeyOptions.Navigation.DefaultOpenKeys.Add("Missing");
        missingOpenKeyOptions.Navigation.AddPage("Overview", "Overview");
        missingOpenKeyOptions.Routes.Map("Overview", screen => new TestRouteViewModel(screen), () => new TestRouteView());

        Should.Throw<GalleryConfigurationException>(() => missingOpenKeyOptions.BuildConfiguration())
              .Message.ShouldContain("Missing");

        var pageOpenKeyOptions = new GalleryKitOptions();
        pageOpenKeyOptions.Navigation.DefaultRoute = "Overview";
        pageOpenKeyOptions.Navigation.DefaultOpenKeys.Add("Overview");
        pageOpenKeyOptions.Navigation.AddPage("Overview", "Overview");
        pageOpenKeyOptions.Routes.Map("Overview", screen => new TestRouteViewModel(screen), () => new TestRouteView());

        Should.Throw<GalleryConfigurationException>(() => pageOpenKeyOptions.BuildConfiguration())
              .Message.ShouldContain("group");

        var validOptions = new GalleryKitOptions();
        validOptions.Navigation.DefaultRoute = "Overview";
        validOptions.Navigation.DefaultOpenKeys.Add("Components");
        validOptions.Navigation.AddPage("Overview", "Overview");
        validOptions.Navigation.AddGroup("Components", "Components")
                    .AddPage("Button", "Button");
        validOptions.Routes.Map("Overview", screen => new TestRouteViewModel(screen), () => new TestRouteView());
        validOptions.Routes.Map("Button", screen => new TestRouteViewModel(screen), () => new TestRouteView());

        var configuration = validOptions.BuildConfiguration();

        configuration.DefaultOpenKeys.ShouldBe([new EntityKey("Components")]);
    }

    [AvaloniaFact]
    public void Navigation_Builder_Rejects_Duplicate_Keys_Across_Tree()
    {
        var builder = new GalleryNavigationBuilder();
        builder.AddPage("Overview", "Overview");

        Should.Throw<GalleryConfigurationException>(() => builder.AddGroup("Overview", "Duplicate"))
              .Message.ShouldContain("Overview");

        var components = builder.AddGroup("Components", "Components");
        components.AddPage("Button", "Button");

        Should.Throw<GalleryConfigurationException>(() => builder.AddPage("Button", "Duplicate"))
              .Message.ShouldContain("Button");
    }

    [AvaloniaFact]
    public void Navigation_ViewModel_Does_Not_Navigate_Group_Or_Current_Route()
    {
        var routeCreationCounts = new Dictionary<EntityKey, int>();
        var configuration       = CreateNavigationConfiguration(routeCreationCounts);
        var screen              = new TestScreen();
        var viewModel           = new GalleryNavigationViewModel(screen, configuration);

        viewModel.NavigateToCommand.Execute("Components").Subscribe();
        viewModel.NavigateToCommand.Execute("Overview").Subscribe();
        viewModel.NavigateToCommand.Execute("Overview").Subscribe();

        routeCreationCounts.GetValueOrDefault("Overview").ShouldBe(1);
        routeCreationCounts.ContainsKey("Components").ShouldBeFalse();
        screen.Router.NavigationStack.Count.ShouldBe(1);
        screen.Router.NavigationStack[0].ShouldBeOfType<TestRouteViewModel>();
    }

    [AvaloniaFact]
    public void Navigation_ViewModel_Diagnostics_Disables_ShowCase_Deferred_Loading_Until_Stopped()
    {
        var oldValue = Environment.GetEnvironmentVariable(
            GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable);
        Environment.SetEnvironmentVariable(
            GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable,
            null);
        GalleryShowCaseRuntimeOptions.ResetDeferredLoadingDisabledOverride();

        var configuration = CreateNavigationConfiguration(new Dictionary<EntityKey, int>());
        var viewModel     = new GalleryNavigationViewModel(new TestScreen(), configuration);

        try
        {
            viewModel.TestNavigatePagesCommand.Execute(TimeSpan.FromMilliseconds(300))
                     .Subscribe();

            GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled.ShouldBeTrue();

            viewModel.StopTestNavigatePagesCommand.Execute()
                     .Subscribe();

            GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled.ShouldBeFalse();
        }
        finally
        {
            Environment.SetEnvironmentVariable(
                GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable,
                oldValue);
            GalleryShowCaseRuntimeOptions.ResetDeferredLoadingDisabledOverride();
        }
    }

    [AvaloniaFact]
    public void Navigation_ViewModel_Dispose_Stops_Diagnostics_And_Resets_ShowCase_Deferred_Loading()
    {
        var oldValue = Environment.GetEnvironmentVariable(
            GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable);
        Environment.SetEnvironmentVariable(
            GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable,
            null);
        GalleryShowCaseRuntimeOptions.ResetDeferredLoadingDisabledOverride();

        var configuration = CreateNavigationConfiguration(new Dictionary<EntityKey, int>());
        var viewModel     = new GalleryNavigationViewModel(new TestScreen(), configuration);

        try
        {
            viewModel.TestNavigatePagesCommand.Execute(TimeSpan.FromMilliseconds(300))
                     .Subscribe();

            GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled.ShouldBeTrue();

            ((IDisposable)viewModel).Dispose();

            GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled.ShouldBeFalse();
        }
        finally
        {
            Environment.SetEnvironmentVariable(
                GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable,
                oldValue);
            GalleryShowCaseRuntimeOptions.ResetDeferredLoadingDisabledOverride();
        }
    }

    [AvaloniaFact]
    public void Navigation_ViewModel_Dispose_Does_Not_Reset_External_ShowCase_Deferred_Loading_Override()
    {
        var oldValue = Environment.GetEnvironmentVariable(
            GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable);
        Environment.SetEnvironmentVariable(
            GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable,
            null);
        GalleryShowCaseRuntimeOptions.ResetDeferredLoadingDisabledOverride();

        var configuration = CreateNavigationConfiguration(new Dictionary<EntityKey, int>());
        var viewModel     = new GalleryNavigationViewModel(new TestScreen(), configuration);

        try
        {
            GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled = true;

            ((IDisposable)viewModel).Dispose();

            GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled.ShouldBeTrue();
        }
        finally
        {
            Environment.SetEnvironmentVariable(
                GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable,
                oldValue);
            GalleryShowCaseRuntimeOptions.ResetDeferredLoadingDisabledOverride();
        }
    }

    [AvaloniaFact]
    public void Workspace_ViewModel_Dispose_Disposes_Navigation_Runtime()
    {
        var oldValue = Environment.GetEnvironmentVariable(
            GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable);
        Environment.SetEnvironmentVariable(
            GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable,
            null);
        GalleryShowCaseRuntimeOptions.ResetDeferredLoadingDisabledOverride();

        var configuration = CreateNavigationConfiguration(new Dictionary<EntityKey, int>());
        var viewModel     = new GalleryWorkspaceViewModel(configuration);

        try
        {
            viewModel.Navigation.TestNavigatePagesCommand.Execute(TimeSpan.FromMilliseconds(300))
                     .Subscribe();

            GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled.ShouldBeTrue();

            ((IDisposable)viewModel).Dispose();

            GalleryShowCaseRuntimeOptions.IsDeferredLoadingDisabled.ShouldBeFalse();
        }
        finally
        {
            Environment.SetEnvironmentVariable(
                GalleryShowCaseRuntimeOptions.DisableDeferredLoadingEnvironmentVariable,
                oldValue);
            GalleryShowCaseRuntimeOptions.ResetDeferredLoadingDisabledOverride();
        }
    }

    [AvaloniaFact]
    public void Workspace_ViewModel_Dispose_Uses_Product_Navigation_Dispose()
    {
        var configuration = CreateNavigationConfiguration(new Dictionary<EntityKey, int>());
        TestDisposableNavigationViewModel? navigation = null;
        var viewModel = new GalleryWorkspaceViewModel(
            configuration,
            screen =>
            {
                navigation = new TestDisposableNavigationViewModel(screen, configuration);
                return navigation;
            });

        ((IDisposable)viewModel).Dispose();

        navigation.ShouldNotBeNull();
        navigation.DisposeCallCount.ShouldBe(1);
    }

    private static GalleryKitConfiguration CreateNavigationConfiguration(
        IDictionary<EntityKey, int> routeCreationCounts, Action<GalleryKitOptions>? configure = null)
    {
        var options = new GalleryKitOptions();
        configure?.Invoke(options);
        options.Navigation.DefaultRoute = "Overview";
        options.Navigation.AddPage("Overview", "Overview");
        options.Navigation.AddGroup("Components", "Components")
               .AddPage("Button", "Button");

        options.Routes.Map(
            "Overview",
            screen => CreateRouteViewModel(routeCreationCounts, "Overview", screen),
            () => new TestRouteView());
        options.Routes.Map(
            "Button",
            screen => CreateRouteViewModel(routeCreationCounts, "Button", screen),
            () => new TestRouteView());

        return options.BuildConfiguration();
    }

    private static TestRouteViewModel CreateRouteViewModel(IDictionary<EntityKey, int> routeCreationCounts,
                                                           EntityKey routeKey,
                                                           IScreen screen)
    {
        routeCreationCounts.TryGetValue(routeKey, out var count);
        routeCreationCounts[routeKey] = count + 1;
        return new TestRouteViewModel(screen);
    }

    private sealed class TestScreen : IScreen
    {
        public RoutingState Router { get; } = new();
    }

    private sealed class TestRouteViewModel : ReactiveObject, IRoutableViewModel
    {
        public string UrlPathSegment => "test";

        public IScreen HostScreen { get; }

        public TestRouteViewModel(IScreen hostScreen)
        {
            HostScreen = hostScreen;
        }
    }

    private sealed class TestRouteView : UserControl, IViewFor<TestRouteViewModel>
    {
        public static readonly StyledProperty<TestRouteViewModel?> ViewModelProperty =
            AvaloniaProperty.Register<TestRouteView, TestRouteViewModel?>(nameof(ViewModel));

        public TestRouteViewModel? ViewModel
        {
            get => GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (TestRouteViewModel?)value;
        }
    }

    private sealed class TestDisposableNavigationViewModel : GalleryNavigationViewModel
    {
        public int DisposeCallCount { get; private set; }

        public TestDisposableNavigationViewModel(IScreen hostScreen, GalleryKitConfiguration configuration)
            : base(hostScreen, configuration)
        {
        }

        public override void Dispose()
        {
            DisposeCallCount++;
            base.Dispose();
        }
    }
}
