using System.Diagnostics.CodeAnalysis;
using AtomUI.Controls;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;

namespace AtomUI.GalleryKit.Desktop.Shell;

internal sealed class GalleryMediaBreakPointResolver : IDisposable
{
    private static readonly (object Key, MediaBreakPoint BreakPoint)[] s_thresholds =
    [
        (SharedTokenKind.ScreenXXXLMin, MediaBreakPoint.ExtraExtraExtraLarge),
        (SharedTokenKind.ScreenXXLMin, MediaBreakPoint.ExtraExtraLarge),
        (SharedTokenKind.ScreenXLMin, MediaBreakPoint.ExtraLarge),
        (SharedTokenKind.ScreenLGMin, MediaBreakPoint.Large),
        (SharedTokenKind.ScreenMDMin, MediaBreakPoint.Medium),
        (SharedTokenKind.ScreenSMMin, MediaBreakPoint.Small)
    ];

    private readonly Action _changed;
    private readonly Control _host;
    private readonly int[] _widths = new int[s_thresholds.Length];

    internal GalleryMediaBreakPointResolver(Control host, Action changed)
    {
        _changed = changed;
        _host    = host;
        for (var i = 0; i < s_thresholds.Length; i++)
        {
            _widths[i] = ReadThreshold(i);
        }

        host.ResourcesChanged += HandleResourcesChanged;
        host.ActualThemeVariantChanged += HandleVariantChanged;
    }

    internal MediaBreakPoint Resolve(double width)
    {
        for (var i = 0; i < s_thresholds.Length; i++)
        {
            if (width >= _widths[i])
            {
                return s_thresholds[i].BreakPoint;
            }
        }
        return MediaBreakPoint.ExtraSmall;
    }

    public void Dispose()
    {
        _host.ResourcesChanged -= HandleResourcesChanged;
        _host.ActualThemeVariantChanged -= HandleVariantChanged;
    }

    private int ReadThreshold(int index)
    {
        _host.TryFindResource(s_thresholds[index].Key, _host.ActualThemeVariant, out var value);
        return ReadWidth(value, _widths[index]);
    }

    private void HandleResourcesChanged(object? sender, ResourcesChangedEventArgs e) => Refresh();

    private void HandleVariantChanged(object? sender, EventArgs e) => Refresh();

    private void Refresh()
    {
        // Publish each changed threshold in order so a theme change preserves breakpoint event ordering.
        for (var i = 0; i < s_thresholds.Length; i++)
        {
            var width = ReadThreshold(i);
            if (_widths[i] != width)
            {
                _widths[i] = width;
                _changed();
            }
        }
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026",
        Justification = "Screen tokens are integers. Local resources retain the same implicit conversion used by the previous Avalonia int property bindings.")]
    private static int ReadWidth(object? value, int current)
    {
        if (value is int width)
        {
            return width;
        }
        return ReferenceEquals(value, BindingOperations.DoNothing)
            ? current
            : BindingValue<int>.FromUntyped(value ?? AvaloniaProperty.UnsetValue).GetValueOrDefault();
    }
}
