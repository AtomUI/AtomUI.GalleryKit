// Compiled outside the repository with the candidate NuGet packages only.
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using AtomUI;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.DesignLanguages.PrimeNG;
using AtomUI.DesignLanguages.Shadcn;
using AtomUI.Desktop.Controls;
using AtomUI.GalleryKit.Desktop;
using AtomUI.GalleryKit.Desktop.Controls.DesignTokens;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using ReactiveUI.Avalonia;
using Border = Avalonia.Controls.Border;
using Window = Avalonia.Controls.Window;

var omitted = args[0];
try
{
    AppBuilder.Configure<Host>().UseHeadless(new AvaloniaHeadlessPlatformOptions())
        .UseReactiveUI(_ => { }).UseAtomUI(builder =>
        {
            builder.UseDesktopControls();
            builder.UseGalleryKit();
            builder.UseAntDesign();
            builder.UsePrimeNG();
            builder.UseShadcn();
            builder.WithInitialDesignLanguage<AntDesignLanguage>();
        }).SetupWithoutStarting();
}
catch (Exception error) when (omitted != "None" &&
                              error.ToString().Contains("Controls without a token rule") &&
                              error.ToString().Contains($"under '{omitted}'"))
{
    Console.WriteLine($"PASS rejected missing AtomUI.GalleryKit.Desktop.Themes.{omitted}");
    return;
}
if (omitted != "None")
{
    throw new InvalidOperationException($"The host started without {omitted} values.");
}

var keyType = typeof(ShowCasePanelTokenKey);
var keys = keyType.Assembly.GetExportedTypes()
    .Where(type => type.IsEnum && type.Namespace == keyType.Namespace && type.Name.EndsWith("TokenKey", StringComparison.Ordinal))
    .SelectMany(type => Enum.GetValues(type).Cast<object>())
    .Where(key => (int)key < 0).ToArray();
if (keys.Length != 184)
{
    throw new InvalidOperationException($"Review the GalleryKit own token inventory ({keys.Length}).");
}

var view = new Border();
var scope = new ThemeConfigProvider { Child = view };
var window = new Window { Content = scope };
try
{
    window.Show();
    var manager = Application.Current!.GetThemeManager()!;
    var compact = new ThemeConfigBuilder().WithDensity(DesignDensity.Compact).Build();
    var overrides = new ThemeConfigBuilder().WithToken("LineWidth", "3").WithToken("FontSize", "20")
        .WithControl(GalleryShowCaseSourceTokens.Identity,
            new ControlThemeConfigBuilder().WithToken("FrameCornerRadius", "17").Build()).Build();
    foreach (var selection in new[] { ThemeSelection.Of<PrimeNGLanguage>(), ThemeSelection.Of<ShadcnLanguage>(),
                                      ThemeSelection.Of<AntDesignLanguage>() })
    {
        foreach (var appearance in new[] { ThemeAppearance.Light, ThemeAppearance.Dark })
        {
            var change = manager.ApplyAsync(selection.WithAppearance(appearance));
            var timer = Stopwatch.StartNew();
            while (!change.IsCompleted && timer.Elapsed < TimeSpan.FromSeconds(15))
            {
                Dispatcher.UIThread.RunJobs();
                Thread.Sleep(1);
            }
            if (!change.IsCompleted)
            {
                throw new TimeoutException($"Cannot switch to {selection.Language} {appearance}.");
            }
            var result = change.GetAwaiter().GetResult();
            if (result.Status != ThemeTransitionStatus.Committed)
            {
                throw new InvalidOperationException($"Theme transition failed: {result.Status}", result.Exception);
            }

            scope.Config = null;
            var defaults = Snapshot();
            scope.Config = compact;
            var dense = Snapshot();
            scope.Config = overrides;
            var local = Snapshot();
            scope.Config = null;
            var restored = Snapshot();
            if (!new Thickness(0, 14, 0, 0).Equals(defaults[ShowCaseExplorerTokenKey.FocusSourceMargin]) ||
                !new Thickness(0, 8, 0, 0).Equals(dense[ShowCaseExplorerTokenKey.FocusSourceMargin]) ||
                !new CornerRadius(17).Equals(local[GalleryShowCaseSourceTokenKey.FrameCornerRadius]) ||
                keys.Any(key => !Equals(defaults[key], restored[key])))
            {
                throw new InvalidOperationException($"Incorrect scoped values for {selection.Language} {appearance}.");
            }
            Console.WriteLine($"PASS {AppContext.TargetFrameworkName} {selection.Language} {appearance}, {keys.Length} keys, default/compact/override/clear");
        }
    }
}
finally
{
    window.Close();
}

System.Collections.Generic.Dictionary<object, object> Snapshot()
{
    Dispatcher.UIThread.RunJobs();
    return keys.ToDictionary(key => key, key =>
    {
        if (!view.TryFindResource(key, out var value) || value is null)
        {
            throw new InvalidOperationException($"Missing resource {key.GetType().Name}.{key}.");
        }
        return value is Avalonia.Media.ISolidColorBrush brush ? (object)(brush.Color, brush.Opacity) : value;
    });
}

internal sealed partial class Host : Application;
