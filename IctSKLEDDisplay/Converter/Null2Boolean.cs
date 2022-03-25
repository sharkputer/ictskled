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
    public class Null2Boolean : IValueConverter
    {
        public bool IsInverted = true;
        object val = null;


        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            val = value;

            if (IsInverted)
            {
                if (value == null)
                    return true;
                else
                    return false;
            }
            else
            {
                if (value == null)
                    return false;
                else
                    return true;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return val;
        }
    }
}
