using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using static IctSKLEDController.ViewModel.SetDeviceWinViewModel;

namespace IctSKLEDController.Converter
{
    public class LEDSignList2String : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            List<LEDSign> LEDSigns = (List<LEDSign>)value;
            string separator = (string)parameter;

            string Ret = "";
            foreach (LEDSign sign in LEDSigns)
            {
                Ret += $"{sign.IndexStr} {separator} ";
            }

            if (Ret.Length != 0) 
                Ret = Ret.Substring(0, Ret.Length - separator.Length - 2);

            return Ret;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
