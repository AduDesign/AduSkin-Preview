# AduSkin 常用接入与样式参考

供应用开发者与 AI 按需查阅，示例以 AduSkin 2.0.4 为基线，不需要访问控件库源码。本文只记录主题接入、通用样式规则和高频易错点，不逐一介绍全部控件。

使用其他版本时，通过可获取的官方文档、随包说明、IDE 智能提示或对象浏览器确认公开 API。具体控件只在本次任务需要时查阅；构建确认类型和属性可用，运行确认资源与显示效果。

## 主题接入

主题类型位于 `AduSkin` 根 CLR 命名空间，控件位于 `AduSkin.Controls`。在 App.xaml 根元素声明：

```xml
xmlns:AduTheme="clr-namespace:AduSkin;assembly=AduSkin"
```

将主题合并到已有资源，不替换应用启动逻辑，也不重复添加主题实例：

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <AduTheme:AduSkinTheme ThemeType="Light" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

主题支持 `Light`、`Dark`。在已加载主题的 WPF UI 线程中修改主色或主题：

```csharp
AduSkin.AduSkinTheme.SetPrimaryColor(System.Windows.Media.Color.FromRgb(59, 130, 246));
var theme = AduSkin.AduSkinTheme.GetAduSkinTheme();
if (theme != null)
    theme.ThemeType = AduSkin.ThemeType.Dark;
```

这是接入示例，不要求每个页面增加主题切换器。主题颜色采用 `DynamicResource`；不要为换主色重建整个 App.Resources。

常用画刷：`PrimaryBrush`、`NormalForeground`、`HighlightForeground`、`NormalBackground`、`PanelBackground`、`WindowBackground`、`NormalBorderBrush`。使用 `DynamicResource` 引用，确保主题已加载；若资源未解析，检查安装版本与应用资源覆盖关系。颜色值和画刷不能随意互换。

全部内置颜色的分组、类型、主题变化规则及 Token 写法见 [主题与内置颜色](theme-colors.md)。新增补充 Token 以实际安装版本为准；字符串资源键的写法也可用于尚未提供对应 Token 成员的版本。

| 资源键 | 用途 |
| --- | --- |
| PrimaryBrush | 主操作、选中状态等需要强调的位置 |
| NormalForeground / HighlightForeground | 正文 / 辅助说明 |
| WindowBackground / PanelBackground / NormalBackground | 窗口、面板及常规内容背景，按实际主题效果选择层次 |
| NormalBorderBrush | 常规边框与分隔 |
| NormalWhite | 白色画刷；仅在背景对比度合适时用作前景 |

例如 `Foreground="{DynamicResource NormalForeground}"` 会随主题资源更新。`PrimaryColor` 是颜色值，`PrimaryBrush` 是画刷；主色变化使用 `SetPrimaryColor`，它会维护相关的主色透明变体。只替换一个自定义画刷不能保证所有主色状态同步更新。

修改主题和主色需在 WPF Application 已创建、主题已加载后进行；跨线程调用时通过应用 Dispatcher 回到 UI 线程。主题配置放在应用级资源中，各页面复用它。

## 尺寸和样式陷阱

| 控件/能力 | 使用要点 |
| --- | --- |
| AduButton | 命名样式键 `AduButton`；默认 Width=100、Height=30、BorderThickness=1、圆角=6；内容居中。需要按文案伸缩时显式设置 Width=Auto |
| 按钮 Padding | 宽高固定时增大 Padding 会压缩文字空间；同时检查字号、边框和内容对齐 |
| 按钮 Type | 支持 Primary、Default、Ghost、Transparent、Text、Info、Success、Error、Warning；Primary 不保证品牌色填充，需要时显式设置 Background 与 Foreground |
| AduTextBox | 命名样式键 `AduTextBox`；默认 Height=30、Padding=4,2、圆角=6；标题、图标和附加按钮会影响文字位置，调整后查看实际显示 |
| 字段标签 | 使用 AduFormBox.Header；垂直布局使用 AduAttach:LayoutAttach.DirectionType="Vertical" |
| 圆角 | 控件使用 AduAttach:BorderAttach.CornerRadius；原生 Border 使用自身 CornerRadius |
| 输入提示 | 使用 AduAttach:InputAttach.InputHint，不猜测 PlaceholderText、Watermark 等属性 |
| 图标 | 可使用 AduPathIconButton 与 PathDataAttach/PathBrushAttach；图形数据采用项目已有资源或自行定义的 Geometry，避免依赖未随包提供的图标 |

样式从现有命名样式派生，保留默认模板。与业务页面相关的样式键加上页面或模块含义，避免覆盖库的 `AduButton`、`Default`、`Button` 等通用键。

```xml
<Style x:Key="Page.ActionButton"
       TargetType="{x:Type AduSkin:AduButton}"
       BasedOn="{StaticResource AduButton}">
    <Setter Property="Width" Value="Auto" />
    <Setter Property="MinWidth" Value="80" />
    <Setter Property="Height" Value="36" />
    <Setter Property="Padding" Value="12,0" />
    <Setter Property="HorizontalAlignment" Value="Left" />
    <Setter Property="AduAttach:BorderAttach.CornerRadius" Value="6" />
</Style>
```

把这段放在声明了 AduSkin 和 AduAttach 前缀的资源字典中，确保应用主题已加载。若做主操作填充，显式设置已确认的 Background/Foreground，再核查悬停、禁用和焦点；不要假设 Type 自动设置全部外观。

部分控件可能没有默认焦点框。需要时在页面样式补充焦点提示，例如用 `IsKeyboardFocused` 触发器显示不同的边框，并在运行中用 Tab 键确认效果；设置属性后仍无变化时，先检查样式覆盖关系和控件支持的外观属性。

## 常见任务的控件起点

下面只提供常用选型线索，不是完整控件清单。

| 任务 | 控件与关键绑定 |
| --- | --- |
| 搜索、编辑文本 | AduTextBox.Text；需要即时搜索时 UpdateSourceTrigger=PropertyChanged |
| 下拉选择 | AduComboBox.ItemsSource / SelectedItem / DisplayMemberPath |
| 布尔值 | AduCheckBox、AduSwitch.IsChecked |
| 数值 | AduIntegerUpDown / AduDoubleUpDown.Value；范围还需 LimitMode |
| 日期时间 | AduDatePicker.SelectedDateTime，Type="DateTime" |
| 数据表格 | AduDataGrid.ItemsSource；手动列 AutoGenerateColumns=False；AduDataGridTextColumn.Binding |
| 分组和页签 | AduGroupBox.Header；AduTabControl + AduTabItem |
| 自定义窗口 | AduWindow；XAML 根类型与代码隐藏基类保持一致 |

遇到未列出的需求，先明确输入输出和交互，再根据用户可获取的控件说明选择。确认控件属于当前安装包，核实绑定属性、枚举值和所需资源后再使用；缺少资料时采用已确认可用的控件组合，并说明需要补充确认的能力。
