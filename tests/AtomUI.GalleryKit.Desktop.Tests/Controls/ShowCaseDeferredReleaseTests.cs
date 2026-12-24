using System.Runtime.CompilerServices;
using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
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
