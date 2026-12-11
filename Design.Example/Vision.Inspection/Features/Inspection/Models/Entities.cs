using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
namespace VisionInspection;

public record InspectionFrame(int Id, string Time, bool Ng, double Diameter, double Scratch) { public string Name => $"PART-{Id:D6}"; public string Verdict => Ng ? "NG / 不合格" : "OK / 合格"; public string Reason => Ng ? "表面划伤超限" : "全部检测项通过"; }
