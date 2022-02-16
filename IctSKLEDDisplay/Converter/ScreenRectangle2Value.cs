using IctSKLEDDisplay.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace IctSKLEDDisplay.Converter
{
    public class ScreenRectangle2Value : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            ScreenRectangle ScreenRect = (ScreenRectangle)value;

            string param = parameter.ToString();

            if (param == "X")
            {
                return ScreenRect.ScreenRect.X;
            }
            else if (param == "Y")
            {
                return ScreenRect.ScreenRect.Y;
            }
            else if (param == "XYString")
            {
                return $"({ScreenRect.ScreenRect.X}, {ScreenRect.ScreenRect.Y})";
            }
            else if (param == "Width")
            {
                return ScreenRect.ScreenRect.Width;
            }
            else if (param == "Height")
            {
                return ScreenRect.ScreenRect.Height;
            }
            else if (param == "WHString")
            {
                return $"({ScreenRect.ScreenRect.Width} X {ScreenRect.ScreenRect.Height})";
            }
            else if (param == "MonitorIndex")
            {
                return ScreenRect.MonitorIndex;
            }
            else if (param == "MX")
            {
                return ScreenRect.MonitorRect.X + ScreenRect.ScreenRect.X;
            }
            else if (param == "MY")
            {
                return ScreenRect.MonitorRect.Y + ScreenRect.ScreenRect.Y;
            }
            else
            {
                return "";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value;
        }
    }
}
