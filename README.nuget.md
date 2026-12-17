# AtomUI GalleryKit for Desktop

Use `AtomUI.GalleryKit.Desktop` for reusable navigation, showcase cards, semantic part previews and code viewing in Avalonia desktop and browser applications. Register the toolkit with `builder.UseGalleryBase(...)` and use `xmlns:gallery="https://atomui.net/gallery-kit/desktop"` in AXAML.

The optional `AtomUI.GalleryKit.Desktop.Generator` package builds a snippet catalog from the consuming project's AXAML and C# additional files. Reference it with `PrivateAssets="all"` in the project that owns the examples. The generator never runs in the application.

See the [GalleryKit documentation](https://github.com/AtomUI/AtomUI.GalleryKit/tree/main/docs) for integration details.
