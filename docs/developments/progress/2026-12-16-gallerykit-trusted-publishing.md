# NuGet 可信发布本地验收

2026-12-16 · GalleryKit 工作区尚无初始提交。此次仅验收[发布工作流](../../../.github/workflows/release-nuget-packages.yml)和[操作说明](../../engineering/nuget-trusted-publishing.md)，不代表已取得线上发布权限。

- 参考本地 AtomUI 工作流。GalleryKit 远端默认分支为 `main`，查询时尚无 `production` 环境。NuGet 登录名按原工程采用 `chinware`，尚未核实 GalleryKit 专属信任策略。
- 复用[同一组 1.0.0-preview.1 候选包](2026-12-16-gallerykit-desktop-package-compatibility.md)，重新检查包内容与 SHA-256。Release 还原成功，按工作流执行的两个模块测试分别为 20/20、10/10，均无跳过。
- actionlint 1.7.12 和 PowerShell 解析通过。提取工作流内的 PowerShell 片段，使用模拟提交、运行标识、远端响应和推送命令完成 25 项检查，覆盖触发限制、完整清单、摘要、版本冲突、部分重试和内容差异。附加签名条目的用例只验证比较逻辑。
- 对本机 HTTP 服务执行工作流中的实际下载与 ZIP 校验路径，验证 404、429 和 200 响应。演练缩短等待时间，未测试真实索引时延。
- 临时驱动、模拟制品和本地工具均在验收后清理。未创建提交、标签或环境，未推送、触发 GitHub Actions 或上传 NuGet 包。Windows runner、真实 artifact 交接、OIDC 换钥和线上回读待首次授权运行验证。
