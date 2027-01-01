# I01 本地迁移结果

> 历史阶段记录：后文“未提交／待验收／未整合”仅描述当时快照。当前 I01 MVP 与模型材质已通过阶段性验收并保存至 feature/i01-product-ui，随 PR #5 整合；最新分维度状态见 [PROJECT_STATUS.md](PROJECT_STATUS.md)，实机验收仍待完成。

- 工作目录：C:/dev/Codex/Projects/CampReady_I01_Integration；独立克隆分支 feature/i01-product-ui，基点及复核远端main均为115e999667cfebd7d1971806c1b38f3845ecb9fe。
- 定向迁入I01及最新视觉修复，保留98个原文件及meta/GUID；新增一个迁移验证入口I01MigrationCheck及其meta，测试输出重定向到新日志目录，模块README增加新分支说明。没有迁入旧I03_EnterTent。
- 唯一新增依赖：com.unity.textmeshpro 3.0.6；现有锁条目完全相同，未覆盖ProjectSettings或改其他包。普通Git管理现有约14MiB资源，无新增LFS规则和大型环境库。
- Common、I02、I03_Manipulation、I04、I05、Integration、ProjectSettings最终与远端基点字节一致。原主工程和原副本保护快照核对未改变；原主工程未提交状态与PDF保留。
- Unity自动序列化的Renderer包内Shader引用与ShaderGraph差异已单独存证、恢复为新克隆初始字节，不列入迁移；没有将公共渲染设置改动夹带入分支。
- 编译通过；五模块／Common／T00／I02接线检查通过；I01定向模拟通过。没有运行其他模块完整功能回归，也没有APK构建。本次自动还原的是Unity落盘的派生引用，不是功能回退。
- 新UI仍待后续Quest实机验收；Continue仍输出选择数据，不代表跨模块流程已完成。材质保持当前简化表现，本轮没有恢复材质、引入新产品或其他模块实现。
- 原始证据与日志：C:/dev/Codex/Logs/I01Migration/Before.json、Excluded-Unity-AutoWrites.json、Compile-and-Verify.log；日志最终标记PHASE1_UI_SIMULATOR_PASS。
- 新截图：[主菜单](C:/dev/Codex/Logs/I01Migration/Screenshots/Main.png)、[产品页](C:/dev/Codex/Logs/I01Migration/Screenshots/Product.png)。
- 新分支所有文件变更未暂存，未执行commit、push、PR或merge，等待用户确认。

## 定向断言

- Exactly one active XROrigin (1)
- Exactly one active XRDeviceSimulator (1)
- Exactly one active CampReadyApp (1)
- Exactly one active EventSystem (1)
- Common XR UI input module
- Exactly one active Camera (1)
- Single camera
- Exactly one active AudioListener (1)
- Camping opens product page
- Trigger selects Olive
- Trigger color Sand Khaki
- Trigger color Ivory Brick
- Trigger color Slate Blue
- Trigger color Olive
- Exactly one selection event
- Selection output
- Coming Soon disabled
- Left Trigger switches route
- Return to menu
- Assembly route enters product page

## Git Diff 摘要

已跟踪修改：I01 README、根README、PROJECT_STATUS.md、Packages/manifest.json、Packages/packages-lock.json。新增：I01脚本／场景／原有模型材质／字体／产品数据及meta、迁移验证入口、本文和完整清单。普通git diff --stat不计尚未跟踪文件，须结合下表清单审阅。

