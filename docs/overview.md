# AtomUI.GalleryKit 文档

AtomUI.GalleryKit 为 AtomUI 生态产品提供搭建 Gallery 所需的基础库。产品决定展示哪些控件、使用哪些页面和品牌素材，GalleryKit 负责把这些输入组织为可导航、可交互、可查看源码的示例。

> [解决方案](../AtomUI.GalleryKit.slnx)包含 Desktop 运行库、三个设计语言取值包、生成器和两个测试工程。Mobile 仍处于设计阶段。构建和本地打包命令见[项目说明](../README.zh-CN.md)。

## 阅读入口

| 想了解的问题 | 入口 |
| --- | --- |
| 各生态产品怎样统一设计、接入和验收 Gallery？ | [AtomUI 生态 Gallery 设计与架构规范](architecture/gallery-standard/overview.md) |
| PC 版 ShowCase 如何分栏、切换阅读方式、加载和放大示例？ | [响应式页面设计规范](architecture/gallery-standard/showcase.md) · [Button 复盘](architecture/gallery-standard/showcase.md#7-button-复盘与验收) · [验收清单](architecture/gallery-standard/adoption.md#pc-响应式示例页验收) |
| 如何查看标准原型，复现不同宽度下的界面？ | [设计图版与场景索引](architecture/gallery-standard/prototype/overview.md) · [交互原型](architecture/gallery-standard/prototype/index.html) |
| 哪些能力归工具包，哪些留在产品仓？ | [架构设计](architecture/overview.md) |
| 四个工程分别交付什么？ | [模块总览](modules/overview.md) |
| 如何隔离桌面工作台和手机预览的依赖？ | [依赖关系与同进程隔离](architecture/dependency-graph.md) |
| 改名会影响哪些 C#、AXAML 和包引用？ | [包与命名契约](architecture/package-contracts.md) |
| 为什么桌面卡片能打开抽屉，却找不到对应的代码？ | [桌面源码查询](modules/desktop/source-code.md) |
| 手机全屏示例、源码面板和系统返回如何协作？ | [移动端示例与详情](modules/mobile/showcase-and-detail.md) |
| 如何检验工具包能否独立使用？ | [架构验证](architecture/verification.md) |
| 各版本有哪些公共 API 变化，怎样升级？ | [版本发布记录](releases/overview.md) |
| 如何编写 Changelog、审计 API 变动？ | [Changelog 与 API 变动](engineering/changelog.md) |
| 如何配置 NuGet 的发布身份，或补发缺失的包？ | [NuGet 可信发布](engineering/nuget-trusted-publishing.md) |

## 文档分工

- `architecture/` 维护跨工程的依赖方向、运行链路、包契约和验证条件。
- [工程流程](engineering/overview.md)维护发布环境、授权边界与制品核验流程。
- [版本发布记录](releases/overview.md)按版本维护公共 API 变化、迁移指南和机器清单。
- `modules/` 按运行库和源码生成器分别维护输入、输出、失败行为及生命周期。模块首页列出各专题的唯一维护位置。
- 示例代码、宿主启动、平台签名、安装包和设备验收记录由产品仓维护。本仓的文档只说明这些使用方与基础库之间的契约。
