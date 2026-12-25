using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.Icons.AntDesign;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using DesktopControls = AtomUI.Desktop.Controls;
using Label = AtomUI.GalleryKit.Desktop.Localization.GalleryReadingLangResourceKind;

namespace AtomUI.GalleryKit.Desktop.Shell;

internal static class GalleryWorkspaceTools
{
    internal static (Control? Wide, Control? Compact) Create(GalleryShellConfiguration shell, GalleryWorkspaceViewModel workspace)
    {
        var theme = shell.IsThemeMenuEnabled && workspace.IsThemeAvailable;
        var language = shell.IsLanguageMenuEnabled && workspace.LanguageManager?.SupportedLanguages.Count > 1;
        if (!theme && !language)
        {
            return (null, null);
        }

        var wide = new StackPanel { Orientation = Orientation.Horizontal };
        if (theme && workspace.DesignLanguages.Count > 1)
        {
            wide.Children.Add(CreateButton(Label.DesignLanguage, AntDesignIconKind.SkinOutlined, AddDesignLanguages));
        }
        if (language)
        {
            wide.Children.Add(CreateButton(Label.InterfaceLanguage, AntDesignIconKind.TranslationOutlined, AddLanguages));
        }
        if (theme)
        {
            wide.Children.Add(CreateButton(Label.Appearance, AntDesignIconKind.BulbOutlined, AddAppearance));
        }

        return (wide, CreateButton(Label.Settings, AntDesignIconKind.MoreOutlined, AddSettings));

        void AddSettings(ItemCollection items)
        {
            if (theme && workspace.DesignLanguages.Count > 1)
            {
                AddGroup(items, Label.DesignLanguage, AddDesignLanguages);
            }
            if (language)
            {
                AddGroup(items, Label.InterfaceLanguage, AddLanguages);
            }
            if (theme)
            {
                AddGroup(items, Label.Appearance, AddAppearance);
            }
        }

        void AddDesignLanguages(ItemCollection items)
        {
            foreach (var name in workspace.DesignLanguages)
            {
                var item = Choice(name == workspace.CurrentDesignLanguage);
                item.Header = name;
                item.Command = workspace.SwitchDesignLanguageCommand;
                item.CommandParameter = name;
                items.Add(item);
            }
        }

        void AddLanguages(ItemCollection items)
        {
            var manager = workspace.LanguageManager!;
            foreach (var definition in manager.SupportedLanguages)
            {
                var item = Choice(definition.Tag == manager.Current.CurrentLanguage);
                item.Header = definition.NativeName;
                item.Click += (_, _) => manager.ChangeLanguage(definition.Tag);
                items.Add(item);
            }
        }

        void AddAppearance(ItemCollection items)
        {
            AddMode(items, Label.Light, ThemePreference.Light);
            AddMode(items, Label.Dark, ThemePreference.Dark);
            AddMode(items, Label.System, ThemePreference.System);
        }

        void AddMode(ItemCollection items, Label label, ThemePreference mode)
        {
            var item = Choice(workspace.AppearanceMode == mode);
            item.Bind(MenuItem.HeaderProperty, new DynamicResourceExtension(label));
            item.Command = workspace.SetAppearanceModeCommand;
            item.CommandParameter = mode;
            items.Add(item);
        }
    }

    private static DesktopControls.MenuItem Choice(bool selected) =>
        new() { ToggleType = MenuItemToggleType.Radio, IsChecked = selected };

    private static void AddGroup(ItemCollection items, Label label, Action<ItemCollection> populate)
    {
        var group = new DesktopControls.MenuItem();
        group.Bind(MenuItem.HeaderProperty, new DynamicResourceExtension(label));
        populate(group.Items);
        items.Add(group);
    }

    private static DesktopControls.IconButton CreateButton(Label label, AntDesignIconKind icon, Action<ItemCollection> populate)
    {
        // Read the active catalog and preferences on demand. Closed title bars have
        // no subscriptions to platform settings and build no hidden menu trees.
        var flyout = new DesktopControls.MenuFlyout();
        flyout.Opening += (_, _) =>
        {
            flyout.Items.Clear();
            populate(flyout.Items);
        };
        var button = new DesktopControls.IconButton { Icon = GalleryNavigationView.Icon(icon), Flyout = flyout };
        button.Bind(AutomationProperties.NameProperty, new DynamicResourceExtension(label));
        button.Bind(DesktopControls.ToolTip.TipProperty, new DynamicResourceExtension(label));
        return button;
    }
}
