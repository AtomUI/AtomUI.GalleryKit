using System.Reactive.Disposables;
using System.Runtime.CompilerServices;
using Avalonia;

namespace AtomUI.GalleryKit.Desktop.Configuration;

/// <summary>
/// Provides access to the <see cref="GalleryKitConfiguration" /> registered for each Avalonia application.
/// </summary>
public static class GalleryKitConfigurationProvider
{
    private static readonly ConditionalWeakTable<Application, GalleryKitConfiguration> Configurations = new();

    /// <summary>
    /// The configuration registered for the current application, or <see langword="null" /> when there is no
    /// current application or when no configuration is registered for it.
    /// </summary>
    public static GalleryKitConfiguration? Current => Application.Current is { } application ? Get(application) : null;

    /// <summary>
    /// Returns the configuration registered for the application.
    /// </summary>
    /// <param name="application">
    /// The application whose configuration is requested.
    /// </param>
    /// <returns>
    /// The registered configuration, or <see langword="null" /> when none is registered for the application.
    /// </returns>
    public static GalleryKitConfiguration? Get(Application application)
    {
        ArgumentNullException.ThrowIfNull(application);
        return Configurations.TryGetValue(application, out var configuration) ? configuration : null;
    }

    /// <summary>
    /// Returns the configuration registered for the current application.
    /// </summary>
    /// <returns>
    /// The configuration of the current application.
    /// </returns>
    /// <exception cref="GalleryConfigurationException">
    /// Thrown when no configuration is registered for the current application, for example because
    /// <see cref="ThemeManagerBuilderExtensions.UseGalleryKit" /> was called without product options.
    /// </exception>
    public static GalleryKitConfiguration GetRequired()
    {
        return Current
               ?? throw new GalleryConfigurationException(
                   "Call UseGalleryKit with a configuration callback before requesting the gallery configuration.");
    }

    /// <summary>
    /// Registers the configuration for this application until the package is unloaded.
    /// </summary>
    /// <param name="application">
    /// The application the configuration belongs to.
    /// </param>
    /// <param name="configuration">
    /// The configuration to register.
    /// </param>
    /// <returns>
    /// A disposable that ends the registration.
    /// </returns>
    internal static IDisposable Register(Application application, GalleryKitConfiguration configuration)
    {
        Configurations.Add(application, configuration);
        return Disposable.Create(() =>
        {
            if (ReferenceEquals(Get(application), configuration))
            {
                Configurations.Remove(application);
            }
        });
    }
}
