using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
namespace IndustrialMonitor;

public class ProductionVm : State, IDemo
{

    readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(2) };
    bool running; int count = 12480; string alarm = "气源压力偏低 · 0.42 MPa · 尚未确认";
    public bool Running { get => running; set { Set(ref running, value); Changed(nameof(RunLabel)); } }
    public string RunLabel => Running ? "运行中" : "已暂停";
    public int Count { get => count; set => Set(ref count, value); }
    public string Alarm { get => alarm; set => Set(ref alarm, value); }
    public ObservableCollection<Row> Events { get; } = [new("14:32:18", "气源压力", "当前 0.42 MPa / 下限 0.45 MPa", "待确认"), new("14:30:00", "批次切换", "BATCH-20261210-08", "完成"), new("14:28:36", "相机心跳", "CAM-01 通讯恢复", "完成")];
    public ICommand Start { get; }
    public ICommand Pause { get; }
    public ICommand Ack { get; }

    void Tick(object? s, EventArgs e) { if (Running) Count += 3; }
    void VerifyOperations() { Start.Execute(null); if (!Running) throw new Exception("Start failed"); Pause.Execute(null); if (Running) throw new Exception("Pause failed"); Ack.Execute(null); if (!Alarm.Contains("已确认")) throw new Exception("Ack failed"); }
    public void Dispose() { timer.Stop(); timer.Tick -= Tick; }


    public string[] Orders { get; } = ["MO-261210-008 / 精密轴承 A17", "MO-261210-009 / 精密轴承 B24"];
    string order = "MO-261210-008 / 精密轴承 A17";
    public string Order { get => order; set { if (Running) { Changed(); return; } Set(ref order, value); Changed(nameof(Target)); Changed(nameof(Progress)); } }
    public int Target => Order.Contains("008") ? 18000 : 24000;
    public double Progress => Math.Min(100, 100.0 * Count / Target);
    public ObservableCollection<Station> Stations { get; } = [new("01", "自动上料", "就绪", "2.1 s", "12,492 件", "料盘余量 68% · 夹爪复位正常"), new("02", "伺服装配", "就绪", "2.3 s", "12,486 件", "扭矩 1.82 N·m · 位移 12.04 mm"), new("03", "视觉检测", "注意", "2.4 s", "12,480 件", "气源压力 0.42 MPa · 下限 0.45 MPa"), new("04", "分拣下料", "就绪", "2.0 s", "12,480 件", "良品通道畅通 · NG 料箱余量 82%")];
    Station station;
    public Station SelectedStation { get => station; set { if (value != null) Set(ref station, value); } }
    public ObservableCollection<Row> Queue { get; } = [new("进行中", "MO-261210-008", "精密轴承 A17 / 18,000 件", "班次 A"), new("待生产", "MO-261210-009", "精密轴承 B24 / 24,000 件", "班次 B"), new("已完成", "MO-261210-007", "精密轴承 A17 / 12,000 件", "已入库")];
    public string Clock { get; private set; } = DateTime.Now.ToString("HH:mm:ss");
    public ProductionVm() { Start = new Command(() => Running = true, () => !Running); Pause = new Command(() => Running = false, () => Running); Ack = new Command(() => { Alarm = "气源压力偏低 · 已确认，等待压力恢复"; Events.Insert(0, new(DateTime.Now.ToString("HH:mm:ss"), "操作确认", "确认不代表故障解除", "已确认")); }, () => !Alarm.Contains("已确认")); timer.Tick += Tick; timer.Start(); station = Stations[2]; PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Count)) Changed(nameof(Progress)); }; }
    public void Verify() { VerifyOperations(); SelectedStation = Stations[0]; if (!SelectedStation.Detail.Contains("夹爪")) throw new Exception("Station selection"); var before = Target; Order = Orders[1]; if (Target == before) throw new Exception("Order selection"); Order = Orders[0]; SelectedStation = Stations[2]; }

}
