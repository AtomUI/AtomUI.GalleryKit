using System.Diagnostics.CodeAnalysis;
using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;

namespace AtomUI.GalleryKit.Desktop.Shell;

internal sealed class GalleryMediaBreakPointResolver : IDisposable
{
    private static readonly (SharedTokenKey Key, MediaBreakPoint BreakPoint)[] s_thresholds =
    [
        (SharedTokenKey.ScreenXXXLMin, MediaBreakPoint.ExtraExtraExtraLarge),
        (SharedTokenKey.ScreenXXLMin, MediaBreakPoint.ExtraExtraLarge),
        (SharedTokenKey.ScreenXLMin, MediaBreakPoint.ExtraLarge),
        (SharedTokenKey.ScreenLGMin, MediaBreakPoint.Large),
        (SharedTokenKey.ScreenMDMin, MediaBreakPoint.Medium),
        (SharedTokenKey.ScreenSMMin, MediaBreakPoint.Small)
    ];

    private readonly CompositeDisposable _subscriptions = new();
    private readonly int[] _widths = new int[s_thresholds.Length];

    internal GalleryMediaBreakPointResolver(Control host, Action changed)
    {
        // The host assigns its resolver after construction. Populate the initial snapshot without
        // notifying it, then report each effective threshold change in descending screen order.
        var initialized = false;
        for (var i = 0; i < s_thresholds.Length; i++)
        {
            var index = i;
            _subscriptions.Add(host.GetResourceObservable(s_thresholds[index].Key).Subscribe(value =>
            {
                var width = ReadWidth(value, _widths[index]);
                if (width != _widths[index])
                {
                    _widths[index] = width;
                    if (initialized)
                    {
                        changed();
                    }
                }
            }));
        }
        initialized = true;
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

    public void Dispose() => _subscriptions.Dispose();

    [UnconditionalSuppressMessage("Trimming", "IL2026",
        Justification = "Screen tokens are integers. Local resources retain the same implicit conversion used by the previous Avalonia int property bindings.")]
    private static int ReadWidth(object? value, int current)
    {
        if (value is int width)
        {
            return width;
        }
        // Detaching can invalidate the resource lookup before the visual tree subscription
        // is released. A missing threshold must not make every width look like the widest tier.
        if (value is null || ReferenceEquals(value, AvaloniaProperty.UnsetValue) ||
            ReferenceEquals(value, BindingOperations.DoNothing))
        {
            return current;
        }

        return BindingValue<int>.FromUntyped(value).GetValueOrDefault();
    }
}
