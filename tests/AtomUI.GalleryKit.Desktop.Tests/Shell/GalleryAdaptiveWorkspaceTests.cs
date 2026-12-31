using AtomUI.GalleryKit.Desktop.Shell;
using AtomUI.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using Shouldly;

namespace AtomUI.GalleryKit.Desktop.Tests.Shell;

public class GalleryAdaptiveWorkspaceTests
{
    [AvaloniaFact]
    public void Content_Host_Resolves_The_New_Scope_On_Reattachment_At_The_Same_Width()
    {
        using var host = new GalleryContentMediaBreakHost { Width = 800 };
        var small = new ThemeConfigBuilder().WithToken("ScreenMDMin", "850").Build();
        var first = new ThemeConfigProvider { Child = host };
        var second = new ThemeConfigProvider { Config = small };
        var window = new Window { Width = 960, Height = 480, Content = new Grid { Children = { first, second } } };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            host.MediaBreakPoint.ShouldBe(MediaBreakPoint.Medium);
            var observed = new List<MediaBreakPoint>();
            host.MediaBreakPointChanged += (_, _) => observed.Add(host.MediaBreakPoint);
            first.Child = null;
            second.Child = host;
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            host.MediaBreakPoint.ShouldBe(MediaBreakPoint.Small);
            first.Config = small;
            first.Config = null;
            Dispatcher.UIThread.RunJobs();
            observed.ShouldBe(new[] { MediaBreakPoint.Small });
            second.Config = null;
            Dispatcher.UIThread.RunJobs();
            host.MediaBreakPoint.ShouldBe(MediaBreakPoint.Medium);
            observed.ShouldBe(new[] { MediaBreakPoint.Small, MediaBreakPoint.Medium });
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Breakpoints_Track_The_Host_Scope_And_Stop_After_Disposal()
    {
        var host = new Border();
        var scope = new ThemeConfigProvider { Child = host };
        var window = new Window { Content = scope };
        try
        {
            window.Show();
            var changes = 0;
            var config = new ThemeConfigBuilder().WithToken("ScreenMDMin", "850").Build();
            using (var resolver = new GalleryMediaBreakPointResolver(host, () => changes++))
            {
                resolver.Resolve(800).ShouldBe(MediaBreakPoint.Medium);
                scope.Config = config;
                Dispatcher.UIThread.RunJobs();
                resolver.Resolve(800).ShouldBe(MediaBreakPoint.Small);
                scope.Config = null;
                Dispatcher.UIThread.RunJobs();
                resolver.Resolve(800).ShouldBe(MediaBreakPoint.Medium);
            }
            changes.ShouldBeGreaterThan(0);
            var afterDispose = changes;
            scope.Config = config;
            Dispatcher.UIThread.RunJobs();
            changes.ShouldBe(afterDispose);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Shared_Edge_Follows_Both_Growth_Ranges_Without_Stealing_Content_Width()
    {
        var page = new Border();
        var sidebar = new Button();
        var workspace = new GalleryAdaptiveWorkspace(sidebar, page);
        var window = new Window { Width = 1300, Height = 500, Content = workspace };
        try
        {
            window.Show();
            foreach (var direction in new[] { FlowDirection.LeftToRight, FlowDirection.RightToLeft })
            {
                workspace.FlowDirection = direction;
                var widths = Enumerable.Range(520, 741);
                foreach (var width in widths.Concat(widths.Reverse()))
                {
                    workspace.Width = width;
                    window.UpdateLayout();
                    var expected = Math.Clamp(width - 608, 0, 64) + Math.Clamp(width - 811, 0, 132);
                    workspace.NavigationWidth.ShouldBe(expected);
                    page.Bounds.Width.ShouldBe(width - expected);
                    sidebar.IsVisible.ShouldBe(expected >= 44);
                    if (sidebar.IsVisible)
                    {
                        sidebar.Bounds.Width.ShouldBe(expected);
                    }
                }
            }
            workspace.Width = 600;
            window.UpdateLayout();
            workspace.OpenOverlay();
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            sidebar.Bounds.Width.ShouldBe(196);
            page.Bounds.Width.ShouldBe(600);
            workspace.CloseOverlay();
            workspace.Width = 1024;
            window.UpdateLayout();
            workspace.ToggleNavigation();
            window.UpdateLayout();
            page.Bounds.Width.ShouldBe(960);
            sidebar.Bounds.Width.ShouldBe(workspace.NavigationWidth);
            workspace.Mode.ShouldBe(GalleryNavigationMode.Icons);
            workspace.ToggleNavigation();
            window.UpdateLayout();
            page.Bounds.Width.ShouldBe(828);
            sidebar.Bounds.Width.ShouldBe(workspace.NavigationWidth);
            workspace.Mode.ShouldBe(GalleryNavigationMode.Expanded);
        }
        finally
        {
            window.Close();
        }
    }
}
