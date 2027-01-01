# CampReady XR 长期开发规范

## 技术基线

- 使用 Unity **2022.3.60f1 LTS（5f63fdee6d95）**；不得用 Unity 6 打开、重建或升级工程。
- 目标平台为 Android / Meta Quest 3，采用 URP、OpenXR 和全手柄输入。精确依赖以 `Packages/manifest.json` 与 `Packages/packages-lock.json` 为共同依据，两者须一致。
- 锁定主要依赖：URP 14.0.12、XRI 2.5.4、OpenXR 1.14.1、Input System 1.11.2、XR Management 4.4.0、TMP 3.0.6；保留锁文件中的传递依赖。未经用户授权不得升级、替换依赖或混用新版 XR/XRI API；必要依赖调整须逐项说明版本、原因及影响范围，不覆盖整个 Packages 或 ProjectSettings。

## 模块及公共资源

- 保持 `Assets/CampReadyXR/Common`、`Modules`、`Integration` 隔离。模块编号固定为 I01_ChooseTent、I02_Assembly、I03_Manipulation、I04_Environment、I05_SpaceBoundary；进入帐篷的公共移动不单独编号。
- 自有场景、脚本、Prefab、模型、材质和数据放在对应模块目录。不擅自修改、覆盖或重构其他成员模块。外部成员成果未导入本仓库时标记“未整合／外部开发进度待确认”，不得仅根据本地占位目录判断为未开发。
- 统一复用 Common XR 的 `CommonXROrigin`、`XR Interaction Setup`、Input Actions、交互管理、移动与 UI 输入。每个运行场景只启用一套 XR Origin、Main Camera、Audio Listener、EventSystem 和输入体系；不重复导入另一套 Rig、相机控制或手柄系统。
- World Space UI 使用 `TrackedDeviceGraphicRaycaster` 和 Common 的 `XRUIInputModule`；射线 Trigger 操作 UI，Grip 用于抓取，移动／转向／传送遵循 Common README。
- 1 Unity Unit = 1 m，Rig Scale 保持 (1,1,1)，地面以 Y=0 为基准，使用 Floor 追踪。布局优先调整场景站位、展示位置和 UI；不得直接写入 XR Camera 的追踪位姿或随意缩放产品模型。
- Common、Input Actions、共享 Prefab、交互层、渲染配置、Packages、ProjectSettings、根级 Git 配置及跨模块接口属于共享范围。若任务需要变更，实施前说明原因、影响和兼容性，由用户／整合负责人确认；不得夹带自动序列化或与任务无关的共享变化。
- 跨模块导航和数据生命周期由 Integration 协调。复用现有接口，不因 UI 演示或产品选择擅自替换 I02 固定参考帐篷和核心组装逻辑。

## Unity 资源与大型文件

- 移动或复制 Unity 资源时一并保留对应 `.meta` 与 GUID，检查目录 meta、重复 GUID、序列化引用及间接依赖。不要为了修复引用批量重新生成 meta。
- 不仅凭文件名、场景外观或直接引用判定资源已实现或未使用；考虑 Resources、StreamingAssets、动态加载、嵌套 Prefab、脚本和数据引用。不得未经确认删除疑似未使用资源。
- 提交前审查每个新增／修改资源的大小、依赖、授权与必要性，排除 Library、Temp、Obj、Logs、UserSettings、缓存、构建产物、个人配置、密钥和凭据。
- 小型源资源、文本序列化场景／Prefab／材质、脚本、数据、文档及 meta 使用普通 Git。必要的大型二进制采用经审查的 **Git LFS 路径白名单**，不对整个 Assets 或所有同类扩展名开启 LFS。
- 大型资源接收先审计，再决定是否导入及是否增加白名单；不把尚未需要的整套景观库带入主工程。不得把现有 `binary` 属性误认为 LFS 跟踪。
- 涉及 LFS 时在 PR 说明具体路径、体积及团队下载成本；提交指针和 meta，确认 `git lfs ls-files` 与上传完整性。新成员先安装 Git LFS、执行 `git lfs install`，克隆后按需 `git lfs pull`，确认资源不是未下载的指针。不擅自迁移历史或执行 LFS 历史重写。

## Git 协作与工作区保护

- 从最新 `origin/main` 建立功能分支，通过 PR 审查整合；未经用户明确授权不得合并 main。合并遵守现有保护、检查和审查要求，保留约定的提交历史，不强制覆盖或绕过规则。
- 开始前检查分支、同步状态、工作区和适用 AGENTS.md。保留用户未提交修改、未跟踪文件、原始交付与独立开发副本；切换／同步前先检查冲突并按需备份。
- 仅暂存明确审查过的路径。提交和推送须在用户授权范围内；不得夹带其他模块或个人文件。未经授权不得 reset --hard、clean、强推、重写历史、删除分支或执行其他破坏性 Git 操作。
- 遵守本机全局 AGENTS.md 的存储与认证规则；仓库规则不迁移 CODEX_HOME、认证、许可证或系统配置。不得从旧文档恢复其他电脑的盘符或用户路径。

## 文档、证据与验证

- 每次完成重要开发任务后更新根 `PROJECT_STATUS.md`，记录实现、验证证据与覆盖边界、远端同步、PR／main 整合、实机验收和后续任务，分别判断，不相互替代。
- 功能、依赖、接口、操作方式或场景入口改变时同步对应模块 README；整体架构、模块索引或全局运行方式改变时同步根 README。保留其他成员已有文档内容，不整体重写无关模块说明。
- 文档冲突时以最新明确开发决定、交接记录及实际实现为准，记录差异。历史记录保留为快照，最新状态须明确标注，避免旧“未提交／未整合”被当作当前结论。
- 按修改影响执行必要编译和定向回归；共享 XR／输入变动才扩大至 T00 及相关模块。纯文档修改检查范围、准确性和链接，不重复已通过且未受影响的功能测试。
- 明确区分“功能已实现”“模拟验证通过”“待／已实机验收”“待／已团队整合”。阶段性视觉验收、APK 构建成功和首轮无明显问题反馈均不等于全面设备验收。
- 未经授权不构建 APK，不运行包含旧绝对路径的构建工具，不执行与任务无关的全面回归。需要构建时遵守本机存储规则并在测试后恢复临时构建设置。

本文仅记录长期规范；动态进度和本轮任务写入 PROJECT_STATUS.md，不在此累计。
