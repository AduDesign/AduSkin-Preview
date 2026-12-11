using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
namespace DeviceStudio;

public class ConfigurationVm : State, IDemo
{
    public Camera[] Devices { get; } = [new("CAM-01 / 顶部检测", "192.168.1.108", "MV-261210-01"), new("CAM-02 / 侧面检测", "192.168.1.109", "MV-261210-02"), new("CAM-03 / 尺寸复核", "192.168.1.110", "MV-261210-03")];
    readonly Dictionary<string, (double Exposure, double Gain, string Trigger)> saved = [];
    Camera device; string exposure = "2500", gain = "1.2", trigger = "软件触发", message = "参数已同步。", logFilter = "全部日志"; bool connected = true;
    public Camera SelectedDevice { get => device; set { if (value == null || value == device) return; if (Dirty) { Message = "当前设备有未下发修改，请先写入或回读后再切换。"; System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() => Changed(nameof(SelectedDevice)))); return; } Set(ref device, value); Connected = false; Load(); Log("INFO", "切换设备，请建立连接"); } }
    public string[] Triggers { get; } = ["软件触发", "硬件触发 / Line 0", "连续采集"];
    public string Exposure { get => exposure; set { Set(ref exposure, value); Changed(nameof(Dirty)); Changed(nameof(EditStatus)); } }
    public string Gain { get => gain; set { Set(ref gain, value); Changed(nameof(Dirty)); Changed(nameof(EditStatus)); } }
    public string Trigger { get => trigger; set { Set(ref trigger, value); Changed(nameof(Dirty)); Changed(nameof(EditStatus)); } }
    public bool Dirty => Exposure != saved[device.Serial].Exposure.ToString() || Gain != saved[device.Serial].Gain.ToString() || Trigger != saved[device.Serial].Trigger;
    public string EditStatus => Dirty ? "有未下发修改" : "编辑值与设备回读一致";
    public string Readback => $"{saved[device.Serial].Exposure} μs  /  {saved[device.Serial].Gain} dB";
    public bool Connected { get => connected; set { Set(ref connected, value); Changed(nameof(Connection)); Changed(nameof(ConnectLabel)); } }
    public string Connection => Connected ? "已连接 / GigE / 模拟" : "已断开 / 回读值已过期";
    public string ConnectLabel => Connected ? "断开连接" : "连接设备";
    public string Message { get => message; set => Set(ref message, value); }
    public string[] LogFilters { get; } = ["全部日志", "仅 ERROR"];
    public string LogFilter { get => logFilter; set { Set(ref logFilter, value); LogView.Refresh(); } }
    public ObservableCollection<Row> Logs { get; } = []; public ICollectionView LogView { get; }
    public ImageSource Image => SampleDrawing.Create(false);
    public ICommand Connect { get; }
    public ICommand Write { get; }
    public ICommand Read { get; }
    public ICommand Preset { get; }
    public ICommand TestCapture { get; }
    void Log(string level, string detail) { Logs.Insert(0, new(DateTime.Now.ToString("HH:mm:ss"), level, detail, "本地")); if (Logs.Count > 80) Logs.RemoveAt(Logs.Count - 1); }
    void Load() { var s = saved[device.Serial]; Exposure = s.Exposure.ToString(); Gain = s.Gain.ToString(); Trigger = s.Trigger; Changed(nameof(Readback)); Changed(nameof(Dirty)); Changed(nameof(EditStatus)); }
    public ConfigurationVm() { device = Devices[0]; foreach (var d in Devices) saved[d.Serial] = (2500, 1.2, "软件触发"); LogView = CollectionViewSource.GetDefaultView(Logs); LogView.Filter = o => LogFilter == "全部日志" || ((Row)o).Name == "ERROR"; Connect = new Command(() => { Connected = !Connected; Message = Connection; Log("LINK", Message); }); Read = new Command(() => { Load(); Message = "参数已回读，未下发修改已丢弃。"; Log("READ", Message); }, () => Connected); Write = new Command(() => { if (!double.TryParse(Exposure, out var e) || !double.IsFinite(e) || e < 100 || e > 100000 || !double.TryParse(Gain, out var g) || !double.IsFinite(g) || g < 0 || g > 24) { Message = "参数错误：曝光 100–100000 μs；增益 0–24 dB。"; Log("ERROR", Message); return; } saved[device.Serial] = (e, g, Trigger); Load(); Message = "参数写入并回读成功。"; Log("WRITE", Readback); }, () => Connected && Dirty); Preset = new Command(() => { Exposure = "1200"; Gain = "2.4"; Trigger = "硬件触发 / Line 0"; Message = "已加载高速检测预设，尚未下发。"; }); TestCapture = new Command(() => { Message = "单帧采集成功 / 2448 × 2048 / 18.6 ms（模拟）"; Log("FRAME", Message); }, () => Connected); Log("LINK", "CAM-01 已连接 / 1000 Mbps"); Log("READ", "参数已同步 / UserSet 1"); Log("INFO", "心跳 1000 ms / 丢包 0 / 接收 2384 帧"); }
    public void Verify() { Exposure = "invalid"; Write.Execute(null); if (!Message.Contains("错误")) throw new Exception("Validation"); Exposure = "3200"; Write.Execute(null); if (Dirty || !Readback.Contains("3200")) throw new Exception("Readback"); SelectedDevice = Devices[1]; if (Connected) throw new Exception("Switch connection"); Connect.Execute(null); if (!Exposure.Contains("2500")) throw new Exception("Per-device settings"); Preset.Execute(null); var current = SelectedDevice; SelectedDevice = Devices[2]; if (SelectedDevice != current) throw new Exception("Dirty switch"); Read.Execute(null); LogFilter = "仅 ERROR"; if (LogView.Cast<Row>().Any(r => r.Name != "ERROR")) throw new Exception("Log filter"); LogFilter = "全部日志"; }
    public void Dispose() { }
}
