using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.GalleryKit.Desktop.Controls;

/// <summary>
/// Catalog entry with a centered concept preview and a caption supplied through
/// <see cref="ContentControl.Content"/>. Detail and original-size preview actions are independent.
/// </summary>
public sealed class GalleryCatalogCard : ContentControl
{
    /// <summary>Identifies the <see cref="Preview"/> property.</summary>
    public static readonly StyledProperty<object?> PreviewProperty =
        AvaloniaProperty.Register<GalleryCatalogCard, object?>(nameof(Preview));

    /// <summary>Artwork centered in the preview area independently of either action.</summary>
    public object? Preview
    {
        get => GetValue(PreviewProperty);
        set => SetValue(PreviewProperty, value);
    }

    /// <summary>Identifies the <see cref="Command"/> property.</summary>
    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<GalleryCatalogCard, ICommand?>(nameof(Command));

    /// <summary>Command invoked by the main detail action.</summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Identifies the <see cref="PreviewCommand"/> property.</summary>
    public static readonly StyledProperty<ICommand?> PreviewCommandProperty =
        AvaloniaProperty.Register<GalleryCatalogCard, ICommand?>(nameof(PreviewCommand));

    /// <summary>Optional command for the separate original-size preview action.</summary>
    public ICommand? PreviewCommand
    {
        get => GetValue(PreviewCommandProperty);
        set => SetValue(PreviewCommandProperty, value);
    }

    /// <summary>Identifies the <see cref="CommandParameter"/> property.</summary>
    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<GalleryCatalogCard, object?>(nameof(CommandParameter));

    /// <summary>Entry identifier or model passed to either command.</summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }
}
