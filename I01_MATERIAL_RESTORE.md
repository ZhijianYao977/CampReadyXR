# 帐篷模型与材质恢复（未提交，待验收）

> 历史阶段记录：后文“未提交／待验收／未整合”仅描述当时快照。当前 I01 MVP 与模型材质已通过阶段性验收并保存至 feature/i01-product-ui，随 PR #5 整合；最新分维度状态见 [PROJECT_STATUS.md](PROJECT_STATUS.md)，实机验收仍待完成。

已验收 I01 UI 基线已提交并推送 feature/i01-product-ui：64a7c60cea94fcc1d6213d1847a28fb6a006539e；远端与本地 SHA 一致。首轮直连推送失败，最终复用 Windows 已启用代理完成，未改永久代理配置。提交署名复用本用户仓库已有身份，仅配置到当前克隆。

本轮恢复结果：

- 从 Part B 原 CampReadyXR 场景读取有效帐篷层级与原网格／材质 fileID，恢复39个原始部件；原资源库及 .meta/GUID 未修改。原始场景和交付目录保持不变。
- 原灰色区域主要因简化预览遗漏前门防雨罩／网布衬层等部件；现已恢复完整前门、防雨罩、包边、内帐、拉绳、地钉和框架，不再出现原灰色缺口。
- 按原材质归属建立 URP/Lit 适配材质，复用原颜色、金属度、光滑度和网布透明语义；外帐与包边独立配色，五金和内帐保持固有色。原 Built-in 的程序化织纹／灯光透射未逐项移植，不声称与原渲染管线逐像素一致。
- 新 I01TentAppearance 仅负责5组外帐与4组包边的颜色属性，不将整顶帐篷统一染色；Ivory Brick 的砖红包边保留。
- 物理尺寸、模型网格和Scale=1不变，UI布局代码未变，产品选择／事件协议未变。未改 Common、I02 或其他模块，未新增包或大型环境。
- 编译与定向回归通过：Restore.log 输出 I01_TENT_RESTORED parts=39 fabric=5 trim=4 scale=(1,1,1)；Verify.log 输出 PHASE1_UI_SIMULATOR_PASS。四配色由实际 Common Trigger 切换后截图，已检查；新视觉仍待Quest实机验收。
- 变更仅含I01场景、材质、原层级recipe、外观组件、App调用、恢复工具、截图测试及文档。此部分未暂存／commit／push，等待验收。未PR、未合main、未APK。

四张实际Unity截图：

- [sand-khaki](C:/dev/Codex/Logs/I01Materials/Screenshots/Color-sand-khaki.png)
- [ivory-brick](C:/dev/Codex/Logs/I01Materials/Screenshots/Color-ivory-brick.png)
- [olive](C:/dev/Codex/Logs/I01Materials/Screenshots/Color-olive.png)
- [slate-blue](C:/dev/Codex/Logs/I01Materials/Screenshots/Color-slate-blue.png)

日志目录：C:/dev/Codex/Logs/I01Materials。

## 阶段验收更新

用户已验收本轮MVP视觉与功能，本文件前面的“未提交／待验收”为开发阶段历史状态。本轮授权保存材质成果并创建PR至main，具体提交与PR状态以PROJECT_STATUS.md最新记录为准。复杂织纹、透光和背景优化暂停；新I01的Quest 3实机验收尚未完成。
