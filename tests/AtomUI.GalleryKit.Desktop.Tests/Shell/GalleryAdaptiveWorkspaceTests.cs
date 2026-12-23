using AtomUI.GalleryKit.Desktop.Shell;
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
