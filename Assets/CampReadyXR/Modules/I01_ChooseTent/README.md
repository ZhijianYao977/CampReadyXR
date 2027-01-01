# I01 产品选择与帐篷展示

I01 复用 Part B 的主菜单／产品页视觉、UI 工厂、产品数据和必要帐篷资源，适配主工程 Common XR。当前 MVP 功能与视觉已通过负责人阶段性验收，编译及定向模拟通过；**新 I01 UI／材质尚未完成 Quest 3 实机验收**。PR / main 的实际整合状态见根 [PROJECT_STATUS.md](../../../../PROJECT_STATUS.md) 与 [PR #5](https://github.com/ZhijianYao977/CampReadyXR/pull/5)。

## 功能与操作

- 主菜单保留 **Camping Experience** / **Product & Assembly**，分别记录 Camping / Assembly 路线并打开产品页。正式 VR UI 没有 Start VR 按钮或键鼠说明。
- 产品页提供 Cloud Up Pro 一款帐篷与 Sand Khaki、Ivory Brick、Olive、Slate Blue 四种配色；第二款 Second tent 保持禁用的 Coming Soon。未提供的容量、重量、防水参数显示 Not provided，不伪造产品指标。
- 深色半透明面板、圆角按钮、清晰边框、青色悬停／选中高亮与 TMP 文字层级。World Space Canvas 复用公共手柄射线输入，不建立第二套 XR 系统。
- Continue 触发一次选择事件并显示确认；Back 返回主菜单，可切换路线。当前不自动切场景、不启动环境或内部体验、不改变 I02 固定参考帐篷和组装逻辑。
- 原始帐篷恢复 39 个有效部件，使用按源属性适配的 URP 材质，补齐前门防雨罩／衬层等；仅外帐和包边切换配色，五金和内帐保持固有色。保持 Scale=1、约宽 1.36 × 高 1.115 × 长 2.17 m。
- 两个大型环境库未导入；采用简单背景。原 Built-in 的复杂程序化织纹和灯光透射未逐项移植，当前 MVP 不继续优化织纹、透光、UI 排版或环境背景。

## 依赖、入口与布局

固定 Unity 2022.3.60f1、TMP 3.0.6，复用主工程 URP 14.0.12、XRI 2.5.4、OpenXR 1.14.1、Input System 1.11.2、XR Management 4.4.0 和锁文件中的传递依赖。I01 整合只新增 TMP 3.0.6，未升级其他包或替换 ProjectSettings。

场景：[Scenes/I01_ProductUI.unity](Scenes/I01_ProductUI.unity)。打开后 Play，使用唯一 Common XROrigin 与 XR Interaction Setup 的 EventSystem / XRUIInputModule，Canvas 使用 TrackedDeviceGraphicRaycaster。

- 手柄：射线指向按钮、Trigger 点击／选择；移动与转向沿用 Common 输入。
- 编辑器：聚焦 Game 视图，XR Device Simulator 的 T / Y 选左右手，鼠标左键模拟 Trigger；它们仅是编辑器验证方式，不是正式 UI 提示。Simulator 为 EditorOnly。
- Canvas 逻辑像素比例为 0.002 m，菜单约 0.856 × 0.84 m、产品页约 0.93 × 1.10 m，面板中心约 (-0.55, 1.45, 1.8)，初始阅读距离约 1.88 m。帐篷位于 (1.05, 0, 4.6)，朝向约 -35°。布局不通过修改 XR Camera 追踪位姿或缩放产品解决。

## 代码、资源与数据输出

| 内容 | 职责 |
| --- | --- |
| [CampReadyApp](Scripts/CampReadyApp.cs) | 页面／路线／产品／配色状态，Continue 事件及 LastSelection |
| [CampReadyView](Scripts/CampReadyView.cs) | TMP World Space 页面、原视觉工厂及 UI 操作接线 |
| [CampReadyButtonFrame](Scripts/CampReadyButtonFrame.cs) | 按钮边框与悬停反馈 |
| [CampReadyProduct](Scripts/CampReadyProduct.cs)、[CampReadyModel](Scripts/CampReadyModel.cs) | 复用 Part B 产品数据结构及必要模型引用 |
| [I01TentAppearance](Scripts/I01TentAppearance.cs) | 外帐／包边 MaterialPropertyBlock 配色 |
| [CloudUpPro.asset](Data/CloudUpPro/CloudUpPro.asset)、[ComingSoon.asset](Data/ComingSoon.asset) | 当前产品及禁用占位产品 |
| [OriginalTentRecipe.json](Data/OriginalTentRecipe.json)、Models、Materials | 原部件层级／网格 fileID 映射、原资源库及 URP 适配材质 |

最小接口：`CampReadyApp.ProductSelected`（`Action<CampReadyApp.Selection>`）；`LastSelection` 保存当前组件实例最后一次 Continue 的输出，不是跨场景持久化存储。

| Selection 字段 | 当前取值／语义 |
| --- | --- |
| productId | `cloud-up-pro` |
| colorId | `sand-khaki` / `ivory-brick` / `olive` / `slate-blue` |
| route | 字符串 `Camping` / `Assembly`（枚举 ToString），不是场景名 |

Integration 后续可订阅／退订 ProductSelected，决定导航、数据生命周期和 I02 适配。仅切换配色不输出事件，Continue 才触发；现有数据中的其他 ready 标志及 lesson 字段不代表相关跨模块功能已经接入。不得未经约定把 I01 展示帐篷替换 I02 参考帐篷。

## 已有验证与后续验收

- Unity 2022.3.60f1 编译通过；五模块、Common/T00/I02 接线兼容检查通过。
- I01 定向模拟通过：唯一 Rig / Camera / EventSystem / AudioListener、双手 Trigger、两路线、四配色、Coming Soon、单次产品事件与返回。
- 材质恢复日志确认 39 部件、5 组外帐、4 组包边和 Scale=1；四配色实际 Unity 运行截图已通过阶段性视觉验收。
- 原证据位于开发笔记本 `C:/dev/Codex/Logs/I01Migration/Compile-and-Verify.log`、`C:/dev/Codex/Logs/I01Materials/Restore.log`、`Verify.log` 和 `Screenshots/Color-*.png`。日志／截图未作为工程缓存提交；详细历史见根 I01_MIGRATION_RESULT.md 与 I01_MATERIAL_RESTORE.md。
- 需要复现时，已有 `CampReady XR > Test Phase1 UI`（Phase1Regression.Start）和 I01MigrationCheck.Start；自动验证会进入 Play Mode、输出截图并退出 Unity，应在专用 batchmode 进程执行，不在当前交互编辑器随意调用。文档更新不触发重新测试，也不调用场景／材质生成工具。
- 待实机确认：双目显示、文字可读性、手柄射线舒适度、四配色／网布表现与性能。Common/I02 首轮无明显问题反馈不能代替新 I01 的验收。
- 待团队整合：两路线跨场景导航、返回／重试、选择数据生命周期及 I02 接口；I03/I04/I05 等待对应成员成果比较，不在本模块重构。
