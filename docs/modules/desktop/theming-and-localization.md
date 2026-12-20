# Desktop 主题、本地化与展示模型

[Desktop 模块](overview.md)随应用选择的设计语言和界面语言工作。设计语言决定主题与 Token，界面语言决定文案。两种切换分别有自己的输入和订阅。

## 主题如何进入控件

1. 产品在应用中登记设计语言、控件取值包和可用主题。`UseGalleryKit` 为工具包控件登记通用取值规则。
2. 取值规则读取全局 Token 并写入自身控件 Token。模板通过资源和 `ControlTheme` 使用这些值，避免在模板中按语言名称分支。
3. 主题或设计语言改变时，主题管理器重新提供对应值，工作区从实际生效的配置同步状态。主题目录改变时刷新可选主题和设计语言列表。

例如，`ShowCaseItemToken` 的卡片圆角取自全局大圆角，阴影来自三级阴影，卡片内边距和延迟占位高度取自尺寸单位。需要改变整个工具包的节奏时调整取值规则或相应覆写。单个示例的业务样式留在产品页面。

### 取值归属

| 控件范围 | 自身 Token |
| --- | --- |
| 窗口标题与页首 | `GalleryWindowTitleBarToken`、`GalleryShowCaseHeaderToken` |
| 吸顶与卡片布局 | `GalleryStickyTabsHostToken`、`ShowCasePanelToken`、`ShowCaseItemToken` |
| 放大舞台 | `ShowCaseZoomOverlayToken` |
| 图标与色板 | `IconInfoItemToken`、`ColorItemControlToken` |

### 工作区命令

| 动作 | 状态来源与限制 |
| --- | --- |
| 切换浅色、深色或跟随系统 | `AppearanceMode` 表示用户偏好。系统外观变化只在跟随模式下驱动外观更新 |
| 切换主题与设计语言 | `AvailableThemes`、`DesignLanguages` 来源于已登记目录。选择主题后以实际应用状态更新当前项 |
| 调整品牌色和中性色 | 仅为当前设计语言允许调整的种子提供入口。品牌色对应 `ColorPrimary`，中性色对应 `BaseColor` |
| 动效、紧凑与波纹 | 使用工作区命令提交配置，避免直接修改每个示例的控件属性 |
| 阅读方向 | 支持跟随语言和显式左右方向。切换界面语言时保留显式选择 |

系统外观、主题目录、语言和阅读方向订阅由工作区持有。释放边界见[工作区和平台](shell-and-platform.md)。

## 本地化

工具包维护标题和语义预览等通用文字，对应的资源种类为 `GalleryShowCaseHeaderLangResourceKind` 和 `SemanticPartPreviewLangResourceKind`。产品自己维护导航、场景说明、版本信息和外部链接。现有资源覆盖 `en-US`、`zh-CN`、`zh-TW`、`pt-BR`。

`GalleryLocalizedText<TResourceKind>` 实现 `IGalleryLocalizedText`，保存资源种类与备用文字，解析时查询当前应用的本地化服务。没有当前应用或本地化服务时使用备用文字。存在服务时，缺失翻译如何处理由本地化服务决定。侧栏适配器在生成导航节点时解析标题，导航键保持稳定。

部件说明随当前界面语言更新。`SemanticPartPreview` 激活时将已匹配的 `SemanticPartDescription` 加入逻辑树，`Description` 接收动态语言资源，部件列表和详情共用同一条说明。切换页签或离开页面时，预览解除属性订阅并移除这些逻辑子项。重新打开预览时，缓存的条目重新读取当前语言。

迁移时同时检查 XLIFF 的文件 ID、语言种类、模块标识和消费方覆盖路径。只改 C# 命名空间可能导致默认文本正常而产品覆写失效。可选一条通用标题和一条产品覆盖文案，切换语言后分别观察。

## 通用展示模型

- `PackageIconItem` 组织图标名、类型、实例和创建委托。`IconGallery` 与 `IconInfoItem` 展示产品提供的图标数据。产品负责选择可用图标包。
- `PaletteMetaItem` 组织色板说明，`PaletteColorInfo` 提供色值、画刷、文字颜色和显示名。`ColorListControl` 与 `ColorItemControl` 负责展示。
- 这些模型描述如何呈现传入的数据。品牌素材、具名主题集合与产品文案不写入基础库。
