---
name: aduskin-ui-design
description: 仅在目标项目已确认使用 AduSkin，或用户明确要求接入 AduSkin 时，规范相关的 WPF 界面、主题资源、转换器、附加属性、MVVM 和消息、循环任务、修改记录等扩展功能的使用。依据项目引用、程序集引用或现有 AduSkin 调用确认；不能仅因任务包含列表、状态显示、表单、主题或 UI 等通用词触发。不适用于未使用 AduSkin 的项目或与 AduSkin 无关的修改。
---

# AduSkin 使用与界面设计

先确认目标项目已使用 AduSkin（包/项目/程序集引用或实际调用），或用户明确要求接入。复用当前任务中已确认的事实；Skill 全局安装不代表所有项目都适用。通用的列表、状态或主题需求本身不能作为使用 AduSkin 的依据。同一项目中与 AduSkin 无关的工作无需加载本规范。

## 按任务定位文档

本文件是入口，不是必读文档清单。根据本次需要选择下表中的入口；能力已明确时直接到对应说明，只有需要比较或选型时才读索引。

| 当前任务或检索词 | 首选文档 | 读取位置 |
| --- | --- | --- |
| 新建/重排/美化页面、视觉审查 | [界面设计与验收](references/ui-design.md) | 对应设计、布局或验收段落；需要骨架再读 [页面示例](references/page-patterns.md) |
| 主题接入、Light/Dark、SetPrimaryColor、样式尺寸 | [接入与样式](references/aduskin-api.md) | 主题接入 / 尺寸和样式陷阱 |
| ColorToken、画刷键、文字/背景/边框/状态配色 | [主题与颜色](references/theme-colors.md) | 已知键直接搜索；否则按颜色分组 |
| 语言切换、翻译、新语言、LanguageManager | [语言资源](references/localization.md) | 切换 / XAML / 业务资源 / 新语言 |
| bool、Visibility、枚举、数值、时间、颜色转换 | [通用转换器](references/converters.md) | 对应转换器类型或用途分组 |
| 圆角、图标、提示、加载、空状态、筛选、高亮 | [附加属性](references/attached-properties.md) | 对应属性组；控件专有行为再查该控件 |
| NotifyPropertyBase、RelayCommand、属性通知 | [MVVM 基础](references/mvvm-basics.md) | 属性通知 / 命令 / 异步参数 |
| 条形图、柱状图、BarChart、ColumnarChart | [统一条形图](references/controls/BarChart.um) | 横纵方向 / 分组与堆叠 / 旧柱状图迁移；布局再读 [XAML](references/controls/BarChart.Xaml.um)，数据再读 [VM](references/controls/BarChart.VM.um) |
| 控件选型、控件名或专有属性 | [控件索引](references/controls-index.md) | 名称匹配行或对应分类，见下文 |
| ModifyTracker、保存差异、修改记录 | [修改跟踪](references/extendeds/ModifyTracker.um) | 对应 API 或场景 |
| LoopTask、轮询、定期刷新、组合任务 | [循环任务](references/extendeds/LoopTaskManager.um) | 普通任务 / 组合任务 / 生命周期 |
| UndoRedo、撤销、重做、历史栈 | [撤销重做](references/extendeds/UndoRedoManager.um) | 自动监听 / 自定义操作 |
| Messenger、消息订阅、模块通信 | [消息通信](references/extendeds/Messenger.um) | 接收与发送 / 线程与注销 |

不确定该用哪种扩展能力时才读 [扩展索引](references/extended-features.md)。修改记录不负责撤销，消息通信不显示弹窗；页面消息提示应查 MessageTip / MessageBox 等控件。

## 控制读取范围

- 先定位文件，再定位标题、类型名或属性名，读取命中段落及必要上下文；材料不足再扩大范围。相对链接和标题只提供导航，不代表读取工具会自动截取章节。
- 已知控件名时，先按文件名查找 `references/controls/`。例如 AduSlider 对应 Slider 文档；AduIntegerUpDown 等非同名入口查索引别名。查不到再搜索索引，不要求先通读所有分类。
- 控件先读 `.um` 说明；需要布局和绑定时再读匹配的 `.Xaml.um`，需要命令或数据逻辑时再读 `.VM.um`。文件名及大小写以实际文件或索引为准；有些控件只有示例，没有说明。
- 支持命令行检索时，先用 `rg --files` 查文件名，用 `rg -n` 搜索指定索引或指定参考文件，再读取相关行。工具不支持分段时可读该份文档，但不因此扩展到整个目录。
- 不递归输出整个 references、controls 或 extendeds 目录的正文，不因为文档互相链接就继续读完所有链接。只在索引无法定位时才对相关文档子目录做关键词检索，先返回命中文件与行号。
- 本次上下文中已读取且仍适用的内容直接复用；确认 API、关键约束与所需示例后停止扩展阅读。交付前不为“完整性”遍历其余文档。

## 实现约束

这些说明供普通用户和 AI 使用，不要求私有源码或内部 Demo。相对路径相对于 Skill 或所在参考文档，不是业务项目当前目录；不要硬编码作者本机路径。随包文档缺失时，检查用户提供的位置或可获取的官方资料，不在无关磁盘目录中反复搜索。

参考资料存在不同版本基线，按实际安装版本确认公开 API；资料不足时明确未确认部分，不编造属性。优先复用项目现有主题、MVVM、命令与生命周期方案，不因某项能力可用而强制引入整套框架。

生成页面代码时控件统一用 `AduSkin:`（`AduSkin.Controls`），附加属性用 `AduAttach:`（`AduSkin.AdditionalAttributes`），主题用 `AduTheme:`（根命名空间 `AduSkin`），程序集均为 `AduSkin`。

示例可能是片段；只提取所需部分，补齐本次 DataContext、模型、命令与资源。属性设置需由目标控件实际支持。按改动范围构建和检查实际 WPF 行为；只改变消息逻辑不要求重做页面设计。涉及视觉变化时按需查阅界面验收段落，如实说明未验证的运行条件。
