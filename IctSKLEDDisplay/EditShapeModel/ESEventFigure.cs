using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Diagrams.Core;
using IctSKLEDDisplay.Model.EventInfo;
using Telerik.Windows.Controls.Diagrams;
using IctSKLEDCommon.Model;

namespace IctSKLEDDisplay.EditShapeModel
{
    public class ESEventFigure : ESText
    {
        #region [ Prop ]

        EventFigureType _EventType = EventFigureType.Picture;
        public EventFigureType EventType
        {
            get { return _EventType; }
            set { _EventType = value; OnPropertyChanged("EventType"); }
        }

        #endregion

        #region [ Serialize / Deserialize ]

        public override Dictionary<string, string> Serialize()
        {
            Dictionary<string, string> Serial = base.Serialize();
            Serial.Add("EventType", EventType.ToString());

            return Serial;
        }

        public override void Deserialize(SerializationInfo info)
        {
            base.Deserialize(info);

            _EventType = (EventFigureType)Enum.Parse(typeof(EventFigureType), info["EventType"].ToString());
        }

        public override void Deserialize(JObject info)
        {
            base.Deserialize(info);
            _EventType = (EventFigureType)Enum.Parse(typeof(EventFigureType), info["EventType"].ToString());
        }

        #endregion

        public ESEventFigure(SerializationInfo info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            Deserialize(info);
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESEventFigure(JObject info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            Deserialize(info);
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESEventFigure(Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            GeometryShape = ShapeFactory.GetShapeGeometry(CommonShapeType.RectangleShape);
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }
    }
}
