# CampReady XR 项目集成

本目录由整合负责人维护。最终主菜单、跨场景导航和模块间数据适配在这里实现。目前包含目录迁移后的场景接线检查。

## 共享边界

各 Interaction 将自己新增的场景、脚本、Prefab、模型和材质放在对应的 `Modules/I0x_...` 目录，按实际需要增加子目录。复用 `Common` 的 Rig、输入和地面。模块间的导航、共享配置变更和最终构建场景列表由整合负责人在 PR 中审查。官方 Samples 与 Unity 的 `Assets/XR`、`Assets/XRI` 设置仍按现有规则维护。

运行 **CampReady XR > Verify Module Scene Wiring** 可核对五个统一编号的模块目录及 README、公共依赖、T00/I02 场景引用和模拟器测试菜单。交互验收使用各模块 README 里的入口。

## GitHub 审查配置

1. 在 [.github/CODEOWNERS.example](../../../.github/CODEOWNERS.example) 中填写有仓库写权限的真实 GitHub 用户或团队，取消对应规则的注释，再以 PR 提交为 `.github/CODEOWNERS`。
2. 管理员在 GitHub 仓库的 **Settings → Rules → Rulesets** 新建针对 `main` 的分支规则集，启用 **Require a pull request before merging**，至少要求一次批准。确认 CODEOWNERS 已合入 `main` 后，再启用 **Require review from Code Owners**。保持禁止强制推送；如需行政例外由仓库管理员决定。
3. 在团队功能分支运行 `pwsh -File Tools/Test-ModuleScope.ps1 -Module I03`（也可用 `powershell -File`）。脚本列出与 `origin/main` 相比分支上和工作区里超出 I03 目录的路径，并返回退出码 1。共享和集成 PR 可以包含这些文件，在 PR 中解释原因并由整合负责人审查。

参考 [GitHub CODEOWNERS 文档](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/about-code-owners) 和 [分支规则集文档](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/creating-rulesets-for-a-repository)。
