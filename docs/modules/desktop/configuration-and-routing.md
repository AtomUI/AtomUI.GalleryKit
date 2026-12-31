# Desktop 配置与路由

[Desktop 模块](overview.md)把产品输入分成两个阶段。产品组装可写的 `GalleryKitOptions`，工作区读取经过校验的 `GalleryKitConfiguration`。页面工厂只在导航时执行。

## 应用配置的生效时机

入口由 `ThemeManagerBuilderExtensions` 提供。产品可以在启动前使用选项对象检查导航树，也可以仅登记包供普通控件页使用。

| 阶段 | 动作 | 可观察结果 |
| --- | --- | --- |
| 登记 | 调用 `UseGalleryKit`，登记工具包控件和 Desktop Controls 依赖。AtomUI 按启用语言匹配[取值包](theming-and-localization.md) | 不传配置委托时只登记包，允许单独使用展示控件 |
| 构造 | 有配置委托时创建选项，运行委托并调用 `BuildConfiguration()` | 建立导航节点和路由表快照。无效配置在此处失败 |
| 提交 | 应用提交时将配置登记到 `GalleryKitConfigurationProvider` | 以 `Application` 实例区分配置。仅构造快照不会改变当前应用 |
| 读取 | `Current` 查看当前应用，`Get(application)` 指定应用 | 未配置时可得到空值。要求完整配置的调用方通过 `GetRequired()` 得到配置或 `GalleryConfigurationException` |
| 释放 | 应用作用域释放拥有的登记句柄 | 仅移除仍指向该实例的登记，旧句柄不能清除后续替换的配置 |

快照复制导航结构和路由集合。产品传入的工厂、图标、查询提供者仍是引用对象，不能把配置冻结理解为递归复制所有对象。长期保存的工厂应避免捕获短生命周期页面。

## 配置项与有效性

| 选项 | 输入 → 快照 | 约束 |
| --- | --- | --- |
| `Branding` | `GalleryBrandingOptions` → `GalleryBrandingConfiguration` | 应用名非空。每个 `GalleryLink` 都有非空键和绝对 URI |
| `Navigation` | `GalleryNavigationBuilder` → `GalleryNavigationNode` 树 | `AddGroup` 返回 `GalleryNavigationGroupBuilder`，`AddPage` 添加页面。整棵树的节点键非空且唯一 |
| `Routes` | `GalleryRouteRegistry` → 只读注册表 | `Map` 将 `EntityKey` 映射到 `GalleryRouteDescriptor`，描述 ViewModel、视图及各自的工厂。重复路由、空键或向快照写入均会失败 |
| `Shell` | `GalleryShellOptions` → `GalleryShellConfiguration` | 侧栏宽度大于零。指定的折叠头部间距有限且非负。最小窗口宽高分别不大于初始值 |
| `Platform` | `GalleryPlatformOptions` → `GalleryPlatformConfiguration` | 宿主选择浏览器浮层、媒体断点及桌面诊断策略。崩溃日志目录名仅允许单个非空路径段 |
| `SourceCodeDisplay` | `GallerySourceCodeDisplayOptions` → `GallerySourceCodeDisplayConfiguration` | 开关和查询提供者共同决定源码入口，见[源码查询](source-code.md) |
| `ShowCaseZoom` | `GalleryShowCaseZoomOptions` → `GalleryShowCaseZoomConfiguration` | 应用级放大开关与卡片开关共同生效，见[示例展示](showcase.md) |

### 导航树与路由表如何配对

假设一棵树包含分组 `input` 和页面 `editor`。将 `input` 放入 `DefaultOpenKeys` 会让侧栏初始展开它。将 `editor` 指定为 `DefaultRoute`，同时为其注册视图工厂，才能在激活后打开编辑器页。

- `DefaultRoute` 必须存在于导航树，指向页面，且已登记路由。将分组设成默认页会在构造配置时失败。
- `DefaultOpenKeys` 中的每个键必须唯一、非空并指向分组。将页面键放入该列表也会失败。
- 每个页面节点都有路由。只向路由表添加工厂不会自动产生侧栏入口。
- `GalleryNavigationMenuAdapter` 将节点转换为侧栏使用的 `NavNode`，解析本地化标题、图标或图标工厂，并将展开键转换为树路径。显示文本可以切换，路由身份保持不变。

## 从选中到视图

1. 产品通过 `RegisterViews` 把有序的视图描述登记给 ReactiveUI 的 `DefaultViewLocator`。配置中存储显式工厂，避免扫描程序集。
2. `GalleryNavigationViewModel` 激活时请求默认路由。`CanNavigateTo` 同时检查页面键集合和路由表。
3. 无效键与重复选择当前页不会再创建 ViewModel。有效切换由 `GalleryRouteRegistry.CreateViewModel` 将当前 `IScreen` 传给工厂。
4. 通过 `Router.NavigateAndReset` 替换当前内容，`RoutedViewHost` 按已登记工厂解析视图。侧栏切换不会持续堆叠历史页。

排查时先区分配置构造失败、没有登记应用配置、路由不满足导航条件和视图工厂未登记。只有最后一步涉及视图定位。工作区、激活订阅和诊断导航的释放见[工作区和平台](shell-and-platform.md)。

## 图鉴卡片与分类路由

按 `GalleryCatalog.Components` 的登记顺序构造图鉴，精选可用 `FeaturedOrder` 筛选排序，分类可按 `Category` 筛选。只读的 `GalleryCatalog.CategoryPageKey` 返回配置时通过校验的分类页键。没有分类页时返回 null，侧栏可继续展开分组。

`GalleryCatalogPanel` 以可用净宽决定列数。576、768、992 DIP 分别允许两列、三列、四列。面板按列检查自然宽度与间距，放不下时减少列数，同行采用最大高度，隐藏条目不占位置。默认间距 16 DIP，可通过 `Spacing` 调整。

将 `GalleryCatalogEntry.CreatePreview()` 交给 `GalleryCatalogCard.Preview`，将标题交给 `Content`。预览在自己的区域等比居中，标题靠左，右下角按钮单独占用点击区域。详情由 `Command` 处理，原尺寸预览由 `PreviewCommand` 处理，二者共用 `CommandParameter`。缺少原尺寸素材时省略预览命令。产品负责按路由键恢复筛选、锚点和焦点。
