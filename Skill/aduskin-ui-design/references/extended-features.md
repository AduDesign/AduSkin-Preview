# 扩展功能索引

适用于已接入 AduSkin 的应用。只读取当前任务需要的功能文档，无需执行完整页面设计流程。下列名称以公开 API 为准；旧版安装包使用前先确认支持情况。已有应用使用自己的消息、任务或历史管理体系时沿用现有方案。

| 业务需求 | 公开类型 | 使用说明 |
| --- | --- | --- |
| 保存前比较差异、实时记录字段或集合变化 | ModifyTracker | [修改跟踪](extendeds/ModifyTracker.um) |
| 周期轮询、后台刷新、多个同步功能按不同周期执行 | LoopTaskManager、LoopTaskBase、CompositeLoopTaskBase | [循环任务](extendeds/LoopTaskManager.um) |
| 用户主动撤销、重做编辑操作 | UndoRedoManager | [撤销与重做](extendeds/UndoRedoManager.um) |
| ViewModel 或模块间发送进程内消息 | Messenger | [消息通信](extendeds/Messager.um) |
| 列表或表格拖拽排序、复制、跨容器移动、指定拖拽手柄 | DragDropAttach、IDragHandler、IDropHandler | [拖放排序](controls/DragDrop.um)；按需读 [XAML](controls/DragDrop.Xaml.um) / [VM](controls/DragDrop.VM.um) |

ModifyTracker 生成差异和修改记录，不负责恢复数据；UndoRedoManager 管理可撤销操作，不代替业务审计。Messenger 不显示 Toast、弹窗或系统通知；后台循环任务也不会自动切换到 WPF UI 线程。根据任务选择能力，不把这些功能当成必须一起引入的框架。

## 文档位置

DragDrop 属于列表交互扩展，其三份文档与控件示例统一维护在 `controls/DragDrop*.um`，通过上表访问，无需在 `extendeds/` 重复存放。

`extendeds/` 与 `controls/` 同级，直接存放随包发布的 `.um` 文本说明，可由用户或 AI 直接读取，无需转成另一份 Markdown。每份文档包含该能力的用途、接入方法和生命周期边界。

本地维护可以将 `extendeds/` 关联到统一维护的扩展文档目录；发布时把实际文件放进 Skill 的 `references/extendeds/`，保留文件名。接收者不需要作者本机路径或私有源码。新增扩展文档后在本表补充入口，不一次加载全部说明。
