# 包与命名契约

本页描述 Desktop 两个模块的工程身份及 Mobile 的设计。Desktop 项目名、根命名空间、程序集和本地包 ID 已统一。既有产品仍沿用各自原有的引用，正式发布及消费方切换需要独立确认兼容性。

## 工程身份

| 目标项目与根命名空间 | 原名称或原规划名称 | 交付角色 |
| --- | --- | --- |
| `AtomUI.GalleryKit.Desktop` | `AtomUI.Toolkits.GalleryBase` | Desktop 与 Browser 共用运行库 |
| `AtomUI.GalleryKit.Desktop.Generator` | `AtomUI.Toolkits.GalleryBase.Generator` | Desktop 源码目录 Analyzer |
| `AtomUI.GalleryKit.Mobile` | `AtomUI.Mobile.Toolkits.GalleryBase`（原规划） | 移动运行库 |
| `AtomUI.GalleryKit.Mobile.Generator` | `AtomUI.Mobile.Toolkits.GalleryBase.Generator`（原规划） | 移动场景源码 Analyzer |

工程目录、项目文件和 `RootNamespace` 采用同一名称。对应测试工程追加 `.Tests`。运行库的目标程序集名和 NuGet ID 与项目名对齐，专用生成器的程序集名也按表命名。生成器是否拥有独立包 ID 由分发方式决定。

### 名称变化的影响面

| 使用位置 | 迁移要求 | 检查方法 |
| --- | --- | --- |
| C# 类型 | 调整命名空间、using、别名和完全限定名。保留控件和入口方法的原有语义 | 编译只引用新包的消费工程，检查生成代码中的类型 |
| AXAML | 同步 `x:Class`、`using:`、`XmlnsDefinition`、`XmlnsPrefix` 与编译绑定数据类型 | 编译带模板、数据源和源码入口的视图 |
| 友元程序集 | 检查 Core、Controls.Shared 向旧运行库和测试开放的 `InternalsVisibleTo` | 以打包后的引用程序集编译，核实每个确需的内部成员 |
| 资源与注册 | 统一 Builder 包标识、`AtomUIRegistrationPackageId`、生成的注册类型、`avares://` 主机名、XLIFF 模块身份和覆盖目录 | 加载主题、切换语言、验证资源覆盖与注册回执 |
| 已编译消费者 | 完整类型名或程序集身份改变需要重新评估二进制兼容性 | 用旧包确认基线，再用迁移后的消费者验证新包。不能用重新编译成功证明旧二进制仍可加载 |

命名空间改变可能改变相对名称解析。例如在 `AtomUI.GalleryKit.Desktop` 内引用上游 `Desktop.Controls` 时，需核对最终绑定的符号。指向上游的注册调用可用 `global::AtomUI.Desktop.Controls` 限定，避免解析到工具包自身的 `Controls`。

Desktop 使用公开的资源事件、Token 绑定和视觉祖先遍历来处理断点、主题与侧栏。新工程不要求上游追加友元授权。Browser 浮层通过固定的 Avalonia 属性访问，并在裁剪时保留相关属性。升级 Avalonia 时需用真实浏览器宿主复验弹层和轻触关闭行为。

## XAML 标识

| 用途 | 建议 URI | 前缀 |
| --- | --- | --- |
| Desktop | `https://atomui.net/gallery-kit/desktop` | `gallery` |
| Mobile | `https://atomui.net/gallery-kit/mobile` | `mgallery` |

Desktop 同时登记 `https://atomui.net/toolkits/gallery-base` 和 `https://atomui.net/oss-controls/gallery` 两个旧 URI，均映射到[新的 CLR 类型](../../src/AtomUI.GalleryKit.Desktop/Properties/AssemblyInfo.cs)。别名不能修复旧的 C# 类型名、直接的 `using:` 路径或带旧程序集名的资源地址。一个应用应只加载一套桌面运行库，避免相同 URI 映射到两套类型。Mobile 的原规划 URI 没有既有发布兼容承诺。

## 构建和分发

| 模块 | 目标框架与候选发布方式 |
| --- | --- |
| Desktop | 日常开发使用 `net10.0`。正式包保留 `net8.0`、`net10.0`、`net11.0`，完整打包使用 .NET SDK 11 或以上。与匹配的 AtomUI 版本验证 |
| Desktop.Generator | `netstandard2.0`。独立生成同版 Analyzer 包，由产品内容工程显式引用。旧应用仍可使用自己的项目引用 |
| Mobile | 目标与 Mobile Controls 对齐，日常开发使用 `net10.0`，正式包提供 `net8.0`、`net10.0`。直接依赖同版本移动控件 |
| Mobile.Generator | 目标为 `netstandard2.0`，按移动设计作为同版 Analyzer 随 Mobile 包交付。需验证未声明场景时不产生无关内容 |

通用 `AtomUI.Generator` 负责 AtomUI 控件、主题和语言等编译能力。GalleryKit 的两个生成器只处理产品示例源码。作为 Analyzer 分发的文件位于 `analyzers/dotnet/cs`，不得进入运行时 `lib/` 或应用发布目录。采用项目引用进行开发验证时使用 `OutputItemType="Analyzer"`、`ReferenceOutputAssembly="false"` 和 `PrivateAssets="all"`。隔离宿主 RID、AOT、裁剪和单文件发布参数。

## 版本选择与编译下界

GalleryKit 与上游独立编号。产品内容工程与最终宿主共同选择 AtomUI 的准确版本。运行库和可选的专用源码生成器应选择同一 GalleryKit 版本。产品控件包本身不引用 GalleryKit。

| [版本配置](../../build/Versions.props) | 含义 |
| --- | --- |
| `GalleryKitVersion` | 运行库和源码生成器的版本。`-VersionOverride` 只影响这两项的版本 |
| `AtomUIBuildVersion` | 实际编译时的最低 AtomUI 版本。通用生成器、主题测试包和本地化引用按该版本锁定 |
| `AtomUIMaxVersion`、`AtomUICompatibilityRange` | 通过 [NuGet 中央版本](../../Directory.Packages.props) 写入各目标框架的 Desktop.Controls 依赖闭区间 |
| `AtomUICompatibleVersions` | 逐个运行兼容性验证的版本列表，也是包内的准入列表。扩展上界时保留已支持的中间版本 |
| `AvaloniaBuildVersion` | Avalonia 编译基线和宿主验证选用的版本，不表示已验证所有更高版本 |

当前编译下界为 `6.3.4`，支持 `6.3.4` 和 `6.3.5`，验证使用 Avalonia `12.2.1`。宿主若要演示 `6.3.5`，应在自己的工程显式选择对应的控件、设计语言及取值包。仅引用工具包时，NuGet 可以还原到允许的最低版本。不要把较新 DLL 的依赖范围直接向下扩大。

## 包内容和交接

- 运行库的每个目标框架都要有对应的实现程序集和正确的依赖组。Desktop 保留原主题目录约定 `AtomUIThemeControlCatalog=AtomUI`，核对传递的构建入口、工具、XLIFF 和资源注册输入。
- [打包目标](../../build/PackageValidation.targets)通过上游本地化任务生成本模块语言入口。运行包保留模块 XLIFF、语言 props、兼容列表与本模块的检查目标。AtomUI 的通用生成器、构建任务和链接后端由消费侧的 AtomUI 提供。GalleryKit 不复制上游工具，也不登记额外候选。
- [打包脚本](../../scripts/BuildNuGetPackages.ps1)先打包一次，再[核对包结构和实际程序集引用](../../scripts/verification/Assert-GalleryKitPackages.ps1)。检查覆盖各框架的 nuspec 依赖组、DLL 的 AtomUI 与 Avalonia 引用、专用 Analyzer 和传递资产白名单。仅改依赖声明无法通过 DLL 下界校验。
- 对照工具包的原有严格锁版消费者，分别验证旧版本仍可使用、新版本能独立还原、同一应用不会重复加载新旧运行库或同类 Analyzer。
- 公开包 ID、兼容别名和分发方式确认前，只验证本地候选。每个包 ID 和版本只有一个发布入口。包内容和消费链路的验证见[架构验证](verification.md)。

### 消费方诊断

[消费端目标](../../build/AtomUI.GalleryKit.Desktop.targets)在解析引用后读取包版本元数据，不修改宿主声明。它只校验有 NuGet 元数据的引用。源码工程仍须由宿主检查实际项目来源、API 变化和工具内容，同号源码不能直接套用发布包的验证结果。

| 诊断 | 处理方式 |
| --- | --- |
| `ATOMUIGK001` | 选中的 Desktop.Controls 不在支持列表。选择兼容的 GalleryKit，或由产品决定是否调整上游版本 |
| `ATOMUIGK002` | 同批核心控件、基础设施或内置桌面取值包出现混版。检查直接与传递依赖来源 |
| `ATOMUIGK003` | 专用片段生成器与运行库的包版本不同。将两者改为相同版本 |
| `ATOMUIREG005` | 上游发现互相冲突的通用工具。核实源码 Analyzer 与 NuGet 构建资产的来源 |

### 升级流程

1. 修改版本配置，确保新增版本进入验证列表。发行构建使用两个生产工程的 `packages.Release.lock.json`，并忽略本地源覆盖文件。普通 Release 构建不更新锁文件。
2. 仅在有意改变依赖时执行 `dotnet restore AtomUI.GalleryKit.slnx -p:Configuration=Release -p:RestoreLockedMode=false --force-evaluate`。审查两个锁文件的依赖、解析值和内容哈希，确保各框架的 AtomUI 仍解析到下界。
3. 执行 `pwsh -NoProfile -File scripts/BuildNuGetPackages.ps1 -VerifyCompatibility`。复用同一份候选包，逐个验证支持列表。任何一项失败时，不得通过移除检查或屏蔽 NuGet 诊断对外宣称兼容。
4. 产品仓自行维护发布锁文件、源码联调与原生体验。升级 GalleryKit 不自动触发产品升级或旧包清理。
