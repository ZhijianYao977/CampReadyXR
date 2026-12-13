# CampReady XR

CampReady XR 是面向 Meta Quest 3 的帐篷体验课程项目。团队在同一个 Unity 工程中开发各 Interaction，通过 Common XR 共享追踪、控制器、交互和移动基础。

| Interaction | 内容 | 本基线状态 |
| --- | --- | --- |
| I01 | 产品选择 | 团队模块，待集成 |
| I02 | 四步引导式帐篷组装 | Assembly V1.0 已通过人工 XR Device Simulator 验收 |
| I03 | 进入帐篷 | 公共移动与传送可用，场景与落点待集成 |
| I04 | 环境切换 | 团队模块，待集成 |
| I05 | 空间边界探索 | 公共世界位姿可用，探索功能待集成 |

## 开发环境

Unity **2022.3.60f1 LTS**，目标平台 **Android / Meta Quest 3**，URP，OpenXR，全手柄输入。

| Package | 锁定版本 |
| --- | --- |
| XR Interaction Toolkit | 2.5.4 |
| OpenXR Plugin | 1.14.1 |
| Input System | 1.11.2 |
| XR Plug-in Management | 4.4.0 |
| Universal RP | 14.0.12 |
| XR Core Utilities | 2.5.1 |

Starter Assets 和 XR Device Simulator 是工程内的 XRI 2.5.4 Samples。完整依赖由 [manifest.json](Packages/manifest.json) 和 [packages-lock.json](Packages/packages-lock.json) 锁定。

## 克隆并打开

1. 在 GitHub 仓库页面的 **Code** 菜单复制 HTTPS 地址。按发布分支克隆，例如：

   ```bash
   git clone -b release/campready-xr-v1.0 <仓库-HTTPS-地址> CampReadyXR
   ```

   发布 PR 合并后，以团队确认的 `main` 为准。本基线当前资源使用普通 Git，克隆此版本无需 Git LFS。
2. 在 Unity Hub 安装 **2022.3.60f1**。需要 Android 部署的成员同时安装 **Android Build Support**、**Android SDK & NDK Tools**、**OpenJDK**。
3. 在 Unity Hub 选择 **Add project from disk**，打开克隆的项目根目录。首次打开等待 Package Manager 按锁文件恢复依赖，并由 Unity 生成本机 Library。
4. 编辑器测试打开 [T00_XR_Base_Test](Assets/CampReadyXR/Scenes/T00_XR_Base_Test.unity) 或 [I02_Assembly](Assets/CampReadyXR/Scenes/I02_Assembly.unity)，进入 Play Mode，聚焦 Game 视图。T/Y 选左右手，G 模拟 Grip，鼠标左键模拟 Trigger。详细键位与自动回归菜单见模块文档。

## 目录与分工

- [Common XR](Assets/CampReadyXR/Common/README.md) 说明公共 Rig、地面、防穿地组件和场景接入。
- [I02 Assembly](Assets/CampReadyXR/Assembly/README.md) 说明四步流程、模型状态、Reset 和后续模块对接。
- `Assets/CampReadyXR/Scenes/` 保存 T00、I02 和后续模块场景；`Prefabs/` 保存公共 Prefab；`Settings/` 保存材质和 URP 设置。
- `Assets/Samples/` 保存已导入的 XRI 依赖资源；`Assets/XR/`、`Assets/XRI/`、`Packages/`、`ProjectSettings/` 保存共享配置。

## 团队 Git 规则

- 从团队确认的基线建立 `feature/i01-...` 等分支，小步提交，使用 Pull Request 合并。优先让不同成员修改各自的场景和模块目录。
- Unity 资源要与其 `.meta` 一起提交。移动或重命名共享资源时保留 GUID。提交前检查 `git status`、暂存差异和是否误加生成文件。
- 公共 Rig、Input Actions、交互层、OpenXR、URP 和包版本改动需与组员协调，再用 T00 回归。场景仅启用一套 Rig、Main Camera 和 Audio Listener。保持 Floor 追踪和单位比例。
- `Library`、`Temp`、`Obj`、`Logs`、`UserSettings`、IDE 缓存和构建产物留在本地。常规分支通过 PR 合并，保留队友提交。

Common XR V1.0、I02 Assembly V1.0 和公共地面防穿模已通过人工模拟器验收。Quest 3 真机输入、Floor 校准和完整项目集成仍待团队验收。
