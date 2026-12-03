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

## 撤销与重做

编辑会话的历史管理、属性和集合监听、自定义操作及生命周期见 [UndoRedoManager 使用说明](extendeds/UndoRedoManager.um)。
