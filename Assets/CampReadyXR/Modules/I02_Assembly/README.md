# Interaction 2 — 四步帐篷组装

场景为 `Assets/CampReadyXR/Modules/I02_Assembly/Scenes/I02_Assembly.unity`。使用 Unity 2022.3.60f1、XRI 2.5.4 和项目现有 OpenXR、Input System、Common XR Origin 及 XR Device Simulator。模块入口为场景中的 `Assembly Flow`，第二步复用 `AssemblyModule.prefab` 和原套管 Socket，实尺寸配置保存在 I02 的 Prefab 实例上。

| 步骤 | 当前内容 |
| --- | --- |
| 1 · Secure the Tent Base | 将地钉移到蓝色角环上方并松开。成功后显示四根地钉的露出部分。 |
| 2 · Assemble the Tent Poles | 两根短杆位于帐篷旁地垫。可用手柄直接抓取或用射线指向后按 Grip，拿起两根短杆后对齐公头和蓝色母头再松开。成功后帐篷旁地面显示两根完整支撑杆。 |
| 3 · Raise the Tent | 抓住预弯长杆的活动端，对准右前角蓝色固定孔后松开。另一端固定在对角固定孔内。成功后切换为撑起的内帐和两根交叉支撑杆。 |
| 4 · Attach the Rainfly | 抓住外帐卡扣，对准蓝色角扣后松开。成功后显示完整外帐、四个固定卡扣和绿色 Tent Assembly Complete。 |

前三步成功后显示绿色反馈，约 1.2 秒后推进。第四步完成提示持续显示，直到重置。按 Backspace 或用手柄射线点击 RESET，可从任意状态返回第一步并清除已完成模型。

## XR Device Simulator

打开 I02 场景，进入 Play Mode 并聚焦 Game 视图。按 T 或 Y 选择模拟手柄，使用鼠标或模拟器面板列出的移动键控制手柄，按住 G 抓取，松开 G 释放。用鼠标左键模拟 Trigger 点击 RESET。必要时移动模拟头显靠近帐篷角或地垫。

内帐底面为 2.10 × 1.40 m。短杆管身长 0.40 m、外径 9.5 mm，公头直径 7.5 mm、露出 40 mm，母头内径 7.8 mm。地钉长 180 mm、直径 5 mm，弯钩宽约 20 mm，安装后露出约 20 mm。抓取检测区域可大于可见模型，地面高度按实际物理碰撞体边界计算。只有地钉被安装目标吸附后才允许受控入地。撑起后的内帐高约 1.10 m。两根完整支撑杆按预弯模型的八段弧线定长，每根约 3.43 m。

用 Unity 菜单 CampReady XR > Test I02 in XR Device Simulator 运行完整四步、卡扣在目标外释放、最终完成反馈和 Reset 的自动回归。

### 模拟器快捷键

- 方向键按当前头显朝向平移整个模拟 XR Rig。Page Up / Page Down 让头显和双手一起升降。
- F8 保留当前位置与头显朝向，恢复头显俯仰、横滚以及双手相对于头显的起始位置和朝向。
- 原有 T / Y 选手柄及独立设备控制仍可用。Backspace 或面板 RESET 用于重置帐篷流程。

- F9（Unstuck）优先在原地调整头显高度和朝向。站在帐篷内、地垫上或超出可用地面时，会移到当前步骤允许的最近安全点。视角朝向操作目标，抓住的松散零件会回到起始摆放位置，已安装零件及进度保留。
- 四步检测均按实际连接端计算三维距离。有效半径依次为 7.5、5.8、9.5 和 7.5 cm。位置和角度合格时，蓝色引导变绿，松开 Grip 后吸附。F8、F9 和流程重置彼此独立。

## 模块资产与依赖

| 用途 | 路径 |
| --- | --- |
| I02 场景 | `Assets/CampReadyXR/Modules/I02_Assembly/Scenes/I02_Assembly.unity` |
| 短杆插接 Prefab | `Assets/CampReadyXR/Modules/I02_Assembly/Prefabs/AssemblyModule.prefab` |
| 四步状态与 Reset | `Assets/CampReadyXR/Modules/I02_Assembly/Scripts/AssemblyManager.cs` |
| 吸附区域与提示 | `Assets/CampReadyXR/Modules/I02_Assembly/Scripts/AssemblySocketTarget.cs`、`SleeveSocketInteractor.cs` |
| 单端固定与可弯杆 | `Assets/CampReadyXR/Modules/I02_Assembly/Scripts/AnchoredAssemblyPole.cs` |
| I02 归位、地钉例外与模拟器 | `Assets/CampReadyXR/Modules/I02_Assembly/Scripts/AssemblyGroundGrab.cs`、`AssemblySimulatorComfort.cs` |
| 公共依赖 | [Common XR](../../Common/README.md)，包括 `CommonXROrigin`、XRI 输入和 `GroundedGrabTransformer` |

`Assembly Flow` 管理整套场景状态。单独拖入 `AssemblyModule.prefab` 可复用第二步套管插接，完整流程以 I02 场景为入口。Unity Hub 导入及 Android 模块需求见[根 README](../../../../README.md)。本地验证直接使用 Play Mode 或自动回归菜单。后续真机部署时，将目标场景加入 Android Build Settings，并由团队统一生成和部署 APK。

## 模块对接

| 相邻模块 | 已实现 | 后续接入 |
| --- | --- | --- |
| I01 产品选择 | I02 当前使用固定的参考帐篷，独立运行。 | 约定产品 ID、颜色及尺寸数据后，再由共享导航或配置传给 I02。当前没有跨场景产品输入接口。 |
| I03 物品操作 | I02 在当前场景内切换到搭建完成的内外帐，并显示 `Tent Assembly Complete`。 | 与物品操作模块的接口待团队约定；当前没有跨场景完成事件或持久化输出。进入帐篷所需移动继续由 Common XR 提供，不作为独立模块。 |

## 当前限制

每步只进行一次代表性安装，重复安装以模型状态呈现。长杆用采样曲线显示单端弯曲；内外帐使用静态网格状态。三维容差、F8/F9、完整流程和公共地面防穿模已通过人工 XR Device Simulator 验收。Quest 3 实际手感、室内移动、跨模块导航及最终资源替换留待集成验收。
