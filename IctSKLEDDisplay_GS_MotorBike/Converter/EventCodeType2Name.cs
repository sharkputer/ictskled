using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using IctSKLEDDisplay.Model.EventInfo;

namespace IctSKLEDDisplay.Converter
{
    public class EventCodeType2Name : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Data.RequestInfo.GetEventCodeToName((Data.RequestInfo.EventCodeType)value) ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
