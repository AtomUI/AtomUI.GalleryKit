using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Shouldly;

namespace AtomUI.GalleryKit.Desktop.Tests.Controls;

public class ShowCaseLayoutTests
{
    [AvaloniaFact]
    public void Themed_And_Explicit_Item_Widths_Use_The_Actual_Content_Width()
    {
        var first = new ShowCaseItem { Title = "First" };
        var second = new ShowCaseItem { Title = "Second" };
        var panel = new ShowCasePanel
        {
            IsScrollEnabled = false,
            ContentMargin = default,
            LayoutMode = ShowCaseLayoutMode.Rows,
            Children = { first, second }
        };
        var window = new Window { Width = 880, Height = 500, Content = panel };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var content = panel.GetVisualDescendants().OfType<ShowCaseMasonryPanel>().Single();
            CheckThreshold(360);
            panel.MinItemWidth = 320;
            CheckThreshold(320);
            panel.ClearValue(ShowCasePanel.MinItemWidthProperty);
            CheckThreshold(360);

            void CheckThreshold(int minWidth)
            {
                var threshold = minWidth * 2 + 16;
                foreach (var width in new[] { threshold - 1, threshold, threshold + 1, threshold - 1 })
                {
                    panel.Width = width;
                    window.UpdateLayout();
                    content.Bounds.Width.ShouldBe(width);
                    content.MinItemWidth.ShouldBe(minWidth);
                    (second.Bounds.X > first.Bounds.X).ShouldBe(width >= threshold);
                }
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Changing_A_Span_Reflows_An_Already_Arranged_Panel()
    {
        var first  = new ShowCaseItem { Height = 80 };
        var second = new ShowCaseItem { Height = 60 };
        var third  = new ShowCaseItem { Height = 40 };
        var panel  = new ShowCaseMasonryPanel { Children = { first, second, third } };

        Layout(panel, 816);
        second.Bounds.ShouldBe(new Rect(416, 0, 400, 60));
        second.Span = ShowCaseItemSpan.Full;
        Layout(panel, 816);
        second.Bounds.ShouldBe(new Rect(0, 96, 816, 60));
        third.Bounds.ShouldBe(new Rect(0, 172, 400, 40));

        second.Span = ShowCaseItemSpan.Auto;
        Layout(panel, 816);
        second.Bounds.ShouldBe(new Rect(416, 0, 400, 60));
        third.Bounds.ShouldBe(new Rect(416, 76, 400, 40));
    }

    [AvaloniaFact]
    public void Rows_Pair_In_Order_And_Resume_After_Full_Width_Examples()
    {
        var panel = new ShowCaseMasonryPanel { LayoutMode = ShowCaseLayoutMode.Rows };
        var cards = new[] { 80, 40, 30, 50, 60, 70, 40, 90 }.Select(h => new ShowCaseItem { MinHeight = h }).ToArray();
        panel.Children.AddRange(cards);
        cards[1].IsVisible = false;
        cards[5].Span = ShowCaseItemSpan.Full;

        Layout(panel, 816);
        cards[0].Bounds.ShouldBe(new Rect(0, 0, 400, 80));
        cards[2].Bounds.ShouldBe(new Rect(416, 0, 400, 80));
        cards[3].Bounds.ShouldBe(new Rect(0, 96, 400, 60));
        cards[4].Bounds.ShouldBe(new Rect(416, 96, 400, 60));
        cards[5].Bounds.ShouldBe(new Rect(0, 172, 816, 70));
        cards[6].Bounds.ShouldBe(new Rect(0, 258, 400, 90));
        cards[7].Bounds.ShouldBe(new Rect(416, 258, 400, 90));

        Layout(panel, 655);
        foreach (var item in cards.Where(item => item.IsVisible))
        {
            item.Bounds.Width.ShouldBe(655);
        }

        Layout(panel, 656);
        cards[0].Bounds.Width.ShouldBe(320);
        cards[5].Bounds.Width.ShouldBe(656);
    }

    [AvaloniaFact]
    public void Auto_Span_Uses_The_Column_Slot_And_Leaves_No_Half_Row()
    {
        var a = new ShowCaseItem { MinHeight = 40 };
        var b = new ShowCaseItem { MinHeight = 40, MinColumnWidth = 400 };
        var c = new ShowCaseItem { MinHeight = 40 };
        var d = new ShowCaseItem { MinHeight = 40 };
        var panel = new ShowCaseMasonryPanel
        {
            LayoutMode = ShowCaseLayoutMode.Rows, Children = { a, b, c, d }
        };

        Layout(panel, 814);
        a.Bounds.Width.ShouldBe(814);
        b.Bounds.ShouldBe(new Rect(0, 56, 814, 40));
        c.Bounds.Width.ShouldBe(399);
        d.Bounds.X.ShouldBe(415);
        Layout(panel, 816);
        b.Bounds.ShouldBe(new Rect(416, 0, 400, 40));
        b.MinColumnWidth = 420;
        Layout(panel, 816);
        b.Bounds.Width.ShouldBe(816);
        b.IsOccupyEntireRow = true;
        Layout(panel, 1000);
        b.Bounds.Width.ShouldBe(1000);
        b.IsOccupyEntireRow = false;
        Layout(panel, 1000);
        b.Bounds.Width.ShouldBe(492);
        b.Span.ShouldBe(ShowCaseItemSpan.Auto);
    }

    [AvaloniaFact]
    public void Height_Changes_Do_Not_Reassign_Masonry_Columns()
    {
        var a = new ShowCaseItem { Height = 50 };
        var b = new ShowCaseItem { Height = 90 };
        var c = new ShowCaseItem { Height = 40 };
        var panel = new ShowCaseMasonryPanel { Children = { a, b, c } };
        Layout(panel, 816);
        c.Bounds.X.ShouldBe(0);
        a.Height = 150;
        a.Measure(new Size(400, double.PositiveInfinity));
        Layout(panel, 816);
        c.Bounds.ShouldBe(new Rect(0, 166, 400, 40));
    }

    private static void Layout(ShowCaseMasonryPanel panel, double width)
    {
        panel.Measure(new Size(width, double.PositiveInfinity));
        panel.Arrange(new Rect(0, 0, width, panel.DesiredSize.Height));
    }
}
