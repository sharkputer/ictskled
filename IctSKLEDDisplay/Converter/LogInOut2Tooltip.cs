using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace IctSKLEDDisplay.Converter
{
    public class LogInOut2Tooltip : IValueConverter
    {
        public LogInOut2Tooltip()
        {

        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool IsLogin = (bool)value;

            string Tooltip = "";

            if (IsLogin)
                Tooltip = "로그아웃";
            else
                Tooltip = "로그인";

            return Tooltip;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
