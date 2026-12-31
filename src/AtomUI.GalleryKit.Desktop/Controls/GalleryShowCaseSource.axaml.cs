using AtomUI.GalleryKit.Desktop.SourceCode;
using Avalonia.Controls;
using DesktopTabItem = AtomUI.Desktop.Controls.TabItem;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>One source panel per reading surface. Each tab owns its viewer from first selection until disposal.</summary>
internal sealed partial class GalleryShowCaseSource : UserControl, IDisposable
{
    public GalleryShowCaseSource(ShowCaseCodeSnippetGroup? group, ShowCaseCodeSnippetKey key)
    {
        InitializeComponent();
        if (group is null || group.Snippets.Count == 0)
        {
            SourceFrame.IsVisible = false;
            Missing.IsVisible = true;
            Location.Text = $"{key.ViewTypeName} / {key.PanelKey} / {key.ItemIndex}";
            return;
        }

        foreach (var snippet in group.Snippets)
        {
            SourceTabs.Items.Add(new DesktopTabItem { Header = snippet.TabTitle, DataContext = snippet });
        }

        SourceTabs.SelectedIndex = 0;
        EnsureSelectedViewer();
        SourceTabs.SelectionChanged += HandleSelectionChanged;
    }

    private void HandleSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        EnsureSelectedViewer();
    }

    private void EnsureSelectedViewer()
    {
        if (SourceTabs.SelectedItem is DesktopTabItem { Content: null, DataContext: ShowCaseCodeSnippet snippet } tab)
        {
            tab.Content = new GalleryCodeViewer(snippet.Text, snippet.Language);
        }
    }

    public void Dispose()
    {
        SourceTabs.SelectionChanged -= HandleSelectionChanged;
        foreach (var tab in SourceTabs.Items.OfType<DesktopTabItem>())
        {
            (tab.Content as GalleryCodeViewer)?.Dispose();
        }
        SourceTabs.Items.Clear();
    }
}
