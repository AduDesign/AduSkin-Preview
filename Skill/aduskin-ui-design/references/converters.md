# 通用转换器

供开发者与 AI 按需使用，以 AduSkin 2.0.4 为基线。这里只收录可在应用绑定中直接复用的转换器，不包含依赖特定控件视觉树、模板或内部数据的实现。不同版本先确认实际安装包支持情况；具体控件用法见 [控件文档索引](controls-index.md)。

## 声明与使用

在 XAML 根元素声明：

```xml
xmlns:AduConverter="clr-namespace:AduSkin.Converters;assembly=AduSkin"
```

按需在页面或应用资源集合中创建实例；已有实例可复用。下列键由应用自行命名，不要求合并库内部资源文件，也不假定所有转换器都已有全局资源键。

```xml
<AduConverter:BooleanToVisibility x:Key="App.BoolToVisibility" />
<AduConverter:BooleanReverseConverter x:Key="App.InvertBool" />
<AduConverter:SecondsToTimeStringConverter x:Key="App.SecondsToText" />
```

在已设置 DataContext 的页面中：

```xml
<StackPanel>
    <TextBlock Text="正在加载…"
        Visibility="{Binding IsLoading, Mode=OneWay, Converter={StaticResource App.BoolToVisibility}}" />
    <TextBlock Text="{Binding DurationSeconds, Mode=OneWay, Converter={StaticResource App.SecondsToText}, ConverterParameter=compact}" />
</StackPanel>
```

展示绑定优先显式使用 `Mode=OneWay`。有 `ConvertBack` 方法不代表可以恢复源值；表中“不可逆”也包括返回 null、参数或原值的占位实现。类型限制按实际输入的 CLR 类型判断，不能假设 WPF 会先把 `int` 自动装箱成 `double`。

## 布尔值、空值与可见性

| 类型名 | 输入与结果 | 反向转换与限制 |
| --- | --- | --- |
| `BooleanToVisibility` | true → Visible；false、null 或非 bool → Collapsed | ConvertBack 抛异常，OneWay |
| `BooleanToReVisibility` | true → Collapsed；false → Visible | 直接转换为 bool，不能传 null 或其他类型；ConvertBack 抛异常 |
| `BooleanReverseConverter` | bool 取反，其他值原样返回 | 支持反向取反，适用于 bool 双向绑定 |
| `NullToVisibilityConverter` | 非 null → Visible；null → Collapsed | ConvertBack 返回 null，OneWay；不判断字符串是否为空或集合是否有项 |
| `NullToReVisibilityConverter` | null → Visible；非 null → Collapsed | ConvertBack 返回 null，OneWay |
| `StringToVisibility` | 非空 string → Visible；null、空字符串或其他类型 → Collapsed | 空白字符串仍显示；ConvertBack 原样返回，OneWay |
| `StringIsEmptyConverter` | 先用 `System.Convert.ToString` 转字符串，再判断 null/空，返回 bool | 不判断纯空白；ConvertBack 返回 null，OneWay |
| `AboveZeroToVisibilityConverter` | double、decimal、float、int 大于 0 → Visible；其余 → Collapsed | 不支持 long 等其他数值类型；ConvertBack 抛异常 |
| `AboveZeroToBooleanConverter` | double 大于 0 → true | 输入必须是 double；ConvertBack 返回 null，OneWay |

例如绑定集合的 `Count`（int）控制可见性时可选 `AboveZeroToVisibilityConverter`；不要为同一输入直接换成只接受 double 的 `AboveZeroToBooleanConverter`。

## 枚举选择与文本

| 类型名 | 用途 | 反向转换与限制 |
| --- | --- | --- |
| `EnumToBooleanConverter` | 源值 `Equals(ConverterParameter)` → true；null → false，适合 RadioButton 绑定 | true 时回写参数；false 时返回 `Binding.DoNothing` |
| `EnumConverter` | 与上项相似，但源值为 null 时结果为 null | true 时回写参数；否则 `Binding.DoNothing` |
| `EnumDescriptionConverter` | 具名枚举成员显示 `DescriptionAttribute` 内容；无描述则显示名称；非枚举原样返回 | 不解析描述文字为枚举，OneWay；未定义数值或无对应字段的 Flags 组合不宜使用 |

枚举选择参数应是真正的枚举值，例如 `{x:Static local:DisplayMode.Compact}`，不能用同名字符串代替。这里的 `DisplayMode` 由应用定义。用于 RadioButton 的 `IsChecked` 时可显式设 `Mode=TwoWay`。

## 数值、尺寸与圆角

| 类型名 | 正向转换 | 反向转换与限制 |
| --- | --- | --- |
| `DoubleFactor` | 源值转 double，再乘 `ConverterParameter`；无参数只转 double；null → 0.0 | 反向除以参数；双向时参数不得为 0，输入与参数须可解析为数字 |
| `HalfConverter` | double 除以 2；其他类型原样返回 | double 乘以 2；其他类型原样返回 |
| `DoubleToPercentageConverter` | double 乘以 100 并追加 `%`；非 double → `0%` | ConvertBack 返回参数，不是百分比解析，OneWay；不控制小数位数 |
| `DoubleToThickness` | 数值转 Thickness；无参数为四边相同，null → 全 0 | 单边参数反向读取对应边；其他参数读取 Left，不保证多边可逆 |
| `DoubleToCornerRadius` | double 转四角相同的 CornerRadius；有参数时先除以参数 | 读取 TopLeft，再乘参数；参数不得为 0，不保留四角差异 |
| `CornerRadiusToDouble` | 读取 TopLeft；有参数时再乘参数 | double 转四角相同的 CornerRadius；有参数时先除以参数，不保留四角差异 |

`DoubleToThickness` 的参数区分大小写，当前实现保留历史拼写：`Left`、`Top`、`Right`、`Buttom`、`LeftTop`、`LeftButtom`、`RightTop`、`RigthButtom`、`LeftRight`、`TopButtom`。未识别参数按四边相同处理。表示底部必须使用 `Buttom`，不能自行改成 `Bottom`；仅需单次固定间距时直接设置 Thickness 即可。

简单的金额、小数位数和日期文本优先用 WPF Binding 的 `StringFormat`，无需为每种展示格式新增转换器。例如：

```xml
<TextBlock Text="{Binding Amount, Mode=OneWay, StringFormat={}{0:F2}}" />
```

## 时间、文件与日期展示

| 类型名 | 用途与参数 | 反向转换与限制 |
| --- | --- | --- |
| `SecondsToTimeStringConverter` | 秒数 → 时间文本；默认 `hh:mm:ss`，支持常见数字类型及可解析字符串 | 反向仅解析冒号分隔的三段或两段整数，失败返回 0；展示建议 OneWay，不当作完整时间校验器 |
| `FileSizeConverter` | double 或 long 字节数 → 可读文件大小文本 | 其他类型返回空字符串；ConvertBack 抛异常，OneWay |
| `FilePathToFileNameConverter` | string 路径 → 不带扩展名的文件名；参数为 `Extension` 时保留扩展名 | 非 string 原样返回；ConvertBack 原样返回，不能还原目录，OneWay |
| `DateToTodayConverter` | DateTime 的日期部分等于本机今天 → true；其他类型 → false | ConvertBack 抛异常；只在绑定重新求值时判断，不会自动在午夜刷新 |

`SecondsToTimeStringConverter` 的格式参数：

- `compact`：无小时时显示 `m:ss`，否则 `h:mm:ss`。
- `hms`：如 `1h 2m 3s`；`verbose`：如 `1小时2分3秒`。
- `short`：`mm:ss`，分钟取小时内的分钟部分，超过一小时不会累加为总分钟。
- 自定义字符串：替换 `{hh}`、`{h}`、`{mm}`、`{m}`、`{ss}`、`{s}`。内置格式会处理负号，自定义格式不自动加负号；包含花括号的参数在 XAML 中需要正确转义。

## 颜色与路径图形

| 类型名 | 输入与结果 | 反向转换与限制 |
| --- | --- | --- |
| `StringToColorBrushConverter` | 颜色字符串（如 `#FF4080`）→ SolidColorBrush；无效输入 → Transparent | ConvertBack 抛异常，OneWay |
| `ColorToSolidColorBrushConverter` | Color → SolidColorBrush；非 Color → Transparent | SolidColorBrush → Color；其他输入 → Colors.Transparent |
| `StringToGeometryConverter` | 非空路径字符串 → Geometry；解析失败或其他输入 → null | ConvertBack 抛异常，OneWay |

主题配色优先直接引用 [主题与内置颜色](theme-colors.md) 的动态画刷；转换器适合绑定应用数据中的 Color、颜色字符串或 Geometry 字符串，不替代主题资源体系。
