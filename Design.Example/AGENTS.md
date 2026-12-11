
## AduSkin 示例设计

新增或修改页面、弹窗时使用 aduskin-visual-design，涉及控件 API 时配合 aduskin-ui-design。当前 Skill 路径为 D:/OpenSources/AduSkin2/src/Skill/，迁移环境时需安装或重新提供路径。先读取目标项目 docs/ui-design.md。
三个项目为独立场景示例，各自维护视觉资源和业务状态，仅共享 lib/AduSkin.dll；禁止改用 NuGet 2.0.4 或源码 ProjectReference。优先使用 AduSkin 对应控件，允许基础布局与 UserControl 组合。
按业务职责组织功能模块，复杂页面按任务区域拆分；页面协调状态，避免过度拆分。整项目任务按页面清单逐页实现、验证并更新记录，单页任务保持范围。
