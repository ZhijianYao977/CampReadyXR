# CampReady XR

CampReady XR 是面向 **Meta Quest 3** 的帐篷体验课程项目。五个 Interaction 在同一个 Unity 工程中开发，共用 Common XR；产品展示、引导式组装与后续露营体验通过模块接口逐步整合。

项目固定使用 **Unity 2022.3.60f1 LTS（5f63fdee6d95）**，目标 Android，采用 URP、OpenXR 和全手柄输入。主要依赖为 URP 14.0.12、XRI 2.5.4、OpenXR 1.14.1、Input System 1.11.2、XR Management 4.4.0、TMP 3.0.6；完整精确版本见 [manifest.json](Packages/manifest.json) 与 [packages-lock.json](Packages/packages-lock.json)。不要用 Unity 6 打开或升级依赖。

长期协作规则见 [AGENTS.md](AGENTS.md)，最新实现、模拟验证、设备验收和整合状态分别记录在 [PROJECT_STATUS.md](PROJECT_STATUS.md)。本 README 描述 PR #5 对应的整合基线；功能分支审查期间以 [PR #5](https://github.com/ZhijianYao977/CampReadyXR/pull/5) 的实际状态为准。

## 模块索引与边界

| 模块 | 实现及整合边界 |
| --- | --- |
| [Common XR V1.0](Assets/CampReadyXR/Common/README.md) | 共享 Rig、输入、抓取、移动、转向、传送、World Space UI 与地面保护；模拟验证通过，Quest 3 首轮暂无明显问题反馈，详细设备记录待补 |
| [I01 产品选择](Assets/CampReadyXR/Modules/I01_ChooseTent/README.md) | MVP 功能／视觉阶段验收通过，主菜单、两路线、一款帐篷四配色、39 部件及产品事件；模拟验证通过，新 I01 待 Quest 3 验收 |
| [I02 四步帐篷组装](Assets/CampReadyXR/Modules/I02_Assembly/README.md) | Assembly V1.0 已实现并通过模拟验证；Quest 3 首轮暂无明显问题反馈，详细设备记录待补；保留固定参考帐篷，未接入 I01 数据 |
| [I03 物品操作](Assets/CampReadyXR/Modules/I03_Manipulation/README.md) | 统一目录已建立；成员成果尚未整合，外部开发进度由成员确认 |
| [I04 环境切换](Assets/CampReadyXR/Modules/I04_Environment/README.md) | 成员／Part B 候选成果尚未统一比较与整合，不根据占位目录判定未开发 |
| [I05 空间边界探索](Assets/CampReadyXR/Modules/I05_SpaceBoundary/README.md) | 可复用公共世界位姿；成员／Part B 候选成果待比较与整合 |
| [Integration](Assets/CampReadyXR/Integration/README.md) | 统一导航、数据生命周期、共享审查与整合验收；目前有布局接线检查，跨模块流程待接入 |

目录为 `Assets/CampReadyXR/Common`、`Modules`、`Integration`。I03 固定为 `I03_Manipulation`；进入帐篷不再作为独立交互模块，公共移动由 Common XR 提供。

## 打开与运行

1. 从 `main` 克隆，使用 Unity Hub 的 **Add project from disk** 选择包含 Assets、Packages、ProjectSettings 的仓库根目录，指定上述精确 Unity 版本。等待依赖恢复与资源导入，不重建工程或覆盖项目设置。
2. 按目标打开场景，然后进入 Play Mode：

| 用途 | 场景 |
| --- | --- |
| I01 主菜单／产品页 | [I01_ProductUI.unity](Assets/CampReadyXR/Modules/I01_ChooseTent/Scenes/I01_ProductUI.unity) |
| 公共 XR 定向测试 | [T00_XR_Base_Test.unity](Assets/CampReadyXR/Common/Scenes/T00_XR_Base_Test.unity) |
| I02 四阶段组装 | [I02_Assembly.unity](Assets/CampReadyXR/Modules/I02_Assembly/Scenes/I02_Assembly.unity) |

3. 正式手柄用射线指向 UI、Trigger 点击；Grip 抓取，左摇杆移动、右摇杆 45° 转向及传送遵循 Common 约定。编辑器聚焦 Game 视图，XR Device Simulator 使用 T / Y 选左右手、鼠标左键模拟 Trigger；其他模拟操作见 Common 和模块 README。
4. I01 的 **Camping Experience** 和 **Product & Assembly** 都进入产品页。选择配色后 Continue 只输出产品选择并显示确认，尚未自动进入其他模块；不是完整跨场景演示入口。设备退出用 Exit，编辑器退出 Play Mode 由 Unity 控制。

本基线没有导入两个大型环境资源库，没有启用 LFS 跟踪。现有小型资源使用普通 Git；后续必要大型二进制按审批路径白名单使用 Git LFS，不启用全 Assets 规则。如未来分支引入 LFS，先安装 Git LFS 并按团队白名单下载，确保指针对应的实际资源完整。

## 团队开发

- 从最新 `origin/main` 建功能分支（例如 `feature/i01-product-ui`），通过 PR 整合，未经用户授权不合并 main；遵守仓库现有保护条件，不绕过审查。
- 在自有模块目录中维护资源与 README，保留 `.meta` / GUID；复用 Common，避免第二套 Rig／输入。共享资源、Packages、ProjectSettings、根级 Git 配置或接口变化先说明原因与跨模块影响，由整合负责人审查。
- 提交前运行 `pwsh -File Tools/Test-ModuleScope.ps1 -Module I01`（替换模块号）；脚本列出超出模块的路径时需要审查，不表示可直接覆盖。共享文档／必要依赖 PR 应解释范围。审查配置与布局检查入口见 Integration README，模板存在不代表保护已启用。
- 每次重要任务更新 PROJECT_STATUS；功能、接口、入口或操作变化更新模块 README；整体架构变化更新本文件。按实际影响编译与定向回归，不重复无关测试。新 I01 的实机验收与跨模块整合仍是后续任务。
