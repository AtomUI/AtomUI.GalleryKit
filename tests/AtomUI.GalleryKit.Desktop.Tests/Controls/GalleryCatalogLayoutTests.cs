using System.Windows.Input;
using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Shouldly;

namespace AtomUI.GalleryKit.Desktop.Tests.Controls;

public class GalleryCatalogLayoutTests
{
    [AvaloniaFact]
    public void Density_Updates_Themed_Spacing_Without_Replacing_Local_Values()
    {
        var catalog = new GalleryCatalogPanel();
        var tiles = new GalleryTilePanel();
        var examples = new ShowCasePanel();
        var body = new Border { Height = 50 };
        var frame = new GalleryPageFrame { Child = body };
        var scope = new ThemeConfigProvider
        {
            Child = new StackPanel { Children = { catalog, tiles, examples, frame } }
        };
        var window = new Window { Content = scope, Width = 800, Height = 650 };
        try
        {
            window.Show();
            catalog.Spacing.ShouldBe(16);
            tiles.Spacing.ShouldBe(12);
            examples.RowGap.ShouldBe(16);
            body.Bounds.Y.ShouldBe(21);
            frame.DesiredSize.Height.ShouldBe(103);

            catalog.Spacing = 7;
            scope.Config = new ThemeConfigBuilder().WithDensity(DesignDensity.Compact).Build();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            catalog.Spacing.ShouldBe(7);
            catalog.ClearValue(GalleryCatalogPanel.SpacingProperty);
            catalog.Spacing.ShouldBe(8);
            tiles.Spacing.ShouldBe(8);
            examples.RowGap.ShouldBe(8);
            body.Bounds.Y.ShouldBeLessThan(21);
            scope.Config = null;
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            tiles.Spacing.ShouldBe(12);
            body.Bounds.Y.ShouldBe(21);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Preview_Is_Centered_In_Its_Own_Area_And_The_Two_Hit_Targets_Are_Independent()
    {
        var details = new CountCommand();
        var zoom = new CountCommand();
        var artwork = new Border { Width = 125, Height = 61 };
        var card = new GalleryCatalogCard
        {
            Content = "Button", Preview = artwork, Command = details, PreviewCommand = zoom,
            CommandParameter = "button"
        };
        var panel = new GalleryCatalogPanel { Children = { card } };
        var window = new Window { Content = panel, Width = 1050, Height = 600 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var area = card.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_PreviewArea");
            var action = card.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_PreviewAction");
            foreach (var width in new[] { 520, 576, 761, 768, 984, 992 })
            {
                panel.Width = width;
                window.UpdateLayout();
                var center = artwork.TranslatePoint(new Point(artwork.Bounds.Width / 2, artwork.Bounds.Height / 2), area)!.Value;
                center.X.ShouldBe(area.Bounds.Width / 2, 1);
                center.Y.ShouldBe(area.Bounds.Height / 2, 1);
            }

            Click(action);
            details.Calls.ShouldBe(0);
            zoom.Calls.ShouldBe(1);
            Click(artwork);
            details.Calls.ShouldBe(1);
            zoom.Calls.ShouldBe(1);
            Click(card, new Point(16, 16));
            Click(card, new Point(16, card.Bounds.Height - 12));
            details.Calls.ShouldBe(3);
            zoom.Calls.ShouldBe(1);
            card.PreviewCommand = null;
            window.UpdateLayout();
            action.IsEffectivelyVisible.ShouldBeFalse();
        }
        finally
        {
            window.Close();
        }

        void Click(Control target, Point? point = null)
        {
            var center = target.TranslatePoint(point ?? new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), window)!.Value;
            window.MouseDown(center, MouseButton.Left);
            window.MouseUp(center, MouseButton.Left);
            Dispatcher.UIThread.RunJobs();
        }
    }

    [AvaloniaFact]
    public void Grid_Uses_The_Available_Width_And_Respects_The_Widest_Entry_In_Each_Column()
    {
        var panel = new GalleryCatalogPanel { UseLayoutRounding = false };
        for (var i = 0; i < 9; i++)
        {
            panel.Children.Add(new Border { MinHeight = i == 1 ? 75 : 40 });
        }
        foreach (var (width, count) in new[] { (575, 1), (576, 2), (767, 2), (768, 3), (991, 3), (992, 4) })
        {
            Arrange(width);
            panel.Children[count - 1].Bounds.Y.ShouldBe(0);
            panel.Children[count].Bounds.Y.ShouldBe((count == 1 ? 40 : 75) + panel.Spacing);
            panel.Children[count - 1].Bounds.Right.ShouldBe(width, 1);
        }
        panel.Children[0].MinWidth = 470;
        panel.Children[1].MinWidth = 150;
        Arrange(600);
        panel.Children[1].Bounds.Y.ShouldBeGreaterThan(0);
        panel.Children[0].IsVisible = false;
        Arrange(600);
        panel.Children[2].Bounds.Y.ShouldBe(0);

        void Arrange(double width)
        {
            panel.Measure(new Size(width, double.PositiveInfinity));
            panel.Arrange(new Rect(0, 0, width, panel.DesiredSize.Height));
        }
    }

    private sealed class CountCommand : ICommand
    {
        public int Calls { get; private set; }
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter)
        {
            parameter.ShouldBe("button");
            Calls++;
        }
    }
}
