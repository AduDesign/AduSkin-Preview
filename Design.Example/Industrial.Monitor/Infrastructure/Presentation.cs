using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
namespace IndustrialMonitor;

public class Command(Action execute, Func<bool>? allowed = null) : ICommand
{
    public bool CanExecute(object? p) => allowed?.Invoke() ?? true; public void Execute(object? p) => execute();
    public event EventHandler? CanExecuteChanged { add { CommandManager.RequerySuggested += value; } remove { CommandManager.RequerySuggested -= value; } }
}
public class State : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void Changed([CallerMemberName] string? n = null) => PropertyChanged?.Invoke(this, new(n));
    protected void Set<T>(ref T field, T value, [CallerMemberName] string? n = null) { field = value; Changed(n); CommandManager.InvalidateRequerySuggested(); }
}
public interface IDemo : IDisposable { void Verify(); }
