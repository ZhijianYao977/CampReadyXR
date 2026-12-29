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
