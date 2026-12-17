using AtomUI.GalleryKit.Desktop.Configuration;
using Avalonia;
using Avalonia.Headless.XUnit;
using Shouldly;
using Xunit;

namespace AtomUI.GalleryKit.Desktop.Tests.Configuration;

public class GalleryBaseRegistrationTests
{
    [AvaloniaFact]
    public void Duplicate_entry_rejects_before_configuration_callback_or_global_state_change()
    {
        // The fixture already registered the package. Exercise the public incremental registration path.
        var application = Application.Current!;
        var originalConfiguration = GalleryBaseConfigurationProvider.Get(application);
        var callbacks = 0;

        var error = Should.Throw<InvalidOperationException>(() =>
            application.GetAtomUI().LoadPackages(builder => builder.UseGalleryBase(_ => callbacks++)));

        error.Message.ShouldContain(ThemeManagerBuilderExtensions.PackageId);
        callbacks.ShouldBe(0);
        GalleryBaseConfigurationProvider.Get(application).ShouldBeSameAs(originalConfiguration);
    }
}
