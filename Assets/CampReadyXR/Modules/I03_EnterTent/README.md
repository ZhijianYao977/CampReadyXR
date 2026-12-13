# I03 进入帐篷

## 范围

负责进入帐篷时的移动引导、可站立区域和落点。新增场景、Prefab、脚本和素材放在本目录。

当前状态：目录已建立，交互功能待开发。

## 公共依赖与接入

复用 Common XR 的连续移动、快速转向和 `TeleportationProvider`。在模块内为可用落点配置 `TeleportationArea`。来自 I02 的完成事件和跨场景入口待团队约定。

参见 [Common XR](../../Common/README.md) 和 [项目总览](../../../../README.md)。

## 开发与验收

从最新 `origin/main` 创建 `feature/i03-enter-tent` 或更具体的任务分支。完成后通过 PR 提交，Unity 资源和对应的 `.meta` 一起提交。模块内记录场景入口、操作方法和验证结果；共享配置改动由整合负责人审查。
