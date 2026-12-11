using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
namespace DeviceStudio;

public record Camera(string Name, string Address, string Serial);
public record Row(string Time, string Name, string Detail, string Status);
