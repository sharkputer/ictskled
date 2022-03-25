using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Telerik.Windows.Controls.Diagrams;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using Telerik.Windows.Diagrams.Core;

namespace IctSKLEDDisplay.EditShapeModel
{
    public class ESBackgroundArea : ESFigure
    {
        #region [ Serialize / Deserialize ]

        public override Dictionary<string, string> Serialize()
        {
            Dictionary<string, string> Serial = base.Serialize();

            return Serial;
        }

        public override void Deserialize(SerializationInfo info)
        {
            base.Deserialize(info);
        }

        public override void Deserialize(JObject info)
        {
            base.Deserialize(info);
        }

        #endregion

        public ESBackgroundArea(SerializationInfo info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            Deserialize(info);
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESBackgroundArea(JObject info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            Deserialize(info);

            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESBackgroundArea(Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            //Position = new System.Windows.Point(0, 0);
            //Width = 288;
            //Height = 96;

            //BackgroundColor = Brushes.Black;
            //StrokeThickness = 5;
            //BorderBrushColor = Brushes.Yellow;

            //GeometryShape = ShapeFactory.GetShapeGeometry(CommonShapeType.RectangleShape);

            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }
    }
}
