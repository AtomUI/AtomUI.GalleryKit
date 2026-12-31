# Desktop 主题、本地化与展示模型

[Desktop 模块](overview.md)随应用选择的设计语言和界面语言工作。设计语言决定主题与 Token，界面语言决定文案。两种切换分别有自己的输入和订阅。

## 主题如何进入控件

1. 产品在应用中登记设计语言、控件取值包和可用主题。`UseGalleryKit` 登记控件包，AtomUI 从已链接的取值包中匹配具体设计语言。
2. 取值规则读取全局 Token 并写入自身控件 Token。模板通过资源和 `ControlTheme` 使用这些值，避免在模板中按语言名称分支。
3. 主题或设计语言改变时，主题管理器重新提供对应值，工作区从实际生效的配置同步状态。主题目录改变时刷新可选主题和设计语言列表。

例如，`ShowCaseItemToken` 的卡片圆角取自全局大圆角，阴影来自三级阴影，卡片内边距和延迟占位高度取自尺寸单位。需要改变整个工具包的节奏时调整取值规则或相应覆写。单个示例的业务样式留在产品页面。

### 取值归属

| 控件范围 | 自身 Token |
| --- | --- |
| 窗口标题与页首 | `GalleryWindowTitleBarToken`、`GalleryShowCaseHeaderToken` |
| 吸顶与卡片布局 | `GalleryStickyTabsHostToken`、`ShowCasePanelToken`、`ShowCaseItemToken` |
| 工作区和页面 | `GalleryShellViewToken`、`GalleryNavigationViewToken`、`GalleryPageFrameToken` |
| 阅读和放大 | `ShowCaseExplorerToken`、`GalleryShowCaseSourceToken`、`GalleryCodeViewerToken`、`ShowCaseZoomOverlayToken` |
| 语义预览 | `SemanticPartPreviewToken` |
| 图鉴和资源 | `GalleryCatalogCardToken`、`GalleryResourcePreviewToken` |
| 快捷入口和安装 | `GalleryShortcutToken`、`GalleryInstallCommandToken`、`GalleryCopyButtonToken` |
| 图标与色板 | `IconGalleryToken`、`IconInfoItemToken`、`ColorItemControlToken` |

`GalleryCatalogPanel`、`GalleryTilePanel` 和 `GalleryOverviewPanel` 的间距使用各自控件范围内生效的全局值。需要固定某个实例时直接设置控件属性。清除实例值后恢复当前主题。示例卡片的最小列宽在主题下为 360 DIP，未加载主题时回退到 320 DIP。独立吸顶栏的默认内距为 28 DIP，组合宿主显式设为零以对齐内容。

### 按设计语言提供取值

宿主为每种已启用的设计语言引用与 Desktop 同版的包。取值包依赖 Desktop、对应的 `AtomUI.DesignLanguages.<Language>` 和 `AtomUI.Desktop.Controls.Themes.<Language>`。安装后沿用 `UseGalleryKit`，无需手动调用生成的注册类型。切换密度、风格和明暗不增加包。参见[当前包版本](../../releases/6.4.3-api-changes.zh-CN.md#packages)和[设计语言注册示例](../../releases/6.4.2-api-changes.zh-CN.md#theme-packages)。

| 宿主入口 | GalleryKit 取值包 | 规则语言类型 |
| --- | --- | --- |
| `UseAntDesign` | `AtomUI.GalleryKit.Desktop.Themes.AntDesign` | `AntDesignToken` |
| `UsePrimeNG` | `AtomUI.GalleryKit.Desktop.Themes.PrimeNG` | `PrimeNGToken` |
| `UseShadcn` | `AtomUI.GalleryKit.Desktop.Themes.Shadcn` | `ShadcnToken` |

Desktop 保留 Token 声明、默认模板和资源地址。三个取值工程各自在 `Language.cs` 声明语言归属和具体 Token 类型，通过[共享构建项](../../../build/GalleryKit.Theme.props)编译[公共公式](../../../src/AtomUI.GalleryKit.Desktop.Themes.Shared)。共享目录本身不生成程序集。控件包不引用取值包，示例生成器不参与取值。

每个语言包必须完整写入所有终端控件的 Own Token，先设置被依赖的字段。显式配置由框架保留。某个语言确需专门的公式时，在该工程排除对应共享文件，并提供该控件的完整实现，避免同一语言重复注册。新增字段时同步验证三种语言的 Schema 和消费项目的键清单。自定义语言需提供与 Desktop 匹配的取值包，只有实际继承且已登记的基语言可以提供回退。

### 独立配置与兼容性

已有应用默认沿用 6.4.1 的跨控件读取关系。迁移时可以先配置新键，再在页面、容器或单个控件上启用独立取值。以下页面中的两个控件可以分别设置内距。

```xml
<StackPanel xmlns="https://github.com/avaloniaui"
            xmlns:gallery="https://atomui.net/gallery-kit/desktop"
            gallery:GalleryTheme.IsTokenIsolationEnabled="True">
    <gallery:GalleryShortcut />
    <gallery:GalleryCatalogCard />
</StackPanel>
```

开关沿逻辑树继承。子树设为 `False` 即使用旧来源，清除本地开关后重新继承。两边同时配置时由开关选择来源。独立模式下仅配置旧键不会转发给新控件，清除新键后回到该控件的主题默认值。未迁移的相邻页面继续使用旧配置。控件自身支持的实例属性仍可单独设置。

| 6.4.1 配置 | 独立模式下的配置 |
| --- | --- |
| `GalleryNavigationView` 的 `ResourceSize`、`ResourceMargin`、`ResourceSpacing`、`ResourceZoomPadding`、`ResourceRadius` | 移到 `GalleryResourcePreview` 的同名键 |
| `GalleryNavigationView` 的 `CopyHeight`、`CopyPadding` | 移到 `GalleryCopyButton` 的同名键，作用于自定义文案态 |
| `GalleryNavigationView` 的 `CommandHeight`、`CommandPadding` | 移到 `GalleryInstallCommand` 的同名键 |
| `GalleryNavigationView.ShortcutPadding` | 同时配置 `GalleryShortcut.ShortcutPadding` 和 `GalleryCatalogCard.CaptionPadding` 可保留两处效果 |
| `GalleryNavigationView` 的 `CompactShortcutPadding`、`DividerMargin`、`CompactDividerMargin`、`InlineDividerLength` | 移到 `GalleryShortcut` 的同名键 |
| `ShowCasePanel` 的 `IndexPadding`、`IndexPickerMargin` | 移到 `ShowCaseExplorer` 的同名键 |
| `GalleryNavigationView` 的 `FooterSpacing`、`InputRadius`、`DisclosureSize` | 快捷入口分别用 `DescriptionSpacing`、`BorderRadiusLG`、`DisclosureSize` |
| `GalleryNavigationView` 的 `RowRadius`、`NestedDivider`、`LabelFontSize` | 分别用 `GalleryResourcePreview.IndicatorRadius`、`ShowCaseExplorer.IndexIndicatorThickness`、资源预览与快捷入口各自的 `LabelFontSize` |
| `ShowCaseItem.CardCornerRadius`、`GalleryShowCaseHeader.TitleFontSize` | 图鉴卡片用 `GalleryCatalogCard.CardCornerRadius`，放大标题用 `ShowCaseZoomOverlay.FontSizeHeading2` |

最后三行的原控件仍使用原键。颜色、字号、边框与动效等全局值在独立模式下取自实际显示控件的范围。例如，需要单独调整资源预览圆角时，将下列配置交给该子树的 `ThemeConfigProvider.Config`。

```csharp
using AtomUI.GalleryKit.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Configuration;

var config = new ThemeConfigBuilder()
    .WithControl(GalleryResourcePreviewTokens.Identity,
        new ControlThemeConfigBuilder().WithToken("ResourceRadius", "23").Build())
    .Build();
```

导航行和分组依旧共享导航配置。[源码阅读](source-code.md)的间距、编辑器和外框以及语义预览的描边可直接配置，无需启用独立取值。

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
