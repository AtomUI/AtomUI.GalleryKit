# GalleryKit 与产品 Gallery 的 AtomUI 版本策略

2026-12-16 · 设计提案，待评审。适用于 Desktop 运行库、示例源码生成器和使用它们的产品。当前工程仍按 AtomUI 6.3.5 精确依赖打包。本文提出下一步改造，不代表已切换依赖或发包。

## 1. 决策

**由产品仓决定要演示的 AtomUI 版本。GalleryKit 独立发版，按支持范围内最低的 AtomUI 版本编译。最终应用只加载一套 AtomUI 运行库，构建时只使用由同一套 AtomUI 提供的通用工具。**

考虑 MachGrid 维护旧版客户环境的场景。维护者只想修正示例源码抽屉。若升级 GalleryKit 时同时把 AtomUI 和 Avalonia 升级，Gallery 展示的输入、布局和主题行为就可能偏离客户实际环境。遇到这种情况，应选择与原基线兼容的工具包，或暂留原实现。若产品决定升级 AtomUI，再把控件库、主题、Gallery 和验收基线作为一次产品变更处理。

| 角色 | 决定什么 | 边界 |
| --- | --- | --- |
| AtomUI | 同一发行批次的 Core、Controls、Desktop、设计语言、取值包、通用生成器和构建工具 | 源码开发时还必须识别提交与实际构建产物 |
| MachGrid 等产品库 | 自身版本和兼容的 AtomUI 范围 | 不引用 GalleryKit。自己的包版本与 Gallery 的版本选择分开 |
| GalleryKit | 自身版本、最低编译基线、经过验证的兼容范围、专用生成器契约 | 不主动升级消费方的控件体系。运行库不携带另一份通用 AtomUI 工具链 |
| 产品 Gallery 的内容工程与最终宿主 | 具体产品版本、具体 AtomUI 与 Avalonia 组合、GalleryKit 版本 | 两级工程共享一个版本选择。最终可执行程序的实际解析与加载结果是交付依据 |

## 2. 调查基线

| 对象 | 当前依赖与入口 | 拆分时的影响 |
| --- | --- | --- |
| GalleryKit Desktop | [版本声明](../../../build/Versions.props)、[中央包版本](../../../Directory.Packages.props)和[包元数据](../../../build/PackageMetadata.props)共用 `AtomUIVersion`。现有运行包要求 `AtomUI.Desktop.Controls [6.3.5]`，Avalonia 最低为 `12.2.1` | 只改 `PackageVersion` 不改变编译引用、程序集引用或随包工具 |
| AtomUI Gallery | `controlgallery/AtomUIGallery/AtomUIGallery.csproj` 直接引用源码控件、生成器、旧基础库和三套设计语言 | 要验证工作区中的控件。即使标称版本与已发包相同，也要保证源码和工具来源一致 |
| MachGrid Gallery | `build/Version.props` 声明产品 `1.0.0`、AtomUI `6.3.0`、Avalonia `12.1.6`。内容工程引用 MachGrid 和三套取值工程，同时直接引用 Desktop、旧 GalleryBase 和通用生成器 | 已有还原记录解析为 `6.3.0`。普通版本写法只表示下限，不能单靠中央版本文件证明精确锁定 |
| Mobile 桌面工作台 | 已有还原记录为 AtomUI `6.3.2`、Avalonia `12.2.0` | 外壳也是 Desktop 工具包的消费方。手机运行库将来按移动控件定义自己的范围 |

项目属性、NuGet 约束和最终解析值是三件事。`6.3.0` 表示最低版本，`[6.3.0]` 表示精确版本。直接依赖有可能覆盖传递约束并产生降级或越界诊断。因此，曾描述的“精确依赖”是包的兼容要求，不等于 NuGet 一定阻止宿主选中其他版本。参见 [NuGet 版本范围](https://learn.microsoft.com/en-us/nuget/concepts/package-versioning)、[依赖解析](https://learn.microsoft.com/en-us/nuget/concepts/dependency-resolution)及 [NU1608](https://learn.microsoft.com/en-us/nuget/reference/errors-and-warnings/nu1608)。

### 为什么更改依赖范围仍会失败

现有 [GalleryKit 打包目标](../../../build/PackageValidation.targets)从上游生成器包带入了 41 个 `tools/` 文件。运行包的 18 个 `buildTransitive/` 文件中，有 16 个通用构建输入、一个登记工具候选的 [Desktop 入口](../../../build/AtomUI.GalleryKit.Desktop.targets)和一个本模块语言入口。

应用中的 AtomUI 控件包也会贡献生成器、构建任务与链接后端。AtomUI 的 `ResolveRegistrationToolsTask` 按种类对比候选文件的身份和内容，存在不同工具集时报告 `ATOMUIREG005`。给直接引用的 `AtomUI.Generator` 设置 `PrivateAssets="all"` 不能移除已经复制到 GalleryKit 包中的文件。`buildTransitive` 的传递行为见 [PackageReference 文档](https://learn.microsoft.com/en-us/nuget/consume-packages/package-references-in-project-files)。

另一个限制来自二进制本身。以较新版本编译的 GalleryKit DLL 已写入对应的程序集引用。改变 nuspec 不会重写 DLL。即使还原、生成器选择和消费工程编译全部成功，启动仍可能失败。第 6 节给出实测结果。

## 3. 版本选择规则

### 分开维护的版本

| 建议字段 | 负责方 | 含义 |
| --- | --- | --- |
| `GalleryKitVersion` | GalleryKit | 独立的发行版本。Desktop 运行库和其专用生成器同批编号 |
| `AtomUIBuildVersion` | GalleryKit | 用于编译发行 DLL 的精确 AtomUI 版本，等于承诺支持的最低版本 |
| `AtomUICompatibilityRange` | GalleryKit | 写入运行包的 Desktop.Controls 依赖范围，由已验证组合决定 |
| `AvaloniaBuildVersion` | GalleryKit | 与编译基线匹配的 Avalonia 版本，同时核实编辑器、ReactiveUI 等依赖的最低要求 |
| `AtomUIVersion`、`AvaloniaVersion` | 各产品仓 | 该产品这次构建要演示的精确组合 |
| 产品自身版本，如 `AtomUIMachGridVersion` | 各产品仓 | 产品的身份与升级节奏，不能从 GalleryKit 版本推导 |

建议 GalleryKit 使用独立的语义化版本。前期可使用 `1.0.0-preview.1` 一类候选编号，具体首版号单独确定。若旧编号已对外分发，先核对升级顺序，避免让直接使用者被动降级。工具包修复可以独立发补丁。移除已承诺的宿主版本、提高公开最低门槛或移除旧 XAML 地址按破坏性变化评审。

### 第一组候选

| 条件 | 候选值 | 依据 |
| --- | --- | --- |
| 发行 DLL 的 AtomUI 编译基线 | `6.3.4` | 同一源码以 `6.3.3` 编译缺少导航类型，`6.3.4` 可构建 |
| 声明的 Desktop.Controls 范围 | `[6.3.4,6.3.5]` | 仅将实测的两个稳定版本列为候选。最终发布前验证实际 nuspec 和产品消费 |
| 已测 Avalonia 组合 | `12.2.1` | 两个宿主使用同一版本，未证明其他版本兼容 |
| 示例生成器 | 与所选运行库同版本 | 生成代码直接构造运行库的源码片段类型 |

**候选范围尚未写入正式工程。** 临时试验使用 `[6.3.4,6.3.6)`，只验证了 `6.3.4` 与 `6.3.5` 两个稳定版。正式建议采用闭区间，并在消费检查中限定已验证的准确版本和构建来源。区间无法表示中间有缺口的支持集合，也不能表达同号不同提交。

- 只有一个版本通过时保留精确依赖。新版本通过后，用新 GalleryKit 包扩展上界。若只需扩展支持范围，保持最低编译基线不变。
- 不预先开放整个 `6.3.*` 或下一个次版本。中间版本有不兼容变化时，维护独立兼容版本或沿用旧包。不要用一个连续区间跨过缺口。
- 每个 GalleryKit 包 ID 和版本只允许一份内容。不能在不同源用相同身份发布面向不同 AtomUI 的 DLL。预发布版、开发包和源码联调使用唯一候选版本，记录来源及内容哈希。
- 若已存在按应用提交的锁文件，升级时重新生成并审查差异，普通构建按锁定模式还原。库自身的锁文件不能替代消费应用的锁。参见 [NuGet 锁定还原](https://learn.microsoft.com/en-us/nuget/consume-packages/package-references-in-project-files#locking-dependencies)。

### 最终选择算法

1. 产品首先确定要演示的版本组合，明确来源为正式 NuGet、候选包或当前源码。
2. 求产品库、主题包和 GalleryKit 支持范围的交集，并核对 Avalonia、编辑器等直接依赖。目标版本必须在交集内。交集内的其他版本不能自动顶替目标版本。
3. 从支持该目标的 GalleryKit 版本中显式选定一个，锁定匹配的专用生成器。没有候选时保留现有 Gallery 或为该基线做兼容工作。
4. 比对编译和发布时选出的所有 AtomUI 家族直接与传递依赖。核查 `project.assets.json` 中的版本和 `project/package` 身份、构建工具指纹及最终加载的程序集。单独编号的 Fonts、Foundation、License、MachGrid、GalleryKit 不参与“同版字符串”比较。
5. 有降级、越界、未声明的近似选择或同版异源时明确失败，列出要求版本、实际版本及引入路径。不以隐藏 [NU1605](https://learn.microsoft.com/en-us/nuget/reference/errors-and-warnings/nu1605)、NU1608、NU1107 或 ATOMUIREG005 继续交付。

## 4. 包结构与构建方案

### 运行库只携带本模块的资产

| 内容 | 处理方式 |
| --- | --- |
| GalleryKit DLL、编译主题、两份内置语言契约和本模块语言 props | 保留在运行库。验证 `AtomUI.GalleryKit.Desktop` 模块标识、主题加载和 XLIFF 覆盖 |
| `AtomUI.Desktop.Controls` 和 Avalonia 相关直接依赖 | 保留真实依赖以及经过验证的范围。禁止通过隐藏依赖把缺包风险交给产品 |
| `AtomUI.Generator`、Build.Tasks、TypeMap 后端及通用 MSBuild 文件 | 供 GalleryKit 自己编译时使用。消费端由最终选定的 AtomUI 产品包或源码工具链提供，停止从 GalleryKit 二次分发 |
| `AtomUI.GalleryKit.Desktop.Generator` | 独立 Analyzer 包，按需直接引用到拥有示例的内容工程。保留 [原路径处理](../../../build/AtomUI.GalleryKit.Desktop.Generator.targets)，不负责选择 AtomUI 通用工具 |
| `AtomUI.MachGrid.Generators` 等产品工具 | 仍由产品管理，与前两种生成器职责分开 |

消费端允许多个上游包登记同一份等价工具。关键是每一类通用工具只有一套匹配的有效内容。若缺少必需工具或存在异源候选，检查应用自己的上游依赖，不能关闭上游检查。验证时要覆盖最终宿主自动取得通用工具的路径，避免只有手动补齐工具引用的样例能通过。

### 生产端的落点

1. 在 [Versions.props](../../../build/Versions.props) 中分离工具包版本、AtomUI 编译版本、声明范围和 Avalonia 基线。[PackageMetadata.props](../../../build/PackageMetadata.props) 使用 GalleryKit 自身版本。独立编号后，两个工程的版本和专用生成器输出契约一起验收。
2. [Directory.Packages.props](../../../Directory.Packages.props) 对外传递的 Desktop.Controls 引用使用目标范围；通用生成器、测试用本地化与取值包按最低编译版本精确选择。生产还原用固定 SDK、锁定还原及解析结果断言，确保运行库所有目标框架实际使用下界。缺少下界时直接失败。原有本地覆盖不得进入正式打包。
3. [PackageValidation.targets](../../../build/PackageValidation.targets) 继续调用本地化任务，停止打入上游 `tools/**`、通用 `buildTransitive/**` 和注册工具入口。保留运行库自己的语言 props 和资源。需要额外的本模块检查时只校验，不向消费方重写版本。
4. [打包脚本](../../../scripts/BuildNuGetPackages.ps1) 改为验证实际 nuspec 各框架依赖组、编译下界、专用 Analyzer、语言文件以及禁止携带的工具。当前脚本明确要求存在通用工具，必须与包布局一起修改。生成一次候选，后续所有消费验证复用同一份文件。
5. 随候选记录实际构建版本、目标框架、包哈希、已经验证的产品和宿主。发布前校验声明范围与证据一致。禁止用事后编辑压缩包的办法生产正式包。

### 消费端示意

下例仅说明版本分工，假设前述候选已完成适配。`1.0.0-preview.1` 是示例编号。产品的中央包版本文件负责约束，具体工程仍要声明实际使用的依赖。

```xml
<PropertyGroup>
    <AtomUIVersion>6.3.5</AtomUIVersion>
    <AvaloniaVersion>12.2.1</AvaloniaVersion>
    <GalleryKitVersion>1.0.0-preview.1</GalleryKitVersion>
    <WarningsAsErrors>$(WarningsAsErrors);NU1603;NU1605;NU1608</WarningsAsErrors>
</PropertyGroup>
<ItemGroup>
    <PackageVersion Include="AtomUI.Desktop.Controls" Version="[$(AtomUIVersion)]" />
    <PackageVersion Include="AtomUI.Generator" Version="[$(AtomUIVersion)]" />
    <PackageVersion Include="Avalonia" Version="[$(AvaloniaVersion)]" />
    <PackageVersion Include="AtomUI.GalleryKit.Desktop" Version="[$(GalleryKitVersion)]" />
    <PackageVersion Include="AtomUI.GalleryKit.Desktop.Generator" Version="[$(GalleryKitVersion)]" />
</ItemGroup>
```

该片段适用于包消费。其余同批上游包按相同原则约束。仅在实际拥有示例的内容工程引入专用生成器并设置 `PrivateAssets="all"`。MachGrid 控件包本身不添加 GalleryKit 依赖。

## 5. 两条实际接入路线

### AtomUI 官方 Gallery

- **源码开发。** 继续以 `ProjectReference` 引用当前仓库的控件、取值包和通用生成器。GalleryKit 作为外部工具包，由源码工程满足其上游依赖。确认 NuGet 依赖图中同名 AtomUI 项目解析为预期的项目节点，未额外引入发布版通用工具、资源或同名 DLL。若不能满足，阻止切换并按下述候选包路径验证。
- **正式预览。** 先从目标提交打出 AtomUI 产品候选包和匹配工具，再由 GalleryKit 消费并验收，最后由产品 Gallery 消费这两套明确编号的制品。无需等 GalleryKit 构建完成才能先打出 AtomUI 产品包。原仓接管期间旧 GalleryBase 的发包仍由原入口负责。
- **同号 API 变化。** 本次核对发现发布基线的 `NavNode.Children` 可写，当前源码将其改为只读视图，插入动作使用 `Entries.Add`。现有 GalleryKit 仍调用 `Children.Add`。即便版本号都显示 6.3.5，也必须核对成员签名，并执行一次带子页面的导航构建。当前源码没有通过本次正式包试验获得兼容结论。
- **源码跑在发布版之前。** 为破坏性修改产生可区分的上游候选版本，再按需生成匹配的 GalleryKit 候选。源码调试仍可沿用原工程，直至新包验证完成。不要复用已发布版本的缓存内容冒充源码。
- **解除旧引用。** 一次性替换旧运行库和旧示例生成器引用、using、直接的 AXAML 类型路径及资源模块名。确保新旧运行库不在同一应用内同时注册。主库发布工具、原 Gallery 和本项目之间不得形成构建循环。

### MachGrid Gallery

**当前建议保持 AtomUI 6.3.0、Avalonia 12.1.6 和现有 GalleryBase。** 若产品需要先获得工具包修复，优先向旧线回移具体修复。只有仍需长期支持旧控件体系，且复用收益明确时，再考虑单独维护旧线适配版本。

当 MachGrid 明确升级基础依赖后，安排以下检查。

1. 同步核对 MachGrid 主库、三套取值工程和 Gallery 的同批 AtomUI 版本。验证控件库本身没有传递 GalleryKit。
2. 新运行库替换旧 GalleryBase。核对现用 `NavMenu`、`IGallerySidebarNavMenuHost` 与新库 `SideNav`、`IGallerySidebarNavHost` 的适配，验证嵌套菜单和折叠交互。旧 XAML 别名无法替代这些 C# API 迁移。
3. 将 XLIFF 的 `AtomUILanguageModuleId` 和覆盖资源目录从旧身份迁到新模块身份，核对默认语言、产品覆盖和语言切换。
4. 现有 `prepare-gallery-analyzer.py` 从固定版本源码构建旧片段生成器。切换到同版专用 Analyzer 包后移除重复的手动 Analyzer 注入，并核对 `MACHGRID_GALLERY_SOURCE_SNIPPETS` 的启用条件和原始路径元数据。
5. 在产品仓分别验证源码开发引用和正式产品包消费。以同一份 GalleryKit 候选打开带分组导航的真实网格页面，切换主题，进入示例、放大并查看代码。核对版本展示与实际程序集中加载的版本。

## 6. 证据和结论范围

本地环境为 macOS arm64、SDK 11.0.100。按原有依赖图建立一个参数化临时消费工程，每组试验使用隔离的还原路径。以下是一次性验证，未改产品代码、原包或发布配置。所有临时包、程序和还原缓存已清理。

| 输入与单项变化 | 结果 | 说明 |
| --- | --- | --- |
| MachGrid 当前 Gallery 的直接包组合，加本地 MachGrid 1.0.0 与三个取值包，旧基础库 6.3.0 | 还原成功，Desktop.Controls 6.3.0、Avalonia 12.1.6 | 作为包级对照。使用本地可取的 License 1.0.5，两组固定相同。原项目引用模式没有被修改 |
| 上述对照只把旧基础库替换为现有 GalleryKit 6.3.5 | 两项 NU1605 | Desktop.Controls 从要求的 6.3.5 降到 6.3.0，Avalonia 从要求的 12.2.1 降到 12.1.6 |
| GalleryKit 6.3.5 与同批正式 AtomUI 6.3.5 | 还原、通用生成器选择成功 | 作为工具对照 |
| 上述组合增加本机 AtomUI 源码构建输出的通用生成器 | 还原成功，ATOMUIREG005 | 源码生成器与包内同名文件的 SHA-256 前缀分别为 `3d29280a3794`、`3e7b577b58e4`。该项只验证工具选择，不代表现有官方 Gallery 构建失败 |
| 临时放宽现有 6.3.5 包范围，选择 6.3.4 宿主 | 还原成功，ATOMUIREG005 | 诊断指向 AtomUI.Controls 6.3.4 和 GalleryKit 包中各自的通用生成器 |
| 维持该范围和 6.3.5 编译的 DLL，只移除重复工具和通用构建入口 | 6.3.5 宿主启动通过。6.3.4 宿主编译成功，启动时报 `FileNotFoundException` | 请求 `AtomUI.Core, Version=6.3.5.0`，单改范围与工具仍不能向下兼容 |
| 用 6.3.0 配 12.1.6、6.3.3 配 12.2.1 分别编译当前 GalleryKit | 均编译失败 | 至少缺少 `SideNav` 和 `NavNode`，版本声明不能补足 API |
| 用 6.3.4 配 12.2.1 重编运行库，试验包移除重复工具并声明试验范围 | 同一份运行库在 6.3.4 和 6.3.5 宿主分别通过 | 两边都验证了注册、分组导航、AXAML 卡片实际布局、生成片段命中与中文资源切换 |

第一次离线还原缺少两套 6.3.0 主题，NuGet 近似解析到 6.3.2。补齐官方源后旧组合正常，新组合才显示表内两个实际降级路径。该次离线缺包不作为产品缺陷。

原运行包 SHA-256 前缀为 `3c1b1d1115282d86`。试验运行包为 `77458dabfda0f06e`，两个宿主加载的 net10.0 工具包 DLL 均为 `e39379a60814ccf0`。试验只在临时目录调整包元数据和构建资产，专用生成器复用原二进制。正式工程仍需按第 4 节生成等价制品并复验。

**验证上限。** 6.3.4 基线的运行库编译覆盖 net8.0、net10.0 和 net11.0。运行证据限于 net10.0 的 Avalonia Headless。未运行真实 AtomUI/MachGrid Gallery、Browser、NativeAOT 或其他平台组合。没有对外发布，也没有把 6.3.4 声明为所有历史版本中绝对最低版本。

## 7. 落地和回退

| 顺序 | 责任方 | 完成条件 |
| --- | --- | --- |
| 1 | GalleryKit | 分离版本属性与通用工具，按下界一次打包。断言没有旧工具副本、硬编码路径和生成器泄漏 |
| 2 | GalleryKit | 正式脚本构建的同一份候选包在下界和目标版本分别通过。负向验证旧版本、越界和不同工具集可被明确拒绝 |
| 3 | AtomUI | 检查主库源码模式的项目解析和公开成员变化，再用对应产品候选做包消费验证。本步骤仅处理官方 Gallery |
| 4 | MachGrid | 保持旧线可交付。产品依赖升级获准后，按第 5 节独立接入，不影响前面三项 |
| 5 | 各产品维护者 | 根据实际宿主的发布形态验收，记录产品版本、上游来源、工具包版本和哈希。失败时恢复上一份完整组合及锁文件 |

旧版 GalleryBase 与新 GalleryKit 可以由不同产品分别使用。每个应用内部只选一套。引入新包不自动删除旧工程，不更改其他仓库的发包权。
