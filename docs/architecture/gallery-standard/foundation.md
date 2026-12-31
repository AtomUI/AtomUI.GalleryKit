# 基础库与产品接入契约

[返回 Gallery 规范](overview.md) · [配置与路由 API](../../modules/desktop/configuration-and-routing.md) · [包与命名契约](../package-contracts.md)

## 1. 依赖与交付

| 所有者 | 对外责任 | 禁止跨越的边界 |
| --- | --- | --- |
| AtomUI 控件与基础设施 | 实际控件、窗口、布局、媒体断点、设计语言、主题令牌、本地化、语义部件描述 | 控件包不得依赖 GalleryKit 或引用产品 Gallery |
| `AtomUI.GalleryKit.Desktop` | 配置校验、工作区、导航适配、页面与示例宿主、源码展示、放大和语义预览 | 不依赖具体产品，不内置产品页面、下载地址、私有服务或品牌 |
| `AtomUI.GalleryKit.Desktop.Themes.<Language>` | 按启用的设计语言为工具包控件提供取值 | 每个包只服务对应语言，Desktop 不反向引用 |
| `AtomUI.GalleryKit.Desktop.Generator` | 在持有示例的产品内容工程编译时提取源码片段，生成静态目录 | 不参与应用运行，不在编译进程执行产品工厂 |
| `AtomUI.GalleryKit.Mobile`（设计中） | 移动目录、界面根内的导航与返回、示例与源码面板、控件详情、产品页骨架、可选的设计工具与诊断 | 不依赖桌面控件、桌面工具包、ReactiveUI 和编辑器。只使用 Mobile 的公开 API |
| `AtomUI.GalleryKit.Mobile.Generator`（设计中） | 编译时按场景工厂生成源码目录 | 不在编译进程执行工厂，不依赖 Desktop 生成器 |
| 产品 Gallery 内容工程 | 产品声明、页面工厂、分类与路由、真实示例、数据、翻译、素材、源码提供器 | 不复制 Shell、卡片排版算法、部件解析器或源码查看器 |
| 平台宿主 | 生命周期、窗口或单视图、包和设计语言登记、平台能力、资源、发布及诊断 | 不按平台复制整套示例或在通用页面直接调用系统窗口接口 |

Desktop 和 Browser 内容工程通过 NuGet 消费运行库。最终宿主为所有启用的设计语言引入同版[取值包](../../modules/desktop/theming-and-localization.md)。启用编译期提取时引用同版专用生成器，设 `PrivateAssets="all"`。仅负责启动的宿主无需重复提取。控件产品可在自身仓库构建，但不得用相邻仓库的工程引用、链接文件或本机绝对路径替代 GalleryKit 包。

运行库与上游 AtomUI 独立编号。产品必须核对实际解析的控件、取值包、生成器及兼容列表。两份包版本相同也不能替代[独立消费验证](../verification.md)。只使用显式只读片段提供器的产品可以省略专用生成器。

移动端的目标依赖为移动内容工程使用移动运行库和场景生成器。手机发布物不得为了复用桌面外观而引入桌面窗口、编辑器或桌面运行库。桌面设备工作台按[同进程隔离](../dependency-graph.md)组合两套界面根。共用规范不要求新增公共 Core 包。移动运行库通过 Mobile 公开的界面根能力接入返回、视口和平台能力，不使用其内部成员。

## 2. 可复用能力与实现状态

[标准原型](prototype/overview.md#4-复用与维护)定义各区域的操作与状态。设计图、场景代码、样例数据和品牌仅用于规范评审，不进入基础库或生成器。接入产品通过下列公开能力装配自己的内容。

下表的“已有”指仓库实现可查。“源码新增”指当前开发树具有该实现，接入前必须检查消费包。“规范要求”定义应交付的行为和归属，不承诺存在同名类型或配置属性。

| 能力 | 复用入口与约束 | 状态 |
| --- | --- | --- |
| 注册、导航、页面工厂 | `UseGalleryKit`、`GalleryKitOptions`、`GalleryNavigationBuilder`、`GalleryRouteRegistry`、`GalleryKitConfigurationProvider` | 已有 |
| 外壳与工作区 | `GalleryShellView`、`GalleryBrowserShellView`、`GalleryWorkspaceViewModel`、`GalleryWindowTitleBar`、`IGallerySidebarNavHost` | 已有。固定宽度折叠尚需迁移至连续增长区间，新标题栏按宿主验收 |
| 页首与页面滚动 | `GalleryShowCaseHeader`、`GalleryStickyTabsHost`、`GalleryShowCaseHost` | 已有。新版标题行对齐和工具排列按视觉规范验收 |
| 示例与加载 | `ShowCasePanel`、`ShowCaseItem`、`DeferredContentTemplate` | 已有 |
| 浏览与专注 | [ShowCaseExplorer](../../modules/desktop/showcase.md)、`SelectedIndex`、`SelectedItem`、`MinPreviewWidth`、`FocusFooter` | 源码新增。页脚是内容槽，需接入选中项对应的源码。可见目录与连续布局还须按下表核验 |
| 顺序分栏 | [ShowCasePanel](../../../src/AtomUI.GalleryKit.Desktop/Controls/ShowCasePanel.axaml.cs) 的 `LayoutMode="Rows"` 与 [ShowCaseItem](../../../src/AtomUI.GalleryKit.Desktop/Controls/ShowCaseItem.axaml.cs) 的 `Span`、`MinColumnWidth` | 源码新增。旧页面的默认排版仍为 `Masonry` |
| 查看源码与放大 | `IShowCaseCodeSnippetProvider`、`GalleryShowCaseCodeDrawerHost`、`GalleryCodeViewer`、`ShowCaseZoomOverlayHost` | 已有。按配置与场景能力显示 |
| 语义部件 | `SemanticPartsContentTemplate`、`SemanticPartPreview`、`SemanticPartPreviewOwner` | 已有。依赖控件登记的描述 |
| 图鉴原尺寸预览 | [GalleryPreviewImage](../../../src/AtomUI.GalleryKit.Desktop/Controls/GalleryPreviewImage.cs) 与 [GalleryTilePanel](../../../src/AtomUI.GalleryKit.Desktop/Controls/GalleryPageFrame.cs) | 源码新增。产品提供位图与采集倍率，共享层计算逻辑尺寸并按需减列 |
| 完整和紧凑品牌、统一检索、概览分区、组件图鉴、社区渠道、同类推荐 | 产品提供内容。跨产品共享的排版、搜索、空态和命令分派由 GalleryKit 统一承载 | 规范要求。现有 `Branding.Logo` 只表示单一素材，不能假定已有紧凑 Logo 属性或整页工厂 |
| 移动目录、触控场景、独立全屏、源码面板与控件详情 | [移动端呈现规范](mobile.md)、[Mobile 模块](../../modules/mobile/overview.md)与[场景提取](../../modules/mobile-generator/overview.md) | 设计中。不可作为已发布依赖写入接入示例 |

新增公共能力时，首先复用现有配置、内容槽、数据模板和命令。仅当多个产品共享相同语义、失效规则和验收条件时才扩大公共接口。模板绑定优先在 AXAML 的 `ControlTheme` 声明，动效在样式 Setter 中配置。产品使用公开主题、令牌和专用 Semantic Part Style，禁止穿透私有模板节点修改外观。

### 图鉴预览的尺寸与所有权

卡片只加载当前明暗模式的 SVG，真实截图在打开弹窗时按[原尺寸规则](pages.md#原尺寸预览与排版)加载。产品对双倍采集的位图使用 `new GalleryPreviewImage(bitmap, captureScale: 2)`，在 AXAML 将 `Image.Stretch` 设为 `None` 并居中。采集倍率必须是有限正数。包装对象实现 `IImage`，只换算逻辑尺寸和源矩形。产品持有位图，所有使用者退出后由持有者释放。禁止根据组件名猜测尺寸或从当前屏幕取采集倍率。

图鉴将 `GalleryTilePanel.IsAutoFitEnabled` 设为 `True`，以 `Columns` 指定列数上限。面板按可见项的自然尺寸试排，保留顺序并按行取最大高度。窄窗减为一列，卡片仍按预览在上、名称在下排列。该属性默认关闭，其他页面保持固定列数和等宽布局。

多列自适应试排时，列宽足以容纳子项就复用本轮自然尺寸测量，实际排列仍用分配的列宽。只有自然宽度超出列宽的子项才按列宽重新测量以计算换行高度。单列卡片与固定列数布局直接按列宽测量。内容、字体和语言变化由 Avalonia 的布局失效机制处理。复测连续缩放时须核对卡片顺序、行高、文字和 SVG 概念图的位置与尺寸。

### 公共展示组件应交付的行为

下表界定尚未整体交付的展示能力。每一行表示可独立验收的职责，可扩展已有控件，不要求逐行新增公开类型。

| 组件职责 | 产品输入 | 基础库输出与状态 | 降级或失效 |
| --- | --- | --- | --- |
| 品牌与导航 | 完整标识、紧凑标识、菜单树、可用命令 | 根据工作区尺寸显示一套导航，发出页面键和展开状态变化 | 收起时移交焦点，按增长区间分配宽度，维持选中路径 |
| 检索与图鉴 | 条目身份、译名、别名、排序、预览来源及位图采集倍率 | 共用索引，返回页面键和预览请求。精选、全部及分类共用卡片模板和筛选逻辑 | 重建索引时保留有效选择，未命中显示空态 |
| 概览与资源 | 横幅、入口、包与版本、安装方式、学习链接 | 响应式分区、当前命令原文、导航和复制请求 | 按可用能力隐藏单项。宿主执行外链和剪贴板操作并返回结果 |
| 渠道展示 | 组织资料、链接、码图、可访问名称 | 适配主题的渠道列表、查看大图和关闭行为 | 资源失效保留文字或替代链接，关闭后释放临时预览 |
| 阅读工具 | 同一面板、场景说明、可选重置动作和当前片段 | 统一选择、目录、阅读模式、源文件选择与同类导航 | 无可操作内容时折叠相应区域，切项时旧结果不得覆盖新结果 |

产品提供内容时可先使用共享控件的组合和资源模板。业务命令通过配置、委托或宿主适配器传入。不得让卡片持有顶层窗口、直接启动浏览器或按产品类型选择模板。

### 布局与交互的实现边界

| 责任方 | 必须复用的行为 | 当前接入注意事项 |
| --- | --- | --- |
| AtomUI | `AdaptiveLayout` 分配非重叠区间，`AdaptivePane` 控制完整、紧凑和关闭呈现 | 复用区间求解、共享像素端点、焦点移交与恢复阈值。勿在产品中重复计算原生布局 |
| GalleryKit 工作区 | [入口与文字槽](workspace.md#桌面导航基线)、单一导航树和图鉴返回锚点 | [现有侧栏绑定](../../../src/AtomUI.GalleryKit.Desktop/Shell/GalleryShellView.cs) 切换两个目标宽度。动画不能替代连续分配 |
| GalleryKit 示例宿主 | [可见目录与源码身份](showcase.md#用法身份和当前项)、嵌套布局、吸顶工具栏、逐层返回 | [当前实现](../../../src/AtomUI.GalleryKit.Desktop/Controls/ShowCaseExplorer.cs) 按全部声明建立目录，测量时切换目录槽显隐。[选择器模板](../../../src/AtomUI.GalleryKit.Desktop/Controls/Themes/ShowCaseExplorerTheme.axaml) 位于预览上方。上述能力须针对所用包分别核验 |
| 产品 | 可见条件、稳定键、内容与能力，独立声明预览预算和每项占宽 | 首次接入以一个普通页和一个宽页验证。缺少公共能力时记录差异与回退路径，禁止把原型代码复制进运行库 |

## 3. 产品输入

以下是逻辑数据契约。表中每一行可以由现有 API、产品模型和资源组合提供，无需新建同名类、复制配置文件或在运行时解释一份清单。

| 资料 | 必需输入 | 可选输入与缺省行为 |
| --- | --- | --- |
| 产品 | 稳定产品标识、显示名、版本来源、完整和紧凑标识、默认可访问页 | 仅迁移期可用菜单入口代替缺失的紧凑标识并登记差异，禁止截取字标 |
| 目录 | 唯一分组键和页面键、父级、排序、单语显示名、稳定技术名、显式视图与 ViewModel 工厂 | 搜索别名、图标、精选顺序。数量由可见目录计算 |
| 详情 | 页面键、技术名、分类、用途、可执行的用法集合 | 本地化名称、状态、包名、命名空间、基类、引入版本、文档链接。未知时隐藏对应项 |
| 用法 | 页内稳定身份、声明位置、标题、用途、真实内容模板、占宽意图 | 列宽下限、放大方式、演示数据、重置动作、可选来源键、语义预览。缺少实现的动作不显示 |
| 资源 | 产品适用的安装或获取方法、学习资料、联系方式、可展示资源范围 | 横幅、外部链接、二维码、社区动态。缺少某项时移除相应占位 |
| 宿主 | 形态、支持的设计语言与资源、可用操作、尺寸限制 | 浏览器浮层、剪贴板、外链、窗口置顶、全屏、源码等均按实际能力启用 |

同一份产品目录驱动导航、搜索、图鉴、计数、关联条目和工厂登记。分类顺序变化或文案翻译不会改变页面身份。面向商业或私有产品，必须在生成和打包之前排除不可公开的示例、源码、凭据、真实客户数据与内部路径。隐藏按钮不能移除已经编入程序集的内容。

## 4. 装配与状态

1. **编译产品。** AXAML 和需要展示的 C# 文件作为明确输入。生成器输出静态目录，产品用 `IShowCaseCodeSnippetProvider` 适配。禁止依赖运行时反射扫描、工作目录或网络下载源码。检查[生成器切分规则](../../modules/desktop-generator/extraction.md)。
2. **配置应用。** 在 `UseAtomUI` 期间登记主题、资源与 `UseGalleryKit(options => …)`。设置 `Branding`、`Navigation`、`Routes`、`Shell`、`Platform`、`SourceCodeDisplay` 和 `ShowCaseZoom`。仅调用无参数入口可以使用展示控件，完整工作区必须有配置。
3. **校验并提交。** 默认页必须是有路由的页面，默认展开键必须指向分组。空键、重键、缺失工厂和非法尺寸应在构造配置时暴露。应用提交后通过 `GalleryKitConfigurationProvider.GetRequired()` 取快照。用同一批描述向 ReactiveUI 登记视图工厂。
4. **导航。** 搜索命中、图鉴卡片和侧栏访问同一页面键。只打开有效条目，重复选择当前页不重建。桌面使用现有路由替换机制。切换用法、阅读模式和展开源码都在当前页面内部完成。
5. **退出。** 页面解除选择和可见性订阅，关闭弹层并归还放大内容，释放查看器、部件高亮和演示使用的计时器或异步操作。工作区释放主题、媒体断点和本地化订阅。应用配置只由持有其登记句柄的作用域注销。

| 状态所有者 | 拥有的状态 | 失效规则 |
| --- | --- | --- |
| 应用 | 提交后的配置、设计语言和本地化服务 | 应用退出或替换配置。工厂不得捕获短生命周期视图 |
| 工作区或移动界面根 | 路由、展开路径、用户偏好、当前搜索和图鉴返回锚点 | 根释放。不得用静态变量跨窗口共享当前示例 |
| 页面 | 页签、浏览模式、选中用法、阅读位置、已创建的演示实例 | 页面释放。调宽、换主题、换语言不丢失可保留状态 |
| 临时界面 | 每层独立的焦点来源与备用目标、查看器、选区、弹层和高亮会话 | 关闭、替换内容或宿主脱离时解除引用。异步结果必须仍属于当前请求 |

故障必须局部处理。配置无效时报告冲突键或缺失项。单个资源或片段缺失时保留页面和可运行示例，不得把另一组件的内容作为回退。

## 5. 最小路由接入示例

以下片段用于已有的 `UseAtomUI` 配置回调。示例只展示一个条目。产品提供名称与本地化标题、`EditorViewModel` 和实现 `IViewFor<EditorViewModel>` 的 `EditorShowCase`。宿主按[配置与路由](../../modules/desktop/configuration-and-routing.md)向视图定位器登记同一批路由。

```csharp
builder.UseGalleryKit(options =>
{
    options.Branding.AppName = productName;
    options.Navigation.DefaultRoute = "editor";
    options.Navigation.DefaultOpenKeys.Add("input");
    options.Navigation.AddGroup("input", inputTitle)
                      .AddPage("editor", editorTitle);
    options.Routes.Map("editor",
                       screen => new EditorViewModel(screen),
                       () => new EditorShowCase());
});
```

这里的 `input` 是分组键，`editor` 是页面键。新增语言只替换标题资源。若产品提供源码，在同一配置回调中同时指定 `SourceCodeDisplay.SnippetProvider` 和 `SourceCodeDisplay.IsEnabled`。不需要源码时保留关闭状态。
