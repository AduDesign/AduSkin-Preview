# 语言切换与资源扩展

供应用开发者与 AI 按需查阅。语言功能位于 `AduSkin.Languages`，语言包基类和内置语言类位于 `AduSkin.Languages.Language`。以下依据当前公开实现整理；使用不同安装版本时，先确认 `RegisterLanguageResources`、`LanguageChanged` 等 API 是否可用，不要求用户访问私有源码。

## 内置语言与切换

| 语言 | 传给 SwitchLanguage 的编码 | 语言包类型 |
| --- | --- | --- |
| 简体中文 | `zh-CN` | `Chinese` |
| 英语 | `en-US` | `English` |
| 日语 | `ja-JP` | `Japanese` |
| 法语 | `fr-FR` | `French` |
| 韩语 | `ko-KR` | `Korean` |

`LanguageManager.Instance` 是单例，首次初始化默认选择 `zh-CN`。切换时使用已注册的语言编码：

```csharp
using AduSkin.Languages;

LanguageManager.Instance.SwitchLanguage("en-US");
```

在 WPF 应用资源和 UI 上操作时，在 UI 线程执行；后台任务可通过应用 Dispatcher 调度。使用 `SwitchLanguage`，不要只给 `CurrentLanguage` 赋值，后者不会刷新字典，也不会发出语言变化事件。未登记的编码会抛异常；语言编码区分大小写。

`LanguageType.English` 的值是 `"English"`，不是 `"en-US"`，不能直接作为切换参数。编码与显示名称定义在 `LanguageAttribute` 上，可用 `GetLanguageKey(typeof(English))` 获取：返回 Tuple 的 `Item1` 为编码、`Item2` 为显示名称；该方法需要引入语言包命名空间。自定义语言列表由应用维护，不要假定 `LanguageType` 会自动包含后续注册的语言。

## XAML 引用可切换文本

在 XAML 根元素声明：

```xml
xmlns:AduLang="clr-namespace:AduSkin.Languages;assembly=AduSkin"
```

对内置文本使用 `LanguageToken`；动态更新由 `DynamicResource` 完成：

```xml
<Button Content="{DynamicResource {x:Static AduLang:LanguageToken.ConfirmOk}}" />
```

这里的 Button 也可换成项目中已接入的 AduButton。`LanguageToken` 提供字符串资源键，不是翻译内容；需翻译的业务文本使用自己的键，不要修改库中的 LanguageToken。

语言管理器在首次创建且 `Application.Current` 存在时会把 `LanguageResourceDictionary` 合并到应用资源。若管理器比 WPF Application 更早创建，启动应用后需确认字典已经合并。下例可放进现有启动流程，在创建主要界面前执行；不要替换应用原有资源字典：

```csharp
using System.Windows;
using AduSkin.Languages;

var manager = LanguageManager.Instance;
var merged = Application.Current.Resources.MergedDictionaries;
if (!merged.Contains(manager.LanguageResourceDictionary))
    merged.Add(manager.LanguageResourceDictionary);
```

动态文本不要使用 `StaticResource` 或只在构造时读取一次字符串。也不要替换 `LanguageResourceDictionary` 实例，否则已合并的旧字典不会自动改为新实例。

## 为现有语言添加业务文本

使用 `RegisterLanguageResources(code, provider)` 为已登记的语言添加应用自己的资源。提供器在目标语言被切换或读取时执行，不会在登记时立即修改当前界面。建议按模块命名键，例如 `App.Settings.Title`，避免与内置键或其他模块冲突。

下面是应用侧完整辅助类；在启动时调用一次 `AppLanguageResources.Initialize()`，之后用 SwitchLanguage 切换：

```csharp
using AduSkin.Languages;

public static class AppLanguageResources
{
    public static void Initialize()
    {
        var manager = LanguageManager.Instance;
        manager.RegisterLanguageResources("zh-CN", language =>
        {
            language.TryAddLanguage("App.Settings.Title", "设置");
            language.TryAddLanguage("App.Settings.Save", "保存");
        });
        manager.RegisterLanguageResources("en-US", language =>
        {
            language.TryAddLanguage("App.Settings.Title", "Settings");
            language.TryAddLanguage("App.Settings.Save", "Save");
        });

        // 登记完成后重新填充当前语言字典。
        manager.SwitchLanguage(manager.CurrentLanguage);
    }
}
```

```xml
<StackPanel>
    <TextBlock Text="{DynamicResource App.Settings.Title}" />
    <Button Content="{DynamicResource App.Settings.Save}" />
</StackPanel>
```

示例只给出中、英两种业务翻译。应用支持哪些语言，就为哪些语言提供相同的业务键，不能因控件库支持五种语言就认为业务文案也自动有五种翻译。

提供器会在多次切换、读取过程中重复执行，适合给当前语言包填充值；不要在里面注册事件、重复登记提供器或执行网络请求。初始化注册也应由应用统一完成一次，管理器没有自动去重或注销资源提供器的接口。

`TryAddLanguage(key, value)` 只在键不存在时添加，返回是否成功；同名键不会覆盖。确实需要覆盖既有翻译时，在提供器中使用 `language.KeyWords[key] = value`，并限定在需要调整的键。后注册的提供器仍遵循它自己的添加或覆盖逻辑，不能假定后注册必定覆盖。

只直接修改当前 `LanguageResourceDictionary` 的临时值会在下次 SwitchLanguage 时被清空；需要长期随语言切换保留的业务翻译应登记提供器。

## 新增一种语言

新语言类需继承 `LanguageBase`（也可以继承内置语言类）、标记 `LanguageAttribute`、提供公共无参构造能力，并在 `InitializationLanguage()` 中初始化非 null 的 `KeyWords`。

例如以下西班牙语包显式使用英语内置资源作为未翻译部分的基线，覆盖确认/取消文本并添加业务键。这是部分翻译示例，不代表所有控件文本均已翻译：

```csharp
using AduSkin.Languages;
using AduSkin.Languages.Language;

[Language("es-ES", "Español")]
public sealed class Spanish : English
{
    public override void InitializationLanguage()
    {
        base.InitializationLanguage();
        KeyWords[LanguageToken.ConfirmOk] = "Aceptar";
        KeyWords[LanguageToken.ConfirmCancel] = "Cancelar";
        KeyWords["App.Settings.Title"] = "Configuración";
        KeyWords["App.Settings.Save"] = "Guardar";
    }
}
```

在启动流程中登记一次，再切换；若还要为它登记资源提供器，先 RegisterLanguage，再 RegisterLanguageResources：

```csharp
LanguageManager.Instance.RegisterLanguage(typeof(Spanish));
LanguageManager.Instance.SwitchLanguage("es-ES");
```

重复登记相同编码会抛异常，不能用注册新类型的方式替换现有 `en-US` 等编码；调整已有语言请用资源提供器。内置语言类不必再次注册。

需要完全独立的语言包时，直接继承 LanguageBase，在初始化方法中创建 `Dictionary<string, string>` 并填充所需键。必须同时覆盖用到的控件内置键和业务键；新语言没有自动补齐其他语言资源的机制。基类的 `LanguageCode` 会由管理器创建语言实例时按注册编码设置。

## C# 读取文本与刷新

读取指定语言的文本，不会改变当前界面语言；未注册的语言或缺失的键返回 false，应用可显式提供后备文本：

```csharp
var manager = LanguageManager.Instance;
string title = manager.TryGetLanguageValue(
    manager.CurrentLanguage, "App.Settings.Title", out var value)
    ? value
    : "设置";
```

`TryGetLanguageAllValue(code, out languages)` 可以取得指定语言完整字典；读取会构造语言包并执行对应提供器，不能把它当作不触发初始化的常驻缓存。返回字典不是当前 UI 资源字典，修改它不会直接更新界面。

对于 ViewModel 文本、绘图文本和应用自己缓存的字符串，可订阅 `LanguageChanged` 后重新读取，并按项目现有通知方式刷新相关属性。事件在资源替换和 CurrentLanguage 更新后同步触发；窗口或页面订阅者在不再使用时解除订阅，避免被单例长期引用。DynamicResource 文本不需要额外手工订阅。

## 缺失翻译与边界

- SwitchLanguage 会清空语言资源字典并写入目标语言现有的 KeyWords，不会自动保留上一语言的缺失项，也不会自动回退中文或英文。应用或页面若有同名本地资源，还可能优先于全局语言字典。
- `LanguageBase.GetLanguageByKey` 在键缺失时会尝试读取 LanguageToken 对应属性的 Description；该逻辑不等于 DynamicResource 或 TryGetLanguageValue 的回退机制，自定义业务键也不能依赖它。
- 切换只影响通过资源或应用刷新逻辑获取的文本；硬编码文案、已赋值的 C# 字符串不会自动翻译。
- 该管理器不会自动设置 `CurrentCulture`、`CurrentUICulture`、WPF 元素的 `Language`、日期数字格式或从右到左布局；应用有这些需求时单独处理。语言选择持久化也由应用负责。

验收时检查当前支持语言下的业务键、已打开界面的动态更新、C# 缓存刷新，以及较长翻译造成的换行或裁切，不只检查语言菜单本身。
