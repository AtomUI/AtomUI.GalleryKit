# 包与命名契约

## 工程身份

项目名、根命名空间、程序集名和 NuGet 包 ID 保持一致。测试工程在对应项目名后追加 `.Tests`。

| 项目 | 交付角色 | 状态 |
| --- | --- | --- |
| `AtomUI.GalleryKit.Desktop` | Desktop 与 Browser 共用运行库 | 已实现 |
| `AtomUI.GalleryKit.Desktop.Themes.<Language>` | AntDesign、PrimeNG、Shadcn 的[独立取值包](../modules/desktop/theming-and-localization.md) | 已实现 |
| `AtomUI.GalleryKit.Desktop.Generator` | Desktop 示例源码生成器 | 已实现 |
| `AtomUI.GalleryKit.Mobile` | 移动运行库 | 设计中 |
| `AtomUI.GalleryKit.Mobile.Generator` | 移动场景源码生成器 | 设计中 |

## 应用注册与 XAML

为每种启用的设计语言添加同版取值包。在 `UseAtomUI` 回调中调用 `builder.UseGalleryKit()` 即可使用展示控件。需要导航和工作区时，通过 `UseGalleryKit(options => …)` 配置页面与路由。应用提交后，`GalleryKitConfigurationProvider.GetRequired()` 返回当前应用的 `GalleryKitConfiguration`。详见[配置与路由](../modules/desktop/configuration-and-routing.md)。

| 模块 | 注册入口 | XAML 命名空间 | 建议前缀 |
| --- | --- | --- | --- |
| Desktop | `UseGalleryKit` | `https://atomui.net/gallery-kit/desktop` | `gallery` |
| Mobile（设计中） | `UseMobileGalleryKit` | `https://atomui.net/gallery-kit/mobile` | `mgallery` |

Desktop 只注册表中的 [XAML 命名空间](../../src/AtomUI.GalleryKit.Desktop/Properties/AssemblyInfo.cs)。使用方统一采用 GalleryKit 的公开 API、程序集名和资源地址。运行库不提供旧类型、转发方法或 XAML 别名。

应用登记、`avares://` 资源和 XLIFF 覆盖目录均使用 `AtomUI.GalleryKit.Desktop` 作为模块标识。Mobile 对应使用 `AtomUI.GalleryKit.Mobile`。移动生成器输出到 `{RootNamespace}.MobileGallery.Generated`，生成文件名、MSBuild 属性与 Item 分别以 `MobileGallery`、`AtomUIMobileGallery` 开头，诊断使用 `ATOMUIGKM` 前缀。两端的公开类型名、配置访问器、Token 种类、语言资源种类和嵌入资源互不重合。运行库通过 AtomUI 的公开 API 访问主题、断点和侧栏。Browser 浮层依赖 Avalonia 的内部属性，升级 Avalonia 时需在浏览器中复验弹层显示和轻触关闭。

## 构建和分发

| 模块 | 目标框架与候选发布方式 |
| --- | --- |
| Desktop | 日常开发使用 `net10.0`。正式包保留 `net8.0`、`net10.0`、`net11.0`，完整打包使用 .NET SDK 11 或以上。与匹配的 AtomUI 版本验证 |
| Desktop.Themes | 与 Desktop 相同的目标框架，每个语言包精确依赖同版 Desktop，不携带本地化或工具资产 |
| Desktop.Generator | `netstandard2.0`。独立生成同版 Analyzer 包，由产品内容工程显式引用 |
| Mobile | 目标与 Mobile Controls 对齐，日常开发使用 `net10.0`，正式包提供 `net8.0`、`net10.0`。直接依赖兼容列表内的 `AtomUI.Mobile.Controls`，与 Desktop 同属一个 `GalleryKitVersion` |
| Mobile.Generator | 目标为 `netstandard2.0`，按移动设计作为同版 Analyzer 随 Mobile 包交付。需验证未声明场景时不产生无关内容 |

通用 `AtomUI.Generator` 负责 AtomUI 控件、主题和语言等编译能力。GalleryKit 的两个生成器只处理产品示例源码。作为 Analyzer 分发的文件位于 `analyzers/dotnet/cs`，不得进入运行时 `lib/` 或应用发布目录。采用项目引用进行开发验证时使用 `OutputItemType="Analyzer"`、`ReferenceOutputAssembly="false"` 和 `PrivateAssets="all"`。隔离宿主 RID、AOT、裁剪和单文件发布参数。

## 版本选择与编译下界

GalleryKit 与上游独立编号。产品内容工程与最终宿主共同选择 AtomUI 的准确版本。运行库、取值包和可选的专用源码生成器应选择同一 GalleryKit 版本。产品控件包本身不引用 GalleryKit。

| [版本配置](../../build/Versions.props) | 含义 |
| --- | --- |
| `GalleryKitVersion` | 运行库、三个取值包和源码生成器的同一版本。`-VersionOverride` 同步影响五个包 |
| `AtomUIBuildVersion` | 实际编译时的最低 AtomUI 版本。通用生成器、主题测试包和本地化引用按该版本锁定 |
| `AtomUIMaxVersion`、`AtomUICompatibilityRange` | 通过 [NuGet 中央版本](../../Directory.Packages.props) 写入各目标框架的 Desktop.Controls 依赖闭区间 |
| `AtomUICompatibleVersions` | 逐个运行兼容性验证的版本列表，也是包内的准入列表。扩展上界时保留已支持的中间版本 |
| `MobileControlsBuildVersion`、`MobileControlsMaxVersion`、`MobileControlsCompatibilityRange`、`MobileControlsCompatibleVersions`（设计中） | Mobile 运行库的编译下界、依赖区间和逐个验证的 Mobile Controls 版本，含义与对应的 AtomUI 字段相同 |
| `AvaloniaBuildVersion` | Avalonia 编译基线和宿主验证选用的版本，不表示已验证所有更高版本 |

GalleryKit `6.4.2` 仅支持 AtomUI `6.4.1`，Avalonia 编译基线为 `12.2.2`。导航通过 `NavNode.Entries` 构建子菜单，主题使用 `UncheckedIcon` 与 `IsBadgeVisible`。包验证按完整版本号核对还原结果，按数字版本核对程序集引用。

代码搜索面板的背景和边框分别使用共享主题令牌 `ColorBgElevated` 和 `ColorBorderSecondary`。导航和关闭命令绑定到所在的搜索面板，切换焦点后仍能操作当前编辑器。修改搜索条件后，计数中的当前位置与编辑器选区同步。

## 包内容和交接

- 运行库的每个目标框架都要有对应的实现程序集和正确的依赖组。Desktop 保留原主题目录约定 `AtomUIThemeControlCatalog=AtomUI`，核对传递的构建入口、工具、XLIFF 和资源注册输入。
- [打包目标](../../build/PackageValidation.targets)通过上游本地化任务生成本模块语言入口。运行包保留模块 XLIFF、语言 props、兼容列表与本模块的检查目标。AtomUI 的通用生成器、构建任务和链接后端由消费侧的 AtomUI 提供。GalleryKit 不复制上游工具，也不登记额外候选。
- [打包脚本](../../scripts/BuildNuGetPackages.ps1)先打包一次，再[核对包结构和实际程序集引用](../../scripts/verification/Assert-GalleryKitPackages.ps1)。检查覆盖各框架的 nuspec 依赖组、DLL 的 AtomUI 与 Avalonia 引用、专用 Analyzer 和传递资产白名单。仅改依赖声明无法通过 DLL 下界校验。
- 用独立消费工程验证包还原、应用注册、XAML 控件加载和片段生成。详见[架构验证](verification.md)。

### 消费方诊断

[消费端目标](../../build/AtomUI.GalleryKit.Desktop.targets)在解析引用后读取包版本元数据，不修改宿主声明。它只校验有 NuGet 元数据的引用。源码工程仍须由宿主检查实际项目来源、API 变化和工具内容，同号源码不能直接套用发布包的验证结果。

| 诊断 | 处理方式 |
| --- | --- |
| `ATOMUIGK001` | 选中的 Desktop.Controls 不在支持列表。选择兼容的 GalleryKit，或由产品决定是否调整上游版本 |
| `ATOMUIGK002` | 同批核心控件、基础设施或内置桌面取值包出现混版。检查直接与传递依赖来源 |
| `ATOMUIGK003` | 专用片段生成器与运行库的包版本不同。将两者改为相同版本 |
| `ATOMUIGK004` | 内置 GalleryKit 取值包与 Desktop 混版。同步更新宿主和内容工程的引用，然后重新构建 |
| 移动消费端诊断（设计中，自 `ATOMUIGK101` 起编号） | 所选 Mobile Controls 不在支持列表，Mobile Controls 与共享层混版，或移动生成器与运行库版本不同。处理方式与对应的 Desktop 诊断相同 |
| `ATOMUIREG005` | 上游发现互相冲突的通用工具。核实源码 Analyzer 与 NuGet 构建资产的来源 |

### 移动控件的跨仓消费（设计中）

GalleryKit 与 AtomUI.Mobile 只经 NuGet 互相消费。开发期使用本地源，每个候选号只对应一份内容，并记录来源与 SHA-256。

Mobile 仓的 Gallery 以工程引用使用移动控件，同时经 GalleryKit 传递同 ID 的包依赖。这一组合的解析结果与 NU1608 诊断在首个本地包上实测确认。源码中的 API 变化可能只在运行时以缺失成员暴露，而消费端诊断不检查源码工程，因此由 Mobile 仓 Gallery 的 Headless 测试和各宿主启动作为兼容依据。工具包使用的 Mobile 公开 API 登记在 [Mobile 模块](../modules/mobile/overview.md#依赖)。

### 升级流程

1. 修改版本配置，确保新增版本进入验证列表。发行构建使用五个生产工程的 `packages.Release.lock.json`，并忽略本地源覆盖文件。普通 Release 构建不更新锁文件。
2. 仅在有意改变依赖时执行 `dotnet restore AtomUI.GalleryKit.slnx -p:Configuration=Release -p:RestoreLockedMode=false --force-evaluate`。审查五个锁文件的依赖、解析值和内容哈希，确保各框架的 AtomUI 仍解析到下界。
3. 执行 `pwsh -NoProfile -File scripts/BuildNuGetPackages.ps1 -VerifyCompatibility`。复用同一份候选包，逐个验证支持列表。任何一项失败时，不得通过移除检查或屏蔽 NuGet 诊断对外宣称兼容。
4. 产品仓自行维护发布锁文件、源码联调与原生体验。产品仓决定依赖升级的时间。
