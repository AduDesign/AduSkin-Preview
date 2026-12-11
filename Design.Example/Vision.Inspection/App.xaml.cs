using System.Windows;
using System.Windows.Media;
namespace VisionInspection;

public partial class App : Application
{
    public void ApplyPalette(bool dark)
    {
        var dictionaries = Resources.MergedDictionaries;
        dictionaries[dictionaries.Count - 1] = new ResourceDictionary { Source = new Uri($"Resources/{(dark ? "Dark" : "Light")}.xaml", UriKind.Relative) };
    }
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        AduSkin.AduSkinTheme.SetPrimaryColor((Color)ColorConverter.ConvertFromString("#626C76"));
        bool dark = true;
        if (e.Args.Contains("--dark")) dark = true;
        if (e.Args.Contains("--light")) dark = false;
        AduSkin.AduSkinTheme.GetAduSkinTheme()!.ThemeType = dark ? AduSkin.ThemeType.Dark : AduSkin.ThemeType.Light;
        ApplyPalette(dark);
    }
}
