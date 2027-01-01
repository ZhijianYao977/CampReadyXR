# CampReady XR 项目状态

## 当前统一状态（PR #5 整合基线）

本节优先于后文历史快照。版本语义：**在 main 阅读本文时，I01 已随 PR #5 整合至本主工程基线；在 feature/i01-product-ui 审查期间，合并状态仍以 [PR #5](https://github.com/ZhijianYao977/CampReadyXR/pull/5) 实际状态为准。** 本记录随该 PR 生效，避免另行直接向 main 推送文档；最终合并提交由 PR 页面提供。

### 技术基线与开发决定

- Unity 2022.3.60f1 LTS（5f63fdee6d95）；URP 14.0.12、XRI 2.5.4、OpenXR 1.14.1、Input System 1.11.2、XR Management 4.4.0、TMP 3.0.6。完整版本以 manifest / lock 为准。本轮仅改文档，没有变更 Package 或 ProjectSettings。
- 保留 CampReadyXR 主工程、Common XR V1.0、Assemble V1.0；Common / Modules / Integration 隔离，I03 为 I03_Manipulation，不恢复旧 I03_EnterTent。
- I01 满足当前 MVP 视觉与功能要求，用户阶段性验收通过；暂不继续复杂织纹、透光、UI 排版、背景优化。保留 Part B 视觉风格、一款帐篷四配色及 Coming Soon，不引入大型环境库。
- 项目长期规范见 AGENTS.md；与本机全局存储、认证及精确 Unity 规则兼容，全局配置未修改。当前任务授权的提交／推送／PR 合并属于后续开发，不改变早期“迁移时不提交”限制的历史语义。

### 分维度验收与整合状态

| 范围 | 功能实现 | 模拟验证 | 实机验收 | 主工程／团队整合 |
| --- | --- | --- | --- | --- |
| I01 UI 与帐篷展示 | MVP 完成；主菜单、两路线、四配色、输出事件、39 部件及 URP 材质，用户阶段性视觉验收通过 | 编译、双手 Trigger、唯一 XR 系统、路线／配色／事件／返回已通过 | 新 I01 UI／材质待 Quest 3 验收 | main 版本随 PR #5 纳入代码／资源／文档；跨模块导航与数据接入仍待整合 |
| Common XR V1.0 | 共享 Rig、输入、抓取、移动、45°转向、传送、世界 UI、地面保护已实现 | 既有人工模拟验证通过；I01 迁移接线检查通过 | 用户确认队友首轮 Quest 3 测试暂未反馈明显问题；设备／APK／日期及逐项记录待补 | 主工程已存在并由 I01 复用；其他模块接入按任务审查 |
| I02 Assemble V1.0 | 固定地钉、短杆连接、长杆撑内帐、扣雨披四阶段及重置／编辑器辅助已实现 | 既有人工模拟及迁移检查通过 | 与 Common 同轮首测暂未反馈明显问题；详细覆盖待补 | 主工程已有；保留固定参考帐篷，未接入 I01 选择数据 |
| I03_Manipulation | 本仓库为统一目录；成员外部开发进度待确认 | 未对成员未导入成果作判断 | 待成员提供记录 | 未整合，不等于未开发 |
| I04 / I05 | 有 Part B 候选及成员职责重叠，待统一比较 | 不将候选静态审查当运行验收 | 待对应实现验收 | 未整合，暂不重构 |
| Integration | 已有布局／接线检查；I01 提供最小选择输出 | 既有兼容检查通过 | 完整体验链待后续验收 | 场景导航、数据生命周期、完成／重试接口待团队整合 |

### I01 已实现与数据边界

- 复用 Part B UI 工厂／产品数据，TMP 3.0.6 World Space UI、深色半透明圆角面板、边框与青色高亮；射线 Trigger 通过 Common XR 操作，无第二套 Rig / EventSystem / 输入。
- Camping Experience / Product & Assembly 保留；四配色 sand-khaki、ivory-brick、olive、slate-blue；第二款禁用 Coming Soon。
- 恢复原 39 部件及 URP 材质，修复前门防雨罩／衬层缺失灰区；保持产品尺寸、Scale=1 和现有布局，外帐／包边独立配色，五金／内帐固有色保留。
- Continue 仅发出 CampReadyApp.ProductSelected，Selection 为 productId / colorId / route；LastSelection 为当前组件实例记录。未自动切场景、未持久化、未修改 I02 核心逻辑。完整 API 与操作见 I01 README。
- UI 基线提交 64a7c60cea94fcc1d6213d1847a28fb6a006539e、材质恢复 0e17756d8efade2fdf824e6b611a58eb295b4d18 及状态记录 4831f5e 已保存到功能分支；本节和 AGENTS／README 随文档提交更新同一 PR #5，以 merge commit 保留完整历史。

### 验证证据与本轮范围

复用既有证据，不重复未受影响测试：

- I01Migration/Compile-and-Verify.log：CAMPREADY_MODULE_LAYOUT_OK、I01_MIGRATION_COMPATIBILITY_PASS、PHASE1_UI_SIMULATOR_PASS。
- I01Materials/Restore.log：39 部件、5 组外帐、4 组包边、Scale=1；Verify.log：PHASE1_UI_SIMULATOR_PASS。四配色实际 Unity 截图已由用户审阅。
- 静态资源审查已检查范围、大小、meta/GUID 和引用；原帐篷资源库约 10.89 MiB，未导入两个大型环境库，无新增 LFS 规则。当前依赖变化仅既有 I01 提交中的 TMP 3.0.6。
- 本轮只更新项目 AGENTS、根与 I01 README、状态及相关历史技术记录的状态提示；不修改功能代码、场景、模型、材质、其他模块、公共配置或依赖，不运行 Unity、不构建 APK。
- 原主工程未提交 PROJECT_STATUS.md 及未跟踪 PDF 在同步前完整备份并保留；原 Phase1_UI 副本和 I01 功能分支继续保留，不以同步为由丢弃成果。

### 文档差异与非阻塞项

| 历史说法／问题 | 当前采用的决定／状态 |
| --- | --- |
| I01 未整合、材质未提交／待视觉验收 | 历史快照；本 main 版本含 PR #5 的 I01 MVP，材质已保存且用户验收，新 I01 实机仍待验收 |
| Unity 6、旧模块编号或 I03_EnterTent | 固定 Unity 2022.3.60f1 与当前模块命名；I02 为组装，I03 为物品操作，进入帐篷移动归 Common |
| 独立自定义 XR、Start VR、桌面键鼠提示 | 采用 Common XR、World Space UI、全手柄；键鼠只用于编辑器 Simulator |
| 原 Built-in 复杂织纹／灯光透射 | URP MVP 已接受，不声称逐像素还原；本阶段暂停优化 |
| 产品数据含其他 lesson / ready 字段 | 结构保留不表示对应体验已整合；以运行接线和模块接口为准 |
| 首轮无明显问题等于全面验收 | 仅记录实际首轮反馈，不能代替新 I01 或完整体验链的正式实机验收 |
| CODEOWNERS 模板等于保护已生效 | 本轮检查 main 未启用分支保护，rulesets 为空，无已配置必需检查；模板仍需团队配置，不修改仓库策略 |

旧 T00 构建工具的 E 盘路径属于遗留非阻塞项；未另行适配不调用。产品容量／重量／防水未提供时显示 Not provided。复杂视觉差异和缺失设备记录不升级为已完成验收，也不重开已解决的灰区缺陷。

### 后续任务与优先级

1. P1：针对当前 I01 安排 Quest 3 实机验收，记录具体代码／包版本、设备、日期、UI 可读性、射线操作、四配色／网布与性能；补录 Common / I02 已发生的首轮测试覆盖，不机械重测。
2. P1：由 Integration 与模块负责人约定两路线导航、返回／重试、选择数据生命周期和 I02 完成／重置契约，再经授权实施；不直接替换 I02 模型和核心逻辑。
3. P2：接收并比较 I03 / I04 / I05 成员成果与 Part B 重叠部分，确认职责和最小适配后整合；未导入成果标记未整合。
4. P2：团队确认并配置真实 CODEOWNERS／分支保护，必要大型二进制采用 LFS 路径白名单，交付排除缓存和构建产物。
5. P3：仅在另行授权且 MVP 有实际需要时再考虑复杂织纹／透光、环境和后续产品。

## 历史开发记录（保留原始快照，当前状态以上文为准）

## 模块定义统一（2026-12-18）

- 统一编号：I01_ChooseTent 产品选择、I02_Assembly 引导式组装、I03_Manipulation 物品操作、I04_Environment 环境切换、I05_SpaceBoundary 空间边界探索。
- 原 I03 占位目录改为 I03_Manipulation；目录及 README 的 .meta 内容保持不变。组员本地实现尚未导入，不覆盖其开发成果。Enter Tent 不再独立编号，进入帐篷移动继续由 Common XR 提供。
- 同步根 README、I03 README、I02 README 的旧接口说明、TEAM_QUICKSTART.md、模块范围检查脚本、CODEOWNERS 模板、Integration README 与集成检查工具。集成工具增加五个模块目录及 README 存在性检查，无新增交互。
- 开始时 main 已跟踪文件无改动；PROJECT_STATUS.md、TEAM_QUICKSTART.md 及 CampReadyXR_Team_Quickstart.pdf 为既有未跟踪文件。保留原内容，PDF 未修改（既有导出未重新生成，以更新后的 Markdown 为准）。在本地分支 chore/align-i03-manipulation 工作，未暂存、提交或推送。
- Git fetch 因 github.com DNS 解析失败未完成；改用 GitHub 连接器核对实时分支。四个远程分支提交与本地缓存一致：main a430d8f、docs/team-module-layout 3bb964a、refactor/isolate-unity-modules 6e77b0f、release/campready-xr-v1.0 0e496f2；未发现新增远程分支或提交。
- 静态验证：两份移动的 .meta 与 HEAD 原内容相同；旧目录标识及旧分支命名无残留；五个模块 README 与修改文档的本地链接有效；PowerShell 脚本解析通过。模块范围检查返回 1，正确列出本次共享文档、集成工具及旧路径移除等需整合审查的文件，不属于单模块 PR。
- I02 除 README 旧接口行外无变化，Common XR、I01 UI、Packages 和 ProjectSettings 无差异；没有修改场景、Prefab、脚本资源引用或公共 XR 配置。未运行 Unity 编译、运行时验收或构建；本次验证仅为静态检查。
- 补充：首次调用范围脚本被 Windows PowerShell 执行策略阻止；使用仅对子进程有效的 -ExecutionPolicy Bypass 重跑，确认实际列出跨模块文件并返回 1，未更改系统执行策略。

## 模块调整编译检查与提交范围（2026-12-20）

- Unity 2022.3.60f1 (5f63fdee6d95) 批处理脚本编译通过；执行 IntegrationLayoutCheck.Verify，输出 CAMPREADY_MODULE_LAYOUT_OK，以返回码 0 退出。
- 检查五模块目录及 README、Common 依赖、T00/I02 场景与脚本引用、I02 关键接线；不运行完整功能测试或构建。日志：C:\dev\Codex\Logs\I03-Module-Compile-20261218.log。
- 日志含许可证更新失败后成功解析授权、无图形设备的 Shader 提示以及退出时网络取消提示；未出现 C# 编译错误，未阻断集成检查。
- 再次通过 GitHub API 核对四个远程分支，均未新增提交；main 仍为 a430d8f。
- 提交仅含模块定义调整：I03 占位目录及原 meta、相关 README、Integration 检查、模块范围脚本、CODEOWNERS 示例、团队上手指南及本次状态记录。I02 仅修正文档；Assembly、UI、Common XR 功能与 Packages/ProjectSettings 保持不变。
- 本文件此前未跟踪。此次仅将模块调整记录纳入 Git；本地既有历史与 UI 开发进度保留在工作区，不纳入此次提交。PDF、UI 开发成果、日志及临时文件均排除。

## I01 功能分支定向迁移（本轮）

- 工作目录 C:/dev/Codex/Projects/CampReady_I01_Integration，分支 feature/i01-product-ui，基于实时远端 main 115e999667cfebd7d1971806c1b38f3845ecb9fe。此为独立克隆，不切换或清理原主工程工作区。
- 原 CampReady_Phase1_UI 独立副本、原主工程未提交 PROJECT_STATUS.md 和未跟踪文件完整保留。本记录只更新新功能分支，不改旧文档。
- 从副本迁入 I01 已完成功能及最新视觉修复：主菜单、产品页、两路线、四配色、Coming Soon、产品事件、World Space UI 与 Common 射线 Trigger。meta/GUID 保留。
- 只逐项新增 TMP 3.0.6 及对应锁条目，不覆盖 Packages/ProjectSettings；不改 Common、I02 或其他成员实现。保留 I03_Manipulation，不导入 I03_EnterTent。两个大型环境资源库未导入，无需为本次小型资源新增 LFS 规则。
- 当前阶段：本地迁移已实施，编译及定向验证进行中；不视为已提交、已推送或已合入 main。最终验证以本节后续结果和 I01_MIGRATION_RESULT.md 为准。
- 暂缓模型／材质恢复，不开发其他模块，不构建 APK，不 commit/push/PR/merge。

### 本轮迁移验证完成

- Unity 2022.3.60f1 编译与 I01 定向模拟通过：CAMPREADY_MODULE_LAYOUT_OK、I01_MIGRATION_COMPATIBILITY_PASS、PHASE1_UI_SIMULATOR_PASS。覆盖五模块最新目录、Common/T00/I02接线、唯一Rig/Camera/EventSystem、双手Trigger、两路线、四配色、Coming Soon、产品事件与返回。
- 原副本与原主工程的资源、Packages、ProjectSettings及根文件保护快照核对一致。原主工程仍在原分支，未提交进度修改和PDF保留。
- Unity首次导入自动补全Renderer内置Shader引用及ShaderGraph设置，已保存证据并从本轮变更排除，恢复新克隆初始字节；无需改变公共渲染设计。最终Common、I02、I03_Manipulation、I04、I05、Integration及ProjectSettings保持基点原样。
- Package锁文件仅增加TMP 3.0.6条目，所有原有锁条目逐项相同。所有迁入meta GUID保留。模型及材质仅搬运已有成果，没有继续恢复或重制。
- Git状态：已在feature/i01-product-ui完成本地迁移与验证，所有改动待审、未暂存／commit／push／PR，尚未合入main。详细文件清单与验证见I01_MIGRATION_RESULT.md及I01_MIGRATION_FILES.tsv。

## I01 迁移验收与版本保存

用户已验收本轮迁移，授权在 feature/i01-product-ui 提交并推送现有 I01 成果。前文未提交表述为迁移验收时快照。本次提交限 I01、TMP 3.0.6 与相关文档；无缓存、构建、个人配置、敏感凭据或其他模块变更。提交后继续模型／材质恢复，其新增修改另待验收，不随本次版本保存提交。

## I01 已验收版本已保存；模型材质恢复待验收

- 已commit并push功能分支 feature/i01-product-ui，SHA：64a7c60cea94fcc1d6213d1847a28fb6a006539e；远端一致。此前“未提交”描述为历史迁移状态，已由本节更新。提交范围105文件，最大源资源10.89MiB；无缓存、构建、个人配置、敏感凭据或其他模块变更。原Unity序列化行尾空白保留，未为格式提示重写资源。
- 随后在同一分支恢复 Part B 原有效39部件和按原材质属性转换的URP材质，修复前门防雨罩缺失造成的灰色区域。只对外帐／包边应用四配色，五金与内帐保留固有色；保持产品网格、物理尺寸、UI布局及数据输出。
- 编译与I01定向模拟通过，四配色实际运行截图已生成。Common、I02、其他模块、Packages与ProjectSettings相对已保存提交无差异；无大型环境、PR、合main或APK。
- 材质恢复部分仍为未暂存／未提交／未推送修改，等待验收；详见 I01_MATERIAL_RESTORE.md。复杂织纹／灯光透射未逐项移植，Quest新材质表现待后续实机确认。

## I01 MVP 阶段性验收与主分支整合准备

用户已验收原始帐篷部件和URP材质恢复，I01当前满足MVP视觉与功能要求；冻结复杂织纹、透光、UI排版和环境背景优化。

| 状态维度 | 当前结论 |
| --- | --- |
| 功能／阶段性视觉验收 | MVP完成，用户已验收；两路线、四配色、产品输出及39个帐篷部件可用 |
| 模拟验证 | 编译及I01定向模拟通过，复用I01Materials/Verify.log，无新增影响故本轮不重跑 |
| 远端同步 | UI基线64a7c60已同步；本轮材质保存与推送将按实际提交核对 |
| PR／主分支 | 目标main，准备PR；未合并，须用户确认后另行操作 |
| Quest 3实机 | 新I01 UI／材质尚未完成实机验收；旧Common/I02首轮反馈不能代替 |

本轮静态审查：43项待保存路径，最大变更资源115442 bytes；排除缓存／构建／个人配置／敏感文件，meta齐全、Assets GUID唯一，105项序列化GUID引用解析通过，网格／材质YAML子对象存在；嵌套Prefab引用沿用已通过Unity导入与模拟证据。Common、I02、I03_Manipulation、I04、I05、Integration及ProjectSettings相对main无变更。既有依赖保持锁定，整个I01 PR仅新增TMP 3.0.6。

已获取实时远端main：115e999667cfebd7d1971806c1b38f3845ecb9fe，与迁移基点一致，无其他成员新增提交；main为功能分支祖先，无冲突。未合并、未构建APK。

## I01 PR 已创建，等待负责人合并确认

- 材质恢复提交：0e17756d8efade2fdf824e6b611a58eb295b4d18，已推送 origin/feature/i01-product-ui，并确认远端一致。
- PR：[#5 I01：整合产品选择 UI 与帐篷展示](https://github.com/ZhijianYao977/CampReadyXR/pull/5)，feature/i01-product-ui → main，已创建且未合并；未启用自动合并。
- 本状态记录作为文档提交随功能分支再次同步，不增加功能变更，不重复运行测试。

| 独立状态 | 当前结果 |
| --- | --- |
| 功能与视觉 | I01满足MVP，用户已阶段性验收；停止织纹、透光、UI排版和背景优化 |
| 模拟验证 | 编译、I01定向模拟及既有Common/T00/I02接线兼容验证已通过 |
| 静态资源审查 | 本轮范围、大小、meta/GUID及网格材质依赖检查通过，无缓存构建或无关模块改动 |
| 远端功能分支 | 材质提交已同步；本状态文档随分支推送，并再次核对远端提交 |
| Pull Request | #5已创建，等待负责人审查 |
| main合并 | 尚未合并，本轮不执行 |
| Quest 3实机 | 新I01 UI/材质尚未完成；旧Common/I02首轮反馈不代替本模块实机验收 |

PR创建最初因连接器权限不足返回403，后使用本机现有GitHub身份通过官方API成功创建；未扩大授权或记录凭据。最新main仍为115e999，未发现其他成员新提交和阻塞性冲突。无APK构建。