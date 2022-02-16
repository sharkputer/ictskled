using IctSKLEDController.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace IctSKLEDController.Converter
{
    public class TreeItemType2Image : IValueConverter
    {
        public TreeItemType2Image()
        {

        }

        public object NoneContent { get; set; }
        public object GroupContent { get; set; }
        public object SiteContent { get; set; }
        public object DeviceContent { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return NoneContent;

            TreeItemType type = (TreeItemType)value;

            if (type == TreeItemType.Device)
                return DeviceContent;
            else if (type == TreeItemType.Site)
                return SiteContent;
            else if (type == TreeItemType.Group)
                return GroupContent;
            else
                return NoneContent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
