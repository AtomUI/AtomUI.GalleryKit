using System.Runtime.CompilerServices;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Shouldly;

namespace AtomUI.GalleryKit.Desktop.Tests.Controls;

public class ShowCaseDeferredReleaseTests
{
    private const double ContentHeight = 400;

    [AvaloniaFact]
    public void Content_Far_From_The_Viewport_Is_Released_At_Its_Height_And_Built_Again_When_It_Returns()
    {
        var built = new List<WeakReference>();
        var page  = CreatePage(10, built);
        try
        {
            page.Show();
            var first = page.Items[0];
            first.IsDeferredContentMaterialized.ShouldBeTrue();
            var firstHeight = first.Bounds.Height;
            var firstContent = WeakContentOf(first);
            var builtBefore  = built.Count;

            page.ScrollToEnd();

            first.IsDeferredContentMaterialized.ShouldBeFalse();
            first.Content.ShouldBeNull();
            first.IsDeferredPlaceholderVisible.ShouldBeTrue();
            first.Bounds.Height.ShouldBe(firstHeight);
            page.Items[^1].IsDeferredContentMaterialized.ShouldBeTrue();
            page.Items.Count(item => item.IsDeferredContentMaterialized).ShouldBeLessThan(page.Items.Count);

            CollectGarbage();
            firstContent.IsAlive.ShouldBeFalse();

            page.ScrollToStart();

            first.IsDeferredContentMaterialized.ShouldBeTrue();
            first.Content.ShouldNotBeNull();
            built.Count.ShouldBeGreaterThan(builtBefore);
            first.Bounds.Height.ShouldBe(firstHeight);
            page.Items[^1].IsDeferredContentMaterialized.ShouldBeFalse();
        }
        finally
        {
            page.Close();
        }
    }

    [AvaloniaFact]
    public void Content_The_User_Pressed_And_Items_That_Opt_Out_Keep_Their_Content()
    {
        var page = CreatePage(10, [], initialCount: 3);
        try
        {
            page.Show();
            var pressed  = page.Items[0];
            var optedOut = page.Items[1];
            var released = page.Items[2];
            optedOut.IsDeferredContentReleaseEnabled = false;
            released.IsDeferredContentMaterialized.ShouldBeTrue();
            var pressedContent  = pressed.Content.ShouldNotBeNull();
            var optedOutContent = optedOut.Content.ShouldNotBeNull();

            var center = pressed.TranslatePoint(new Point(pressed.Bounds.Width / 2, ContentHeight / 2), page.Window)
                                .ShouldNotBeNull();
            page.Window.MouseDown(center, MouseButton.Left);
            page.Window.MouseUp(center, MouseButton.Left);

            page.ScrollToEnd();

            pressed.Content.ShouldBeSameAs(pressedContent);
            optedOut.Content.ShouldBeSameAs(optedOutContent);
            released.IsDeferredContentMaterialized.ShouldBeFalse();
        }
        finally
        {
            page.Close();
        }
    }

    [AvaloniaFact]
    public void Nothing_Is_Released_Before_The_Viewport_Moves_Or_While_Release_Is_Disabled()
    {
        new ShowCasePanel().IsDeferredContentReleaseEnabled.ShouldBeFalse();
        var page = CreatePage(10, [], initialCount: 10);
        try
        {
            page.Show();
            page.Items.ShouldAllBe(item => item.IsDeferredContentMaterialized);

            page.Panel.IsDeferredContentReleaseEnabled = false;
            page.ScrollToEnd();
            page.Items.ShouldAllBe(item => item.IsDeferredContentMaterialized);

            page.Panel.IsDeferredContentReleaseEnabled = true;
            page.Pump();
            page.Items[0].IsDeferredContentMaterialized.ShouldBeFalse();
            page.Items[^1].IsDeferredContentMaterialized.ShouldBeTrue();
        }
        finally
        {
            page.Close();
        }
    }

    [AvaloniaFact]
    public void Releasing_Short_And_Mixed_Rows_Preserves_The_Extent_And_Last_Card()
    {
        var page = CreatePage(24, [], initialCount: 24);
        page.Panel.MaxColumns = 2;
        for (var i = 0; i < page.Items.Count; i++)
        {
            var height = i % 4 == 3 ? 240 : 32;
            page.Items[i].DeferredContentTemplate = new FuncDataTemplate<object>((_, _) => new Border { Height = height });
        }
        page.Items[0].BadgeText = "New";
        try
        {
            page.Show();
            var extent = page.ScrollViewer.Extent.Height;
            var first = page.Items[0];
            var height = first.Bounds.Height;
            var slot = first.GetVisualDescendants().OfType<Grid>().Single(grid => grid.Name == "PART_Preview");
            var slotHeight = slot.Bounds.Height;
            page.ScrollToEnd();
            first.IsDeferredContentMaterialized.ShouldBeFalse();
            first.Bounds.Height.ShouldBe(height);
            slot.Bounds.Height.ShouldBe(slotHeight);
            page.ScrollViewer.Extent.Height.ShouldBe(extent);
            page.ScrollViewer.Offset.Y.ShouldBe(extent - page.ScrollViewer.Viewport.Height, 1);
            var last = page.Items[^1];
            last.TranslatePoint(new Point(0, last.Bounds.Height), page.ScrollViewer)!.Value.Y
                .ShouldBe(page.ScrollViewer.Viewport.Height, 1);
            page.ScrollToStart();
            first.IsDeferredContentMaterialized.ShouldBeTrue();
            first.Bounds.Height.ShouldBe(height);
        }
        finally
        {
            page.Close();
        }
    }

    [AvaloniaFact]
    public void The_Built_In_Viewer_Loads_And_Releases_In_Both_Directions()
    {
        var page = CreatePage(18, []);
        page.ScrollViewer.Content = null;
        page.Panel.IsScrollEnabled = true;
        page.Window.Content = page.Panel;
        try
        {
            page.Show();
            var viewer = page.Panel.GetVisualDescendants().OfType<ScrollViewer>().First();
            var first = page.Items[0];
            var last = page.Items[^1];
            first.IsDeferredContentMaterialized.ShouldBeTrue();
            last.IsDeferredContentMaterialized.ShouldBeFalse();
            viewer.Offset = new Vector(0, viewer.ScrollBarMaximum.Y);
            page.Pump();
            last.IsDeferredContentMaterialized.ShouldBeTrue();
            first.IsDeferredContentMaterialized.ShouldBeFalse();
            viewer.Offset = default;
            page.Pump();
            first.IsDeferredContentMaterialized.ShouldBeTrue();
            last.IsDeferredContentMaterialized.ShouldBeFalse();
        }
        finally
        {
            page.Close();
        }
    }

    [AvaloniaFact]
    public void Switching_Scroll_Hosts_Observes_Only_The_Current_Layout()
    {
        var page = CreatePage(12, []);
        try
        {
            page.Show();
            page.ScrollToEnd();
            page.Items[0].IsDeferredContentMaterialized.ShouldBeFalse();
            page.ScrollViewer.Content = null;
            page.Panel.IsScrollEnabled = true;
            page.Window.Content = page.Panel;
            page.Pump();
            page.Items[0].IsDeferredContentMaterialized.ShouldBeTrue();
            var viewer = page.Panel.GetVisualDescendants().OfType<ScrollViewer>().First();
            viewer.Offset = new Vector(0, viewer.ScrollBarMaximum.Y);
            page.Pump();
            page.Items[0].IsDeferredContentMaterialized.ShouldBeFalse();
            page.Items[^1].IsDeferredContentMaterialized.ShouldBeTrue();

            page.Window.Content = null;
            page.Panel.IsScrollEnabled = false;
            page.ScrollViewer.Content = page.Panel;
            page.Window.Content = page.ScrollViewer;
            page.ScrollToStart();
            page.Items[0].IsDeferredContentMaterialized.ShouldBeTrue();
            page.ScrollToEnd();
            page.Items[0].IsDeferredContentMaterialized.ShouldBeFalse();
            page.Items[^1].IsDeferredContentMaterialized.ShouldBeTrue();
        }
        finally
        {
            page.Close();
        }
    }

    [AvaloniaFact]
    public void Replacing_Content_Does_Not_Retain_The_Template_Instance()
    {
        var item = CreateItem(0, []);
        var replacement = new Border { DataContext = "Replacement" };
        var reference = ReplaceContent(item, replacement);
        CollectGarbage();
        reference.IsAlive.ShouldBeFalse();
        item.DataContext = "Updated";
        replacement.DataContext.ShouldBe("Replacement");
        item.ReleaseDeferredContent().ShouldBeFalse();
        item.MaterializeDeferredContent();
        item.Content.ShouldBeSameAs(replacement);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ReplaceContent(ShowCaseItem item, Control replacement)
    {
        item.MaterializeDeferredContent();
        var reference = WeakContentOf(item);
        item.Content = replacement;
        return reference;
    }

    private static TestPage CreatePage(int count, List<WeakReference> built, int initialCount = 1)
    {
        var items = Enumerable.Range(0, count).Select(index => CreateItem(index, built)).ToList();
        var panel = new ShowCasePanel
        {
            Name                            = "ExamplesContent",
            LayoutMode                      = ShowCaseLayoutMode.Rows,
            MaxColumns                      = 1,
            ContentMargin                   = new Thickness(0),
            IsScrollEnabled                 = false,
            IsDeferredLoadingEnabled        = true,
            InitialDeferredLoadItemCount    = initialCount,
            DeferredLoadBatchSize           = 2,
            DeferredLoadViewportBuffer      = 0,
            IsDeferredContentReleaseEnabled = true,
            DeferredReleaseViewportBuffer   = 600
        };
        foreach (var item in items)
        {
            panel.Children.Add(item);
        }

        var scrollViewer = new ScrollViewer { Content = panel };
        var window       = new Window { Width = 800, Height = 600, Content = scrollViewer };
        return new TestPage(window, scrollViewer, panel, items);
    }

    private static ShowCaseItem CreateItem(int index, List<WeakReference> built)
    {
        return new ShowCaseItem
        {
            Title                    = $"Example {index}",
            IsDeferredContentEnabled = true,
            DeferredContentTemplate  = new FuncDataTemplate<object>((_, _) => CreateContent(built))
        };
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Control CreateContent(List<WeakReference> built)
    {
        var content = new Border { Height = ContentHeight, Background = Avalonia.Media.Brushes.Transparent };
        built.Add(new WeakReference(content));
        return content;
    }

    // Kept out of the test frame so that no temporary of the test roots the content.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference WeakContentOf(ShowCaseItem item) => new(item.Content);

    private static void CollectGarbage()
    {
        for (var i = 0; i < 3; i++)
        {
            // The compositor keeps the removed visuals until it renders the next frame.
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        GC.Collect();
    }

    private sealed record TestPage(Window Window, ScrollViewer ScrollViewer, ShowCasePanel Panel, List<ShowCaseItem> Items)
    {
        public void Show()
        {
            Window.Show();
            Pump();
        }

        public void ScrollToEnd()
        {
            ScrollViewer.Offset = new Vector(0, ScrollViewer.Extent.Height);
            Pump();
        }

        public void ScrollToStart()
        {
            ScrollViewer.Offset = default;
            Pump();
        }

        // Each viewport pass builds or releases one batch and queues the next.
        public void Pump()
        {
            for (var i = 0; i < 20; i++)
            {
                Window.UpdateLayout();
                Dispatcher.UIThread.RunJobs();
            }
        }

        public void Close() => Window.Close();
    }
}
