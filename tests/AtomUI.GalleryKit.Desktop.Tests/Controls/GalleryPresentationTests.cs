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
}
