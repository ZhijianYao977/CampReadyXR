# I01 Part B UI 第一阶段开发副本

入口：Scenes/I01_ProductUI.unity；Unity 2022.3.60f1，TMP 3.0.6。打开该场景后 Play，使用原有 Common XR Device Simulator。T/Y 选手，鼠标左键模拟 Trigger；这些仅为编辑器测试方法，正式 World Space UI 无键鼠说明或 Start VR。

保留 Part B 主菜单、产品页面工厂、配色与产品数据；唯一 Common Rig / Setup / EventSystem 提供 UI 输入。两个按钮保留 Camping Experience / Product & Assembly 路线，当前 Continue 仅输出数据并显示确认，不启动环境或替换 Assemble。

最小接口：CampReadyApp.ProductSelected 事件，参数 Selection 含 productId、colorId、route；LastSelection 可读取最后一次输出。Integration 可订阅事件；本阶段未将数据接入 Assemble。正式原工程和 Part B 原交付不变。

模型展示复用原帐篷库的必要网格，采用简化 URP 材质；不是完整迁移原来的透明网布／透光／环境渲染。两个大型环境资源库未导入。

菜单 CampReady XR > Test Phase1 UI 为定向模拟验证；使用真实模拟器、公共动作和射线 Trigger，覆盖两路线、四配色、禁用 Coming Soon、事件单次输出、返回和唯一 Rig/Camera/EventSystem。验证日志与截图在 C:/dev/Codex/Logs/Phase1-* 和 Phase1Screenshots。尚未进行这一新 UI 的 Quest 实机验收。

## 统一 Git 功能分支迁移（本轮）

当前目录：C:/dev/Codex/Projects/CampReady_I01_Integration；分支 feature/i01-product-ui，基于远端 main 115e999。原 CampReady_Phase1_UI 及主工程未提交内容均保留不动。

此处包含原副本 I01 功能和最新视觉修复，完整保留资源 meta/GUID。TMP 3.0.6 是唯一新增依赖；I03_Manipulation 及其余模块取远端最新基线，未复制旧 I03_EnterTent。

验证入口 I01MigrationCheck.Start 先执行现有 IntegrationLayoutCheck.Verify（五模块、Common 与 T00/I02 接线），再执行 Phase1Regression.Start（I01 定向模拟）。日志和新截图位于 C:/dev/Codex/Logs/I01Migration，不覆盖先前验证证据。运行方式使用 Unity 2022.3.60f1；未构建 APK。

Continue 仍为产品选择事件，不自动启动尚未整合模块；材质保持已有简化 URP 表现，本轮不做模型／材质恢复。所有迁移变更等待确认，尚无 commit/push/PR。

## 模型材质恢复待验收

已保存UI基线提交64a7c60；后续恢复原39部件，按源材质转换为URP，灰色缺口由防雨罩／衬层补齐；外帐及包边独立配色，尺寸与UI不变。此部分尚未提交，详见根目录I01_MATERIAL_RESTORE.md；四配色截图及日志位于C:/dev/Codex/Logs/I01Materials。
