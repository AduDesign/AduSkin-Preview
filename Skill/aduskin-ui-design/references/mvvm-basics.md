# MVVM 基础能力

供新建应用或尚未选定 MVVM 基础设施的页面使用。已有项目沿用现有命令和通知体系，不为了引入 AduSkin 重写 ViewModel。以下 API 以 AduSkin 2.0.4 为基线，具体以安装版本为准。

## 属性通知

`AduSkin.Utility.Mvvm.NotifyPropertyBase` 实现 `INotifyPropertyChanged`，提供：

- `SetProperty<T>(ref T field, T value, string propertyName = null)`：供派生类调用；值不变时返回 false，变化时赋值、通知并返回 true。通常省略属性名，自动取当前属性名。
- `OnPropertyChanged(string propertyName = null)`：显式通知，适合更新依赖于其他属性的计算属性。

集合增删使用 `ObservableCollection<T>`；每项内部属性变化仍需该项自身实现属性通知。通知基类不会自动切换 UI 线程；与界面绑定的集合和 UI 状态更新按应用线程模型处理。

## 命令

命名空间为 `AduSkin.Utility.Commands`：

| 类型 | 同步构造参数 | 异步构造参数 |
| --- | --- | --- |
| RelayCommand | Action execute，可选 Func<bool> canExecute | Func<Task> executeAsync，可选 Func<bool> canExecute |
| RelayCommand<T> | Action<T> execute， 可选 Func<T, bool> canExecute | Func<T, Task> executeAsync，可选 Func<T, bool> canExecute |

两者都实现 WPF 的 `System.Windows.Input.ICommand`。执行条件相关属性变化后调用 `RaiseCanExecuteChanged()` 通知按钮重新查询，不依赖自动轮询；支持的版本也提供同义方法 `NotifyCanExecuteChanged()`。

泛型命令的 `CommandParameter` 必须是匹配的 T 类型。引用类型和可空类型可以接收 null；普通值类型不能接收 null。XAML 中的字符串不会自动变为 int 或业务对象，应绑定实际类型正确的属性。

## 可直接接入的通知与命令示例

```csharp
using AduSkin.Utility.Commands;
using AduSkin.Utility.Mvvm;

public sealed class AccountViewModel : NotifyPropertyBase
{
    private string _displayName = "";
    private string _status = "尚未保存";

    public RelayCommand SaveCommand { get; }

    public string DisplayName
    {
        get => _displayName;
        set
        {
            if (SetProperty(ref _displayName, value))
            {
                OnPropertyChanged(nameof(CanSave));
                SaveCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool CanSave => !string.IsNullOrWhiteSpace(DisplayName);

    public string Status
    {
        get => _status;
        private set => SetProperty(ref _status, value);
    }

    public AccountViewModel()
    {
        SaveCommand = new RelayCommand(Save, () => CanSave);
    }

    private void Save()
    {
        // 演示命令反馈，接入业务时在此执行真正的保存。
        Status = "已确认名称：" + DisplayName.Trim();
    }
}
```

在视图初始化后设置 `DataContext = new AccountViewModel();`，或使用项目原有的依赖注入方式。输入绑定 DisplayName、按钮 Command 绑定 SaveCommand，状态文字绑定 Status；输入为空时按钮不可执行。

## 异步与参数示例

异步方法返回 Task，明确传给异步构造函数，避免误用 async void：

```csharp
var refreshCommand = new RelayCommand(new System.Func<System.Threading.Tasks.Task>(RefreshAsync));
var openCommand = new RelayCommand<string>(name => OpenItem(name));
```

这里的 `RefreshAsync` 是应用实现的返回 Task 的方法，`OpenItem(string)` 是应用实现的业务方法；不要把片段当作完整业务代码。

异步执行期间命令会使 CanExecute 返回 false，阻止同一命令重入，并在完成后刷新执行状态。命令不会自动显示异常或业务结果，业务异步方法应自行 try/catch 并更新可绑定的错误、加载和结果状态；不要让异常直接逃出命令执行入口。它也不提供可直接 await 的公开 ExecuteAsync、自动取消或进度报告，相关需求通过业务服务和 ViewModel 显式实现。

如果从代码直接调用 ICommand.Execute，先检查 CanExecute；不要依赖 Execute 自动验证业务条件。普通 UI 命令在 UI 线程创建、调用并刷新状态。

## 视图与视图模型映射

视图与视图模型映射（ViewModel-to-View Mapping）用于根据视图模型（ViewModel）类型自动选择对应视图（View）。在 AduSkin 中，使用根命名空间 `AduSkin` 中的 `ViewDataContextMapping.AddViewTemplate`，通过隐式数据模板注册全局默认映射。通常在程序启动的 UI 线程统一注册所需映射，先于首次展示页面；可配合现有 MVVM 框架使用，不要求更换通知基类或导航体系。

```csharp
using AduSkin;

// 参数顺序：视图（View）类型在前，视图模型（ViewModel）类型在后。
ViewDataContextMapping.AddViewTemplate(typeof(AccountView), typeof(AccountViewModel));
```

该方法向共享字典 `ViewDataContextMapping.Instance` 添加隐式数据模板（`DataTemplate`），以 `DataTemplateKey(视图模型类型)` 为键，模板内容为指定视图。正常加载 `AduSkinTheme` 时，字典会自动合并到应用资源。若应用未加载该主题，需要在 WPF Application 创建后、UI 线程上手动合并一次：

```csharp
if (!System.Windows.Application.Current.Resources.MergedDictionaries
    .Contains(ViewDataContextMapping.Instance))
{
    System.Windows.Application.Current.Resources.MergedDictionaries
        .Add(ViewDataContextMapping.Instance);
}
```

### 宿主绑定视图模型实例

```xml
<ContentControl Content="{Binding CurrentPage}" />
```

`CurrentPage` 保存 ViewModel 实例，而不是 `typeof(...)` 或视图实例。例如在继承 `NotifyPropertyBase` 的宿主 ViewModel 中：

```csharp
private object _currentPage = new AccountViewModel();
public object CurrentPage
{
    get => _currentPage;
    set => SetProperty(ref _currentPage, value);
}
```

这里 `AccountView` 是应用提供的视图，`AccountViewModel` 可采用上文示例；宿主的 `DataContext` 为包含 `CurrentPage` 的 ViewModel。WPF 按内容类型选择模板，创建视图，并让它继承该内容实例作为 `DataContext`。视图内部绑定 `DisplayName`、`SaveCommand` 等属性和命令；业务编辑值通过绑定传递，无需由宿主按控件名称读取。

视图通常使用带公开无参构造函数的公开 `UserControl`，由 WPF 模板创建；此方法不会通过 DI 容器解析视图，也不会创建 ViewModel。需要依赖的 ViewModel 可先由容器解析，再赋给宿主属性。避免在模板视图的构造函数或 XAML 中重新设置运行时 `DataContext`，以免覆盖传入实例；设计期数据可使用 `d:DataContext`。

### 特定页面覆盖全局模板

全局映射提供默认显示方式。同一 ViewModel 类型在某个页面需要不同视图时，在该页面的资源中定义局部隐式模板，局部模板优先于应用级模板：

```xml
<UserControl x:Class="MyApp.Views.AccountHostView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="clr-namespace:MyApp.ViewModels"
             xmlns:views="clr-namespace:MyApp.Views">
    <UserControl.Resources>
        <DataTemplate DataType="{x:Type vm:AccountViewModel}">
            <views:AccountCompactView />
        </DataTemplate>
    </UserControl.Resources>
    <ContentControl Content="{Binding CurrentPage}" />
</UserControl>
```

示例中的命名空间和视图由业务项目提供。局部资源只影响其作用域，不修改其他页面的全局默认映射。当前 `AddViewTemplate` 没有指定局部资源字典的重载；再次调用它仍写入全局字典，同一视图模型类型重复注册会保留第一次映射，不能实现页面级覆盖。

同一宿主还需要按数据状态动态选择不同视图时，可显式使用 `DataTemplateSelector`。匹配异常时检查宿主绑定、运行时内容类型、局部模板以及显式 `ContentTemplate` / `ContentTemplateSelector` 设置。

### 注册开销与生命周期

注册只创建模板定义、`FrameworkElementFactory` 并添加资源，不会立即实例化对应视图或 ViewModel。因此通常可以在启动时集中注册，无需为了避免提前创建页面而把注册延迟到导航时。大量映射的具体耗时仍应按应用规模测量；不要把该机制当作所有页面的预加载。

视图创建、XAML 加载、绑定和布局主要发生在模板实际展示时。若启动时同时构造全部 ViewModel，构造函数中的数据加载或订阅会产生额外开销，应按业务需要创建上下文。注册和资源修改在 UI 线程进行，不要在每次页面切换或刷新时重复注册。

映射不提供页面实例缓存、导航历史、ViewModel 释放或业务生命周期管理，这些沿用应用自身方案。

## 撤销与重做

编辑会话的历史管理、属性和集合监听、自定义操作及生命周期见 [UndoRedoManager 使用说明](extendeds/UndoRedoManager.um)。
