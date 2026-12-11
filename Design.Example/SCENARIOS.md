# AduSkin 场景示例

三个可独立启动的 net11.0-windows WPF 项目，均保留单页工作台。打开 Design.Example.slnx，将相应项目设为启动项目即可查看；也可使用 dotnet run --project <项目目录>。

| 项目 | 视觉方向与区域划分 | 设计记录与截图 |
| --- | --- | --- |
| Industrial.Monitor | 灰色偏中性的运行工作台；工位流程、运行控制、报警事件、生产任务 | [设计与验证](Industrial.Monitor/docs/ui-design.md) |
| Vision.Inspection | 默认深色，突出图像证据；图像视口、历史复核、结果面板 | [设计与验证](Vision.Inspection/docs/ui-design.md) |
| Device.Studio | 浅色工程工具，低饱和操作色；设备资源、参数编辑、回读、预览、通讯日志 | [设计与验证](Device.Studio/docs/ui-design.md) |

每个项目独立维护 Resources、Features、Infrastructure 和业务 Model/ViewModel，MainWindow 只组合区域和协调窗口行为。区域继承页面 DataContext，共享同一页当前任务上下文，没有重复建立设备连接或采集计时器。Shared 目录已移除。

仅引用 lib/AduSkin.dll，来自当前 AduSkin2 源码的 Release/net10.0-windows 构建；详情见 lib/BUILD-INFO.txt。没有 NuGet 2.0.4 或源码 ProjectReference。窗口、滑块、列表、表格等继续使用 AduSkin 控件，UserControl 仅用于组合功能区域。

生产检查覆盖启动/暂停、报警确认、工位与工单选择；检测检查覆盖采集、历史图像与判定联动、结果筛选和历史冻结；设备检查覆盖非法参数、写入回读、多设备参数隔离、未下发修改的切换保护和日志筛选。所有设备与数据为本地模拟，图像为几何合成。

三个项目构建均为 0 警告、0 错误；默认、Light、Dark、紧凑窗口共 12 次运行通过命令及运行时主题切换检查，无绑定 Error 日志。实际 WPF 渲染保存在各项目 docs/previews，尺寸 1540×1000 与 1180×850、96 DPI。已查看代表性默认、相反主题和紧凑窗口渲染。

未验证完整真实鼠标键盘路径、150% DPI、现场设备与长时间性能。运行 --smoke 可重复模拟命令自检并生成输出目录中的渲染和结果，配合 --light、--dark 或 --compact 切换条件。
