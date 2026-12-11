using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
namespace VisionInspection;

public class InspectionVm : State, IDemo
{
    readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(2) }; int serial = 1042; bool live, overlay = true; double zoom = 1; string filter = "全部记录"; InspectionFrame selected;
    public ObservableCollection<InspectionFrame> Frames { get; } = [];
    public ICollectionView HistoryView { get; }
    public string[] Filters { get; } = ["全部记录", "仅 NG", "仅 OK"];
    public string Filter { get => filter; set { Set(ref filter, value); HistoryView.Refresh(); Changed(nameof(VisibleCount)); } }
    public int VisibleCount => HistoryView.Cast<object>().Count();
    public InspectionFrame Selected { get => selected; set { if (value == null || value == selected) return; Set(ref selected, value); Live = false; Changed(nameof(Frame)); Changed(nameof(Result)); Changed(nameof(Image)); Changed(nameof(DefectVisibility)); Changed(nameof(Measurements)); Changed(nameof(ViewMode)); } }
    public string Frame => Selected.Name + " · " + Selected.Time;
    public string Result => Selected.Verdict;
    public string ViewMode => Live ? "实时采集 / 每 2 秒" : "历史复核 / 画面已冻结";
    public bool Live { get => live; set { Set(ref live, value); Changed(nameof(LiveLabel)); Changed(nameof(ViewMode)); } }
    public string LiveLabel => Live ? "暂停采集" : "连续采集";
    public bool Overlay { get => overlay; set { Set(ref overlay, value); Changed(nameof(DefectVisibility)); } }
    public Visibility DefectVisibility => Overlay && Selected.Ng ? Visibility.Visible : Visibility.Collapsed;
    public double Zoom { get => zoom; set => Set(ref zoom, value); }
    public string Measurements => $@"外径  {Selected.Diameter:F2} mm   /   38.00 ± 0.05
内径  17.00 mm   /   17.00 ± 0.03
划伤  {Selected.Scratch:F1} mm   /   ≤ 1.0 mm";
    public ImageSource Image => SampleDrawing.Create(Selected.Ng);
    public ICommand Capture { get; }
    public ICommand ToggleLive { get; }
    public ICommand Fit { get; }
    public InspectionVm() { for (int i = 0; i < 18; i++) Frames.Add(new(1042 - i, $"14:32:{(42 - i * 2):D2}", i % 4 == 0, 38.01 + i % 3 * .01, i % 4 == 0 ? 2.4 : 0)); selected = Frames[0]; HistoryView = CollectionViewSource.GetDefaultView(Frames); HistoryView.Filter = o => Filter == "全部记录" || (Filter == "仅 NG" ? ((InspectionFrame)o).Ng : !((InspectionFrame)o).Ng); Capture = new Command(() => Next()); ToggleLive = new Command(() => Live = !Live); Fit = new Command(() => Zoom = 1); timer.Tick += Tick; timer.Start(); }
    void Tick(object? s, EventArgs e) { if (Live) Next(); }
    void Next() { bool resume = Live; serial++; var ng = serial % 4 == 0; var frame = new InspectionFrame(serial, DateTime.Now.ToString("HH:mm:ss.fff"), ng, 38.02, ng ? 2.4 : 0); Frames.Insert(0, frame); if (Frames.Count > 100) Frames.RemoveAt(Frames.Count - 1); Filter = "全部记录"; Selected = frame; Live = resume; Changed(nameof(VisibleCount)); }
    public void Verify() { var old = Selected.Id; Capture.Execute(null); if (Selected.Id == old) throw new Exception("Capture"); Selected = Frames.First(f => f.Ng); if (!Result.Contains("NG")) throw new Exception("History verdict"); Filter = "仅 OK"; if (HistoryView.Cast<InspectionFrame>().Any(f => f.Ng)) throw new Exception("Filter"); Filter = "全部记录"; ToggleLive.Execute(null); Selected = Frames[2]; if (Live) throw new Exception("History must freeze"); Selected = Frames.First(f => f.Ng); }
    public void Dispose() { timer.Stop(); timer.Tick -= Tick; }
}
