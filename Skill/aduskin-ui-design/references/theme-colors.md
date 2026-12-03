# 主题与内置颜色

面向使用 AduSkin 的开发者和 AI。颜色资源在应用加载 AduSkinTheme 后使用，无需访问控件库源码。以下记录当前库的资源契约；新增的 ColorToken 成员可能尚未包含在用户已安装的旧版本中，应按实际版本确认。

## 三类颜色

- **主色资源**：随 SetPrimaryColor 改变；切换 Light/Dark 保留所选主色。
- **主题自适应资源**：相同键名在 Light/Dark 中提供适合对应主题的值；切换主题时更新。
- **共享固定资源**：黑白和状态等固定颜色，切换 Light/Dark 不会自动反色。固定白色不能代替正文的 NormalForeground。

主题切换不会要求每种颜色都改变数值，例如品牌图标、透明画刷、成功和错误色可以跨主题保持一致。关键是所需键始终可解析且类型一致；自适应背景、文字和边框采用各主题对应值。

## 引用方式与类型

XAML 中使用 `{DynamicResource NormalForeground}` 等字符串键最直接。需要通过 Token 避免拼写错误时，在 XAML 根元素声明：

```xml
xmlns:AduColor="clr-namespace:AduSkin.Themes.Colors;assembly=AduSkin"
```

```xml
<TextBlock Text="跟随主题的正文"
    Foreground="{DynamicResource {x:Static AduColor:ColorToken.NormalForeground}}" />
```

ColorToken 成员返回字符串资源键，不是颜色或画刷。C# 中可用 `element.SetResourceReference(TextBlock.ForegroundProperty, ColorToken.NormalForeground)` 保留动态引用；一次性 FindResource 取出的对象不会在资源字典替换后自动重新查找。

以下名称带 Color 的底色资源及 PrimaryColor 系列是 `Color`；其他表中资源是 `Brush`。Foreground、Background、BorderBrush 接收 Brush；SolidColorBrush.Color 接收 Color。

## 透明

| 资源键 | 类型与用途 |
| --- | --- |
| TransparentColor / NormalTransparentBrush | 透明 Color / Brush |

## 字体颜色

| 资源键 | 用途 |
| --- | --- |
| NormalForeground | 正常正文，浅色主题偏黑、深色主题偏白 |
| NormalForeground05、NormalForeground10、NormalForeground30、NormalForeground50、NormalForeground70、NormalForeground90 | 同主题前景的透明变体，Opacity 分别为 5%、10%、30%、50%、70%、90% |
| MouseOverForeground、PressedForeground、SelectedForeground | 悬停、按下、选中文字 |
| HighlightForeground、DisabledForeground | 辅助强调文字、禁用文字；名称不代表必然使用品牌色 |
| InputHintForeground、TooltipForeground | 输入提示和工具提示文字 |

## 图标色

| 资源键 | 用途 |
| --- | --- |
| NormalPathBrush、MouseOverPathBrush、PressedPathBrush、SelectedPathBrush、DisabledPathBrush、PlaceHolderPathBrush | 图标常态、悬停、按下、选中、禁用、占位画刷，当前随主色变化；禁用态是否弱化还取决于控件透明度 |

## 边框色

| 资源键 | 用途 |
| --- | --- |
| NormalBorderBrush、MouseOverBorderBrush、PressedBorderBrush、SelectedBorderBrush、DisabledBorderBrush | 常态、悬停、按下、选中、禁用边框 |
| PanelBorderBrush、SeparatorBrush | 面板边框、分隔线 |
| NormalBorderBrush05、NormalBorderBrush10、NormalBorderBrush30、NormalBorderBrush50、NormalBorderBrush70 | 主题边框底色的透明画刷，Opacity 分别为 5%、10%、30%、50%、70% |

| Color 资源键 | 浅色 / 深色行为 |
| --- | --- |
| NormalBorderColor | #E6E6E6 / #3A3A3A |
| NormalBorderColor10、NormalBorderColor30、NormalBorderColor50 | 上述边框底色搭配后缀所示的十六进制 Alpha |

## 背景色

| 资源键 | 用途 |
| --- | --- |
| NormalBackground | 常规背景，浅色 #FFFFFF，深色 #1E1E1E |
| WindowBackground | 窗口背景，浅色 #FFFFFF，深色 #131313 |
| PanelBackground | 面板背景，浅色 #FFFFFF，深色 #202020 |
| MouseOverBackground、PressedBackground、SelectedBackground | 悬停、按下、选中背景，通常是半透明状态叠色 |
| HighlightBackground、DisabledBackground | 高亮、禁用背景 |
| AlternationIndex0Background、AlternationIndex1Background | 交替行背景 |
| TooltipBackground | 工具提示背景 |
| MaskBackground | 遮罩背景，当前以主题常规底色搭配透明度，不保证为黑色遮罩 |
| ScrollbarBackground | 滚动条背景 |
| NormalPathBackground | 图形背景，当前随主色变化 |
| MosaicBrush | 马赛克图案使用的主色透明画刷，不是整幅棋盘图案 |

对应底色值如下，可用于构建自定义画刷；普通界面优先采用上面的语义画刷：

| Color 资源键 | 浅色 / 深色行为 |
| --- | --- |
| NormalBackgroundColor | #FFFFFF / #1E1E1E |
| NormalBackgroundColor05、NormalBackgroundColor10、NormalBackgroundColor30、NormalBackgroundColor50、NormalBackgroundColor70 | 上述底色搭配后缀所示的十六进制 Alpha |

## 常规颜色

| 资源键 | 类型、颜色或用途 |
| --- | --- |
| WhiteColor / NormalWhite | 白色 Color / Brush |
| NormalWhite05、NormalWhite10、NormalWhite30、NormalWhite50、NormalWhite70、NormalWhite90 | 白色透明画刷，后缀对应百分比 Opacity |
| BlackColor / NormalBlack | 黑色 Color / Brush |
| NormalBlack05、NormalBlack08、NormalBlack10、NormalBlack15、NormalBlack20、NormalBlack30、NormalBlack50、NormalBlack70、NormalBlack90 | 黑色透明画刷，后缀对应百分比 Opacity |
| RedColor / NormalRed | #FF4B52，Color / Brush |
| BlueColor / NormalBlue | #0079FF，Color / Brush |
| NormalBlue10、NormalBlue80、NormalBlue90 | 蓝色画刷，10%、80%、90% Opacity |
| GreenColor / NormalGreen | #15AC70，Color / Brush |
| GreenColorLight | Color，#05DF72 |
| NormalLightGreen | Brush，GreenColor 搭配 20% Opacity；不是 GreenColorLight 的直接画刷 |
| YellowColor / NormalYellow | #FBBC05，Color / Brush |

## 状态颜色

| 资源键 | 类型、颜色或用途 |
| --- | --- |
| IdelBrush | 空闲状态画刷，黄色；保留该历史拼写，不写成 IdleBrush |
| InfoBrush | 信息状态，蓝色 |
| WarnBrush | 警告状态，#FF9900 |
| ErrorBrush | 错误状态，#FF0000，与 NormalRed 的值不同 |
| SuccessBrush | 成功状态，绿色 |

状态色同时配合文字、图标或说明；不要仅凭颜色表达状态，也不要认为固定品牌或状态色在所有底色上都可读。

完整键名保持精确大小写，根据对应的界面语义选择颜色，避免仅凭颜色外观选用不相关的资源。

## 主色

| 资源键 | 类型与用途 |
| --- | --- |
| PrimaryColor | Color，主色 RGB；初始值 #F0786E |
| PrimaryColor05、PrimaryColor10、PrimaryColor20、PrimaryColor30、PrimaryColor40、PrimaryColor50、PrimaryColor70、PrimaryColor80、PrimaryColor90 | Color，后缀是十六进制 Alpha 字节，不是百分比 |
| PrimaryBrush | Brush，不透明主色 |
| PrimaryBrush05、PrimaryBrush10、PrimaryBrush30、PrimaryBrush50、PrimaryBrush70、PrimaryBrush90 | Brush，Opacity 分别为 0.05、0.1、0.3、0.5、0.7、0.9 |

例如 PrimaryColor10 的 Alpha 为 0x10/255，PrimaryBrush10 的 Opacity 为 10%，两者不同；不要根据后缀自行推导不存在的资源。修改主色使用 AduSkinTheme.SetPrimaryColor，它采用输入 RGB 并保留各变体原有透明度。
