using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>Copies unformatted source or installation text and reports the result in place.</summary>
public sealed class GalleryCopyButton : TemplatedControl
{
    /// <summary>Identifies the optional localized label for the copy action.</summary>
    public static readonly StyledProperty<string?> CopyLabelProperty =
        AvaloniaProperty.Register<GalleryCopyButton, string?>(nameof(CopyLabel));

    /// <summary>Page-specific wording for the copy action. The default follows the interface locale.</summary>
    public string? CopyLabel
    {
        get => GetValue(CopyLabelProperty);
        set => SetValue(CopyLabelProperty, value);
    }

    /// <summary>Identifies the <see cref="Text"/> property.</summary>
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<GalleryCopyButton, string?>(nameof(Text));

    /// <summary>Original clipboard payload, independent of wrapping and syntax highlighting.</summary>
    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    private readonly DispatcherTimer _feedback = new() { Interval = TimeSpan.FromSeconds(2) };
    private int _request;

    /// <summary>Creates a localized copy action.</summary>
    public GalleryCopyButton()
    {
        _feedback.Tick += HandleTimeout;
        AddHandler(Button.ClickEvent, HandleCopy);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ResetFeedback();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CopyLabelProperty)
        {
            PseudoClasses.Set(":custom", !string.IsNullOrWhiteSpace(CopyLabel));
        }
        if (change.Property == TextProperty)
        {
            ResetFeedback();
        }
    }

    private async void HandleCopy(object? sender, RoutedEventArgs e)
    {
        if (Text is not { Length: > 0 } text)
        {
            return;
        }
        e.Handled = true;
        ResetFeedback();
        var request = _request;
        var copied = false;
        try
        {
            if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
            {
                var item = new DataTransferItem();
                item.SetText(text);
                var transfer = new DataTransfer();
                transfer.Add(item);
                await clipboard.SetDataAsync(transfer);
                copied = true;
            }
        }
        catch (Exception error)
        {
            Trace.TraceWarning("Clipboard write failed: {0}", error.Message);
        }
        if (_request == request)
        {
            PseudoClasses.Set(copied ? ":copied" : ":failed", true);
            _feedback.Start();
        }
    }

    private void HandleTimeout(object? sender, EventArgs e)
    {
        ResetFeedback();
    }

    private void ResetFeedback()
    {
        _request++;
        _feedback.Stop();
        PseudoClasses.Set(":copied", false);
        PseudoClasses.Set(":failed", false);
    }
}
