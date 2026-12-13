# Common XR V1.0

团队共享基线使用 Unity 2022.3.60f1、XRI 2.5.4 和现有 OpenXR / Input System 锁定版本。保留资源的 `.meta`，避免场景与输入动作引用断开。

| 用途 | 项目路径 |
| --- | --- |
| 公共玩家 Rig | `Assets/CampReadyXR/Common/Prefabs/CommonXROrigin.prefab` |
| Interaction Manager、Input Action Manager、EventSystem | `Assets/CampReadyXR/Common/Prefabs/XR Interaction Setup.prefab` |
| 公共输入动作 | `Assets/CampReadyXR/Common/Input/XRI Default Input Actions.inputactions` |
| XRI 层和 OpenXR 项目配置 | `Assets/XRI/Settings/`、`Assets/XR/Settings/` |
| T00 验证场景 | `Assets/CampReadyXR/Common/Scenes/T00_XR_Base_Test.unity` |
| 可选编辑器模拟器 | `Assets/Samples/XR Interaction Toolkit/2.5.4/XR Device Simulator/` |

将公共 Rig 与 XR Interaction Setup 一起放入模块场景。若 Setup 带示例 Rig，在场景实例中禁用该示例 Rig，保留其 Manager 与 EventSystem。每个模块场景只启用一个 XR Origin、一个 Main Camera 和一个 Audio Listener。交互 UI 使用 World Space Canvas 和 `TrackedDeviceGraphicRaycaster`，由 EventSystem 上的 `XRUIInputModule` 接收控制器射线。

- **米制和追踪**：1 Unity Unit = 1 m。保持 Rig 世界 Scale 为 `(1,1,1)`，地面以 Y=0 为基准，XR Origin 请求 Floor 追踪。I05 通过 `XROrigin.Camera.transform` 与公共 Rig 下 `Left Controller`、`Right Controller` 的 `Transform.position` / `rotation` 读取 Unity 世界位姿。建议使用 Inspector 中的序列化引用，先确认控制器处于追踪状态。物理房间边界的读取不属于这组世界位姿。
- **统一手柄按键**：左右 Grip 直接或射线抓取，松开释放；射线 Trigger 点击 UI。左摇杆连续移动，右摇杆左右快速转向（45°），向前瞄准传送区、回中确认。I03 在帐篷内可站立位置放置带 Collider 的 `TeleportationArea`，选择 `Teleport` 交互层，复用 Rig 上已有的 `TeleportationProvider`。`Teleport` 是 XRI 交互层，碰撞体的 GameObject Layer 可保留在 Default。
- **人工验证**：打开 T00 进入 Play Mode，聚焦 Game 视图。T / Y 选模拟左 / 右手，G 模拟 Grip，鼠标左键模拟 Trigger；鼠标移动和姿态操作见模拟器面板。手柄模式下 WASD 模拟选中手的摇杆。对准立方体和按钮，分别用左右手验证，再用左手 W、右手 A/D 和右手 W 松开测试移动、转向和传送。也可在编辑模式运行 `CampReady XR > Test T00 Common XR in XR Device Simulator`。
- **维护**：模块目标、碰撞体、自有逻辑放在模块场景或 Prefab；公共 Rig 和共享动作改动由组员协调，再用 T00 回归。两种测试入口均使用同一公共 Prefab。模拟器根物体标记为 `EditorOnly`；Assembly 的 F8/F9 属于 I02 专用编辑器辅助。

T00 已通过左右手直接抓取、射线抓取、释放、UI 点击、左摇杆移动、右摇杆 45° 转向及传送验证。Quest 3 的实际输入、Floor 校准和 I03 帐篷内部落点留待真机验收。

### 公共地面与抓取防穿地

1. 将 `Assets/CampReadyXR/Common/Prefabs/CommonGround.prefab` 拖进模块场景。根节点是地面基准，默认表面位于 Y=0。调整子物体 `Ground Surface` 的 X/Z 尺寸和 Renderer 材质即可复用。调整厚度时同时调整子物体 Y，使地面上表面留在目标高度。保留启用、非 Trigger 的 BoxCollider。
2. 公共 Rig 上现有的 CharacterController 和 XRI 连续移动共同处理虚拟玩家与地面的物理碰撞。保持地面 Layer 和玩家物理 Layer 可互相碰撞。此配置不改写头显与手柄的真实追踪位姿。
3. 对需要防穿地的抓取物添加 `Assets/CampReadyXR/Common/Scripts/GroundedGrabTransformer.cs`。对象需有 XR Grab Interactable、Rigidbody 和代表物体真实边界的 BoxCollider。将该 BoxCollider 赋给 `Physical Bounds`，指定水平地面的实体 Collider，并将组件加入 XR Grab Interactable 的 `Starting Single Grab Transformers`。使用 `Kinematic` 持握模式可以获得与 T00 一致的效果。物理层应允许实体碰撞；可选 `Grab Targets` 仅填放大后的抓取代理，实体 Collider 不填入此组。组件以指定地面的上表面作为统一高度基准。
4. 实物放下后继续受 Rigidbody 和地面约束。I02 专用的零件归位、杆件约束和地钉吸附后的入地例外由 Assembly 自己维护。

专项验证入口为 T00 场景和菜单 `CampReady XR > Test T00 Common Ground in XR Device Simulator`。人工可进入 Play Mode，用左手 W 在地面上移动，再选右手、按 G 抓住立方体，向地面按压和旋转，然后松开查看落地。

## 与各 Interaction 对接

- I01 产品选择可复用射线和 World Space UI。
- I02 使用公共 Rig、XRI 输入与实体地面约束，模块内维护自己的吸附、归位和 F8/F9。
- I03 使用连续移动、快速转向和传送，在内帐中配置自己的落点与可通行地面。
- I04 环境切换可复用公共 UI，场景环境状态由该模块管理。
- I05 通过头显和双手世界位姿与模块自己的虚拟边界比较。真实 Quest 房间边界需单独验证。

公共配置和地面功能已通过 XR Device Simulator 人工验收。Quest 3 的追踪、手柄交互及实际房间边界仍待真机验证。

公共输入和 Interaction Setup 已纳入 Common。XRI Samples 中其余模型、预设及 XR Device Simulator 仍由公共基线维护。请直接使用本仓库资源，避免重复导入 Starter Assets 而生成同名 Input Actions 或 Setup Prefab。
