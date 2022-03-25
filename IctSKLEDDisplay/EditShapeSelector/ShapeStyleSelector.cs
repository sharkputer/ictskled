using IctSKLEDDisplay.EditShapeModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace IctSKLEDDisplay.EditShapeSelector
{
    public class ShapeStyleSelector : StyleSelector
    {
        public Style FigureStyle { get; set; }
        public Style EventFigureStyle { get; set; }
        public Style ImageStyle { get; set; }
        public Style TextStyle { get; set; }
        public Style BackgroundAreaStyle { get; set; }

        public override Style SelectStyle(object item, DependencyObject container)
        {
            

            if (item.GetType() == typeof(ESFigure))
                return FigureStyle;
            else if (item.GetType() == typeof(ESEventFigure))
                return EventFigureStyle;
            else if (item.GetType() == typeof(ESImage))
                return ImageStyle;
            else if (item.GetType() == typeof(ESText))
                return TextStyle;
            else if (item.GetType() == typeof(ESBackgroundArea))
                return BackgroundAreaStyle;
            return base.SelectStyle(item, container);
        }
    }
}
