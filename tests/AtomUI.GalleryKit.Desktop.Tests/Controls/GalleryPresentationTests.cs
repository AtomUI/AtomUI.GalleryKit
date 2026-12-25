using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Shouldly;

namespace AtomUI.GalleryKit.Desktop.Tests.Controls;

public class GalleryPresentationTests
{
    [AvaloniaFact]
    public void A_Lead_Spans_The_Row_And_Only_Browsing_Uses_Description_First()
    {
        var lead = new ShowCaseItem { Presentation = ShowCaseItemPresentation.Lead, Content = new Border { Height = 50 } };
        var item = new ShowCaseItem
        {
            Presentation = ShowCaseItemPresentation.DescriptionFirst,
            Content = new TextBox(), Description = "Brief", Title = "Second"
        };
        var panel = new ShowCasePanel
        {
            ContentMargin = new Thickness(0), LayoutMode = ShowCaseLayoutMode.Rows, IsScrollEnabled = false,
            Children = { lead, item, new ShowCaseItem() }
        };
        var explorer = new ShowCaseExplorer { Examples = panel, SelectedIndex = 1 };
        var window = new Window { Content = explorer, Width = 920, Height = 720 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            lead.Bounds.Width.ShouldBeGreaterThan(item.Bounds.Width * 2);
            item.Bounds.Y.ShouldBeGreaterThan(lead.Bounds.Bottom);
            var preview = Part(item, "PART_Preview");
            var description = Part(item, "PART_Description");
            preview.Bounds.Y.ShouldBeGreaterThan(description.Bounds.Y);
            explorer.IsFocusMode = true;
            window.UpdateLayout();
            preview.Bounds.Y.ShouldBeLessThan(description.Bounds.Y);
            explorer.IsFocusMode = false;
            window.UpdateLayout();
            preview.Bounds.Y.ShouldBeGreaterThan(description.Bounds.Y);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Reading_Width_Constrains_The_Page_But_Not_Its_Scrollbar_And_Tools_Follow_Examples()
    {
        var tools = new Button { Content = "Tools" };
        var header = new GalleryShowCaseHeader
        {
            Title = "Button", Subtitle = "Button", IsSubtitleInline = true, Breadcrumb = new TextBlock { Text = "Catalog" },
            Package = "Package", IsMetadataExpanded = false, Actions = new Button { Content = "Details" }
        };
        var host = new GalleryShowCaseHost
        {
            ReadingMaxWidth = 1048, ExampleCount = 6, ExampleTools = tools, Header = header,
            ExamplesContent = new Border { Height = 1250 }
        };
        var window = new Window { Width = 1400, Height = 620, Content = host };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            Part(host, "PART_ScrollViewer").Bounds.Width.ShouldBe(1400);
            Part(host, "PART_StickyPanel").Bounds.Width.ShouldBe(1048);
            tools.IsEffectivelyVisible.ShouldBeTrue();
            tools.IsAttachedToVisualTree().ShouldBeTrue();
            Part(header, "PART_InlineSubtitle").IsVisible.ShouldBeFalse();
            Part(header, "PART_MetadataCard").IsVisible.ShouldBeFalse();
            header.Subtitle = "按钮";
            header.IsMetadataExpanded = true;
            host.ExampleCount = 4;
            window.UpdateLayout();
            Part(header, "PART_InlineSubtitle").IsVisible.ShouldBeTrue();
            Part(header, "PART_MetadataCard").IsVisible.ShouldBeTrue();
            host.SemanticPartsContentTemplate = new FuncDataTemplate<object>((_, _) => new SemanticPartPreview { PreviewContent = new AtomUI.Desktop.Controls.Button() });
            window.UpdateLayout();
            tools.IsAttachedToVisualTree().ShouldBeTrue();
            host.SelectedTab = GalleryShowCaseTab.SemanticParts;
            window.UpdateLayout();
            host.SelectedTab.ShouldBe(GalleryShowCaseTab.SemanticParts);
            tools.IsEffectivelyVisible.ShouldBeFalse();
            host.SelectedTab = GalleryShowCaseTab.Examples;
            window.Content = null;
            window.Content = host;
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            tools.IsAttachedToVisualTree().ShouldBeTrue();
            tools.IsEffectivelyVisible.ShouldBeTrue();
            Part(host, "PART_StickyPanel").Bounds.Width.ShouldBe(1048);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Tools_And_Count_Can_Be_Configured_After_The_Semantic_Template()
    {
        var tools = new Button();
        var host = new GalleryShowCaseHost
        {
            SemanticPartsContentTemplate = new FuncDataTemplate<object>((_, _) =>
                new SemanticPartPreview { PreviewContent = new AtomUI.Desktop.Controls.Button() }),
            ExampleCount = 6,
            ExampleTools = tools
        };
        var window = new Window { Content = host, Width = 840, Height = 540 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            tools.IsAttachedToVisualTree().ShouldBeTrue();
            var count = host.GetVisualDescendants().OfType<TextBlock>().Single(block => block.Text == "6");
            host.ExampleCount = 5;
            count.Text.ShouldBe("5");
            var strip = host.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.TabStrip>().Single();
            strip.SelectedIndex = 1;
            host.SelectedTab.ShouldBe(GalleryShowCaseTab.SemanticParts);
            tools.IsEffectivelyVisible.ShouldBeFalse();
            strip.SelectedIndex = 0;
            tools.IsEffectivelyVisible.ShouldBeTrue();
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Title_Bar_Tracks_The_Breakpoint_Without_Replacing_An_Explicit_AddOn()
    {
        var bar = new GalleryWindowTitleBar { Tools = new Button(), CompactTools = new Button(), Width = 880 };
        var window = new Window { Content = bar, Width = 1040, Height = 480 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            bar.RightAddOn.ShouldBeSameAs(bar.CompactTools);
            bar.Width = 890;
            window.UpdateLayout();
            bar.RightAddOn.ShouldBeSameAs(bar.Tools);
            var custom = new Button();
            bar.RightAddOn = custom;
            bar.Width = 889;
            window.UpdateLayout();
            bar.RightAddOn.ShouldBeSameAs(custom);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void First_Pin_In_A_Plain_Window_Can_Install_The_Adorner_Layer_And_Unpin()
    {
        var tools = new Button();
        var host = new GalleryShowCaseHost
        {
            Header = new Border { Height = 100 }, ExampleCount = 2, ExampleTools = tools,
            ExamplesContent = new Border { Height = 1500 }
        };
        var window = new Window { Width = 840, Height = 500, Content = host };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var viewer = Part(host, "PART_ScrollViewer").ShouldBeAssignableTo<ScrollViewer>();
            var panel = Part(host, "PART_StickyPanel").ShouldBeOfType<GalleryStickyTabsPanel>();
            for (var i = 0; i < 2; i++)
            {
                Scroll(250);
                panel.IsStickyPinned.ShouldBeTrue();
                tools.FindAncestorOfType<AtomUI.Controls.Primitives.ScopeAwareAdornerLayer>().ShouldNotBeNull();
                Scroll(0);
                panel.IsStickyPinned.ShouldBeFalse();
                tools.FindAncestorOfType<GalleryStickyTabsPanel>().ShouldBeSameAs(panel);
            }

            void Scroll(double offset)
            {
                viewer.Offset = new Vector(0, offset);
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

    private static Control Part(Control parent, string name)
    {
        return parent.GetVisualDescendants().OfType<Control>().Single(control => control.Name == name);
    }
}
