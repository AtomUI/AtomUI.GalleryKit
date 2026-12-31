# Changelog

All notable changes to AtomUI.GalleryKit are documented in this file.

`AtomUI.GalleryKit` follows Semantic Versioning 2.0.0.

## 6.4.3

`2026-12-30`

- Breaking Changes
  - Update GalleryKit Desktop, its value packages and the optional snippet generator to `6.4.3`. Upgrade AtomUI to `6.4.2`. [Package versions](docs/releases/6.4.3-api-changes.md#packages)
  - Rebuild the application, extensions and AXAML to resolve the new generated registration type. [Generated registration](docs/releases/6.4.3-api-changes.md#registration)

## 6.4.2

`2026-12-30`

- Breaking Changes
  - Install a matching GalleryKit value package for each enabled design language. Keep AtomUI at `6.4.1`. [Theme packages](docs/releases/6.4.2-api-changes.md#theme-packages)
  - Rebuild and redeploy the application host with GalleryKit so its startup image includes the new token declarations. [Startup image](docs/releases/6.4.2-api-changes.md#startup-image)
  - Remove direct uses of the generated token rule registrar and recompile projects that reference the 6.4.1 registration marker. [Registration](docs/releases/6.4.2-api-changes.md#registration)
- ShowCase
  - Keep source tabs, selections and scrollbars inside the rounded frame in focus mode and in the source drawer. Copy the active file from either view.
  - Leave space above and below the code and to the left of the line numbers. Align the horizontal scrollbar with the start of the code when line numbers are shown or hidden.
  - Respect the motion setting on the first zoom. Apply card padding, borders and corners to both plain and badged examples. Keep the inspector layout and its margins in sync as the available width changes.
- Theming
  - Source views, the shell, navigation, catalog and semantic previews now follow scoped theme values. The default source radius is 12 DIPs and the gap above inline source is 14 DIPs at regular density.
  - Set `GalleryTheme.IsTokenIsolationEnabled` on a subtree to configure the catalog card, shortcut, install command, copy button, resource preview, example index and zoom title independently. Existing override scopes remain the default. [Token mapping](docs/modules/desktop/theming-and-localization.md#独立配置与兼容性)

## 6.4.1

`2026-12-27`

- Breaking Changes
  - Update AtomUI, `AtomUI.GalleryKit.Desktop` and its optional snippet generator together to `6.4.1`. [Package versions](docs/releases/6.4.1-api-changes.md#packages)
  - Rebuild applications and AXAML that reference the previous generated registration type. [Generated registration](docs/releases/6.4.1-api-changes.md#registration)
- Workspace
  - Use `GalleryWindowTitleBar.UseWorkspaceTools` to show available design language, interface language and appearance settings in the title bar. Access them from one menu below 890 DIPs. Keep custom tools through `Tools` and `CompactTools`. [Workspace](docs/modules/desktop/shell-and-platform.md)
  - Show registered branding links in the adaptive sidebar. Keep the version visible when expanded and stack link icons vertically when collapsed.
- GalleryNavigationView
  - Open the selected category on the first click even when its sidebar group is already expanded.
  - Give component names the space reserved for category counts and arrows. Long names can wrap to two lines without shifting adjacent rows on selection. Hover or focus a component with the keyboard to see its full name and technical name.
- Catalog
  - Use `GalleryCatalogPanel` and `GalleryCatalogCard` for responsive rows with centered previews and independent detail and preview actions. Read the validated category route through `GalleryCatalog.CategoryPageKey`. [Catalog](docs/modules/desktop/configuration-and-routing.md#图鉴卡片与分类路由)
- ShowCase
  - Add breadcrumbs, header actions, an inline subtitle and collapsible metadata. Bind the example count and reading tools to the tab bar. Limit the reading width without moving the scrollbar. [Page layout](docs/modules/desktop/showcase.md#选择页首和工具栏)
  - Mark a lead example or put descriptions above previews with `ShowCaseItem.Presentation`. Keep the active preview attached and preserve valid scroll positions across mode changes. Start a newly selected example below the sticky toolbar. Number visible entries consecutively and keep `SelectedIndex` in declaration order. Enable inline source through `ShowCaseExplorer.IsFocusSourceEnabled`.
  - Bind to the read-only `ShowCaseItem.IsZoomed` to adapt a live preview to the zoom stage. Open source from the stage and press Escape to return one layer at a time. [Zoom](docs/modules/desktop/showcase.md#放大时保留原实例)
  - Prevent duplicate attachment when tabs first pin in a plain Avalonia window. Load deferred examples when the panel scrolls internally and keep the page position when zooming the last example.
  - Set `ShowCasePanel.IsDeferredContentReleaseEnabled` to free the examples of a long page that lie far from the viewport and rebuild them when they come near again, which lowers memory use. Released previews keep their measured height. Examples that the user has interacted with retain their state. Opt a single example out with `ShowCaseItem.IsDeferredContentReleaseEnabled` and set the distance with `DeferredReleaseViewportBuffer`. [Releasing off-screen content](docs/modules/desktop/showcase.md#释放离开视口的内容)

## 6.4.0

`2026-12-24`

This release includes the changes listed under 6.4.0-preview.1. The items below cover the changes made since that preview.

- Breaking Changes
  - Update AtomUI and both GalleryKit packages to `6.4.0` together, then rebuild compiled AXAML. [Packages](docs/releases/6.4.0-api-changes.md#packages)
  - Recompile code that uses `ShowCasePanelTokenKey`. Migrate keys stored as numbers, since `MaxColumns`, `MinItemWidth` and `RowGap` have new values. [Token keys](docs/releases/6.4.0-api-changes.md#token-keys)
  - Remove duplicate branding link keys and supply positive, finite window sizes. `UseGalleryKit` now rejects other values. [Configuration checks](docs/releases/6.4.0-api-changes.md#configuration)
  - Update custom `SemanticPartPreview` templates to host the sample in a `VisualLayerManager`. [Semantic previews](docs/releases/6.4.0-api-changes.md#semantic-preview)
- Navigation
  - Add `GalleryNavigationView`, a searchable sidebar that narrows to an icon rail and opens over the page in small windows. Existing `IGallerySidebarNavHost` sidebars keep working.
  - Search pages by localized title, technical name or alias. Register aliases and previews with `GalleryKitOptions.Catalog`.
  - Return from a component to its catalog position with `OpenFromCatalog` and `ReturnToCatalog`.
- ShowCase
  - Read one example at a time with `ShowCaseExplorer`, which lists the other examples beside or above it.
  - Align cards in rows with `ShowCasePanel.LayoutMode`. Set `ShowCaseItem.MinColumnWidth` to give wide examples a full row when columns are too narrow.
  - Open the source drawer above an enlarged example.
- Page controls
  - Build overview and resource pages with `GalleryPageFrame`, `GalleryTilePanel`, `GalleryOverviewPanel`, `GalleryShortcut` and `GalleryResourcePreview`.
  - Copy source or installation commands with `GalleryCopyButton` and `GalleryInstallCommand`. Show dialogs above the workspace with `GalleryOverlay`.
- GalleryWindowTitleBar
  - Show a shorter caption in narrow windows with `CompactTitle` and place a navigation button with `NavigationToggle`. Supply a small product mark through `Branding.CompactLogo`.
- Semantic previews
  - Keep highlights inside the preview while scrolling and below sticky headers.

## 6.4.0-preview.1

`2026-12-20`

First release of GalleryKit as separate packages. It replaces `AtomUI.Toolkits.GalleryBase` 6.3.5.

- Breaking Changes
  - Replace the `AtomUI.Toolkits.GalleryBase` package, namespaces and AXAML namespace, and call `UseGalleryKit` in place of `UseGalleryBase`. [Packages and names](docs/releases/6.4.0-preview.1-api-changes.md#gallery-base)
  - Replace the `*TokenKind` enums with `*TokenKey` and remove `MetadataItemSpacing` overrides. [Token keys](docs/releases/6.4.0-preview.1-api-changes.md#token-keys)
  - Rename `GalleryCodeViewer.ShowLineNumbers` to `IsLineNumberColumnVisible`. [Code viewer](docs/releases/6.4.0-preview.1-api-changes.md#code-viewer)
- Generator
  - Publish `AtomUI.GalleryKit.Desktop.Generator`, which extracts AXAML and C# snippets for each showcase card.
- Source viewer
  - Fix the first request to open the source drawer being dropped.
  - Keep search controls visible in every theme and keep the match counter in step with the editor selection.
- Semantic previews
  - Refresh part descriptions when the interface language changes.
