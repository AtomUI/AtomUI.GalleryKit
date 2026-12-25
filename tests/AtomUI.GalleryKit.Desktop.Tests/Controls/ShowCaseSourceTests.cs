using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.SourceCode;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ReactiveUI;
using Shouldly;

namespace AtomUI.GalleryKit.Desktop.Tests.ShowCases.Reading;

public class ShowCaseSourceTests
{
    [AvaloniaFact]
    public void Inline_Source_Uses_The_Declaration_Key_And_Browsing_Does_Not_Requery()
    {
        var provider = new Snippets();
        var options = new GalleryKitOptions();
        options.Navigation.DefaultRoute = "Demo";
        options.Navigation.AddPage("Demo", "Demo");
        options.Routes.Map("Demo", screen => new PageModel(screen), () => new Page());
        options.SourceCodeDisplay.IsEnabled = true;
        options.SourceCodeDisplay.SnippetProvider = provider;
        var config = options.BuildConfiguration();
        using var registration = GalleryKitConfigurationProvider.Register(Application.Current!, config);
        var item = new ShowCaseItem { Title = "Selected", SourceKey = "edit", Content = new TextBox() };
        var panel = new ShowCasePanel
        {
            Name = "Examples",
            IsScrollEnabled = false,
            Children = { new ShowCaseItem { IsVisible = false }, new Border(), item, new ShowCaseItem() }
        };
        var explorer = new ShowCaseExplorer { Examples = panel, IsFocusMode = true, IsFocusSourceEnabled = true };
        var host = new ShowCaseZoomOverlayHost { PageContent = new Page { Content = explorer } };
        var drawerHost = new GalleryShowCaseCodeDrawerHost(config) { PageContent = host };
        var window = new Window { Content = drawerHost, Width = 920, Height = 680 };
        try
        {
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var expected = new ShowCaseCodeSnippetKey(typeof(Page).FullName!, "Examples", 1, "edit");
            provider.Requests.ShouldBe(new[] { expected });
            var source = explorer.FocusSource.ShouldNotBeNull();
            for (var i = 0; i < 10; i++)
            {
                explorer.IsFocusMode = !explorer.IsFocusMode;
                window.UpdateLayout();
            }
            provider.Requests.Count.ShouldBe(1);
            explorer.FocusSource.ShouldBeSameAs(source);

            item.IsSourceCodeEnabled = false;
            explorer.FocusSource.ShouldBeNull();
            item.IsCodeActionVisible.ShouldBeFalse();
            window.Content = null;
            explorer.FocusSource.ShouldBeNull();
        }
        finally
        {
            window.Close();
        }
    }

    private sealed class Page : GalleryReactiveUserControl<PageModel>;

    private sealed class PageModel(IScreen screen) : ReactiveObject, IRoutableViewModel
    {
        public IScreen HostScreen => screen;
        public string? UrlPathSegment => "Demo";
    }

    private sealed class Snippets : IShowCaseCodeSnippetProvider
    {
        public List<ShowCaseCodeSnippetKey> Requests { get; } = [];

        public bool TryGetSnippetGroup(ShowCaseCodeSnippetKey key, out ShowCaseCodeSnippetGroup group)
        {
            Requests.Add(key);
            group = new ShowCaseCodeSnippetGroup("Demo", [new ShowCaseCodeSnippet("AXAML", "xml", "<Border />", null, 1, 1)]);
            return true;
        }
    }
}
