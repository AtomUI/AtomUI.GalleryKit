using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Controls.DesignTokens;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Shouldly;

namespace AtomUI.GalleryKit.Desktop.Tests.Controls;

public class GalleryTokenScopeTests
{
    [AvaloniaFact]
    public void Local_Opt_In_Migrates_Shared_Keys_Without_Affecting_Legacy_Siblings()
    {
        var card = new GalleryCatalogCard { Content = "Caption" };
        var sibling = new GalleryCatalogCard { Content = "Legacy" };
        var shortcut = new GalleryShortcut { Content = "Guide" };
        var preview = new GalleryResourcePreview { Title = "Resource", Content = new Border() };
        var command = new GalleryInstallCommand { Text = "Example", CopyLabel = "Copy example" };
        var section = new StackPanel { Children = { card, shortcut, preview, command } };
        var scope = new ThemeConfigProvider
        {
            Child = new StackPanel { Children = { section, sibling } },
            Config = new ThemeConfigBuilder()
                .WithControl(ShowCaseItemTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("ColorBgContainer", "#DC215E").Build())
                .WithControl(GalleryNavigationViewTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("EnableMotion", "false")
                    .WithToken("ResourceRadius", "23")
                    .WithToken("CommandHeight", "80")
                    .WithToken("CopyHeight", "47")
                    .WithToken("ShortcutPadding", "3").Build())
                .WithControl(GalleryCatalogCardTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("ColorBgContainer", "#1288AA")
                    .WithToken("CaptionPadding", "12").Build())
                .WithControl(GalleryShortcutTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("EnableMotion", "true")
                    .WithToken("ShortcutPadding", "9")
                    .WithToken("CompactShortcutPadding", "11").Build())
                .WithControl(GalleryResourcePreviewTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("EnableMotion", "true")
                    .WithToken("ResourceRadius", "15").Build())
                .WithControl(GalleryInstallCommandTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("CommandHeight", "64").Build())
                .WithControl(GalleryCopyButtonTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("CopyHeight", "33").Build())
                .Build()
        };
        var window = new Window { Width = 780, Height = 900, Content = scope };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var frame = Part<Border>(card, "Card");
            var caption = Part<ContentPresenter>(card, "Caption");
            var surface = Part<Border>(preview, "Surface");
            var line = Part<Border>(command, "CommandSurface");
            var copy = Part<AtomUI.Desktop.Controls.Button>(command, "PART_Copy");
            foreach (var isolated in new[] { false, true, false, true })
            {
                GalleryTheme.SetIsTokenIsolationEnabled(section, isolated);
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                ColorOf(frame).ShouldBe(Color.Parse(isolated ? "#1288AA" : "#DC215E"));
                ColorOf(Part<Border>(sibling, "Card")).ShouldBe(Color.Parse("#DC215E"));
                caption.Padding.ShouldBe(new Thickness(isolated ? 12 : 3));
                shortcut.Padding.ShouldBe(new Thickness(isolated ? 9 : 3));
                shortcut.IsMotionEnabled.ShouldBe(isolated);
                preview.IsMotionEnabled.ShouldBe(isolated);
                surface.CornerRadius.ShouldBe(new CornerRadius(isolated ? 15 : 23));
                line.MinHeight.ShouldBe(isolated ? 64 : 80);
                copy.Height.ShouldBe(isolated ? 33 : 47);
            }
            GalleryTheme.SetIsTokenIsolationEnabled(card, false);
            ColorOf(frame).ShouldBe(Color.Parse("#DC215E"));
            card.ClearValue(GalleryTheme.IsTokenIsolationEnabledProperty);
            ColorOf(frame).ShouldBe(Color.Parse("#1288AA"));
            shortcut.Classes.Add("compact");
            shortcut.Padding.ShouldBe(new Thickness(11));
            shortcut.Classes.Add("inline");
            Part<Border>(shortcut, "Separator").Margin.ShouldBe(default);
            shortcut.Classes.Remove("inline");
            shortcut.Classes.Remove("compact");
            shortcut.Padding = default;
            scope.Config = null;
            Dispatcher.UIThread.RunJobs();
            shortcut.Padding.ShouldBe(default);
            shortcut.ClearValue(GalleryShortcut.PaddingProperty);
            shortcut.Padding.ShouldBe(new Thickness(10, 4));
            caption.Padding.ShouldBe(new Thickness(10, 4));
            surface.CornerRadius.ShouldBe(new CornerRadius(13));
            copy.Height.ShouldBe(29);
        }
        finally
        {
            window.Close();
        }

        static Color ColorOf(Border border) => border.Background.ShouldBeAssignableTo<ISolidColorBrush>()!.Color;
    }

    [AvaloniaFact]
    public void Index_And_Overlay_Can_Use_Their_Own_Overrides_And_Return_To_The_Old_Sources()
    {
        var explorer = new ShowCaseExplorer
        {
            IsFocusMode = true,
            Examples = new ShowCasePanel
            {
                IsScrollEnabled = false,
                Children = { new ShowCaseItem { Title = "First" }, new ShowCaseItem { Title = "Second" } }
            }
        };
        var overlay = new ShowCaseZoomOverlay { Title = "Preview", IsOpen = true };
        var scope = new ThemeConfigProvider
        {
            Child = new Grid { Children = { explorer, overlay } },
            Config = new ThemeConfigBuilder()
                .WithControl(ShowCasePanelTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("IndexPadding", "23").Build())
                .WithControl(ShowCaseExplorerTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("IndexPadding", "9").WithToken("IndexPickerMargin", "7")
                    .WithToken("ColorPrimary", "#1288AA").Build())
                .WithControl(GalleryShowCaseHeaderTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("TitleFontSize", "35").Build())
                .WithControl(ShowCaseZoomOverlayTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken("FontSizeHeading2", "26").Build())
                .Build()
        };
        var window = new Window { Content = scope, Width = 1024, Height = 700 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var frame = Part<Border>(explorer, "IndexFrame");
            var title = Part<TextBlock>(overlay, "TitleText");
            foreach (var isolated in new[] { false, true, false })
            {
                GalleryTheme.SetIsTokenIsolationEnabled(scope, isolated);
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
                frame.Padding.ShouldBe(new Thickness(isolated ? 9 : 23));
                title.FontSize.ShouldBe(isolated ? 26 : 35);
                if (isolated)
                {
                    var row = explorer.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.ListBoxItem>()
                        .Single(item => item.IsSelected);
                    row.BorderBrush.ShouldBeAssignableTo<ISolidColorBrush>()!.Color.ShouldBe(Color.Parse("#1288AA"));
                    Part<Control>(explorer, "PART_IndexPicker").Margin.ShouldBe(new Thickness(7));
                }
            }
        }
        finally
        {
            window.Close();
        }
    }

    private static T Part<T>(Control owner, string name) where T : Control =>
        owner.GetVisualDescendants().OfType<T>().Single(item => item.Name == name);
}
