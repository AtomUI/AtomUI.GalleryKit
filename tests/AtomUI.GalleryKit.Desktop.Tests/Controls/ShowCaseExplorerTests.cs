using AtomUI.GalleryKit.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Shouldly;

namespace AtomUI.GalleryKit.Desktop.Tests.Controls;

public class ShowCaseExplorerTests
{
    [AvaloniaFact]
    public void Index_Moves_Above_The_Preview_Without_Losing_The_Selected_Instance()
    {
        var first = CreateCard("First");
        var second = CreateCard("Second");
        var third = CreateCard("Third");
        var examples = new ShowCasePanel
        {
            Name = "ExamplesContent",
            LayoutMode = ShowCaseLayoutMode.Rows,
            ContentMargin = new Thickness(0),
            MinItemWidth = 320,
            ColumnGap = 16,
            IsScrollEnabled = false,
            IsDeferredLoadingEnabled = true,
            Children = { first, new Border(), second, third }
        };
        var explorer = new ShowCaseExplorer
        {
            IsFocusMode = true,
            SelectedIndex = 1,
            Examples = examples,
            Width = 720
        };

        var window = new Window { Width = 900, Height = 640, Content = explorer };
        try
        {
            window.Show();
            UpdateLayout();
            var list = explorer.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.ListBox>().Single();
            var picker = explorer.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.ComboBox>().Single();

            list.IsEffectivelyVisible.ShouldBeTrue();
            picker.IsEffectivelyVisible.ShouldBeFalse();
            list.SelectedIndex.ShouldBe(1);
            explorer.SelectedItem.ShouldBeSameAs(second);
            second.Bounds.Width.ShouldBe(520);
            first.IsDeferredContentMaterialized.ShouldBeFalse();
            third.IsDeferredContentMaterialized.ShouldBeFalse();
            var content = second.Content.ShouldNotBeNull();

            list.SelectedIndex = 2;
            UpdateLayout();
            explorer.SelectedItem.ShouldBeSameAs(third);
            explorer.Width = 687;
            UpdateLayout();
            list.IsEffectivelyVisible.ShouldBeFalse();
            picker.IsEffectivelyVisible.ShouldBeTrue();
            picker.SelectedIndex.ShouldBe(2);
            third.Bounds.Width.ShouldBe(687);
            picker.SelectedIndex = 1;
            UpdateLayout();
            second.Content.ShouldBeSameAs(content);
            explorer.Width = 688;
            UpdateLayout();
            list.IsEffectivelyVisible.ShouldBeTrue();
            list.SelectedIndex.ShouldBe(1);
            second.Bounds.Width.ShouldBe(520);

            explorer.IsFocusMode = false;
            UpdateLayout();
            first.Bounds.Width.ShouldBe(336);
            second.Bounds.X.ShouldBe(352);
            third.Bounds.Width.ShouldBe(688);
            second.Content.ShouldBeSameAs(content);
            examples.Children[2].ShouldBeSameAs(second);
        }
        finally
        {
            window.Close();
        }

        void UpdateLayout()
        {
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
        }
    }

    private static ShowCaseItem CreateCard(string title)
    {
        return new ShowCaseItem
        {
            Title = title,
            IsDeferredContentEnabled = true,
            DeferredContentTemplate = new FuncDataTemplate<object>((_, _) => new Border { Height = 40 })
        };
    }
}
