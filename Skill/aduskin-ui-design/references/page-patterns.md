# 页面组合与示例

## 选择适合业务的结构

**管理列表**：页标题左对齐，主操作靠近标题；筛选区与结果表格共享内容边界。表格占 `Grid` 的 `*` 行，顶部工具区用 `Auto`。列宽优先保证核心字段，次要信息可缩减；统计和分页只在真实数据流需要时添加。空结果区说明原因并给出清除筛选或新增入口。

**设置页**：每组设置一个标题和简短说明；短表单纵向排列，长表单按任务分组。字段标签对齐；标签与开关分列，说明置于标签下方。选择直接生效或显式保存后，保持行为一致；保存按钮有实际命令与处理反馈。

**仪表盘**：先回答一个业务问题，例如“哪些设备现在需要处理”。少量关键指标使用大数字与短标签，趋势图附单位、时间范围与图例。正常、告警、离线用明确语义展示，避免每张卡片使用不同的装饰色。图表按当前安装版本提供的能力选择，先确认数据格式与绑定方式。

**登录页**：表单保持合理阅读宽度并随窗口居中；标题、输入和操作形成连续阅读顺序。只显示产品已支持的登录方式。键盘提交、错误反馈和密码处理沿用项目能力，不将视觉示例中的普通 TextBox 当成密码框。

这些结构可直接用于应用设计，按实际中文文案、窗口尺寸、绑定和业务状态调整。参考其他界面时先提取信息层级与布局规则，再使用当前项目已具备的控件和资源实现。

## 设置表单的 XAML 起点

下面是可放入已有 WPF 页面内容区的 `UserControl`。应用须先引用 AduSkin 并加载主题。它演示层级、动态画刷、局部派生样式和两类操作，不是完整业务页面。

宿主提供 DataContext：可读写的 `DisplayName` 字符串，以及 `SaveCommand`、`ResetCommand` 两个 ICommand。正式实现要补齐命令和状态反馈；若用户要求可运行页面，不可只复制本片段。示例没有 x:Class，嵌入项目已有视图时保留该视图自己的声明。

```xml
<UserControl
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:AduSkin="clr-namespace:AduSkin.Controls;assembly=AduSkin"
    xmlns:AduAttach="clr-namespace:AduSkin.AdditionalAttributes;assembly=AduSkin"
    FontSize="14"
    Foreground="{DynamicResource NormalForeground}"
    Background="{DynamicResource WindowBackground}">
    <UserControl.Resources>
        <Style x:Key="Settings.Action"
               TargetType="{x:Type AduSkin:AduButton}"
               BasedOn="{StaticResource AduButton}">
            <Setter Property="Width" Value="Auto" />
            <Setter Property="MinWidth" Value="80" />
            <Setter Property="Height" Value="36" />
            <Setter Property="Padding" Value="12,0" />
            <Setter Property="HorizontalAlignment" Value="Left" />
            <Style.Triggers>
                <Trigger Property="IsKeyboardFocused" Value="True">
                    <Setter Property="BorderBrush" Value="{DynamicResource PrimaryBrush}" />
                    <Setter Property="BorderThickness" Value="2" />
                </Trigger>
            </Style.Triggers>
        </Style>
    </UserControl.Resources>

    <ScrollViewer VerticalScrollBarVisibility="Auto"
                  HorizontalScrollBarVisibility="Disabled">
        <StackPanel Margin="24" MaxWidth="640" HorizontalAlignment="Stretch">
            <TextBlock Text="账户设置" FontSize="24" FontWeight="SemiBold" />
            <TextBlock Text="管理你的公开资料。修改后点击保存。"
                       Margin="0,8,0,24" TextWrapping="Wrap"
                       Foreground="{DynamicResource HighlightForeground}" />
            <Border Padding="24" CornerRadius="8"
                    Background="{DynamicResource NormalBackground}"
                    BorderBrush="{DynamicResource NormalBorderBrush}"
                    BorderThickness="1">
                <StackPanel>
                    <TextBlock Text="基本资料" FontSize="16" FontWeight="SemiBold"
                               Margin="0,0,0,16" />
                    <Label Content="显示名称" Target="{Binding ElementName=DisplayNameInput}"
                           Padding="0" Margin="0,0,0,8"
                           Foreground="{DynamicResource NormalForeground}" />
                    <AduSkin:AduTextBox x:Name="DisplayNameInput" Height="36"
                        AutomationProperties.Name="显示名称"
                        AduAttach:InputAttach.InputHint="请输入显示名称"
                        Text="{Binding DisplayName, Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}" />
                    <TextBlock Text="此名称将用于团队成员列表。" Margin="0,8,0,0"
                               TextWrapping="Wrap"
                               Foreground="{DynamicResource HighlightForeground}" />
                </StackPanel>
            </Border>
            <WrapPanel Margin="0,24,0,0">
                <AduSkin:AduButton Content="保存修改" Command="{Binding SaveCommand}"
                    Style="{StaticResource Settings.Action}" Margin="0,0,8,8"
                    Background="{DynamicResource PrimaryBrush}"
                    Foreground="{DynamicResource NormalWhite}" />
                <AduSkin:AduButton Content="重置" Command="{Binding ResetCommand}"
                    Style="{StaticResource Settings.Action}" Margin="0,0,0,8" />
            </WrapPanel>
        </StackPanel>
    </ScrollViewer>
</UserControl>
```

`NormalWhite` 在本示例对应版本中是白色画刷。强调色与白色的可读性取决于项目主色，实际运行时检查；必要时根据品牌规范选择合适的前景与强调色。表单滚动容器仅用于本例的少量字段，不复制到数据表格外层。

这段代码只提供布局起点。复制后根据项目样式覆盖关系验证资源解析、焦点、中文字体、最小窗口与深浅主题；不能仅凭示例宣称已通过视觉验收。
