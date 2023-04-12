using IctSKLEDCommon.Model;
using MahApps.Metro.IconPacks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;


namespace IctSKLEDCommon.Converter
{
    public class EventFigureType2Icon : IValueConverter
    {
        public double Thckness { get; set; } = 0.25;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            GeometryDrawing geo = new GeometryDrawing();

            geo.Brush = Brushes.White;
            geo.Pen = new Pen(geo.Brush, Thckness);

            EventFigureType type = (EventFigureType)value;

            if (type == EventFigureType.Picture)
                geo.Geometry = Geometry.Parse((new PackIconFeatherIcons { Kind = PackIconFeatherIconsKind.Image }).Data);
            else if (type == EventFigureType.Speed)
                geo.Geometry = Geometry.Parse((new PackIconIonicons { Kind = PackIconIoniconsKind.SpeedometeriOS }).Data);
            else if (type == EventFigureType.Speed2)
                geo.Geometry = Geometry.Parse((new PackIconIonicons { Kind = PackIconIoniconsKind.SpeedometeriOS }).Data);
            else if (type == EventFigureType.LicensePlate)
                geo.Geometry = Geometry.Parse((new PackIconMaterial { Kind = PackIconMaterialKind.CardText }).Data);
            else if (type == EventFigureType.LicensePlate2)
                geo.Geometry = Geometry.Parse((new PackIconMaterial { Kind = PackIconMaterialKind.CardText }).Data);
            else if (type == EventFigureType.Sound_dB)
                geo.Geometry = Geometry.Parse((new PackIconFeatherIcons { Kind = PackIconFeatherIconsKind.Volume }).Data);


            DrawingGroup group = new DrawingGroup { Children = { geo }/*, Transform = type == TreeItemType.Device ? new RotateTransform(0) : new RotateTransform(180)*/ };

            return new DrawingImage { Drawing = group };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
