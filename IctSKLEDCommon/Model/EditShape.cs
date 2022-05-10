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

namespace IctSKLEDCommon.Model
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
                if (AddDiagramUndoRedoService != null &&
                    _BackgroundColor.Color != value.Color)
                {
                    var redo = value.Color.ToString();
                    var undo = _BackgroundColor.Color.ToString();

                    AddDiagramUndoRedoService(
                        () =>
                        {
                            _BackgroundColor = (SolidColorBrush)new BrushConverter().ConvertFrom(undo);
                            OnPropertyChanged("BackgroundColor");
                        }, () =>
                        {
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
                        () =>
                        {
                            _BackgroundOpacity = undo;
                            OnPropertyChanged("BackgroundOpacity");
                        }, () =>
                        {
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
                        () =>
                        {
                            _StrokeThickness = undo;
                            OnPropertyChanged("StrokeThickness");
                        }, () =>
                        {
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
                        () =>
                        {
                            _BorderBrushColor = (SolidColorBrush)new BrushConverter().ConvertFrom(undo);
                            OnPropertyChanged("BorderBrushColor");
                        }, () =>
                        {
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
                        () =>
                        {
                            _BorderBrushOpacity = undo;
                            OnPropertyChanged("BorderBrushOpacity");
                        }, () =>
                        {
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
                        () =>
                        {
                            _ZIndex = undo;
                            OnPropertyChanged("ZIndex");
                        }, () =>
                        {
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

    public class ESText : ESFigure
    {
        #region [ Prop ]

        string _FontFamily = "굴림";
        public string FontFamily
        {
            get { return _FontFamily; }
            set
            {
                if (AddDiagramUndoRedoService != null &&
                    _FontFamily != value &&
                    value != null)
                {
                    var redo = value;
                    var undo = _FontFamily;

                    AddDiagramUndoRedoService(
                        () => {
                            _FontFamily = undo;
                            OnPropertyChanged("FontFamily");
                        }, () => {
                            _FontFamily = redo;
                            OnPropertyChanged("FontFamily");
                        }, "");
                }
            }
        }

        string _FontWeight = "보통";
        public string FontWeight
        {
            get { return _FontWeight; }
            set
            {
                if (AddDiagramUndoRedoService != null &&
                    _FontWeight != value)
                {
                    var redo = value;
                    var undo = _FontWeight;

                    AddDiagramUndoRedoService(
                        () => {
                            _FontWeight = undo;
                            OnPropertyChanged("FontWeight");
                        }, () => {
                            _FontWeight = redo;
                            OnPropertyChanged("FontWeight");
                        }, "");
                }
            }
        }

        double _FontSize = 10;
        public double FontSize
        {
            get { return _FontSize; }
            set
            {
                if (AddDiagramUndoRedoService != null &&
                    _FontSize != value)
                {
                    var redo = value;
                    var undo = _FontSize;

                    AddDiagramUndoRedoService(
                        () => {
                            _FontSize = undo;
                            OnPropertyChanged("FontSize");
                        }, () => {
                            _FontSize = redo;
                            OnPropertyChanged("FontSize");
                        }, "");
                }
            }
        }

        SolidColorBrush _TextColor = Brushes.White;
        public SolidColorBrush TextColor
        {
            get { return _TextColor; }
            set
            {
                if (AddDiagramUndoRedoService != null &&
                    _TextColor.Color != value.Color)
                {
                    var redo = value.Color.ToString();
                    var undo = _TextColor.Color.ToString();

                    AddDiagramUndoRedoService(
                        () => {
                            _TextColor = (SolidColorBrush)new BrushConverter().ConvertFrom(undo);
                            OnPropertyChanged("TextColor");
                        }, () => {
                            _TextColor = (SolidColorBrush)new BrushConverter().ConvertFrom(redo);
                            OnPropertyChanged("TextColor");
                        }, "");
                }
            }
        }

        string _Text = "글자를 입력해주세요";
        public string Text
        {
            get { return _Text; }
            set
            {
                if (AddDiagramUndoRedoService != null &&
                    _Text != value)
                {
                    var redo = value;
                    var undo = _Text;

                    AddDiagramUndoRedoService(
                        () => {
                            _Text = undo;
                            OnPropertyChanged("Text");
                        }, () => {
                            _Text = redo;
                            OnPropertyChanged("Text");
                        }, "");
                }
            }
        }

        #endregion

        #region [ Serialize / Deserialize ]

        public override Dictionary<string, string> Serialize()
        {
            Dictionary<string, string> Serial = base.Serialize();

            Serial.Add("FontFamily", FontFamily.ToString());
            Serial.Add("FontWeight", FontWeight.ToString());
            Serial.Add("FontSize", FontSize.ToString());
            Serial.Add("TextColor", TextColor.Color.ToString());
            Serial.Add("Text", Text.ToString());

            return Serial;
        }

        public override void Deserialize(SerializationInfo info)
        {
            base.Deserialize(info);

            _FontFamily = info["FontFamily"].ToString();
            _FontWeight = info["FontWeight"].ToString();
            _FontSize = double.Parse(info["FontSize"].ToString());
            _TextColor = (SolidColorBrush)new BrushConverter().ConvertFrom(info["TextColor"].ToString());
            _Text = info["Text"].ToString();
        }

        public override void Deserialize(JObject info)
        {
            base.Deserialize(info);

            _FontFamily = info["FontFamily"].ToString();
            _FontWeight = info["FontWeight"].ToString();
            _FontSize = double.Parse(info["FontSize"].ToString());
            _TextColor = (SolidColorBrush)new BrushConverter().ConvertFrom(info["TextColor"].ToString());
            _Text = info["Text"].ToString();
        }

        #endregion

        public ESText(SerializationInfo info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            Deserialize(info);
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESText(JObject info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            Deserialize(info);
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESText(Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            GeometryShape = ShapeFactory.GetShapeGeometry(CommonShapeType.RectangleShape);
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;
        }

        public ESText()
        {

        }
    }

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
