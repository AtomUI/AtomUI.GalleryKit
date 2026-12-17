# AtomUI.GalleryKit

[English](README.md) · [文档总览](docs/overview.md) · [架构设计](docs/architecture/overview.md)

GalleryKit 为生态产品提供可复用的 Gallery 基础库。产品仓负责自己的示例、品牌、应用入口和平台发布。

| 工程 | 用途 |
| --- | --- |
| [AtomUI.GalleryKit.Desktop](docs/modules/desktop/overview.md) | Desktop 与 Browser 共用的导航、外壳、示例卡片、部件预览与源码查看 |
| [AtomUI.GalleryKit.Desktop.Generator](docs/modules/desktop-generator/overview.md) | 按卡片生成静态源码目录的 Roslyn 生成器 |

[Mobile 工具包](docs/modules/mobile/overview.md)目前处于设计阶段。解决方案中只有 Desktop 两个生产工程及各自的库级测试。

## 构建与验证

完整构建使用 .NET 11 SDK，测试运行在 .NET 10。无需移动设备或浏览器工作负载。

```sh
dotnet build AtomUI.GalleryKit.slnx
pwsh -NoProfile -File scripts/BuildNuGetPackages.ps1 -VerifyCompatibility
```

脚本在 `.artifacts/Nuget/Release/<版本>/` 生成并检查两个本地包，不上传。可传入 `-VersionOverride 1.0.0-dev.1` 单独指定工具包候选版本。可选的 `-VerifyCompatibility` 使用同一对包逐个验证受支持的宿主，Release 需要安装 .NET 8、10、11 运行时。模块测试命令见[开发约定](AGENTS.md)。

GalleryKit 独立编号，由产品宿主选择 AtomUI 版本。发行版本、编译下界与支持列表见[版本配置](build/Versions.props)，升级和锁文件维护见[包契约](docs/architecture/package-contracts.md)。

## 接入产品

产品引用运行库，在 C# 中导入 `AtomUI.GalleryKit.Desktop`，通过 `UseGalleryBase` 登记基础能力。AXAML 使用 `xmlns:gallery="https://atomui.net/gallery-kit/desktop"`。要按卡片查看示例代码，在拥有示例源码的项目里显式引用生成器，声明[源码输入](docs/modules/desktop-generator/overview.md)，并接入[查询提供者](docs/modules/desktop/source-code.md)。

版本与迁移见[包契约](docs/architecture/package-contracts.md)，授权文件见 [LICENSE](LICENSE)。

## 发布

[NuGet 工作流](.github/workflows/release-nuget-packages.yml)由维护者手动触发，默认只构建和验证。正式发布从 `main` 经 `production` 环境使用 GitHub OIDC 取得短期凭据。首次配置和部分失败后的重试步骤见[可信发布指南](docs/engineering/nuget-trusted-publishing.md)。
