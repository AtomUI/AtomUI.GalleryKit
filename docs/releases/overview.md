# 版本发布记录

本目录按版本维护公共 API 变化和迁移示例。正式发布摘要由仓库根目录的 [CHANGELOG.md](../../CHANGELOG.md) 与 [CHANGELOG.zh-CN.md](../../CHANGELOG.zh-CN.md) 维护，编写要求见[Changelog 与 API 变动](../engineering/changelog.md)。

## 6.4.3（未发布）

[Migration guide](6.4.3-api-changes.md) · [迁移指南](6.4.3-api-changes.zh-CN.md) · [API Breaks · 机器清单](6.4.3-api-breaks.json)

清单覆盖 `6.4.2 → 6.4.3`。将 GalleryKit 包统一升级至 `6.4.3`，将 AtomUI 升级至 `6.4.2`，重新编译应用、扩展及其 AXAML。

## 6.4.2

[Migration guide](6.4.2-api-changes.md) · [迁移指南](6.4.2-api-changes.zh-CN.md) · [API Breaks · 机器清单](6.4.2-api-breaks.json)

清单覆盖 `6.4.1 → 6.4.2`。为每种已启用的设计语言安装同版取值包并重新构建宿主，AtomUI 保持 `6.4.1`。

## 6.4.1

[Migration guide](6.4.1-api-changes.md) · [迁移指南](6.4.1-api-changes.zh-CN.md) · [API Breaks · 机器清单](6.4.1-api-breaks.json)

清单覆盖 `6.4.0 → 6.4.1`。AtomUI 与两个 GalleryKit 包同步升级至 `6.4.1`。引用旧版生成注册类型的应用需重新编译。

## 6.4.0

[Migration guide](6.4.0-api-changes.md) · [迁移指南](6.4.0-api-changes.zh-CN.md) · [API Breaks · 机器清单](6.4.0-api-breaks.json)

清单覆盖 `6.4.0-preview.1 → 6.4.0`。从 GalleryBase 6.3.5 升级时，先应用 `6.4.0-preview.1` 的迁移步骤。

## 6.4.0-preview.1

[Migration guide](6.4.0-preview.1-api-changes.md) · [迁移指南](6.4.0-preview.1-api-changes.zh-CN.md)

GalleryKit 的首个发布版本。指南依据已发布的包补写，原发布提交不含这些文件。GalleryBase 的包 ID 不同，因此没有机器清单。
