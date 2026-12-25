using AtomUI.Desktop.Controls;
using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Shell;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// The title bar of the Gallery workspace window. It adds a <see cref="Menu" /> area on the left of the bar.
/// </summary>
[PseudoClasses(CompactTitlePseudoClass, CompactToolsPseudoClass)]
public class GalleryWindowTitleBar : WindowTitleBar
{
    /// <summary>Identifies the <see cref="Tools"/> property.</summary>
    public static readonly StyledProperty<Control?> ToolsProperty =
        AvaloniaProperty.Register<GalleryWindowTitleBar, Control?>(nameof(Tools));

    /// <summary>Workspace tools displayed in the right add-on area at 890 DIPs and above.</summary>
    public Control? Tools
    {
        get => GetValue(ToolsProperty);
        set => SetValue(ToolsProperty, value);
    }

    /// <summary>Identifies the <see cref="CompactTools"/> property.</summary>
    public static readonly StyledProperty<Control?> CompactToolsProperty =
        AvaloniaProperty.Register<GalleryWindowTitleBar, Control?>(nameof(CompactTools));

    /// <summary>Optional menu replacing the wide tools below 890 DIPs.</summary>
    public Control? CompactTools
    {
        get => GetValue(CompactToolsProperty);
        set => SetValue(CompactToolsProperty, value);
    }

    private const string CompactToolsPseudoClass = ":compact-tools";
    private const string CompactTitlePseudoClass = ":compact-title";
    private const double CompactTitleThreshold = 890;

    /// <summary>Identifies the <see cref="CompactTitle"/> property.</summary>
    public static readonly StyledProperty<string?> CompactTitleProperty =
        AvaloniaProperty.Register<GalleryWindowTitleBar, string?>(nameof(CompactTitle));

    /// <summary>
    /// The optional caption displayed below 890 DIPs. The window keeps its complete system title.
    /// A missing or blank caption leaves the regular title in place.
    /// </summary>
    public string? CompactTitle
    {
        get => GetValue(CompactTitleProperty);
        set => SetValue(CompactTitleProperty, value);
    }

    /// <summary>
    /// Identifies the <see cref="Menu" /> property.
    /// </summary>
    public static readonly StyledProperty<Control?> MenuProperty =
        AvaloniaProperty.Register<GalleryWindowTitleBar, Control?>(nameof(Menu));

    /// <summary>
    /// Content shown in the left add-on area of the title bar, normally the menu of the Gallery workspace. The
    /// value is forwarded to the inherited <c>LeftAddOn</c> property whenever it changes. The default is
    /// <see langword="null" />, which shows nothing in that area.
    /// </summary>
    public Control? Menu
    {
        get => GetValue(MenuProperty);
        set => SetValue(MenuProperty, value);
    }

    /// <summary>Identifies the <see cref="NavigationToggle"/> property.</summary>
    public static readonly StyledProperty<Control?> NavigationToggleProperty =
        AvaloniaProperty.Register<GalleryWindowTitleBar, Control?>(nameof(NavigationToggle));

    /// <summary>Navigation action placed with the menu inside the native left add-on safe area.</summary>
    public Control? NavigationToggle
    {
        get => GetValue(NavigationToggleProperty);
        set => SetValue(NavigationToggleProperty, value);
    }

    private readonly StackPanel _tools = new() { Orientation = Avalonia.Layout.Orientation.Horizontal };

    static GalleryWindowTitleBar()
    {
        MenuProperty.Changed.AddClassHandler<GalleryWindowTitleBar>((bar, _) => bar.UpdateTools());
        NavigationToggleProperty.Changed.AddClassHandler<GalleryWindowTitleBar>((bar, _) => bar.UpdateTools());
        CompactTitleProperty.Changed.AddClassHandler<GalleryWindowTitleBar>((bar, _) => bar.UpdateTitleMode());
    }

    /// <inheritdoc />
    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        if (e.PreviousSize.Width == 0 ||
            (e.PreviousSize.Width < CompactTitleThreshold) != (e.NewSize.Width < CompactTitleThreshold))
        {
            UpdateTitleMode();
        }
    }

    /// <summary>
    /// Installs standard design language, UI language and appearance menus for the given workspace.
    /// Only enabled capabilities are offered. Custom right add-ons still take precedence.
    /// </summary>
    public void UseWorkspaceTools(GalleryKitConfiguration configuration, GalleryWorkspaceViewModel workspace)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(workspace);
        (Tools, CompactTools) = GalleryWorkspaceTools.Create(configuration.Shell, workspace);
    }

    private void UpdateTitleMode()
    {
        PseudoClasses.Set(CompactToolsPseudoClass, Bounds.Width < CompactTitleThreshold);
        PseudoClasses.Set(CompactTitlePseudoClass,
            Bounds.Width < CompactTitleThreshold && !string.IsNullOrWhiteSpace(CompactTitle));
    }

    private void UpdateTools()
    {
        LeftAddOn = null;
        _tools.Children.Clear();
        if (NavigationToggle is null)
        {
            LeftAddOn = Menu;
            return;
        }
        _tools.Children.Add(NavigationToggle);
        if (Menu is not null)
        {
            _tools.Children.Add(Menu);
        }
        LeftAddOn = _tools;
    }
}
