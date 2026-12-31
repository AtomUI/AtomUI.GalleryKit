using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Controls.DesignTokens;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia;
using Avalonia.Media;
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
    public void Inspector_Uses_The_Remaining_Height_And_Only_Falls_Back_To_The_Cap_When_Unbounded()
    {
        var stage = new Border();
        var pane = new Border { Height = 900 };
        var layout = new SemanticPartPreviewLayoutPanel
        {
            IsCompact = true,
            Spacing = 10,
            PreviewStageMinHeight = 320,
            CompactPaneMaxHeight = 370,
            Children = { stage, pane }
        };
        foreach (var height in new[] { 540, double.PositiveInfinity, 280, 540 })
        {
            layout.Measure(new Size(580, height));
            stage.MinHeight.ShouldBe(Math.Min(320, height));
            var remaining = double.IsFinite(height) ? Math.Max(0, height - 330) : 370;
            pane.DesiredSize.Height.ShouldBe(remaining);
        }
    }

    [AvaloniaFact]
    public void Icon_And_Palette_Keep_Reference_Sizes_And_Sample_Colors_Across_Themes()
    {
        var icon = new IconInfoItem { IconName = "Icon" };
        var swatch = new ColorItemControl { ColorName = "Sample", Background = Brushes.Tomato, Hex = "#FF6347" };
        var scope = new ThemeConfigProvider { Child = new StackPanel { Children = { icon, swatch } } };
        var window = new Window { Content = scope, Width = 540, Height = 480 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            CheckSamples();
            window.RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
            scope.Config = new ThemeConfigBuilder().WithDensity(AtomUI.Theme.Languages.DesignDensity.Compact).Build();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            CheckSamples();
            icon.Margin.Left.ShouldBeLessThan(10);
            scope.Config = null;
            window.RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light;
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            CheckSamples();
            icon.Margin.Left.ShouldBe(10);

            void CheckSamples()
            {
                icon.Bounds.Size.ShouldBe(new Size(150, 150));
                swatch.Bounds.Height.ShouldBe(35);
                swatch.Background.ShouldBeSameAs(Brushes.Tomato);
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Inspector_Chooses_One_Mode_From_The_Wide_Content_Width_In_Both_Directions()
    {
        using var preview = new SemanticPartPreview { PreviewContent = new Border() };
        var scope = new ThemeConfigProvider { Child = preview };
        var window = new Window { Content = scope, Width = 1000, Height = 680 };
        try
        {
            window.Show();
            var border = preview.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_InspectionPanel");
            var layout = preview.GetVisualDescendants().OfType<SemanticPartPreviewLayoutPanel>().Single();
            foreach (var width in new[] { 819, 820, 840, 869, 870, 869, 820, 819, 870 })
            {
                preview.Width = width;
                window.UpdateLayout();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                var stacked = width < 870;
                border.Margin.ShouldBe(stacked ? new Thickness(16, 16, 16, 24) : new Thickness(24, 20, 24, 32));
                (layout.Children[1].Bounds.Y > 0).ShouldBe(stacked);
                (layout.Children[1].Bounds.X > 0).ShouldBe(!stacked);
            }
            scope.Config = new ThemeConfigBuilder().WithToken("LineWidth", "3").Build();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            border.Margin.ShouldBe(new Thickness(16, 16, 16, 24));
            preview.Width = 874;
            window.UpdateLayout();
            border.Margin.ShouldBe(new Thickness(24, 20, 24, 32));
            layout.Children[1].Bounds.Y.ShouldBe(0);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Both_Card_Templates_Apply_Instance_Overrides_And_Restore_The_Current_Scope()
    {
        var card = new ShowCaseItem { Content = new Border() };
        var sibling = new ShowCaseItem { Content = new Border() };
        var scope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder()
                .WithControl(ShowCaseItemTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("CardPadding", "15").Build()).Build(),
            Child = card
        };
        var window = new Window { Content = new StackPanel { Children = { scope, sibling } } };
        try
        {
            window.Show();
            foreach (var badge in new string?[] { null, "New", null })
            {
                card.BadgeText = badge;
                window.UpdateLayout();
                var root = CardBorder(card);
                root.Padding.ShouldBe(new Thickness(15));
                card.Padding = new Thickness(3);
                card.Background = Brushes.Red;
                root.Padding.ShouldBe(new Thickness(3));
                root.Background.ShouldBeSameAs(Brushes.Red);
                CardBorder(sibling).Padding.ShouldBe(new Thickness(20));
                card.IsFake = true;
                root.BorderThickness.ShouldBe(default);
                card.IsFake = false;
                card.ClearValue(ShowCaseItem.PaddingProperty);
                card.ClearValue(ShowCaseItem.BackgroundProperty);
                root.Padding.ShouldBe(new Thickness(15));
                root.Background.ShouldNotBeSameAs(Brushes.Red);
            }
            scope.Config = null;
            Dispatcher.UIThread.RunJobs();
            CardBorder(card).Padding.ShouldBe(new Thickness(20));
        }
        finally
        {
            window.Close();
        }

        static Border CardBorder(ShowCaseItem item) =>
            item.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_RootBorder" && b.TemplatedParent == item);
    }

    [AvaloniaFact]
    public void Sticky_Content_Respects_Standalone_And_Flush_Host_Defaults_And_Live_Stroke_Width()
    {
        var standalone = new GalleryStickyTabsHost { StickyContent = new Border() };
        var host = new GalleryShowCaseHost { ExampleCount = 2 };
        var scope = new ThemeConfigProvider { Child = new StackPanel { Children = { standalone, host } } };
        var window = new Window { Content = scope, Width = 800, Height = 600 };
        try
        {
            window.Show();
            var nested = host.GetVisualDescendants().OfType<GalleryStickyTabsHost>().Single();
            standalone.StickyContentPadding.ShouldBe(new Thickness(28, 0));
            nested.StickyContentPadding.ShouldBe(default);
            scope.Config = new ThemeConfigBuilder().WithToken("LineWidth", "3")
                .WithControl(GalleryStickyTabsHostTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("StickyContentPadding", "19").Build()).Build();
            Dispatcher.UIThread.RunJobs();
            standalone.StickyContentPadding.ShouldBe(new Thickness(19));
            nested.StickyContentPadding.ShouldBe(default);
            host.StickyContentPadding = new Thickness(7);
            nested.StickyContentPadding.ShouldBe(new Thickness(7));
            host.StickyContentPadding = default;
            nested.StickyContentPadding.ShouldBe(default);
            foreach (var tabs in new[] { standalone, nested })
            {
                var edge = tabs.GetVisualDescendants().OfType<AtomUI.Controls.Primitives.PixelAlignedBorder>()
                    .Single(b => b.Name == "PART_StickyContentHost");
                edge.BorderThickness.ShouldBe(new Thickness(0, 0, 0, 3));
            }
        }
        finally
        {
            window.Close();
        }
    }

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
            window.UpdateLayout();
            var preview = host.GetVisualDescendants().OfType<SemanticPartPreview>().Single();
            host.SemanticPartsContentMinHeight.ShouldBe(360 + 42);
            preview.PreviewStageMinHeight = 420;
            host.SemanticPartsContentMinHeight.ShouldBe(420 + 42);
            preview.BorderThickness = new Thickness(3);
            window.UpdateLayout();
            host.SemanticPartsContentMinHeight.ShouldBe(420 + 46);
            strip.SelectedIndex = 0;
            host.SemanticPartsContentMinHeight.ShouldBe(0);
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
