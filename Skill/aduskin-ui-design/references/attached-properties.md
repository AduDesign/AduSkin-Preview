# 常用附加属性

供开发者与 AI 按需查阅，以 AduSkin 2.0.4 为基线。属性名、类型与行为需结合实际安装版本确认。控件专有的完整用法见 [控件文档索引](controls-index.md)，颜色键见 [主题与内置颜色](theme-colors.md)。

## 声明与生效条件

在 XAML 根元素声明：

```xml
xmlns:AduSkin="clr-namespace:AduSkin.Controls;assembly=AduSkin"
xmlns:AduAttach="clr-namespace:AduSkin.AdditionalAttributes;assembly=AduSkin"
```

外观类附加属性一般只存储值，需要控件模板或控件代码读取才生效。把属性写到任意原生 WPF 控件上，不会自动增加对应 UI；行为类附加属性则可能注册事件并主动改变目标行为。下面按用途列出常用入口，未列出的同类状态不能靠名称自行拼接。

表中默认值未特别注明时不作保证：属性注册值与控件样式赋值可能不同。样式也可能覆盖模板中的使用方式，设置后要检查实际目标控件。

## 圆角、边框与状态颜色

| 属性组 | 常用属性与类型 | 使用方式 |
| --- | --- | --- |
| `BorderAttach` | `CornerRadius`、`SelectedCornerRadius`：CornerRadius | 常态、选中圆角；原生 Border 直接用自身 CornerRadius |
| `BorderAttach` | `BorderBrush`、`SelectedBorderBrush`、`MouseOverBorderBrush`、`PressedBorderBrush`、`PanelBorderBrush`：Brush | 控件内部或各状态边框，按模板支持情况设置 |
| `BorderAttach` | `BorderThickness`、`SelectedBorderThickness`、`MouseOverBorderThickness`、`ItemBorderThickness`、`Margin`：Thickness | 内部边框、项目边框与外边距；不等同于控件自身同名属性 |
| `BackgroundAttach` | `NormalBackground`、`HighlightBackground`、`SelectedBackground`、`MouseOverBackground`、`PressedBackground`、`DisabledBackground`、`PanelBackground`：Brush | 常态、高亮、选中、悬停、按下、禁用及面板背景 |
| `ForegroundAttach` | `NormalForeground`、`HighlightForeground`、`SelectedForeground`、`MouseOverForeground`、`PressedForeground`、`DisabledForeground`：Brush | 对应状态文字或内容前景 |

控件自身的 `Background`、`Foreground`、`BorderBrush` 与这些附加属性不是自动互通的；例如 `AduButton` 的 Ghost 模板会使用悬停背景、边框附加属性，其他按钮类型不保证相同。

```xml
<AduSkin:AduButton Content="更多操作" Type="Ghost"
    AduAttach:BorderAttach.CornerRadius="6"
    AduAttach:BackgroundAttach.MouseOverBackground="{DynamicResource MouseOverBackground}"
    AduAttach:BorderAttach.MouseOverBorderBrush="{DynamicResource PrimaryBrush}" />
```

## 图标与路径

| 属性 | 类型与用途 | 注意 |
| --- | --- | --- |
| `PathDataAttach.PathData` | Geometry，常态路径 | 使用应用提供的几何图形或已确认可用的资源 |
| `PathDataAttach.SelectedPathData` / `SelectNullPathData` | Geometry，选中或选择为空时的图形入口 | 由目标控件决定具体使用场景 |
| `PathDataAttach.Width` / `Height` / `Margin` / `Visibility` | double / double / Thickness / Visibility | 控制模板中的图标区域，不是按钮外框尺寸 |
| `PathBrushAttach.NormalPathBrush` / `SelectedPathBrush` / `HighlightPathBrush` / `MouseOverPathBrush` / `PressedPathBrush` / `DisabledPathBrush` | Brush，对应状态路径画刷 | 只设置目标模板实际支持的状态 |
| `IconAttach.Icon` | object，图标内容入口 | 并非所有控件都使用此入口，不能与 PathData 自动互换 |
| `LayoutAttach.IconLayout` | `AduSkin.Datas.Direction`，图标布局方向 | 取值与表现以目标控件说明为准 |

```xml
<AduSkin:AduPathIconButton Width="36" Height="36"
    ToolTip="关闭" AutomationProperties.Name="关闭"
    AduAttach:PathDataAttach.PathData="M 0,1 L 1,0 L 5,4 L 9,0 L 10,1 L 6,5 L 10,9 L 9,10 L 5,6 L 1,10 L 0,9 L 4,5 Z"
    AduAttach:PathDataAttach.Width="14"
    AduAttach:PathBrushAttach.NormalPathBrush="{DynamicResource NormalForeground}" />
```

此片段只演示图标外观，实际应用还需绑定关闭命令。

## 输入提示、布局与内容区域

| 属性组 | 常用属性与类型 | 使用场景与边界 |
| --- | --- | --- |
| `InputAttach` | `InputHint` / `OperationHint`：string | 输入与操作提示；需要控件支持，不能替代可见标签或完整验证逻辑 |
| `LayoutAttach` | `DirectionType`：Horizontal / Vertical；`Columns` / `Rows`：int | 支持的表单、字段或布局模板；不会自动改变任意 Panel 的排列 |
| `PanelAttach` | `Height`、`MaxHeight`、`MinHeight`、`MaxWidth`、`MinWidth`：double | 模板内面板尺寸，例如 ComboBox 下拉面板最大高度 |
| `HeaderAttach` | `Header`：object；`ContentTemplate`：DataTemplate；`ContentStringFormat`：string；`Visible`：Visibility | 支持的控件头部内容与模板，不能替代所有控件自身的 Header 属性 |
| `HeaderAttach` | `Height` / `Width`：GridLength；`Padding` / `Margin`：Thickness；`FontSize`：double；`FontWeight`：FontWeight | 头部布局、文字和间距；尺寸是否支持 Auto 或星号取决于模板目标，不能把 GridLength 直接当作 double 尺寸 |
| `ContentAttach` | `Visible`：Visibility；`Height` / `Width`：double；`Padding` / `Margin`：Thickness | 模板内部内容区域，区别于控件外部布局 |
| `HeaderAttach` / `ContentAttach` | `Background` / `Foreground` / `BorderBrush`：Brush；`BorderThickness`：Thickness；`HorizontalAlignment` / `VerticalAlignment` | 对应头部或内容区域的外观与对齐，不会全局影响子控件 |
| `StringFormatAttach.StringFormat` | string，注册默认值 `#0.0` | 供支持的模板格式化显示，例如范围滑块提示；普通 TextBlock 用 Binding.StringFormat |
| `NumberAttach.DecimalPlaces` | int，注册默认值 0 | 只是小数位数配置入口，回调本身不做格式化；不能据此承诺任意数值输入都会舍入 |

```xml
<AduSkin:AduFormBox Header="显示名称"
    AduAttach:LayoutAttach.DirectionType="Vertical">
    <AduSkin:AduTextBox
        AduAttach:BorderAttach.CornerRadius="6"
        AduAttach:InputAttach.InputHint="请输入名称"
        Text="{Binding DisplayName, Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}" />
</AduSkin:AduFormBox>
```

`AduWindow` 的标题栏用法见 [窗口与标题栏](controls/Window.um)：`Visible` 控制标题内容和背景，系统按钮由 `SysButtonVisible` 独立控制；`Margin` 作用于标题内容区，不包含背景和系统按钮。`Height` 的类型兼容及拖动区域限制见该文档，不将通用附加属性的全部能力推断为窗口模板均已支持。

## 加载与空状态

| 属性组 | 常用属性与类型 | 使用说明 |
| --- | --- | --- |
| `LoadingAttach` | `IsActive`：bool；`Message`：string；`Foreground`：Brush | 加载状态、提示及颜色入口；模板不保证使用所有字段；Message 注册默认值为 `Loading...` |
| `PlaceHolderAttach` | `PlaceHolderVisible`：Visibility；`Message`：string；`PathData`：Geometry；`PlaceHolderBrush`：Brush | 空状态显示、文案与图标；注册可见性默认为 Collapsed；部分列表模板会根据 Items.Count 自动显示 |
| `PlaceHolderAttach` | `IsLoading`：bool；`LoadingPathData`：Geometry | 占位区域加载入口，不等同于 LoadingAttach.IsActive，按具体模板使用 |

例如已设置 DataContext 的 AduDataGrid 可以绑定其加载蒙层，并设置空状态文案：

```xml
<AduSkin:AduDataGrid ItemsSource="{Binding Items}"
    IsReadOnly="True"
    AduAttach:LoadingAttach.IsActive="{Binding IsLoading, Mode=OneWay}"
    AduAttach:PlaceHolderAttach.Message="暂无数据" />
```

实际应用仍需配置列和数据。附加属性不会执行加载请求或自行完成异步任务，也不保证为原生 Grid 增加加载蒙层。

## 下拉菜单与提示

`MenuAttach` 用于 AduButton 的点击下拉菜单：

| 属性 | 类型与注册默认值 | 注意 |
| --- | --- | --- |
| `DropDownMenu` | ContextMenu，null | 不等同于右键 ContextMenu 属性；按钮先执行标准点击，再打开菜单 |
| `Placement` | PlacementMode，Bottom | 弹出相对位置 |
| `HorizontalOffset` / `VerticalOffset` | double，均为 -20 | 通常应按页面实际需要显式设置 |
| `IsDropDownOpen` | bool，false | 点击逻辑读取该值后设置菜单 IsOpen；不保证自动双向同步，不能当作完整弹层状态绑定 |

```xml
<AduSkin:AduButton Content="更多"
    AduAttach:MenuAttach.HorizontalOffset="0"
    AduAttach:MenuAttach.VerticalOffset="0">
    <AduAttach:MenuAttach.DropDownMenu>
        <ContextMenu>
            <MenuItem Header="查看详情" />
        </ContextMenu>
    </AduAttach:MenuAttach.DropDownMenu>
</AduSkin:AduButton>
```

菜单项需接入真实命令。ContextMenu 不在普通页面视觉树中，不假定菜单项自动继承页面 DataContext；按应用现有方式提供数据或通过 PlacementTarget 关联。

`TooltipAttach.Foreground`、`Background`、`BorderBrush` 为 Brush；`IsShowHoverTooltip` 为 bool，供支持的图表等控件读取，不会给任意元素自动生成提示。普通元素的提示直接使用 WPF `ToolTip`。`IsShowDataGridCellTextTooltip` 控制表格单元格文本提示，需结合相应表格样式与行为验证。

## 表格筛选与批量编辑

这些入口依赖表格及列的配合；完整例子按需读 [DataGrid 说明](controls/DataGrid.um) 和对应 XAML、VM，不扩展到所有列表控件。

| 属性 | 类型与用途 |
| --- | --- |
| `DataGridFilterAttach.EnableColumnFilter` | bool，整表启用列筛选 |
| `DataGridFilterAttach.IsFilterEnabled` | bool，设置在具体列上启用筛选入口 |
| `DataGridFilterAttach.ClearFilterOnUnload` | bool，卸载时是否清理筛选，结合页面生命周期使用 |
| `DataGridBatchEditAttach.EnableBatchColumnEdit` | bool，整表启用批量列编辑 |
| `DataGridBatchEditAttach.IsBatchEditEnabled` | bool，具体列启用批量编辑 |
| `DataGridBatchEditAttach.BatchEditTemplate` | DataTemplate，自定义批量编辑界面 |
| `DataGridBatchEditAttach.BatchPropertyName` | string，模板列对应的业务属性名 |
| `DataGridHeaderAttach.HorizontalContentAlignment` / `Padding` / `HeaderBorderBrush` | HorizontalAlignment / Thickness / Brush，列头对齐、留白和边框 |

## 文本关键词高亮

`TextBlockHighlightAttach` 是行为类能力，可直接用于 TextBlock。常用属性：

| 属性 | 类型与用途 |
| --- | --- |
| `IsEnabled` | bool，开启高亮行为 |
| `HighlightText` | string，要匹配的关键词 |
| `HighlightBrush` / `HighlightForeground` | Brush，匹配部分的背景与前景；默认背景为 Yellow，可改用主题画刷 |
| `IsIgnoreCase` | bool，默认 true |
| `HighlightFontWeight` | FontWeight，匹配部分字重 |
| `HighlightStyle` | Background、Underline、Strikethrough、UnderlineStrikethrough、None，选择装饰方式 |

```xml
<TextBlock Text="{Binding DisplayName}"
    AduAttach:TextBlockHighlightAttach.IsEnabled="True"
    AduAttach:TextBlockHighlightAttach.HighlightText="{Binding SearchText}"
    AduAttach:TextBlockHighlightAttach.HighlightStyle="Underline"
    AduAttach:TextBlockHighlightAttach.HighlightForeground="{DynamicResource PrimaryBrush}" />
```

该行为会重建 TextBlock 的 Inlines；适合普通文本，不应与手工构造的富文本 Inlines 混用。

## 其他场景的入口

列表和表格的拖拽排序、复制、跨容器移动及指定手柄，见 [DragDrop 使用说明](controls/DragDrop.um)。先核对集合要求与默认处理器行为，需要布局和数据绑定时再读配套 [XAML](controls/DragDrop.Xaml.um) 与 [VM](controls/DragDrop.VM.um)。

按任务查具体控件说明，不默认加载所有高级能力：`RangeAttach` 用于支持的范围控件端点图标等配置，`ChartAttach` / `LegendAttach` 用于图表及图例，`DragDropAttach` 提供拖放入口，`ModalAttach` 提供模态展示入口，`GuideAttach` 用于引导步骤。这些能力需要配套控件、容器或业务处理；不能仅靠设置一个属性就推断完整交互已实现。
