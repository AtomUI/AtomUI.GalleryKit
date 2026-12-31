# GalleryKit NuGet 可信发布

[发布工作流](../../.github/workflows/release-nuget-packages.yml)处理 `AtomUI.GalleryKit.Desktop`、`AtomUI.GalleryKit.Desktop.Generator` 和 `AtomUI.GalleryKit.Desktop.Themes` 下的 AntDesign、PrimeNG、Shadcn 三个取值包。五个包使用 [GalleryKitVersion](../../build/Versions.props) 指定的同一版本。工作流只接受手动触发，默认仅生成候选产物。

## 首次接入

1. 在 [GitHub Environments](https://github.com/AtomUI/AtomUI.GalleryKit/settings/environments) 创建 `production`，将部署规则设为仅允许分支 `release/6.0`。按团队需要配置审批人。不要给标签或其他分支增加同名通配规则。参见 [GitHub 部署环境](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments)。
2. 在 nuget.org 使用有相应包发布权限的账号进入 **Trusted Publishing**，为 GalleryKit 单独登记下表策略。GitHub 仓库名与包 ID 的大小范围不同，不能复用 AtomUI 主仓的信任关系。参见 [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)。
3. 在获准提交并推送后，确认工作流文件已位于默认分支。GitHub 需要在默认分支识别 [workflow_dispatch](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#workflow_dispatch)，才提供手动运行入口。

| 策略字段 | 值 |
| --- | --- |
| NuGet 登录用户名 | `chinware`，对应工作流中 `NuGet/login` 的 `user`。若更换账号，需同时更新策略和工作流 |
| Repository Owner | `AtomUI` |
| Repository | `AtomUI.GalleryKit` |
| Workflow File | `release-nuget-packages.yml`，只填写文件名 |
| Environment | `production` |
| 发布权限 | Push new packages and package versions |
| 包范围 | 限定为上述五个 GalleryKit 包，首次发布取值包前核对新 ID 的授权。策略使用前缀匹配时填写 `AtomUI.GalleryKit.*` |

只有发布 Job 获得 `id-token: write`。它在确认仍有缺包后，通过 [NuGet/login](https://github.com/NuGet/login) 交换临时凭据。推送步骤读取本次登录输出，无需在仓库配置长期 `NUGET_API_KEY`。若 NuGet 界面提示策略待激活，按界面给出的期限安排经授权的首次发布。

## 构建演练与正式发布

在 [Actions](https://github.com/AtomUI/AtomUI.GalleryKit/actions/workflows/release-nuget-packages.yml) 选择 **GalleryKit NuGet Packages Release**。构建演练和正式发布都从 `release/6.0` 运行。正式发布在同一次运行中完成构建、验证和推送，验证失败就不会推送，因此演练按需进行。

| 参数 | 只构建演练 | 正式发布 |
| --- | --- | --- |
| Run workflow 分支 | 日常验证使用 `release/6.0` | 仅 `release/6.0` |
| `TargetRef` | 默认 `release/6.0`，可指定分支、标签或提交 | `release/6.0` 或本次运行的完整提交 SHA |
| `BuildType` | 默认 `Release`，也可选择 `Debug` | 仅 `Release` |
| `PublishToNuget` | `false` | 经授权后选择 `true` |

正式发布检出本次运行的 `github.sha`，不跟随执行期间移动的分支。构建前先确认该版本尚未出现在 nuget.org，也没有同名标签，否则立即停止。随后核对 [API 变动审核](changelog.md#api-变动清单)是否覆盖当前源码，有未审核的改动时同样停止。它不覆盖版本号，也不创建提交。版本和包兼容性检查见[架构验证](../architecture/verification.md)。

### 构建产物

构建任务在独立目录安装 SDK，并在打包前检查实际选用的版本是否与工作流中的 `PACK_SDK` 一致。SDK 补丁升级可能改变隐式依赖 `Microsoft.NET.ILLink.Tasks` 的版本，导致锁定还原报 `NU1004`。升级时用目标 SDK 按[升级流程](../architecture/package-contracts.md#升级流程)复核 Release 锁文件，再用只构建演练验证。日常开发仍沿用仓库根目录的 `global.json`。

[打包脚本](../../scripts/BuildNuGetPackages.ps1)执行包结构和程序集引用检查、API 变动核验以及隔离消费验证。两个库级测试工程随后分别运行。构建成功后，`GalleryKit-NuGet-<构建尝试号>` 包含五个 `.nupkg`、`<版本>-api-breaks.json` 和 `release-manifest.json`。清单保存仓库、提交、运行 ID、构建尝试号、配置、版本，以及包和 API 变动文件的名称与 SHA-256。Release 构建另将 API 比较证据保存为 `API-Breaks-<构建尝试号>`。清单自身的 SHA-256 和 artifact ID 通过构建 Job 输出传递。

演练时核对五个包的版本、源提交和摘要，并确认发布 Job 被跳过。候选包构建成功只能证明构建阶段通过，OIDC 信任策略需要在首次真实发布时验证。

### 发布与回读

发布 Job 在独立 runner 上按 artifact ID 下载同一次运行的产物。它不检出仓库，不执行包内脚本，也不重新打包。复核清单、包集合和文件摘要后，逐包查询 [NuGet 包内容接口](https://learn.microsoft.com/en-us/nuget/api/package-base-address-resource)。首次推送前发现任一同版本已存在就停止，避免部分覆盖。

推送后从 nuget.org 下载五个包，逐项比较 ZIP 文件名和解压后的 SHA-256。仅忽略服务端可能附加的 `.signature.p7s`。遇到尚未索引、限流或服务暂时不可用时，在有限时间内重新查询。只有五个包都可取且内容一致，才视为本次发布成功。

随后由独立 Job 检出发布提交，运行[发布脚本](../../scripts/verification/github_release.py)创建标签 `v<版本>` 和 GitHub Release。说明取自[中英文 Changelog](changelog.md) 中该版本的条目，预发布版本标为 Pre-release。仅该 Job 拥有 `contents: write`。标签已指向其他提交时停止，不移动标签。

## 异常处理

| 表现 | 处理 |
| --- | --- |
| 交换凭据失败 | 对照仓库、工作流文件名、环境、登录用户名、策略状态及包权限。修复配置后复用原构建，禁止退回长期密钥 |
| 一包已成功，另一包失败 | 在原 Actions 运行里仅重试失败的发布 Job，保留原 artifact。已上传的包即使尚未索引也会跳过，回读时仍比较内容。不要重新运行所有 Job |
| 推送成功但可见性检查超时 | 在同一运行内仅重试发布 Job。若五个包内容都相同，跳过登录和推送，再核对远端 |
| 包已发布，标签或 GitHub Release 创建失败 | 在同一运行内仅重试该 Job。已有的标签和 Release 会保留 |
| 原 artifact 已过期或已有包内容不同 | 停止自动补推。核验历史制品与已发布内容，按需要准备新的修复版本 |
| API 变动核验失败 | 按输出列出的文件重新审核，更新审核文件、迁移指南和 Changelog 后重新构建 |
| 包摘要、运行 ID 或提交不符 | 停止发布并检查所选运行和构建产物，不手工改写清单 |

GitHub Environment、NuGet 策略和线上发布结果属于远端状态。仓库中的 YAML 本身不会创建 NuGet 信任策略。
