using System.Windows;
using System.Windows.Media;
namespace IndustrialMonitor;

public partial class App : Application
{
    public void ApplyPalette(bool dark)
    {
        // The icon and accessible name describe the theme the button will activate.
        Resources["ThemeSwitchIcon"] = Geometry.Parse(dark
            ? "M12,8 A4,4 0 1 1 12,16 A4,4 0 1 1 12,8 M12,2 V5 M12,19 V22 M2,12 H5 M19,12 H22 M5,5 L7,7 M17,17 L19,19 M5,19 L7,17 M17,7 L19,5"
            : "M20,15 A8.5,8.5 0 0 1 9,4 A8.5,8.5 0 1 0 20,15 Z");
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
