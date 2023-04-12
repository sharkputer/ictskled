using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace IctSKLEDDisplay.Converter
{
    public class Null2Visibility : IValueConverter
    {
        object val = null;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            val = value;

            if (value == null)
                return Visibility.Hidden;
            else
                return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return val;
        }
    }
}
