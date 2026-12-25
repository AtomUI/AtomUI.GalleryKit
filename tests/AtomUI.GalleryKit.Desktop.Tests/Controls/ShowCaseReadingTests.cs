using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Shouldly;

namespace AtomUI.GalleryKit.Desktop.Tests.Controls;

public class ShowCaseReadingTests
{
    [AvaloniaFact]
    public void Direct_Focus_On_A_Late_Card_Does_Not_Construct_The_Page_Or_Consume_Hidden_Slots()
    {
        var created = new List<int>();
        var panel = new ShowCasePanel
        {
            IsDeferredLoadingEnabled = true, InitialDeferredLoadItemCount = 1,
            MaxColumns = 1, DeferredLoadViewportBuffer = 0
        };
        for (var i = 0; i < 100; i++)
        {
            var index = i;
            panel.Children.Add(new ShowCaseItem
            {
                IsVisible = index != 0, IsDeferredContentEnabled = true, DeferredPlaceholderHeight = 320,
                DeferredContentTemplate = new FuncDataTemplate<object>((_, _) =>
                {
                    created.Add(index);
                    return new Border { Height = 320 };
                })
            });
        }
        var explorer = new ShowCaseExplorer { Examples = panel, SelectedIndex = 88, IsFocusMode = true };
        var window = new Window { Content = explorer, Width = 780, Height = 480 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            explorer.ExampleCount.ShouldBe(99);
            created.ShouldBe(new[] { 88 });
            var list = explorer.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.ListBox>().Single();
            list.SelectedIndex.ShouldBe(87);
            var selectedRow = list.ContainerFromIndex(87).ShouldNotBeNull();
            var top = selectedRow.TranslatePoint(default, list)!.Value.Y;
            top.ShouldBeGreaterThanOrEqualTo(0);
            top.ShouldBeLessThan(list.Bounds.Height);
            explorer.SelectedIndex = 90;
            explorer.SelectedIndex = 88;
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            created.ShouldBe(new[] { 88, 90 });
            explorer.IsFocusMode = false;
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            created.ShouldContain(1);
            created.ShouldNotContain(0);
            created.Count.ShouldBeLessThan(10);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Returning_To_Browse_Restores_The_Offset_After_Short_Focus_Content()
    {
        var panel = new ShowCasePanel { MaxColumns = 1, IsScrollEnabled = false };
        for (var i = 0; i < 10; i++)
        {
            panel.Children.Add(new ShowCaseItem { Content = new Border { Height = 180, Background = Brushes.Blue } });
        }
        var explorer = new ShowCaseExplorer { Examples = panel };
        var viewer = new ScrollViewer { Content = explorer };
        var window = new Window { Content = viewer, Width = 840, Height = 440 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var item = (ShowCaseItem)panel.Children[4];
            var content = (Border)item.Content!;
            var point = content.TranslatePoint(new Point(60, 80), window)!.Value;
            viewer.Offset = new Vector(0, point.Y - 160);
            window.UpdateLayout();
            var initial = viewer.Offset.Y;
            initial.ShouldBeGreaterThan(400);
            var target = content.TranslatePoint(new Point(60, 80), window)!.Value;
            window.MouseDown(target, MouseButton.Left);
            window.MouseUp(target, MouseButton.Left);
            explorer.SelectedItem.ShouldBeSameAs(item);
            explorer.IsFocusMode = true;
            window.UpdateLayout();
            viewer.Offset.Y.ShouldBeLessThan(initial);
            explorer.IsFocusMode = false;
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            viewer.Offset.Y.ShouldBe(initial, 1);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Scrolling_Within_A_Tall_Focused_Card_Takes_Precedence_Over_The_Old_Browse_Offset()
    {
        var panel = new ShowCasePanel
        {
            IsScrollEnabled = false, MaxColumns = 1,
            Children = { new ShowCaseItem { Content = new Border { Height = 1550 } }, new ShowCaseItem() }
        };
        var explorer = new ShowCaseExplorer { Examples = panel };
        var viewer = new ScrollViewer { Content = explorer };
        var window = new Window { Content = viewer, Width = 840, Height = 500 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            viewer.Offset = new Vector(0, 120);
            window.UpdateLayout();
            explorer.IsFocusMode = true;
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            viewer.Offset.Y.ShouldBe(120, 1);
            viewer.Offset = new Vector(0, 675);
            window.UpdateLayout();
            explorer.IsFocusMode = false;
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            viewer.Offset.Y.ShouldBe(675, 1);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Selecting_Another_Tall_Card_Starts_Below_The_Sticky_Tools_In_Both_Modes()
    {
        var second = new ShowCaseItem { Content = new Border { Height = 1500 } };
        var panel = new ShowCasePanel
        {
            IsScrollEnabled = false, MaxColumns = 1,
            Children = { new ShowCaseItem { Content = new Border { Height = 1400 } }, second }
        };
        var explorer = new ShowCaseExplorer { Examples = panel };
        var host = new GalleryStickyTabsHost
        {
            Header = new Border { Height = 100 }, StickyContent = new Border { Height = 40 }, Content = explorer
        };
        var window = new Window { Content = host, Width = 840, Height = 500 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var viewer = host.GetVisualDescendants().OfType<ScrollViewer>().First();
            var tabs = viewer.GetVisualDescendants().OfType<GalleryStickyTabsPanel>().Single();
            var toolbarHeight = tabs.Children[tabs.StickyIndex].Bounds.Height;
            toolbarHeight.ShouldBeGreaterThan(0);
            viewer.Offset = new Vector(0, 675);
            Layout();
            explorer.IsFocusMode = true;
            Layout();
            viewer.Offset.Y.ShouldBe(675, 1);
            var list = explorer.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.ListBox>().Single();
            list.SelectedIndex = 1;
            Layout();
            second.TranslatePoint(default, viewer)!.Value.Y.ShouldBe(toolbarHeight, 1);
            explorer.IsFocusMode = false;
            Layout();
            second.TranslatePoint(default, viewer)!.Value.Y.ShouldBe(toolbarHeight, 1);

            void Layout()
            {
                window.UpdateLayout();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Focused_Index_Tracks_Inherited_Visibility_Without_Renumbering_The_Declaration()
    {
        var first = new ShowCaseItem();
        first.Bind(Visual.IsVisibleProperty, new Avalonia.Data.ReflectionBinding(nameof(Filter.IsAvailable)));
        var second = new ShowCaseItem();
        var last = new ShowCaseItem();
        var panel = new ShowCasePanel { Children = { first, new Border(), second, last } };
        var explorer = new ShowCaseExplorer
        {
            DataContext = new Filter(false), Examples = panel, IsFocusMode = true, SelectedIndex = 1
        };
        var window = new Window { Content = explorer, Width = 840, Height = 500 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var list = explorer.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.ListBox>().Single();
            explorer.ExampleCount.ShouldBe(2);
            first.IsAttachedToVisualTree().ShouldBeFalse();
            explorer.SelectedItem.ShouldBeSameAs(second);
            list.SelectedIndex.ShouldBe(0);
            list.SelectedIndex = 1;
            explorer.SelectedIndex.ShouldBe(2);
            explorer.SelectedItem.ShouldBeSameAs(last);
            explorer.DataContext = new Filter(true);
            explorer.ExampleCount.ShouldBe(3);
            list.SelectedIndex.ShouldBe(2);
            explorer.DataContext = new Filter(false);
            explorer.ExampleCount.ShouldBe(2);
            explorer.SelectedIndex.ShouldBe(2);
            explorer.IsFocusMode = false;
            window.UpdateLayout();
            explorer.IsFocusMode = true;
            window.UpdateLayout();
            explorer.ExampleCount.ShouldBe(2);
            explorer.SelectedItem.ShouldBeSameAs(last);
        }
        finally
        {
            window.Close();
        }
    }

    private sealed record Filter(bool IsAvailable);

    [AvaloniaFact]
    public void Switching_Reading_Mode_Does_Not_Detach_The_Current_Example()
    {
        var input = new TextBox { Text = "Draft" };
        var active = new ShowCaseItem { Content = input };
        var panel = new ShowCasePanel { Children = { new ShowCaseItem(), active, new ShowCaseItem() } };
        var explorer = new ShowCaseExplorer { Examples = panel, SelectedIndex = 1 };
        var window = new Window { Content = explorer, Width = 800, Height = 600 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            input.IsAttachedToVisualTree().ShouldBeTrue();
            var detaches = 0;
            input.DetachedFromVisualTree += (_, _) => detaches++;
            for (var i = 0; i < 20; i++)
            {
                explorer.IsFocusMode = !explorer.IsFocusMode;
                window.UpdateLayout();
            }
            detaches.ShouldBe(0);
            active.Content.ShouldBeSameAs(input);
            input.Text.ShouldBe("Draft");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Hiding_The_Selection_Prefers_Its_Successor_And_Restoring_Does_Not_Steal_Selection()
    {
        var first = new ShowCaseItem();
        var middle = new ShowCaseItem();
        var last = new ShowCaseItem();
        var panel = new ShowCasePanel { Children = { first, middle, last } };
        var explorer = new ShowCaseExplorer { Examples = panel, SelectedIndex = 1, IsFocusMode = true };
        var window = new Window { Content = explorer, Width = 840, Height = 600 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            middle.IsVisible = false;
            explorer.SelectedItem.ShouldBeSameAs(last);
            explorer.SelectedIndex.ShouldBe(2);
            middle.IsVisible = true;
            explorer.SelectedItem.ShouldBeSameAs(last);
            explorer.SelectedIndex.ShouldBe(2);
            last.IsVisible = false;
            explorer.SelectedItem.ShouldBeSameAs(middle);
            middle.IsVisible = false;
            first.IsVisible = false;
            explorer.SelectedItem.ShouldBeNull();
            first.IsVisible = true;
            explorer.SelectedItem.ShouldBeSameAs(first);
        }
        finally
        {
            window.Close();
        }
    }
}
