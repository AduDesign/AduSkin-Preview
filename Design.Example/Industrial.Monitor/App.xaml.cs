using System.Windows;
using System.Windows.Media;
namespace IndustrialMonitor;

public partial class App : Application
{
    public void ApplyPalette(bool dark)
    {
        Resources["IsDarkTheme"] = dark;
        Resources["ThemeSwitchLabel"] = dark ? "切换到浅色主题" : "切换到深色主题";

        var dictionaries = Resources.MergedDictionaries;
        dictionaries[dictionaries.Count - 1] = new ResourceDictionary { Source = new Uri($"Resources/{(dark ? "Dark" : "Light")}.xaml", UriKind.Relative) };
    }
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        AduSkin.AduSkinTheme.SetPrimaryColor((Color)ColorConverter.ConvertFromString("#46534D"));
        bool dark = false;
        if (e.Args.Contains("--dark")) dark = true;
        if (e.Args.Contains("--light")) dark = false;
        AduSkin.AduSkinTheme.GetAduSkinTheme()!.ThemeType = dark ? AduSkin.ThemeType.Dark : AduSkin.ThemeType.Light;
        ApplyPalette(dark);
    }
}
