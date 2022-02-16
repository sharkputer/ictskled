using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;

namespace IctSKLEDDisplay.EditShapeModel
{
    public class ESFigure : NodeViewModelBase
    {


        public ESFigure(string msg, int x, int y)
        {
            Position = new System.Windows.Point(x, y);

            Width = 100;
            Height = 100;
            Content = msg;
        }
    }
}
