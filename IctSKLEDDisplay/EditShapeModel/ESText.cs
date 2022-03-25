using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls.Diagrams;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using Telerik.Windows.Diagrams.Core;
using static IctSkCommon.Display.Font;

namespace IctSKLEDDisplay.EditShapeModel
{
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
}
