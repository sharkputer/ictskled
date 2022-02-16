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
        public Style ImageStyle { get; set; }
        public Style TextStyle { get; set; }

        public override Style SelectStyle(object item, DependencyObject container)
        {
            if (item is ESFigure)
                return FigureStyle;
            else if (item is ESImage)
                return ImageStyle;
            else if (item is ESText)
                return TextStyle;
            return base.SelectStyle(item, container);
        }
    }
}
