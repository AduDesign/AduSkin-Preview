using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.IO;
using IndustrialMonitor;
namespace IndustrialMonitor;

public partial class MainWindow : AduSkin.Controls.AduWindow
{
    public MainWindow() { InitializeComponent(); if (Environment.GetCommandLineArgs().Contains("--smoke")) { var listener = new System.Diagnostics.TextWriterTraceListener(new StreamWriter(Path.Combine(AppContext.BaseDirectory, "binding-check.log"), false)); System.Diagnostics.PresentationTraceSources.DataBindingSource.Listeners.Add(listener); System.Diagnostics.PresentationTraceSources.DataBindingSource.Switch.Level = System.Diagnostics.SourceLevels.Error; System.Diagnostics.Trace.AutoFlush = true; } if (Environment.GetCommandLineArgs().Contains("--compact")) { Width = 1180; Height = 850; } DataContext = new ProductionVm(); Closed += (_, _) => ((IDemo)DataContext).Dispose(); if (Environment.GetCommandLineArgs().Contains("--smoke")) Loaded += (_, _) => Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => { try { ((IDemo)DataContext).Verify();
                    var before = Application.Current.FindResource("Workspace.Chrome");
                    ToggleTheme(this, new RoutedEventArgs());
                    var after = Application.Current.FindResource("Workspace.Chrome");
                    if (ReferenceEquals(before, after)) throw new InvalidOperationException("Application palette did not change");
                    ToggleTheme(this, new RoutedEventArgs()); UpdateLayout(); System.Diagnostics.PresentationTraceSources.DataBindingSource.Flush(); var target = new RenderTargetBitmap((int)ActualWidth, (int)ActualHeight, 96, 96, PixelFormats.Pbgra32); target.Render(this); var encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(target)); using var stream = File.Create(Path.Combine(AppContext.BaseDirectory, Environment.GetCommandLineArgs().Contains("--dark") ? "preview-dark.png" : Environment.GetCommandLineArgs().Contains("--compact") ? "preview-compact.png" : "preview.png")); encoder.Save(stream); File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "smoke-result.txt"), "PASS: commands and WPF render"); } catch (Exception ex) { File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "smoke-result.txt"), ex.ToString()); Environment.ExitCode = 1; } finally { Close(); } })); }
    void ToggleTheme(object sender, RoutedEventArgs e) { var theme = AduSkin.AduSkinTheme.GetAduSkinTheme(); if (theme != null) { theme.ThemeType = theme.ThemeType == AduSkin.ThemeType.Light ? AduSkin.ThemeType.Dark : AduSkin.ThemeType.Light; ((App)Application.Current).ApplyPalette(theme.ThemeType == AduSkin.ThemeType.Dark); } }
}