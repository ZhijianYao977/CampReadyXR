# CampReady XR｜组员上手步骤

项目使用 **Unity 2022.3.60f1**。团队共用一个 Unity 工程，从 GitHub 最新的 `main` 开始，**无需安装 Git LFS**。

## 1. 下载或同步代码（三选一）

**A. 首次下载**：在想存放项目的目录打开终端，执行：

```bash
git clone -b main https://github.com/ZhijianYao977/CampReadyXR.git
cd CampReadyXR
```

**B. 已下载，准备开始新任务**：在仓库目录执行：

```bash
git switch main
git pull --ff-only origin main
```

**C. 已经有功能分支**：先提交或暂存本地改动，再在自己的功能分支执行：

```bash
git fetch origin
git merge origin/main
```

已有分支同步成功后，直接跳到第 3 步。遇到资源路径或 `.meta` 冲突时，先联系整合负责人。

## 2. 创建功能分支

首次下载或刚更新完 `main` 的同学，用下面的命令创建分支。以 I03 为例，把分支名换成自己的：

```bash
git switch -c feature/i03-manipulation main
```

## 3. 打开 Unity，在自己的目录开发

1. 在 Unity Hub 安装或选用 **2022.3.60f1**，选择 **Add project from disk**，打开仓库根目录 `CampReadyXR`。首次打开等待依赖恢复。
2. 在 `Assets/CampReadyXR/Modules/` 下找到自己的目录。场景、脚本、Prefab、模型、材质和模块 README 都放在对应目录。

   | 模块 | 目录 |
   | --- | --- |
   | I01 产品选择 | `I01_ChooseTent` |
   | I02 帐篷组装 | `I02_Assembly` |
   | I03 物品操作 | `I03_Manipulation` |
   | I04 环境切换 | `I04_Environment` |
   | I05 空间边界探索 | `I05_SpaceBoundary` |

3. 完成后按模块 README 的入口测试。公共 XR 可打开 `Assets/CampReadyXR/Common/Scenes/T00_XR_Base_Test.unity` 检查。

## 4. 提交、推送并开 PR

以 I03 为例，其他模块请替换命令中的模块编号和目录名：

```powershell
git fetch origin
powershell -NoProfile -File Tools/Test-ModuleScope.ps1 -Module I03
git status --short
git add -- Assets/CampReadyXR/Modules/I03_Manipulation
git diff --cached --stat
git commit -m "I03: implement object manipulation"
git push -u origin HEAD
```

路径检查列出目录外文件时，先确认来源再提交。Unity 文件与对应的 `.meta` 一起提交。推送后，在 GitHub 上为自己的功能分支创建 **PR → `main`**，说明改动、测试入口和结果。

`Common/`、公共输入和 XR 设置、`Packages/`、`ProjectSettings/`、`Integration/` 的改动请在 PR 中说明原因和影响范围，由整合负责人审查。
