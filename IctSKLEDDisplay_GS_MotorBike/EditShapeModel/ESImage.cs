using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using Telerik.Windows.Diagrams.Core;

namespace IctSKLEDDisplay.EditShapeModel
{
    public class ESImage : NodeViewModelBase
    {
        #region [ Prop ]

        public Action<Action, Action, string> AddDiagramUndoRedoService;

        int _ZIndex = 0;
        public int ZIndex
        {
            get { return _ZIndex; }
            set
            {
                if (AddDiagramUndoRedoService != null &&
                    _ZIndex != value)
                {
                    var redo = value;
                    var undo = _ZIndex;

                    AddDiagramUndoRedoService(
                        () => {
                            _ZIndex = undo;
                            OnPropertyChanged("ZIndex");
                        }, () => {
                            _ZIndex = redo;
                            OnPropertyChanged("ZIndex");
                        }, "");
                }
            }
        }

        string _ImageBase64 = "";
        public string ImageBase64
        {
            get { return _ImageBase64; }
            set { _ImageBase64 = value; OnPropertyChanged("ImageBase64"); }
        }


        #endregion

        #region [ Serialize / Deserialize ]

        public virtual Dictionary<string, string> Serialize()
        {
            Dictionary<string, string> Serial = new Dictionary<string, string>();

            Serial.Add("X", Position.X.ToString());
            Serial.Add("Y", Position.Y.ToString());
            Serial.Add("Width", Width.ToString());
            Serial.Add("Height", Height.ToString());
            Serial.Add("RotationAngle", RotationAngle.ToString());

            Serial.Add("ZIndex", ZIndex.ToString());
            Serial.Add("ESType", this.GetType().ToString());
            Serial.Add("ImageBase64", ImageBase64);

            return Serial;
        }

        public virtual void Deserialize(SerializationInfo info)
        {
            double X = double.Parse(info["X"].ToString());
            double Y = double.Parse(info["Y"].ToString());
            Position = new System.Windows.Point(X, Y);
            Width = double.Parse(info["Width"].ToString());
            Height = double.Parse(info["Height"].ToString());
            _ZIndex = int.Parse(info["ZIndex"].ToString());
            _ImageBase64 = info["ImageBase64"].ToString();
        }

        public virtual void Deserialize(JObject info)
        {
            double X = double.Parse(info["X"].ToString());
            double Y = double.Parse(info["Y"].ToString());
            Position = new System.Windows.Point(X, Y);
            Width = double.Parse(info["Width"].ToString());
            Height = double.Parse(info["Height"].ToString());
            _ZIndex = int.Parse(info["ZIndex"].ToString());
            _ImageBase64 = info["ImageBase64"].ToString();
        }

        #endregion

        public ESImage(Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESImage(SerializationInfo info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            Deserialize(info);
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESImage(JObject info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            Deserialize(info);
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }
    }
}
