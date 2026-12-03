# 控件文档索引

按任务选择分类，再读取所需控件的文档；不需要从头阅读全部文件。这里的名称是文档分组名，具体公开控件类型以说明或示例为准。

## 快速定位

已知名称时只搜索索引中的匹配行，或直接列出匹配文件；不必读完整索引。只有不确定选哪个控件时才读取相应分类。表格中的中文为检索词，公开类型以文档为准。

以下命令相对于 **Skill 根目录** 执行；工具支持时先取命中行号，再读所需范围：

```sh
rg --files references/controls -g '*Slider*'
rg -n 'AduIntegerUpDown|整数' references/controls-index.md
rg -n '^## ' references/controls-index.md
```

找到说明后，先在该文件内搜索所需属性或标题；需要示例才打开该行链接的 XAML 或 VM。原始文档可能包含多个演示，读取所需例子及相关依赖即可。说明缺失的行用“—”标记，不把示例当作完整 API。

分类检索词：按钮/操作；输入/选择/表单；列表/表格/树；导航/窗口/工作区；布局/容器；反馈/状态/通知；文本/展示；图表/可视化；流程/蓝图。

## 按钮与操作

| 文档分组 | 说明 | XAML | VM |
| --- | --- | --- | --- |
| Button（按钮、主操作） | [说明](controls/Button.um) | [XAML](controls/Button.Xaml.um) | — |
| PathIconButton（图标按钮） | [说明](controls/PathIconButton.um) | [XAML](controls/PathIconButton.xaml.um) | — |
| SplitButton（分裂按钮、下拉操作） | [说明](controls/SplitButton.um) | [XAML](controls/SplitButton.Xaml.um) | [VM](controls/SplitButton.VM.um) |
| ToggleButton（切换按钮） | [说明](controls/ToggleButton.um) | [XAML](controls/ToggleButton.Xaml.um) | [VM](controls/ToggleButton.VM.um) |
| SegmentButton（分段选择） | [说明](controls/SegmentButton.um) | [XAML](controls/SegmentButton.xaml.um) | — |

## 输入、选择与表单

| 文档分组 | 说明 | XAML | VM |
| --- | --- | --- | --- |
| TextBox（文本输入、搜索框） | [说明](controls/TextBox.um) | [XAML](controls/TextBox.Xaml.um) | — |
| PasswordBox（密码） | [说明](controls/PasswordBox.um) | [XAML](controls/PasswordBox.xaml.um) | [VM](controls/PasswordBox.VM.um) |
| NumericUpDown（AduIntegerUpDown、AduDoubleUpDown、整数、小数、步进） | [说明](controls/NumericUpDown.um) | [XAML](controls/NumericUpDown.xaml.um) | [VM](controls/NumericUpDown.VM.um) |
| CheckBox（复选框） | [说明](controls/CheckBox.um) | [XAML](controls/CheckBox.Xaml.um) | — |
| RadioButton（单选框） | [说明](controls/RadioButton.um) | [XAML](controls/RadioButton.Xaml.um) | — |
| Switch（开关） | [说明](controls/Switch.um) | [XAML](controls/Switch.xaml.um) | — |
| ComboBox（下拉选择） | [说明](controls/ComboBox.um) | [XAML](controls/ComboBox.Xaml.um) | [VM](controls/ComboBox.VM.um) |
| TreeComboBox（树形下拉） | — | [XAML](controls/TreeComboBox.Xaml.um) | [VM](controls/TreeComboBox.VM.um) |
| ChooseBox（文件、文件夹、路径选择） | [说明](controls/ChooseBox.um) | [XAML](controls/ChooseBox.Xaml.um) | [VM](controls/ChooseBox.VM.um) |
| DatePicker（日期） | [说明](controls/DatePicker.um) | [XAML](controls/DatePicker.Xaml.um) | [VM](controls/DatePicker.VM.um) |
| ColorPicker（颜色选择） | [说明](controls/ColorPicker.um) | [XAML](controls/ColorPicker.Xaml.um) | [VM](controls/ColorPicker.VM.um) |
| IpAddress（IP地址） | [说明](controls/IpAddress.um) | [XAML](controls/IpAddress.Xaml.um) | [VM](controls/IpAddress.VM.um) |
| Slider（滑块、音量、进度调节） | [说明](controls/Slider.um) | [XAML](controls/Slider.Xaml.um) | [VM](controls/Slider.VM.um) |
| RangeSlider（范围滑块、区间） | [说明](controls/RangeSlider.um) | [XAML](controls/RangeSlider.xaml.um) | [VM](controls/RangeSlider.VM.um) |
| RatingBar（评分） | [说明](controls/RatingBar.um) | [XAML](controls/RatingBar.xaml.um) | — |
| Captcha（验证码） | [说明](controls/Captcha.um) | [XAML](controls/Captcha.Xaml.um) | [VM](controls/Captcha.VM.um) |
| FormBox（表单分组） | [说明](controls/FormBox.um) | [XAML](controls/FormBox.Xaml.um) | — |
| ConditionsFilter（条件筛选） | — | [XAML](controls/ConditionsFilter.Xaml.um) | [VM](controls/ConditionsFilter.VM.um) |

## 列表、表格与树

| 文档分组 | 说明 | XAML | VM |
| --- | --- | --- | --- |
| DataGrid（表格、列筛选、批量编辑） | [说明](controls/DataGrid.um) | [XAML](controls/DataGrid.Xaml.um) | [VM](controls/DataGrid.VM.um) |
| TreeDataGrid（树形表格） | — | [XAML](controls/TreeDataGrid.xaml.um) | [VM](controls/TreeDataGrid.VM.um) |
| ListBox（列表） | [说明](controls/ListBox.um) | [XAML](controls/ListBox.xaml.um) | [VM](controls/ListBox.VM.um) |
| TreeView（树形目录） | [说明](controls/TreeView.um) | [XAML](controls/TreeView.Xaml.um) | [VM](controls/TreeView.VM.um) |
| PagerContainer（分页） | [说明](controls/PagerContainer.um) | [XAML](controls/PagerContainer.Xaml.um) | [VM](controls/PagerContainer.VM.um) |

## 导航、窗口与工作区

| 文档分组 | 说明 | XAML | VM |
| --- | --- | --- | --- |
| Window（窗口） | [说明](controls/Window.um) | [XAML](controls/Window.Xaml.um) | [VM](controls/Window.VM.um) |
| Page（页面） | [说明](controls/Page.um) | [XAML](controls/Page.xaml.um) | [VM](controls/Page.VM.um) |
| Menu（菜单） | — | [XAML](controls/Menu.Xaml.um) | — |
| ContextMenu（右键菜单） | [说明](controls/ContextMenu.um) | [XAML](controls/ContextMenu.xaml.um) | — |
| NavigationItem（导航项） | — | [XAML](controls/NavigationItem.xaml.um) | — |
| BreadcrumbBar（面包屑） | [说明](controls/BreadcrumbBar.um) | — | — |
| ScaleNavigationRail | [说明](controls/ScaleNavigationRail.um) | [XAML](controls/ScaleNavigationRail.Xaml.um) | [VM](controls/ScaleNavigationRail.VM.um) |
| TitleMenu | [说明](controls/TitleMenu.um) | [XAML](controls/TitleMenu.xaml.um) | — |
| TabControl（选项卡） | [说明](controls/TabControl.um) | [XAML](controls/TabControl.xaml.um) | [VM](controls/TabControl.VM.um) |
| WorkTabControl（工作标签页） | [说明](controls/WorkTabControl.um) | [XAML](controls/WorkTabControl.Xaml.um) | [VM](controls/WorkTabControl.VM.um) |
| DockWorkspace（停靠工作区） | [说明](controls/DockWorkspace.um) | [XAML](controls/DockWorkspace.Xaml.um) | [VM](controls/DockWorkspace.VM.um) |
| WorkLayout（工作布局） | — | [XAML](controls/WorkLayout.Xaml.um) | [VM](controls/WorkLayout.VM.um) |
| Drawer（抽屉） | [说明](controls/Drawer.um) | [XAML](controls/Drawer.Xaml.um) | [VM](controls/Drawer.VM.um) |
| Modal（模态） | [说明](controls/Modal.um) | [XAML](controls/Modal.Xaml.um) | [VM](controls/Modal.VM.um) |

## 布局与内容容器

| 文档分组 | 说明 | XAML | VM |
| --- | --- | --- | --- |
| GroupBox（分组） | [说明](controls/GroupBox.um) | [XAML](controls/GroupBox.Xaml.um) | — |
| Expander（折叠展开） | [说明](controls/Expander.um) | [XAML](controls/Expander.Xaml.um) | — |
| GridSplitter（布局分割条） | [说明](controls/GridSplitter.um) | [XAML](controls/GridSplitter.Xaml.um) | — |
| RunContainer | [说明](controls/RunContainer.um) | [XAML](controls/RunContainer.Xaml.um) | [VM](controls/RunContainer.VM.um) |
| TransitionContainer | [说明](controls/TransitionContainer.um) | [XAML](controls/TransitionContainer.xaml.um) | — |
| WaterfallFlow（瀑布流） | [说明](controls/WaterfallFlow.um) | [XAML](controls/WaterfallFlow.Xaml.um) | [VM](controls/WaterfallFlow.VM.um) |
| Carousel3D（轮播） | [说明](controls/Carousel3D.um) | — | — |
| CoverFlow（封面浏览） | [说明](controls/CoverFlow.um) | [XAML](controls/CoverFlow.Xaml.um) | [VM](controls/CoverFlow.VM.um) |

## 反馈、状态与通知

| 文档分组 | 说明 | XAML | VM |
| --- | --- | --- | --- |
| Badge（徽标、角标） | [说明](controls/Badge.um) | [XAML](controls/Badge.Xaml.um) | — |
| StatusIcon（状态图标） | — | [XAML](controls/StatusIcon.Xaml.um) | — |
| ProgressBar（进度条） | [说明](controls/ProgressBar.um) | [XAML](controls/ProgressBar.xaml.um) | — |
| CircularProgressBar（环形进度） | — | [XAML](controls/CircularProgressBar.xaml.um) | — |
| Loading（加载） | — | [XAML](controls/Loading.Xaml.um) | — |
| DelayLoading（延迟加载） | [说明](controls/DelayLoading.um) | [XAML](controls/DelayLoading.Xaml.um) | [VM](controls/DelayLoading.VM.um) |
| MessageBox（确认对话框、弹窗） | [说明](controls/MessageBox.um) | [XAML](controls/MessageBox.Xaml.um) | [VM](controls/MessageBox.VM.um) |
| MessageTip（页面消息提示） | [说明](controls/MessageTip.um) | [XAML](controls/MessageTip.Xaml.um) | [VM](controls/MessageTip.VM.um) |
| Toast（通知提示） | [说明](controls/Toast.um) | — | — |
| Sonner | — | [XAML](controls/Sonner.xaml.um) | [VM](controls/Sonner.VM.um) |
| NotifyIcon（系统托盘） | [说明](controls/NotifyIcon.um) | [XAML](controls/NotifyIcon.Xaml.um) | [VM](controls/NotifyIcon.VM.um) |
| StepBar（步骤） | [说明](controls/StepBar.um) | [XAML](controls/StepBar.xaml.um) | [VM](controls/StepBar.VM.um) |

## 文本、展示与辅助

| 文档分组 | 说明 | XAML | VM |
| --- | --- | --- | --- |
| Avatar（头像） | [说明](controls/Avatar.um) | [XAML](controls/Avatar.Xaml.um) | [VM](controls/Avatar.VM.um) |
| EditBlock（行内编辑） | [说明](controls/EditBlock.um) | [XAML](controls/EditBlock.Xaml.um) | [VM](controls/EditBlock.VM.um) |
| HighlightText（高亮文本） | [说明](controls/HighlightText.um) | [XAML](controls/HighlightText.Xaml.um) | [VM](controls/HighlightText.VM.um) |
| RichTextBox（富文本） | [说明](controls/RichTextBox.um) | — | — |
| MarkDownViewer（Markdown展示） | [说明](controls/MarkDownViewer.um) | [XAML](controls/MarkDownViewer.Xaml.um) | [VM](controls/MarkDownViewer.VM.um) |
| TagBox（标签） | [说明](controls/TagBox.um) | [XAML](controls/TagBox.Xaml.um) | [VM](controls/TagBox.VM.um) |
| Chat（聊天） | — | [XAML](controls/Chat.Xaml.um) | [VM](controls/Chat.VM.um) |
| Clock（时钟） | [说明](controls/Clock.um) | — | — |
| Counter | [说明](controls/Counter.um) | — | — |
| TimeBar | [说明](controls/TimeBar.um) | [XAML](controls/TimeBar.Xaml.um) | — |
| TimeLine（时间线） | [说明](controls/TimeLine.um) | [XAML](controls/TimeLine.Xaml.um) | [VM](controls/TimeLine.VM.um) |

## 图表与数据可视化

横向条形图和纵向柱状图统一使用 AduBarChart / AduBarSeries，通过 Orientation 切换方向，分类统一使用 Labels。AduColumnarChart / AduColumnarSeries 已移除，不再作为独立控件列出，也不要在新代码中生成这两个类型；旧名称、属性映射及模板差异见 [BarChart 迁移说明](controls/BarChart.um#旧柱状图迁移)。

| 文档分组 | 说明 | XAML | VM |
| --- | --- | --- | --- |
| ArcGauge（仪表盘、弧形仪表） | [说明](controls/ArcGauge.um) | [XAML](controls/ArcGauge.Xaml.um) | [VM](controls/ArcGauge.VM.um) |
| BarChart（条形图、柱状图；横向/纵向、分组/堆叠） | [说明](controls/BarChart.um) | [XAML](controls/BarChart.Xaml.um) | [VM](controls/BarChart.VM.um) |
| CandlestickChart（K线） | [说明](controls/CandlestickChart.um) | — | — |
| Contribution（贡献热力图） | [说明](controls/Contribution.um) | [XAML](controls/Contribution.Xaml.um) | [VM](controls/Contribution.VM.um) |
| DefectMap（缺陷图） | — | [XAML](controls/DefectMap.Xaml.um) | [VM](controls/DefectMap.VM.um) |
| LargeDataLineChart（大数据折线） | — | [XAML](controls/LargeDataLineChart.Xaml.um) | [VM](controls/LargeDataLineChart.VM.um) |
| LineChart（折线图） | [说明](controls/LineChart.um) | [XAML](controls/LineChart.Xaml.um) | [VM](controls/LineChart.VM.um) |
| PieChart（饼图） | [说明](controls/PieChart.um) | [XAML](controls/PieChart.Xaml.um) | [VM](controls/PieChart.VM.um) |
| RadarChart（雷达图） | [说明](controls/RadarChart.um) | [XAML](controls/RadarChart.Xaml.um) | [VM](controls/RadarChart.VM.um) |
| SpatialView | [说明](controls/SpatialView.um) | [XAML](controls/SpatialView.Xaml.um) | [VM](controls/SpatialView.VM.um) |
| Spectrum | [说明](controls/Spectrum.um) | — | — |
| TrendChart（趋势图） | [说明](controls/TrendChart.um) | — | — |

## 流程与蓝图

| 文档分组 | 说明 | XAML | VM |
| --- | --- | --- | --- |
| BlueprintEditor（蓝图编辑） | [说明](controls/BlueprintEditor.um) | [XAML](controls/BlueprintEditor.Xaml.um) | [VM](controls/BlueprintEditor.VM.um) |
| Workflow（工作流） | [说明](controls/Workflow.um) | [XAML](controls/Workflow.Xaml.um) | [VM](controls/Workflow.VM.um) |


## 扩展功能

修改跟踪、循环任务、撤销重做和消息通信不属于控件，按需查阅 [扩展功能索引](extended-features.md)。

## 文档位置与读取方式

本索引的链接相对于当前文件，指向 `controls/` 中随 AduSkin 发布的原始文档。`.um` 是文本文件扩展名，可以直接读取，不需要转换或生成另一份说明。

- **说明**：优先阅读，了解用途、属性、默认值和使用限制。
- **XAML**：需要布局、控件组合、模板或绑定示例时阅读。
- **VM**：需要配套数据、命令或交互逻辑时阅读；可能只是 ViewModel 内部片段。
- **—**：当前没有对应文件，不表示控件不支持该能力；缺失的 API 信息需另行核实。

本地维护时，`controls/` 可以关联到已有文档目录，以便只维护一份内容。分发时应将实际文档放入 `references/controls/`，保留原文件名与大小写，使以下相对链接可用；接收者不需要原仓库或作者的本机目录。若文档另行提供，使用用户给出的文档位置按文件名查找，不在无关磁盘目录中反复搜索。

示例中的内部模型、图标、资源和命令不一定随控件库提供。提取本次所需部分，补齐应用侧依赖后再构建与运行。当前文档未标注适用版本时，结合项目实际安装的 AduSkin 版本确认，不把索引视为版本兼容保证。
