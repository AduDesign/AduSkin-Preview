using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
namespace VisionInspection;

public static class SampleDrawing
{
    public static DrawingImage Create(bool scratch)
    {
        var group = new DrawingGroup(); using (var dc = group.Open())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(23, 29, 38)), null, new Rect(0, 0, 760, 480));
            var brush = new RadialGradientBrush(); brush.GradientStops.Add(new(Color.FromRgb(221, 226, 230), 0)); brush.GradientStops.Add(new(Color.FromRgb(112, 127, 139), .65)); brush.GradientStops.Add(new(Color.FromRgb(198, 208, 215), .84)); brush.GradientStops.Add(new(Color.FromRgb(78, 92, 103), 1));
            dc.DrawEllipse(brush, new Pen(Brushes.LightGray, 2), new Point(380, 240), 190, 190); dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(23, 29, 38)), new Pen(Brushes.SlateGray, 10), new Point(380, 240), 85, 85);
            for (int i = 0; i < 32; i++) { double a = i * Math.PI / 16; var c = new Point(380 + 159 * Math.Cos(a), 240 + 159 * Math.Sin(a)); dc.DrawEllipse(null, new Pen(new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)), 1), c, 12, 12); }
            if (scratch) { var geometry = Geometry.Parse("M 487,126 L 508,150 496,165 515,181"); dc.DrawGeometry(null, new Pen(Brushes.DarkSlateGray, 3), geometry); }
        }
        var image = new DrawingImage(group); image.Freeze(); return image;
    }
}
