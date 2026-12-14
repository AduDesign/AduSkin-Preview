# 表面质量检测

## 项目规则

独立维护本项目的样式、模型及 MVVM 基础类型，仅通过程序集引用共用 ../lib/AduSkin.dll。默认 Dark；支持明暗切换。主色 #626C76，常规表面保持中性，警告使用文字与颜色共同表达。语义资源位于 Resources/Light.xaml、Dark.xaml，基础样式位于 Resources/Design.xaml。

## 页面与区域

| 页面 | 入口 | 角色与任务 | 场景 | 区域组件 | 状态归属 | 实现 / 验证 |
| --- | --- | --- | --- | --- | --- | --- |
| 表面质量检测 | 启动窗口 | 质检人员采集、判定、冻结图像复核 | Inspection | InspectionStatistics、ImageViewport、HistoryReview、InspectionTrend、ResultPanel | InspectionVm 统一协调当前任务与区域状态，组件继承 DataContext | 已实现 / 构建、模拟命令及实际 WPF 渲染已验证 |

页面 MainWindow 负责外壳和区域布局；Features/Inspection/Views 中的组件维护区域展示。没有独立生命周期的区域不额外复制 ViewModel。模拟数据与设备指令全部为本地演示，图像为合成样本。

统计为本次演示累计值，历史回看和筛选不会改变统计口径。双图显示同一帧的原始画面和标注结果，共用缩放设置。外径趋势按采集顺序显示最近 12 件相对 38.00 mm 的偏差，使用 μm 显示细微变化。

## 本次验证

构建 0 警告、0 错误。默认、强制 Light、强制 Dark、1180×850 紧凑窗口共四种运行均通过模拟命令检查与运行时明暗切换检查，绑定 Error 日志为空。默认窗口 1540×1000；渲染按 96 DPI 生成，已查看默认、相反主题与紧凑窗口的代表页面。

实际渲染：[默认](previews/normal.png)、[浅色](previews/light.png)、[深色](previews/dark.png)、[紧凑窗口](previews/compact.png)。截图在模拟命令验证后生成，因此可能显示已确认报警、所选历史帧或已切换设备；不是全部状态的截图覆盖。

未验证：完整真实鼠标悬浮与键盘路径、150% DPI、真实相机/PLC/设备以及长时间刷新性能。小窗口下工位列表、运行说明和参数编辑区按各自边界滚动，操作及数据没有扩展为整页无限滚动。
