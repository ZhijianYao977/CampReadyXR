# I01 产品选择

## 范围

负责帐篷产品选择与参数展示。新增场景、UI、Prefab、脚本和素材放在本目录。

当前状态：目录已建立，交互功能待开发。

## 公共依赖与接入

复用 Common XR 的控制器射线和 World Space UI。向 I02、I04、I05 传递产品 ID、颜色或尺寸前，先和整合负责人及接收模块约定数据格式。

参见 [Common XR](../../Common/README.md) 和 [项目总览](../../../../README.md)。

## 开发与验收

从最新 `origin/main` 创建 `feature/i01-product-selection` 或更具体的任务分支。完成后通过 PR 提交，Unity 资源和对应的 `.meta` 一起提交。模块内记录场景入口、操作方法和验证结果；共享配置改动由整合负责人审查。
