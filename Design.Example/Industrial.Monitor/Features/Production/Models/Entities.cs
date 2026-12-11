using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
namespace IndustrialMonitor;

public record Station(string Number, string Name, string Status, string Cycle, string Output, string Detail);
public record Row(string Time, string Name, string Detail, string Status);
