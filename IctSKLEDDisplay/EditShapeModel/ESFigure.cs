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
    public class ESFigure : NodeViewModelBase
    {
        #region [ Prop ]

        public Action<Action, Action, string> AddDiagramUndoRedoService;

        SolidColorBrush _BackgroundColor = Brushes.Black;
        public SolidColorBrush BackgroundColor
        {
            get { return _BackgroundColor; }
            set
            {
                if(AddDiagramUndoRedoService != null && 
                    _BackgroundColor.Color != value.Color)
                {
                    var redo = value.Color.ToString();
                    var undo = _BackgroundColor.Color.ToString();

                    AddDiagramUndoRedoService(
                        () => {
                            _BackgroundColor = (SolidColorBrush)new BrushConverter().ConvertFrom(undo) ;
                            OnPropertyChanged("BackgroundColor");
                        }, () => {
                            _BackgroundColor = (SolidColorBrush)new BrushConverter().ConvertFrom(redo);
                            OnPropertyChanged("BackgroundColor");
                        }, "");
                }     
            }
        }

        double _BackgroundOpacity = 1.0;
        public double BackgroundOpacity
        {
            get { return _BackgroundOpacity; }
            set
            {
                if (AddDiagramUndoRedoService != null &&
                    _BackgroundOpacity != value)
                {
                    var redo = value;
                    var undo = _BackgroundOpacity;

                    AddDiagramUndoRedoService(
                        () => {
                            _BackgroundOpacity = undo;
                            OnPropertyChanged("BackgroundOpacity");
                        }, () => {
                            _BackgroundOpacity = redo;
                            OnPropertyChanged("BackgroundOpacity");
                        }, "");
                }
            }
        }

        double _StrokeThickness = 2;
        public double StrokeThickness
        {
            get { return _StrokeThickness; }
            set
            {
                if (AddDiagramUndoRedoService != null &&
                    _StrokeThickness != value)
                {
                    var redo = value;
                    var undo = _StrokeThickness;

                    AddDiagramUndoRedoService(
                        () => {
                            _StrokeThickness = undo;
                            OnPropertyChanged("StrokeThickness");
                        }, () => {
                            _StrokeThickness = redo;
                            OnPropertyChanged("StrokeThickness");
                        }, "");
                }
            }
        }

        SolidColorBrush _BorderBrushColor = Brushes.Yellow;
        public SolidColorBrush BorderBrushColor
        {
            get { return _BorderBrushColor; }
            set
            {
                if (AddDiagramUndoRedoService != null &&
                    _BorderBrushColor.Color != value.Color)
                {
                    var redo = value.Color.ToString();
                    var undo = _BorderBrushColor.Color.ToString();

                    AddDiagramUndoRedoService(
                        () => {
                            _BorderBrushColor = (SolidColorBrush)new BrushConverter().ConvertFrom(undo);
                            OnPropertyChanged("BorderBrushColor");
                        }, () => {
                            _BorderBrushColor = (SolidColorBrush)new BrushConverter().ConvertFrom(redo);
                            OnPropertyChanged("BorderBrushColor");
                        }, "");
                }
            }
        }

        double _BorderBrushOpacity = 1.0;
        public double BorderBrushOpacity
        {
            get { return _BorderBrushOpacity; }
            set
            {
                if (AddDiagramUndoRedoService != null &&
                    _BorderBrushOpacity != value)
                {
                    var redo = value;
                    var undo = _BorderBrushOpacity;

                    AddDiagramUndoRedoService(
                        () => {
                            _BorderBrushOpacity = undo;
                            OnPropertyChanged("BorderBrushOpacity");
                        }, () => {
                            _BorderBrushOpacity = redo;
                            OnPropertyChanged("BorderBrushOpacity");
                        }, "");
                }
            }
        }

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

        Geometry _GeometryShape = null;
        public Geometry GeometryShape
        {
            get { return _GeometryShape; }
            set { _GeometryShape = value; OnPropertyChanged("GeometryShape"); }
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

            Serial.Add("BackgroundColor", BackgroundColor.Color.ToString());
            Serial.Add("BackgroundOpacity", BackgroundOpacity.ToString());
            Serial.Add("StrokeThickness", StrokeThickness.ToString());
            Serial.Add("BorderBrushColor", BorderBrushColor.Color.ToString());
            Serial.Add("BorderBrushOpacity", BorderBrushOpacity.ToString());
            Serial.Add("ZIndex", ZIndex.ToString());
            Serial.Add("GeometryShape", GeometryShape.ToString());
            Serial.Add("ESType", this.GetType().ToString());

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

            _BackgroundColor = (SolidColorBrush)new BrushConverter().ConvertFrom(info["BackgroundColor"].ToString());
            _BackgroundOpacity = double.Parse(info["BackgroundOpacity"].ToString());
            _StrokeThickness = double.Parse(info["StrokeThickness"].ToString());
            _BorderBrushColor = (SolidColorBrush)new BrushConverter().ConvertFrom(info["BorderBrushColor"].ToString());
            _BorderBrushOpacity = double.Parse(info["BorderBrushOpacity"].ToString());
            _GeometryShape = Geometry.Parse(info["GeometryShape"].ToString());
        }

        public virtual void Deserialize(JObject info)
        {
            double X = double.Parse(info["X"].ToString());
            double Y = double.Parse(info["Y"].ToString());
            Position = new System.Windows.Point(X, Y);
            Width = double.Parse(info["Width"].ToString());
            Height = double.Parse(info["Height"].ToString());
            _ZIndex = int.Parse(info["ZIndex"].ToString());

            _BackgroundColor = (SolidColorBrush)new BrushConverter().ConvertFrom(info["BackgroundColor"].ToString());
            _BackgroundOpacity = double.Parse(info["BackgroundOpacity"].ToString());
            _StrokeThickness = double.Parse(info["StrokeThickness"].ToString());
            _BorderBrushColor = (SolidColorBrush)new BrushConverter().ConvertFrom(info["BorderBrushColor"].ToString());
            _BorderBrushOpacity = double.Parse(info["BorderBrushOpacity"].ToString());
            _GeometryShape = Geometry.Parse(info["GeometryShape"].ToString());
        }

        #endregion


        public ESFigure(Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESFigure(SerializationInfo info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            Deserialize(info);
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESFigure(JObject info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            Deserialize(info);
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESFigure()
        {

        }
    }
}
