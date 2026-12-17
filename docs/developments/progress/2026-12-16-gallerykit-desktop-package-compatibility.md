# Desktop 独立版本及包兼容性验证

2026-12-16 · macOS arm64，.NET SDK 11.0.100。对应[版本方案](../specs/2026-12-16-gallerykit-atomui-version-policy.md)的 GalleryKit 生产与消费检查。仅生成本地候选，未切换其他产品的引用。

## 输入与产物

原包 6.3.5 要求 Desktop.Controls 精确版本并带入上游通用工具。新包 1.0.0-preview.1 的依赖声明为 `[6.3.4,6.3.5]`，编译使用 AtomUI 6.3.4、Avalonia 12.2.1。运行库与专用生成器各有一份 Release 锁文件。

执行 `pwsh -NoProfile -File scripts/BuildNuGetPackages.ps1` 生成以下两个制品，再对原文件运行同一脚本的兼容验证步骤，未修改压缩包。合并执行入口为 `pwsh -NoProfile -File scripts/BuildNuGetPackages.ps1 -VerifyCompatibility`。

| 产物 | SHA-256 |
| --- | --- |
| `AtomUI.GalleryKit.Desktop.1.0.0-preview.1.nupkg` | `CD5F545119833050D553062B583868B3680B7EF6D8500F1836414F4104627124` |
| `AtomUI.GalleryKit.Desktop.Generator.1.0.0-preview.1.nupkg` | `D1C4DEE677EE8994991B9B3DB9782A7CF6F997D6E975133A41F56C39A48D1EDB` |

运行库三个目标框架的实际 DLL 引用与下界一致，nuspec 依赖组、语言入口、XLIFF 及专用 Analyzer 内容均通过结构检查。运行包没有 `tools/`、通用生成器或注册工具候选。包大小从 5,274,319 字节降至 1,007,567 字节。

## 消费结果

消费工程使用独立缓存，核对两份包的哈希。宿主通过 NuGet 选择控件和 AntDesign 取值包，未额外引用通用生成器。每项执行均核对实际程序集版本、分组导航、AXAML 布局、源码片段和中文文案。

| AtomUI | net8.0 | net10.0 | net11.0 |
| --- | --- | --- | --- |
| 6.3.4 | 通过 | 通过 | 通过 |
| 6.3.5 | 通过 | 通过 | 通过 |

## 拒绝路径

| 输入变化 | 实际结果 |
| --- | --- |
| 直接选择 Desktop.Controls 6.3.3，或旧产品基线 6.3.0 与 Avalonia 12.1.6 | 两组均在还原阶段报告 NU1605 |
| 选择 Desktop.Controls 6.3.4 和 Core 6.3.5 | 编译前报告 ATOMUIGK002 |
| 运行库 1.0.0-preview.1 搭配旧专用生成器 6.3.5 | 编译前报告 ATOMUIGK003 |
| 6.3.5 宿主另引 6.3.4 通用生成器 | 上游报告 ATOMUIREG005 |
| 单独指定编译基线 6.3.5，沿用旧锁文件 | Release 还原报告 NU1004 |
| 对已打包的检查目标输入 6.3.6 或 6.3.5-preview.1 引用元数据 | 两组均报告 ATOMUIGK001。此项模拟版本元数据，未加载这两个版本的 DLL |

另以 `-BuildType Debug -VersionOverride 1.0.0-dev.20261216 -VerifyCompatibility` 验证独立版本覆盖。两个 net10.0 消费路径及三项引用诊断检查通过。临时消费项目、隔离缓存、实验包与临时驱动均已清理，保留可复用的打包和验证入口。

清理后 Debug 构建零警告、零错误。按两个工程的完整命名空间分别运行 `dotnet test --no-build --framework net10.0 --filter`，Desktop 20/20、Generator 10/10 通过，均无跳过。运行验证采用 Avalonia Headless，未运行其他仓库的应用、Browser 或 NativeAOT。
