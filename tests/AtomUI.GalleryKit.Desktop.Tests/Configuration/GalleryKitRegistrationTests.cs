using System.Reflection;
using AtomUI.GalleryKit.Desktop.Configuration;
using Avalonia;
using Avalonia.Headless.XUnit;
using Avalonia.Metadata;
using Shouldly;
using Xunit;

namespace AtomUI.GalleryKit.Desktop.Tests.Configuration;

public class GalleryKitRegistrationTests
{
    [Fact]
    public void Desktop_exposes_a_single_gallery_xaml_namespace()
    {
        const string uri = "https://atomui.net/gallery-kit/desktop";
        var assembly = typeof(GalleryKitOptions).Assembly;
        var definitions = assembly.GetCustomAttributes<XmlnsDefinitionAttribute>();
        var prefix = assembly.GetCustomAttributes<XmlnsPrefixAttribute>().Single();

        definitions.Select(definition => definition.XmlNamespace).Distinct().Single().ShouldBe(uri);
        prefix.XmlNamespace.ShouldBe(uri);
        prefix.Prefix.ShouldBe("gallery");
    }

    [AvaloniaFact]
    public void Registration_without_options_leaves_the_gallery_unconfigured()
    {
        GalleryKitConfigurationProvider.Current.ShouldBeNull();
        var error = Should.Throw<GalleryConfigurationException>(() => GalleryKitConfigurationProvider.GetRequired());
        error.Message.ShouldContain(nameof(ThemeManagerBuilderExtensions.UseGalleryKit));
    }

    [AvaloniaFact]
    public void Duplicate_entry_rejects_before_configuration_callback_or_global_state_change()
    {
        // The fixture already registered the package. Exercise the public incremental registration path.
        var application = Application.Current!;
        var originalConfiguration = GalleryKitConfigurationProvider.Get(application);
        var callbacks = 0;

        var error = Should.Throw<InvalidOperationException>(() =>
            application.GetAtomUI().LoadPackages(builder => builder.UseGalleryKit(_ => callbacks++)));

        error.Message.ShouldContain(ThemeManagerBuilderExtensions.PackageId);
        callbacks.ShouldBe(0);
        GalleryKitConfigurationProvider.Get(application).ShouldBeSameAs(originalConfiguration);
    }
}
