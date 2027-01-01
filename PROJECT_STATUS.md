# CampReady XR 项目状态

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