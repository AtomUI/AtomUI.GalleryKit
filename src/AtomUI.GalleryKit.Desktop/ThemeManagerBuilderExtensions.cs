using AtomUI.Generated.AtomUIGalleryKitDesktop;
using AtomUI.GalleryKit.Desktop.Configuration;

namespace AtomUI.GalleryKit.Desktop;

/// <summary>
/// Registers GalleryKit with an AtomUI application.
/// </summary>
public static class ThemeManagerBuilderExtensions
{
    internal const string PackageId = "AtomUI.GalleryKit.Desktop";

    /// <summary>
    /// Registers GalleryKit controls and their desktop controls dependency. Reference a matching
    /// GalleryKit theme package for each enabled design language.
    /// </summary>
    /// <param name="builder">
    /// The builder that assembles the application.
    /// </param>
    /// <param name="configure">
    /// Configures the product options of the Gallery. The resulting configuration is registered when the package
    /// is committed. When <see langword="null" />, no configuration is registered and
    /// <see cref="GalleryKitConfigurationProvider.GetRequired" /> throws.
    /// </param>
    /// <returns>
    /// The builder, for chaining.
    /// </returns>
    public static IAtomUIBuilder UseGalleryKit(this IAtomUIBuilder builder,
                                               Action<GalleryKitOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return PackageMetadata.Definition.Register(builder, package =>
        {
            package.DependsOn(static root => global::AtomUI.Desktop.Controls.ThemeManagerBuilderExtensions.UseDesktopControls(root));
            if (configure is not null)
            {
                var options = new GalleryKitOptions();
                configure(options);
                var configuration = options.BuildConfiguration();
                package.OnCommit(context => context.Own(
                    GalleryKitConfigurationProvider.Register(context.Application, configuration)));
            }
        });
    }
}
