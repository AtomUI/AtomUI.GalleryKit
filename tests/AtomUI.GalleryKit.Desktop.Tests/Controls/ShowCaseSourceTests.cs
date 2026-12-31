using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Controls.DesignTokens;
using AtomUI.GalleryKit.Desktop.SourceCode;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Controls.Presenters;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaEdit;
using AvaloniaEdit.Editing;
using ReactiveUI;
using Shouldly;

namespace AtomUI.GalleryKit.Desktop.Tests.ShowCases.Reading;

public class ShowCaseSourceTests
{
    [AvaloniaFact]
    public void Editor_Gives_The_Gutter_Space_And_Aligns_The_Scrollbar_With_The_Code()
    {
        using var viewer = new GalleryCodeViewer
        {
            CodeText = string.Join("\n", Enumerable.Repeat(new string('x', 180), 42))
        };
        var window = new Window { Content = viewer, Width = 500, Height = 280 };
        try
        {
            window.Show();
            var editor = viewer.GetVisualDescendants().OfType<TextEditor>().Single();
            foreach (var visible in new[] { true, false, true })
            {
                viewer.IsLineNumberColumnVisible = visible;
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                var view = editor.TextArea.TextView;
                var origin = view.TranslatePoint(default, viewer)!.Value;
                var bar = editor.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ScrollBar>()
                    .Single(x => x.Orientation == Avalonia.Layout.Orientation.Horizontal);
                bar.IsVisible.ShouldBeTrue();
                origin.Y.ShouldBeGreaterThanOrEqualTo(12d);
                (viewer.Bounds.Height - editor.Bounds.Bottom).ShouldBeGreaterThanOrEqualTo(12d);
                if (visible)
                {
                    var numbers = editor.TextArea.LeftMargins.OfType<LineNumberMargin>().Single();
                    numbers.TranslatePoint(default, viewer)!.Value.X.ShouldBeGreaterThanOrEqualTo(12d);
                    var separator = editor.TextArea.LeftMargins.Single(DottedLineMargin.IsDottedLineMargin);
                    var end = numbers.TranslatePoint(new Point(numbers.Bounds.Width, 0), viewer)!.Value;
                    (separator.TranslatePoint(default, viewer)!.Value.X - end.X).ShouldBeGreaterThanOrEqualTo(8d);
                }
                else
                {
                    origin.X.ShouldBe(12d);
                }
                bar.TranslatePoint(default, viewer)!.Value.X.ShouldBe(origin.X, 1d);
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Shared_Source_Frame_Clips_All_Tabs_And_Copies_The_Active_Snippet()
    {
        var group = new ShowCaseCodeSnippetGroup("Demo",
        [
            new ShowCaseCodeSnippet("AXAML", "xml", "<Border />", null, 1, 1),
            new ShowCaseCodeSnippet("C#", "csharp", "var answer = 42;", null, 1, 1)
        ]);
        using var source = new GalleryShowCaseSource(group, new ShowCaseCodeSnippetKey("Page", "Examples", 0));
        var scope = new ThemeConfigProvider { Child = source };
        var window = new Window { Content = scope, Width = 620, Height = 300 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var tabs = source.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.TabControl>().Single();
            var frame = tabs.GetVisualParent().ShouldBeOfType<AtomUI.Controls.Primitives.PixelAlignedBorder>();
            frame.IsCornerClippingEnabled.ShouldBeTrue();
            frame.CornerRadius.ShouldBe(new CornerRadius(12));
            frame.BorderThickness.ShouldBe(new Thickness(1));
            var copy = tabs.GetVisualDescendants().OfType<GalleryCopyButton>().Single();
            tabs.Items[1].ShouldBeOfType<AtomUI.Desktop.Controls.TabItem>().Content.ShouldBeNull();
            foreach (var index in new[] { 0, 1, 0 })
            {
                tabs.SelectedIndex = index;
                Dispatcher.UIThread.RunJobs();
                tabs.SelectedContent.ShouldBeOfType<GalleryCodeViewer>().CodeText.ShouldBe(group.Snippets[index].Text);
                copy.Text.ShouldBe(group.Snippets[index].Text);
            }

            var viewer = tabs.SelectedContent.ShouldBeOfType<GalleryCodeViewer>();
            var editor = viewer.GetVisualDescendants().OfType<TextEditor>().Single();
            tabs.HeaderStartEdgePadding.ShouldBe(12);
            tabs.HeaderEndEdgePadding.ShouldBe(10);
            copy.Margin.ShouldBe(new Thickness(6, 4, 0, 4));
            editor.FontSize.ShouldBe(13);
            var search = editor.SearchPanel!;
            source.FlowDirection = Avalonia.Media.FlowDirection.RightToLeft;
            search.Open();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            search.BorderThickness.ShouldBe(new Thickness(1, 0, 1, 1));
            search.FlowDirection.ShouldBe(Avalonia.Media.FlowDirection.RightToLeft);

            scope.Config = new ThemeConfigBuilder()
                .WithDensity(DesignDensity.Compact)
                .WithToken("LineWidth", "3")
                .WithToken("FontSize", "20")
                .Build();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            frame.BorderThickness.ShouldBe(new Thickness(3));
            tabs.HeaderStartEdgePadding.ShouldBe(8);
            copy.Margin.Left.ShouldBeLessThan(6);
            viewer.Padding.ShouldBe(new Thickness(8, 8, 0, 8));
            editor.FontSize.ShouldBe(19);
            search.BorderThickness.ShouldBe(new Thickness(3, 0, 3, 3));
            viewer.Resources["ThemeBorderThickness"].ShouldBe(new Thickness(3));
            viewer.Resources["FontSizeNormal"].ShouldBe(19d);
            tabs.SelectedContent.ShouldBeSameAs(viewer);

            scope.Config = new ThemeConfigBuilder()
                .WithControl(GalleryShowCaseSourceTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("FrameCornerRadius", "17")
                    .WithToken("HeaderEndPadding", "23").Build())
                .WithControl(GalleryCodeViewerTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("CodeFontSize", "16")
                    .WithToken("ColorBgContainer", "#102030")
                    .WithToken("SearchCornerRadius", "0,0,15,15")
                    .WithToken("LineNumbersMargin", "9,0,7,0").Build())
                .Build();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            frame.CornerRadius.ShouldBe(new CornerRadius(17));
            tabs.HeaderEndEdgePadding.ShouldBe(23);
            editor.FontSize.ShouldBe(16);
            viewer.Resources["ThemeBackgroundColor"].ShouldBe(Avalonia.Media.Color.Parse("#102030"));
            search.CornerRadius.ShouldBe(new CornerRadius(0, 0, 15, 15));
            search.Close();
            editor.FlowDirection.ShouldBe(Avalonia.Media.FlowDirection.LeftToRight);
            editor.LineNumbersMargin.ShouldBe(new Thickness(9, 0, 7, 0));
            var separator = editor.TextArea.LeftMargins.Single(DottedLineMargin.IsDottedLineMargin);
            separator.Margin.ShouldBe(editor.LineNumbersMargin);

            scope.Config = null;
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            frame.BorderThickness.ShouldBe(new Thickness(1));
            tabs.HeaderStartEdgePadding.ShouldBe(12);
            frame.CornerRadius.ShouldBe(new CornerRadius(12));
            tabs.HeaderEndEdgePadding.ShouldBe(10);
            viewer.Padding.ShouldBe(new Thickness(12, 12, 0, 12));
            editor.FontSize.ShouldBe(13);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task Inline_And_Zoom_Use_The_Declaration_Key_And_Browsing_Does_Not_Requery()
    {
        var provider = new Snippets();
        var options = new GalleryKitOptions();
        options.Navigation.DefaultRoute = "Demo";
        options.Navigation.AddPage("Demo", "Demo");
        options.Routes.Map("Demo", screen => new PageModel(screen), () => new Page());
        options.SourceCodeDisplay.IsEnabled = true;
        options.SourceCodeDisplay.SnippetProvider = provider;
        var config = options.BuildConfiguration();
        using var registration = GalleryKitConfigurationProvider.Register(Application.Current!, config);
        var item = new ShowCaseItem { Title = "Selected", SourceKey = "edit", Content = new TextBox() };
        var panel = new ShowCasePanel
        {
            Name = "Examples",
            IsScrollEnabled = false,
            Children = { new ShowCaseItem { IsVisible = false }, new Border(), item, new ShowCaseItem() }
        };
        var explorer = new ShowCaseExplorer { Examples = panel, IsFocusMode = true, IsFocusSourceEnabled = true };
        var host = new ShowCaseZoomOverlayHost { PageContent = new Page { Content = explorer } };
        var drawerHost = new GalleryShowCaseCodeDrawerHost(config) { PageContent = host };
        var scope = new ThemeConfigProvider { Child = drawerHost };
        var window = new Window { Content = scope, Width = 920, Height = 680 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var expected = new ShowCaseCodeSnippetKey(typeof(Page).FullName!, "Examples", 1, "edit");
            provider.Requests.ShouldBe(new[] { expected });
            var source = explorer.FocusSource.ShouldNotBeNull();
            var presenter = source.GetVisualParent().ShouldBeOfType<ContentPresenter>();
            presenter.Margin.ShouldBe(new Thickness(0, 14, 0, 0));
            scope.Config = new ThemeConfigBuilder().WithDensity(DesignDensity.Compact).Build();
            Dispatcher.UIThread.RunJobs();
            presenter.Margin.ShouldBe(new Thickness(0, 8, 0, 0));
            scope.Config = new ThemeConfigBuilder().WithToken("SizeUnit", "6").Build();
            Dispatcher.UIThread.RunJobs();
            presenter.Margin.ShouldBe(new Thickness(0, 21, 0, 0));
            scope.Config = null;
            Dispatcher.UIThread.RunJobs();
            presenter.Margin.ShouldBe(new Thickness(0, 14, 0, 0));
            for (var i = 0; i < 10; i++)
            {
                explorer.IsFocusMode = !explorer.IsFocusMode;
                window.UpdateLayout();
            }
            provider.Requests.Count.ShouldBe(1);
            explorer.FocusSource.ShouldBeSameAs(source);

            ShowCaseCodeSnippetKey? requested = null;
            item.SourceCodeRequested += (_, e) => requested = e.Key;
            var trigger = item.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_ZoomButton");
            trigger.Focus().ShouldBeTrue();
            item.RaiseEvent(new ShowCaseZoomRequestedEventArgs(ShowCaseItem.ZoomRequestedEvent, item, item.Title, null));
            Dispatcher.UIThread.RunJobs();
            var overlay = host.GetVisualDescendants().OfType<ShowCaseZoomOverlay>().Single();
            var action = overlay.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_ShowSourceButton");
            // Hit testing and the visual transform must refer to the same frame after the opening transition.
            var overlayRoot = overlay.GetVisualDescendants().OfType<Border>()
                .Single(b => b.Name == "PART_RootBorder" && b.TemplatedParent == overlay);
            for (var attempt = 0; attempt < 100 && overlayRoot.RenderTransform?.Value.IsIdentity == false; attempt++)
            {
                await Task.Delay(16);
                Dispatcher.UIThread.RunJobs();
            }
            window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick(2);
            action.IsEffectivelyVisible.ShouldBeTrue();
            var point = action.TranslatePoint(new Point(action.Bounds.Width / 2, action.Bounds.Height / 2), window)!.Value;
            var target = (window.InputHitTest(point) as Visual).ShouldNotBeNull();
            (target == action || target.GetVisualAncestors().Contains(action)).ShouldBeTrue(
                $"Expected the source action at {point}, hit {string.Join(" -> ", target.GetSelfAndVisualAncestors().OfType<Control>().Select(c => c.GetType().Name + c.Name))}.");
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            requested.ShouldBe(expected);
            Dispatcher.UIThread.RunJobs();
            var drawer = drawerHost.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.Drawer>().Single();
            drawer.IsOpen.ShouldBeTrue();
            drawer.ContentPadding.ShouldBe(new Thickness(8, 1, 1, 1));
            scope.Config = new ThemeConfigBuilder().WithToken("LineWidth", "3").Build();
            Dispatcher.UIThread.RunJobs();
            drawer.ContentPadding.ShouldBe(new Thickness(8, 3, 3, 3));
            scope.Config = null;
            item.IsZoomed.ShouldBeTrue();
            window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            window.KeyRelease(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            Dispatcher.UIThread.RunJobs();
            drawer.IsOpen.ShouldBeFalse();
            item.IsZoomed.ShouldBeTrue();
            action.IsFocused.ShouldBeTrue();
            window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            window.KeyRelease(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            Dispatcher.UIThread.RunJobs();
            item.IsZoomed.ShouldBeFalse();
            trigger.IsFocused.ShouldBeTrue();
            item.IsSourceCodeEnabled = false;
            explorer.FocusSource.ShouldBeNull();
            item.IsCodeActionVisible.ShouldBeFalse();
            presenter.IsVisible.ShouldBeFalse();
            window.Content = null;
            explorer.FocusSource.ShouldBeNull();
        }
        finally
        {
            window.Close();
        }
    }

    private sealed class Page : GalleryReactiveUserControl<PageModel>;

    private sealed class PageModel(IScreen screen) : ReactiveObject, IRoutableViewModel
    {
        public IScreen HostScreen => screen;
        public string? UrlPathSegment => "Demo";
    }

    private sealed class Snippets : IShowCaseCodeSnippetProvider
    {
        public List<ShowCaseCodeSnippetKey> Requests { get; } = [];

        public bool TryGetSnippetGroup(ShowCaseCodeSnippetKey key, out ShowCaseCodeSnippetGroup group)
        {
            Requests.Add(key);
            group = new ShowCaseCodeSnippetGroup("Demo", [new ShowCaseCodeSnippet("AXAML", "xml", "<Border />", null, 1, 1)]);
            return true;
        }
    }
}
