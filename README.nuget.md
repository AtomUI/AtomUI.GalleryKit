# AtomUI.GalleryKit

Build interactive component galleries for desktop and browser applications with [AtomUI](https://github.com/AtomUI/AtomUI) and Avalonia.

## Add a showcase card

Reference `AtomUI.GalleryKit.Desktop` and a matching GalleryKit value package for each enabled design language.

- AntDesign uses `AtomUI.GalleryKit.Desktop.Themes.AntDesign`.
- PrimeNG uses `AtomUI.GalleryKit.Desktop.Themes.PrimeNG`.
- Shadcn uses `AtomUI.GalleryKit.Desktop.Themes.Shadcn`.

GalleryKit `6.4.3` requires AtomUI `6.4.2`. Keep all GalleryKit packages at the same version. Call `builder.UseGalleryKit();` inside `UseAtomUI` and rebuild the application host after upgrading. A custom design language needs its own matching values or full coverage from a registered base language.

Add `xmlns:gallery="https://atomui.net/gallery-kit/desktop"` to your AXAML view. In this example, the slider controls the text size.

```xml
<gallery:ShowCasePanel Name="Examples">
    <gallery:ShowCaseItem Title="Font size" SourceKey="font-size">
        <StackPanel Spacing="12">
            <TextBlock Text="GalleryKit" FontSize="{Binding #SizeSlider.Value}" />
            <Slider x:Name="SizeSlider" Minimum="12" Maximum="48" Value="24" />
        </StackPanel>
    </gallery:ShowCaseItem>
</gallery:ShowCasePanel>
```

## Show source code

The optional `AtomUI.GalleryKit.Desktop.Generator` package extracts AXAML and C# snippets for each card. [Configure the generator](https://github.com/AtomUI/AtomUI.GalleryKit/blob/main/docs/modules/desktop-generator/overview.md) in the project that contains the examples.

[Documentation](https://github.com/AtomUI/AtomUI.GalleryKit/blob/main/docs/overview.md) · [Issues](https://github.com/AtomUI/AtomUI.GalleryKit/issues) · [LGPL-3.0](https://github.com/AtomUI/AtomUI.GalleryKit/blob/main/LICENSE)
