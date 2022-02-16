using IctSKLEDController.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;
using MahApps.Metro.IconPacks;

namespace IctSKLEDController.Converter
{
    public class TreeItemType2PackIcon : IValueConverter
    {
        public TreeItemType2PackIcon()
        {

        }
        


        public double Thckness { get; set; } = 0.25;


        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            GeometryDrawing geo = new GeometryDrawing();

            geo.Brush = Brushes.White;
            geo.Pen = new Pen(geo.Brush, Thckness);

            TreeItemType type = (TreeItemType)value;

            if (type == TreeItemType.Device)
                geo.Geometry = Geometry.Parse((new PackIconMaterial { Kind = PackIconMaterialKind.SignRealEstate }).Data);
            else if (type == TreeItemType.Site)
                geo.Geometry = Geometry.Parse((new PackIconRemixIcon { Kind = PackIconRemixIconKind.RoadMapLine}).Data);
            else if (type == TreeItemType.Group)
                geo.Geometry = Geometry.Parse((new PackIconVaadinIcons { Kind = PackIconVaadinIconsKind.Sitemap}).Data);
            else if (type == TreeItemType.User)
                geo.Geometry = Geometry.Parse((new PackIconRemixIcon { Kind = PackIconRemixIconKind.ContactsFill }).Data);
            else
                geo.Geometry = Geometry.Parse((new PackIconBootstrapIcons { Kind = PackIconBootstrapIconsKind.QuestionDiamond}).Data);

            DrawingGroup group = new DrawingGroup { Children = { geo }, Transform = type == TreeItemType.Device ? new RotateTransform(0) : new RotateTransform(180) };

            return new DrawingImage { Drawing = group };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
