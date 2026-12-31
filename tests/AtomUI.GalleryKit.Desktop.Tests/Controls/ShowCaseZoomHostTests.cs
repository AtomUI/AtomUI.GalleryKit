using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Shouldly;

namespace AtomUI.GalleryKit.Desktop.Tests.Controls;

public class ShowCaseZoomHostTests
{
    [AvaloniaFact]
    public void Zoom_Transitions_Respect_Initial_And_Live_Motion_Preferences()
    {
        var overlay = new ShowCaseZoomOverlay { IsOpen = true };
        var scope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder().WithToken("EnableMotion", "false").Build(),
            Child = overlay
        };
        var window = new Window { Content = scope, Width = 720, Height = 480 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var root = overlay.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_RootBorder");
            root.Transitions.ShouldBeNull();
            root.IsVisible.ShouldBeTrue();
            root.Opacity.ShouldBe(1);
            scope.Config = new ThemeConfigBuilder().WithToken("EnableMotion", "true").Build();
            Dispatcher.UIThread.RunJobs();
            root.Transitions.ShouldNotBeNull().Count.ShouldBe(2);
            overlay.IsMotionEnabled = false;
            root.Transitions.ShouldBeNull();
            overlay.ClearValue(ShowCaseZoomOverlay.IsMotionEnabledProperty);
            root.Transitions.ShouldNotBeNull().Count.ShouldBe(2);
            overlay.IsOpen = false;
            root.Transitions.ShouldBeNull();
            root.IsVisible.ShouldBeFalse();
            overlay.IsOpen = true;
            root.Transitions.ShouldNotBeNull().Count.ShouldBe(2);
            scope.Config = new ThemeConfigBuilder().WithToken("EnableMotion", "false").Build();
            Dispatcher.UIThread.RunJobs();
            root.Transitions.ShouldBeNull();
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Only_An_Accepted_Request_Borrows_The_Original_Visual_And_Keeps_Logical_Scope()
    {
        var input = new TextBox { Text = "Draft" };
        var first = new ShowCaseItem
        {
            Title = "Sample", Content = input, DataContext = new object(),
            ZoomContentLayout = ShowCaseZoomContentLayout.Stretch
        };
        var second = new ShowCaseItem { Content = new Border(), IsZoomEnabled = false };
        var host = new ShowCaseZoomOverlayHost { PageContent = new StackPanel { Children = { first, second } } };
        var window = new Window { Content = host, Width = 520, Height = 420 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var overlay = host.GetVisualDescendants().OfType<ShowCaseZoomOverlay>().Single();
            Request(second).ShouldBeFalse();
            second.IsZoomed.ShouldBeFalse();
            second.IsZoomEnabled = true;
            for (var i = 0; i < 3; i++)
            {
                Request(first).ShouldBeTrue();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                first.IsZoomed.ShouldBeTrue();
                first.Content.ShouldBeNull();
                Request(second).ShouldBeFalse();
                second.IsZoomed.ShouldBeFalse();
                input.Parent.ShouldBeSameAs(first);
                input.DataContext.ShouldBeSameAs(first.DataContext);
                var stage = input.GetVisualParent().ShouldBeOfType<ShowCaseZoomStagePanel>();
                stage.Bounds.Height.ShouldBeGreaterThan(0);
                input.Bounds.Size.ShouldBe(stage.Bounds.Size);
                input.Text = "Edited";
                Escape(overlay);
                first.IsZoomed.ShouldBeFalse();
                first.Content.ShouldBeSameAs(input);
                input.Text.ShouldBe("Edited");
                overlay.StageContent.ShouldBeNull();
            }

            Request(first).ShouldBeTrue();
            host.PageContent = null;
            Dispatcher.UIThread.RunJobs();
            first.IsZoomed.ShouldBeFalse();
            first.Content.ShouldBeSameAs(input);
            overlay.IsOpen.ShouldBeFalse();
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Escape_Consumed_By_A_Nested_Control_Does_Not_Exit_Zoom()
    {
        var editor = new TextBox();
        var item = new ShowCaseItem { Content = editor };
        var host = new ShowCaseZoomOverlayHost { PageContent = item };
        var window = new Window { Content = host };
        try
        {
            window.Show();
            Request(item).ShouldBeTrue();
            Dispatcher.UIThread.RunJobs();
            editor.KeyDown += (_, e) => e.Handled = true;
            Escape(editor);
            item.IsZoomed.ShouldBeTrue();
            window.Content = null;
            item.IsZoomed.ShouldBeFalse();
            item.Content.ShouldBeSameAs(editor);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Reentrant_Visibility_Change_During_Transfer_Returns_Content()
    {
        var preview = new Border();
        var item = new ShowCaseItem { Content = preview };
        var host = new ShowCaseZoomOverlayHost { PageContent = item };
        var window = new Window { Content = host };
        try
        {
            window.Show();
            item.PropertyChanged += (_, e) =>
            {
                if (e.Property == ShowCaseItem.IsZoomedProperty && item.IsZoomed)
                {
                    item.IsVisible = false;
                }
            };
            Request(item).ShouldBeFalse();
            item.IsZoomed.ShouldBeFalse();
            item.Content.ShouldBeSameAs(preview);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Reapplying_The_Overlay_Template_Moves_The_Preview_Or_Returns_It_When_No_Stage_Remains()
    {
        var preview = new Border();
        var item = new ShowCaseItem { Content = preview };
        var host = new ShowCaseZoomOverlayHost { PageContent = item };
        var window = new Window { Content = host };
        try
        {
            window.Show();
            var overlay = host.GetVisualDescendants().OfType<ShowCaseZoomOverlay>().Single();
            Request(item).ShouldBeTrue();
            var stage = new ShowCaseZoomStagePanel { Name = "PART_StagePanel" };
            overlay.Template = new FuncControlTemplate<ShowCaseZoomOverlay>((_, scope) =>
            {
                scope.Register("PART_StagePanel", stage);
                return stage;
            });
            overlay.ApplyTemplate();
            preview.GetVisualParent().ShouldBeSameAs(stage);
            preview.Parent.ShouldBeSameAs(item);
            overlay.Template = new FuncControlTemplate<ShowCaseZoomOverlay>((_, _) => new Border());
            overlay.ApplyTemplate();
            item.Content.ShouldBeSameAs(preview);
            item.IsZoomed.ShouldBeFalse();
            Request(item).ShouldBeFalse();
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Failed_Preview_Initialization_Returns_Content_And_Allows_Retry()
    {
        var preview = new Border();
        var item = new ShowCaseItem { Content = preview };
        var host = new ShowCaseZoomOverlayHost { PageContent = item };
        var window = new Window { Content = host };
        try
        {
            window.Show();
            item.PropertyChanged += RejectPreview;
            Should.Throw<InvalidOperationException>(() => Request(item));
            item.PropertyChanged -= RejectPreview;
            item.Content.ShouldBeSameAs(preview);
            item.IsZoomed.ShouldBeFalse();
            Request(item).ShouldBeTrue();
            var replacement = new Border();
            item.Content = replacement;
            Escape(host.GetVisualDescendants().OfType<ShowCaseZoomOverlay>().Single());
            item.Content.ShouldBeSameAs(replacement);
            preview.Parent.ShouldBeNull();
        }
        finally
        {
            window.Close();
        }

        void RejectPreview(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == ShowCaseItem.IsZoomedProperty && item.IsZoomed)
            {
                throw new InvalidOperationException("Preview initialization failed.");
            }
        }
    }

    [AvaloniaFact]
    public void Zooming_The_Last_Item_Reserves_Its_Slot_And_Keeps_The_Trigger_In_View()
    {
        var preview = new Border { Height = 350 };
        var item = new ShowCaseItem { Content = preview };
        var panel = new ShowCasePanel
        {
            IsScrollEnabled = false, MaxColumns = 1,
            Children = { new ShowCaseItem { Height = 900 }, item }
        };
        var viewer = new ScrollViewer { Content = panel };
        var host = new ShowCaseZoomOverlayHost { PageContent = viewer };
        var window = new Window { Width = 800, Height = 500, Content = host };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            viewer.Offset = new Vector(0, viewer.ScrollBarMaximum.Y);
            window.UpdateLayout();
            var button = item.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_ZoomButton");
            button.Focus().ShouldBeTrue();
            var before = viewer.Offset;
            var point = button.TranslatePoint(default, window);
            Request(item).ShouldBeTrue();
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            viewer.Offset.ShouldBe(before);
            Escape(host.GetVisualDescendants().OfType<ShowCaseZoomOverlay>().Single());
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            button.IsFocused.ShouldBeTrue();
            viewer.Offset.ShouldBe(before);
            button.TranslatePoint(default, window).ShouldBe(point);
            preview.Height = 500;
            window.UpdateLayout();
            viewer.ScrollBarMaximum.Y.ShouldBeGreaterThan(before.Y);
        }
        finally
        {
            window.Close();
        }
    }

    private static bool Request(ShowCaseItem item)
    {
        var e = new ShowCaseZoomRequestedEventArgs(ShowCaseItem.ZoomRequestedEvent, item, item.Title, item.Description);
        item.RaiseEvent(e);
        return e.Handled;
    }

    private static void Escape(InputElement target)
    {
        target.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape });
    }
}
