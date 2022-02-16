using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;
using MahApps.Metro.IconPacks;

namespace IctSKLEDDisplay.Converter
{
    public class LogInOut2PackIcon : IValueConverter
    {
        public LogInOut2PackIcon()
        {

        }

        public double Thckness { get; set; } = 0.25;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            GeometryDrawing geo = new GeometryDrawing();

            geo.Brush = Brushes.White;
            geo.Pen = new Pen(geo.Brush, Thckness);

            bool IsLogin = (bool)value;

            if (IsLogin)
                geo.Geometry = Geometry.Parse((new PackIconOcticons { Kind = PackIconOcticonsKind.SignOut }).Data);
            else
                geo.Geometry = Geometry.Parse((new PackIconOcticons { Kind = PackIconOcticonsKind.SignIn }).Data);;

            DrawingGroup group = new DrawingGroup { Children = { geo } };

            return new DrawingImage { Drawing = group };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
