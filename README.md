# CampReady XR

CampReady XR 是面向 Meta Quest 3 的帐篷体验课程项目。五个 Interaction 在同一个 Unity 工程中开发，共用一套 Common XR。项目使用 **Unity 2022.3.60f1 LTS**，目标平台为 **Android / Meta Quest 3**，采用 OpenXR、URP 和全手柄输入。Package 版本以 [manifest.json](Packages/manifest.json) 和 [packages-lock.json](Packages/packages-lock.json) 为准。

## 模块导航

| 模块 | 当前状态 |
| --- | --- |
| [Common XR](Assets/CampReadyXR/Common/README.md) | 公共 Rig、输入、移动与地面碰撞已通过模拟器验收 |
| [Integration](Assets/CampReadyXR/Integration/README.md) | 由整合负责人维护导航、共享审查和集成验收 |
| [I01 产品选择](Assets/CampReadyXR/Modules/I01_ChooseTent/README.md) | 已迁入当前 I01 功能分支，主菜单／产品页验证结果见模块 README；尚未合入 main |
| [I02 四步帐篷组装](Assets/CampReadyXR/Modules/I02_Assembly/README.md) | Assembly V1.0 已通过人工模拟器验收 |
| [I03 物品操作](Assets/CampReadyXR/Modules/I03_Manipulation/README.md) | 目录就绪；组员本地开发中，尚未接入主工程 |
| [I04 环境切换](Assets/CampReadyXR/Modules/I04_Environment/README.md) | 目录就绪，功能待开发 |
| [I05 空间边界探索](Assets/CampReadyXR/Modules/I05_SpaceBoundary/README.md) | 公共世界位姿可用，边界交互待开发 |

从 `main` 克隆，用 Unity Hub 的 **Add project from disk** 打开仓库根目录，等待 Package Manager 恢复依赖。当前基线无需 Git LFS。公共测试从 [T00](Assets/CampReadyXR/Common/Scenes/T00_XR_Base_Test.unity) 开始，组装测试从 [I02](Assets/CampReadyXR/Modules/I02_Assembly/Scenes/I02_Assembly.unity) 开始。具体操作见各模块 README。

进入帐篷不再作为独立交互模块；进入帐篷所需的移动继续由 Common XR 提供。

## 团队协作

- 每个模块从最新 `origin/main` 建立自己的功能分支，例如 `feature/i01-product-selection`。通过 Pull Request 合入 `main`，由整合负责人审查。多人共同开发一个模块时，也按任务建分支。
- 模块成员在 `Assets/CampReadyXR/Modules/` 下自己的目录中添加场景、Prefab、脚本和资源，并维护该目录的 README。提交 Unity 资源时一并提交其 `.meta`。T00 在 `Common/Scenes/`，I02 在 `Modules/I02_Assembly/Scenes/`。
- 根 README 由整合负责人维护项目总览和模块导航。修改公共 XR、共享 Prefab、Input Actions、交互层、`Packages/`、`ProjectSettings/` 或根级 Git 配置时，在 PR 说明改动和跨模块影响，由整合负责人审查，并按影响范围回归 T00 或相关模块。
- 由整合负责人协调场景入口、跨模块数据和最终发布。各模块的新功能、操作说明和验收记录写进自己的 README。
- 提交前运行 `pwsh -File Tools/Test-ModuleScope.ps1 -Module I03`（换成自己的模块编号）。[Integration 说明](Assets/CampReadyXR/Integration/README.md)列出了 CODEOWNERS 模板和分支保护设置。
