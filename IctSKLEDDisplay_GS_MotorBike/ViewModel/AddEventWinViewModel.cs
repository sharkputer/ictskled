using IctSkCommon;
using IctSkCommon.Dialog;
using Microsoft.Win32;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using Telerik.Windows.Controls.Diagrams;
using IctSKLEDDisplay.Model.EventInfo;
using IctSKLEDCommon.Model;
//using IctSKLEDDisplay.EditShapeModel;
using IctSKLEDDisplay.Window;

namespace IctSKLEDDisplay.ViewModel
{
    #region [ GrapSource ]

    public class GraphSource : ObservableGraphSourceBase<NodeViewModelBase, LinkViewModelBase<NodeViewModelBase>>
    {
        public ESBackgroundArea BackgroundArea = null;

        //public void Clear(Action<Action, Action, string> _AddDiagramUndoRedoService)
        //{
        //    base.Clear();

        //    BackgroundArea = new ESBackgroundArea(_AddDiagramUndoRedoService);
        //    AddNode(BackgroundArea);
        //}

        public JObject SerializeJson()
        {
            JObject json = new JObject();

            JArray nodearray = new JArray();

            foreach(NodeViewModelBase node in this.InternalItems)
            {
                JObject nodejs = new JObject();

                Dictionary<string, string> Serial = new Dictionary<string, string>();

                if (node.GetType() == typeof(ESBackgroundArea))
                    Serial = (node as ESBackgroundArea).Serialize();
                else if (node.GetType() == typeof(ESFigure))
                    Serial = (node as ESFigure).Serialize();
                else if (node.GetType() == typeof(ESImage))
                    Serial = (node as ESImage).Serialize();
                else if (node.GetType() == typeof(ESText))
                    Serial = (node as ESText).Serialize();
                else if (node.GetType() == typeof(ESEventFigure))
                    Serial = (node as ESEventFigure).Serialize();

                foreach (KeyValuePair<string, string> val in Serial)
                {
                    nodejs[val.Key] = val.Value;
                }

                nodearray.Add(nodejs);
            }

            json["Nodes"] = nodearray;
            return json;
        }

        public void DeserializeJson(JObject info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {
            Clear();

            if (info.ContainsKey("Nodes"))
            {
                JArray nodearray = JArray.Parse(info["Nodes"].ToString());

                foreach (JObject node in nodearray)
                {
                    if (node.ContainsKey("ESType")) 
                    {
                        string[] temp = node["ESType"].ToString().Split('.');
                        string ESType = temp[temp.Length - 1];

                        if (ESType == "ESBackgroundArea")
                        {
                            ESBackgroundArea bk = new ESBackgroundArea(node, _AddDiagramUndoRedoService);
                            BackgroundArea = bk;
                            AddNode(BackgroundArea);
                        }
                        else if (ESType == "ESFigure")
                            AddNode(new ESFigure(node, _AddDiagramUndoRedoService));
                        else if (ESType == "ESImage")
                            AddNode(new ESImage(node, _AddDiagramUndoRedoService));
                        else if (ESType == "ESText")
                            AddNode(new ESText(node, _AddDiagramUndoRedoService));
                        else if (ESType == "ESEventFigure")
                            AddNode(new ESEventFigure(node, _AddDiagramUndoRedoService));
                    }
                }
            }
        }


        public void SerializeNode(NodeViewModelBase node, Telerik.Windows.Diagrams.Core.SerializationInfo info)
        {            

            Dictionary<string, string> Serial = new Dictionary<string, string>();

            if (node.GetType() == typeof(ESBackgroundArea))
                Serial = (node as ESBackgroundArea).Serialize();
            else if (node.GetType() == typeof(ESFigure))
                Serial = (node as ESFigure).Serialize();
            else if (node.GetType() == typeof(ESImage))
                Serial = (node as ESImage).Serialize();
            else if (node.GetType() == typeof(ESText))
                Serial = (node as ESText).Serialize();

            foreach (KeyValuePair<string, string> val in Serial)
            {
                info[val.Key] = val.Value;
            }

            
        }

        public NodeViewModelBase DeserializeNode(Telerik.Windows.Diagrams.Core.IShape shape, Telerik.Windows.Diagrams.Core.SerializationInfo info, Action<Action, Action, string> _AddDiagramUndoRedoService)
        {

            if (info["ESType"] != null)
            {
                string[] temp = info["ESType"].ToString().Split('.');
                string ESType = temp[temp.Length - 1];

                if (ESType == "ESBackgroundArea")
                    return new ESBackgroundArea(info, _AddDiagramUndoRedoService);
                else if (ESType == "ESFigure")
                    return new ESFigure(info, _AddDiagramUndoRedoService);
                else if (ESType == "ESImage")
                    return new ESImage(info, _AddDiagramUndoRedoService);
                else if (ESType == "ESText")
                    return new ESText(info, _AddDiagramUndoRedoService);
            }

            return null;
        }
    }

    #endregion

    #region [ Illustrations ]

    public class Illustration :Notifier
    {
        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        Geometry _GeometryShape = null;
        public Geometry GeometryShape
        {
            get { return _GeometryShape; }
            set { _GeometryShape = value; OnPropertyChanged("GeometryShape"); }
        }
    }

    public class EventIllustration : Notifier
    {
        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        EventFigureType _EventType = EventFigureType.Picture;
        public EventFigureType EventType
        {
            get { return _EventType; }
            set { _EventType = value; OnPropertyChanged("EventType"); }
        }

        string _ToolTip = "";
        public string ToolTip
        {
            get { return _ToolTip; }
            set { _ToolTip = value; OnPropertyChanged("ToolTip"); }
        }
    }

    public static class IllustrationCollection
    {
        public static ObservableCollection<Illustration> GetIllustrationCollection()
        {
            ObservableCollection<Illustration> Illustrations = new ObservableCollection<Illustration>();

            foreach (KeyValuePair<CommonShapeType, Geometry> Common in ShapeFactory.CommonGeometries)
            {
                Illustration Illust = new Illustration();
                Illust.Name = Common.Key.ToString();
                Illust.GeometryShape = Common.Value;
                Illustrations.Add(Illust);
            }

            foreach (KeyValuePair<FlowChartShapeType, Geometry> Flowchart in ShapeFactory.FlowchartGeometries)
            {
                Illustration Illust = new Illustration();
                Illust.Name = Flowchart.Key.ToString();
                Illust.GeometryShape = Flowchart.Value;
                Illustrations.Add(Illust);
            }

            foreach (KeyValuePair<ArrowShapeType, Geometry> Arrow in ShapeFactory.ArrowGeometries)  
            {
                Illustration Illust = new Illustration();
                Illust.Name = Arrow.Key.ToString();
                Illust.GeometryShape = Arrow.Value;
                Illustrations.Add(Illust);
            }

            return Illustrations;
        }

        static string GetEventIllustrationToolTip(EventFigureType type)
        {
            string ToolTip = "";

            switch(type)
            {
                case EventFigureType.Picture:
                    {
                        ToolTip = "이미지 영역";
                        break;
                    }
                case EventFigureType.Speed:
                    {
                        ToolTip = "속도 영역";
                        break;
                    }
                case EventFigureType.Speed2:
                    {
                        ToolTip = "속도 영역2";
                        break;
                    }
                case EventFigureType.LicensePlate:
                    {
                        ToolTip = "번호판 영역";
                        break;
                    }
                case EventFigureType.LicensePlate2:
                    {
                        ToolTip = "번호판 영역2";
                        break;
                    }
                case EventFigureType.Sound_dB:
                    {
                        ToolTip = "사운드 (데시벨) 영역";
                        break;
                    }
            }

            return ToolTip;
        }

        public static ObservableCollection<EventIllustration> GetEventIllustrationCollection()
        {
            ObservableCollection<EventIllustration> EventIllustrations = new ObservableCollection<EventIllustration>();

            foreach (EventFigureType EventType in Enum.GetValues(typeof(EventFigureType)))
            {
                EventIllustration Illust = new EventIllustration();
                Illust.Name = EventType.ToString();
                Illust.EventType = EventType;
                Illust.ToolTip = GetEventIllustrationToolTip(EventType);
                EventIllustrations.Add(Illust);
            }

            return EventIllustrations;
        }
    }

    #endregion

    public class AddEventWinViewModel : Notifier
    {
        #region [ Prop ]

        string _ScreenName = "";
        public string ScreenName
        {
            get { return _ScreenName; }
            set { _ScreenName = value; OnPropertyChanged("ScreenName"); }
        }

        string _EventName = "";
        public string EventName
        {
            get { return _EventName; }
            set { _EventName = value; OnPropertyChanged("EventName"); }
        }

        EventScreenCopy EScreenCopy = null;

        AddEventWin OwnerWin = null;

        Action<Action, Action, string> AddDiagramUndoRedoService;

        GraphSource _EditShapeInfos = new GraphSource();
        public GraphSource EditShapeInfos
        {
            get { return _EditShapeInfos; }
            set { _EditShapeInfos = value; OnPropertyChanged("EditShapeInfos"); }
        }

        NodeViewModelBase ClearItem = new NodeViewModelBase();
        NodeViewModelBase _DiagramSelectedItem = null;
        public NodeViewModelBase DiagramSelectedItem
        {
            get { return _DiagramSelectedItem; }
            set
            {
                _DiagramSelectedItem = value;
                OwnerWin.PG_Figure_Rotate.Visibility = System.Windows.Visibility.Collapsed;
                OwnerWin.PG_Figure_Background_Color.Visibility = System.Windows.Visibility.Collapsed;
                OwnerWin.PG_Figure_Background_Opacity.Visibility = System.Windows.Visibility.Collapsed;
                OwnerWin.PG_Figure_BorderBrush_Color.Visibility = System.Windows.Visibility.Collapsed;
                OwnerWin.PG_Figure_BorderBrush_Opacity.Visibility = System.Windows.Visibility.Collapsed;
                OwnerWin.PG_Figure_StrokeThickness.Visibility = System.Windows.Visibility.Collapsed;
                OwnerWin.PG_Text_FontFamilys.Visibility = System.Windows.Visibility.Collapsed;
                OwnerWin.PG_Text_FontWeights.Visibility = System.Windows.Visibility.Collapsed;
                OwnerWin.PG_Text_FontSize.Visibility = System.Windows.Visibility.Collapsed;
                OwnerWin.PG_Text_FontColor.Visibility = System.Windows.Visibility.Collapsed;


                if (_DiagramSelectedItem != null)
                {
                    //_DiagramSelectedItem = value;

                    if (DiagramSelectedItem.GetType() == typeof(ESEventFigure))
                    {
                        OwnerWin.PG_Figure_Background_Color.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Text_FontFamilys.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Text_FontWeights.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Text_FontSize.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Text_FontColor.Visibility = System.Windows.Visibility.Visible;
                    }
                    else if (DiagramSelectedItem.GetType() == typeof(ESBackgroundArea))
                    {
                        OwnerWin.PG_Figure_Background_Color.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_Background_Opacity.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_BorderBrush_Color.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_BorderBrush_Opacity.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_StrokeThickness.Visibility = System.Windows.Visibility.Visible;
                    }
                    else if (DiagramSelectedItem.GetType() == typeof(ESImage))
                    {
                        OwnerWin.PG_Figure_Rotate.Visibility = System.Windows.Visibility.Visible;
                    }
                    else if (DiagramSelectedItem.GetType() == typeof(ESFigure))
                    {
                        OwnerWin.PG_Figure_Rotate.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_Background_Color.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_Background_Opacity.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_BorderBrush_Color.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_BorderBrush_Opacity.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_StrokeThickness.Visibility = System.Windows.Visibility.Visible;
                    }
                    else if (DiagramSelectedItem.GetType() == typeof(ESText))
                    {
                        OwnerWin.PG_Figure_Rotate.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_Background_Color.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_Background_Opacity.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_BorderBrush_Color.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_BorderBrush_Opacity.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Figure_StrokeThickness.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Text_FontFamilys.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Text_FontWeights.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Text_FontSize.Visibility = System.Windows.Visibility.Visible;
                        OwnerWin.PG_Text_FontColor.Visibility = System.Windows.Visibility.Visible;
                    }
                }

                OnPropertyChanged("DiagramSelectedItem");
            }
        }

        ObservableCollection<Illustration> _Illustrations = null;
        public ObservableCollection<Illustration> Illustrations
        {
            get
            {
                if (_Illustrations == null)
                {
                    _Illustrations = IllustrationCollection.GetIllustrationCollection();
                }

                return _Illustrations;
            }
        }

        public Illustration SelectedIllustration
        {
            set
            {
                if (value != null)
                {
                    ESFigure fig = new ESFigure(AddDiagramUndoRedoService);
                    fig.BackgroundColor = System.Windows.Media.Brushes.Black;
                    fig.StrokeThickness = 1;
                    fig.BorderBrushColor = System.Windows.Media.Brushes.Yellow;
                    fig.GeometryShape = value.GeometryShape;
                    fig.Width = 50;
                    fig.Height = 50;

                    AddDiagramUndoRedoService(
                        () => {
                            EditShapeInfos.RemoveItem(fig);
                        }, () => {
                            EditShapeInfos.AddNode(fig);
                        }, "");
                }
            }
        }

        ObservableCollection<EventIllustration> _EventIllustrations = null;
        public ObservableCollection<EventIllustration> EventIllustrations
        {
            get
            {
                if (_EventIllustrations == null)
                {
                    _EventIllustrations = IllustrationCollection.GetEventIllustrationCollection();
                }

                return _EventIllustrations;
            }
        }

        public EventIllustration SelectedEventIllustration
        {
            set
            {
                if (value != null)
                {
                    ESEventFigure fig = new ESEventFigure(AddDiagramUndoRedoService);
                    fig.BackgroundColor = System.Windows.Media.Brushes.Black;
                    fig.StrokeThickness = 1;
                    fig.BorderBrushColor = System.Windows.Media.Brushes.Red;
                    fig.EventType = value.EventType;
                    fig.Width = 50;
                    fig.Height = 50;

                    switch(value.EventType)
                    {
                        case EventFigureType.Picture:
                            {
                                fig.Text = "(이벤트 그림)";
                                break;
                            }
                        case EventFigureType.Speed:
                            {
                                fig.Text = "(99)";
                                break;
                            }
                        case EventFigureType.Speed2:
                            {
                                fig.Text = "(99)_2nd";
                                break;
                            }
                        case EventFigureType.LicensePlate:
                            {
                                fig.Text = "(123가 1234)";
                                break;
                            }
                        case EventFigureType.LicensePlate2:
                            {
                                fig.Text = "(123가 1234)_2nd";
                                break;
                            }
                        case EventFigureType.Sound_dB:
                            {
                                fig.Text = "(dB)";
                                break;
                            }
                    }

                    AddDiagramUndoRedoService(
                        () => {
                            EditShapeInfos.RemoveItem(fig);
                        }, () => {
                            EditShapeInfos.AddNode(fig);
                        }, "");
                }
            }
        }

        #endregion

        #region [ Evt ]

        RelayCommand _NewPage;
        public RelayCommand NewPage
        {
            get { return _NewPage ?? (_NewPage = new RelayCommand(OnNewPage)); }
        }

        void OnNewPage()
        {
            Clear();
        }

        RelayCommand _AddShapeImage;
        public RelayCommand AddShapeImage
        {
            get { return _AddShapeImage ?? (_AddShapeImage = new RelayCommand(OnAddShapeImage)); }
        }

        void OnAddShapeImage()
        {
            string base64str = SimpleFileDialog.ToBase64(new List<SimpleFileDialog.FileFilterList> { SimpleFileDialog.FileFilterList.SharkImageSet });
            


            if (base64str != "")
            {
                int Width = 0;
                int Height = 0;

                byte[] imagebytes = Convert.FromBase64String(base64str);
                using (var ms = new MemoryStream(imagebytes))
                {
                    Image img = Image.FromStream(ms);
                    Width = img.Width;
                    Height = img.Height;
                }

                ESImage image = new ESImage(AddDiagramUndoRedoService);
                image.ImageBase64 = base64str;
                image.Width = Width;
                image.Height = Height;

                AddDiagramUndoRedoService(
                        () => {
                            EditShapeInfos.RemoveItem(image);
                        }, () => {
                            EditShapeInfos.AddNode(image);
                        }, "");
                
            }
        }

        RelayCommand _AddShapeClipboard;
        public RelayCommand AddShapeClipboard
        {
            get { return _AddShapeClipboard ?? (_AddShapeClipboard = new RelayCommand(OnAddShapeClipboard)); }
        }

        void OnAddShapeClipboard()
        {
            string base64str = IctSkCommon.Utils.Clipboard.GetBase64FromClipboardImage();
            int Width = 0;
            int Height = 0;

            byte[] imagebytes = Convert.FromBase64String(base64str);
            using (var ms = new MemoryStream(imagebytes))
            {
                Image img = Image.FromStream(ms);
                Width = img.Width;
                Height = img.Height;
            }

            if (base64str != "")
            {
                ESImage image = new ESImage(AddDiagramUndoRedoService);
                image.ImageBase64 = base64str;
                image.Width = Width;
                image.Height = Height;

                AddDiagramUndoRedoService(
                        () => {
                            EditShapeInfos.RemoveItem(image);
                        }, () => {
                            EditShapeInfos.AddNode(image);
                        }, "");
            }
            else
            {
                string header = "확인";
                string content = "저장된 클립보드에 이미지가 없습니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
            }
        }

        RelayCommand _LoadPage;
        public RelayCommand LoadPage
        {
            get { return _LoadPage ?? (_LoadPage = new RelayCommand(OnLoad)); }
        }

        void OnLoad()
        {
            var dialog = new OpenFileDialog { Multiselect = false, Filter = "All Files (*.*)|*.*" };
            if (dialog.ShowDialog() == true)
            {
                using (var fileStream = File.OpenRead(dialog.FileName))
                {
                    var reader = new StreamReader(fileStream);
                    var serializationString = reader.ReadToEnd();
                    EditShapeInfos.DeserializeJson(JObject.Parse(serializationString), AddDiagramUndoRedoService);
                }
            }
        }

        RelayCommand<AddEventWin> _SavePage;
        public RelayCommand<AddEventWin> SavePage
        {
            get { return _SavePage ?? (_SavePage = new RelayCommand<AddEventWin>(OnSave)); }
        }

        void OnSave(AddEventWin win)
        {
            //JObject json = EditShapeInfos.SerializeJson();

            //var dialog = new SaveFileDialog
            //{
            //    DefaultExt = "xml",
            //    Filter = "Diagram files|*.xml|All Files (*.*)|*.*",
            //    FileName = "Diagram.json"
            //};
            //if (dialog.ShowDialog() == true)
            //{
            //    using (var fileStream = dialog.OpenFile())
            //    {
            //        using (var writer = new StreamWriter(fileStream))
            //        {
            //            writer.Write(json.ToString());
            //        }
            //    }
            //}

            //SaveEventWin s_win = new SaveEventWin();
            //s_win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            //s_win.ShowDialog();

            //if (s_win.DialogResult == true)
            //{
            //    Save();
            //    //Name = s_win.vm.Name;
            //    //EventType = Data.RequestInfo.GetNameToEventCode(s_win.vm.SelectedEventType);
            //    win.DialogResult = true;
            //    win.Close();
            //}

            {
                string header = "확인";
                string content = $"편집한 이벤트 문구를 저장하시겠습니까?\n(최종적인 저장은 화면 설정에서 저장 버튼을 누르셔야합니다.)";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    return;
                }

                Save();
            }

            {
                string header = "확인";
                string content = $"저장되었습니다. 창을 닫으시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    return;
                }

                OwnerWin.Close();
            }
        }

        //RelayCommand<RadDiagram> _ShowTestScreen;
        //public RelayCommand<RadDiagram> ShowTestScreen
        //{
        //    get { return _ShowTestScreen ?? (_ShowTestScreen = new RelayCommand<RadDiagram>(OnShowTestScreen)); }
        //}

        //void OnShowTestScreen(RadDiagram diagram)
        //{
        //    using (var stream = new MemoryStream())
        //    {
        //        System.Windows.Point pos = EditShapeInfos.BackgroundArea.Position;
        //        System.Windows.Size size = new System.Windows.Size(EditShapeInfos.BackgroundArea.Width, EditShapeInfos.BackgroundArea.Height);

        //        diagram.ExportToImage(stream, null, new Rect(pos, size), size);

        //        string header = "이벤트 이미지 확인";
        //        string okbuttoncontent = "확인";
        //        RadSimpleDialog.Alert(OwnerWin, header, stream, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
        //    }
        //}

        RelayCommand _AddShapeText;
        public RelayCommand AddShapeText
        {
            get { return _AddShapeText ?? (_AddShapeText = new RelayCommand(OnAddShapeText)); }
        }

        void OnAddShapeText()
        {
            ESText text = new ESText(AddDiagramUndoRedoService);
            text.Width = 100;
            text.Height = 50;

            AddDiagramUndoRedoService(
                        () => {
                            EditShapeInfos.RemoveItem(text);
                        }, () => {
                            EditShapeInfos.AddNode(text);
                        }, "");
        }



        #endregion

        #region [ Func ]

        #region [ UI ]

        void InitUI()
        {
            EditShapeInfos.DeserializeJson(EScreenCopy.AllJson, AddDiagramUndoRedoService);

            ScreenName = EScreenCopy.ScreenName;
            EventName = EScreenCopy.EventName;

            OwnerWin.PG_Figure_Background_Color.Visibility = System.Windows.Visibility.Collapsed;
            OwnerWin.PG_Figure_Background_Opacity.Visibility = System.Windows.Visibility.Collapsed;
            OwnerWin.PG_Figure_BorderBrush_Color.Visibility = System.Windows.Visibility.Collapsed;
            OwnerWin.PG_Figure_BorderBrush_Opacity.Visibility = System.Windows.Visibility.Collapsed;
            OwnerWin.PG_Figure_StrokeThickness.Visibility = System.Windows.Visibility.Collapsed;
            OwnerWin.PG_Text_FontFamilys.Visibility = System.Windows.Visibility.Collapsed;
            OwnerWin.PG_Text_FontWeights.Visibility = System.Windows.Visibility.Collapsed;
            OwnerWin.PG_Text_FontSize.Visibility = System.Windows.Visibility.Collapsed;
        }

        //#region [ Fit Diagram ]

        //public void FitDiagramTimer(int sec = 1)
        //{
        //    UiLoadTimer.Interval = TimeSpan.FromSeconds(sec);
        //    UiLoadTimer.Tick += UiLoadTimer_Tick;
        //}

        //DispatcherTimer UiLoadTimer = new DispatcherTimer();

        //void UiLoadTimer_Tick(object sender, EventArgs e)
        //{
        //    OwnerWin.RootDiagram.BringIntoView(new System.Windows.Point(-600, -400));
        //    UiLoadTimer.Stop();
        //}

        //#endregion

        #endregion

        void Clear()
        {
            EditShapeInfos.Clear();

            JObject NewJson = JObject.Parse(PathInfo.Resource.BaseAllJson);
            EditShapeInfos.DeserializeJson(NewJson, AddDiagramUndoRedoService);
        }

        public void Save(/*string Name, Data.RequestInfo.EventCodeType EventType, AddEventWin win*/)
        {
            //DirectoryInfo DirPath = new DirectoryInfo($@"{PathInfo.EventScreen.MainFolder}\{Name}");

            //PathInfo.ConfirmAndCreateFolder(DirPath.FullName);

            SaveAllJson();
            SaveEventAreaJson();
            SaveBackgroundImage();
        }

        void SaveAllJson(/*string Path*/)
        {
            JObject Json = EditShapeInfos.SerializeJson();

            //DateTime Now = DateTime.Now;

            //if (RegDate.Year == 1)
            //    Json["RegDate"] = Now.ToString("yyyy/MM/dd HH:mm:ss");
            //else
            //    Json["RegDate"] = RegDate.ToString("yyyy/MM/dd HH:mm:ss");

            //Json["ModDate"] = Now.ToString("yyyy/MM/dd HH:mm:ss");

            //return PathInfo.WriteNewFile($@"{Path}\{PathInfo.EventScreen.AllJson}", Json.ToString());
            EScreenCopy.AllJson = Json;
        }

        void SaveEventAreaJson(/*string Path*/)
        {
            JObject Json = new JObject();

            JArray PictureArea = new JArray();
            JArray SpeedArea = new JArray();
            JArray SpeedArea2 = new JArray();
            JArray LicensePlateArea = new JArray();
            JArray LicensePlateArea2 = new JArray();
            JArray Sound_dBArea = new JArray();

            foreach (NodeViewModelBase EditShape in EditShapeInfos.Items)
            {
                if (EditShape.GetType() == typeof(ESEventFigure))
                {
                    bool IsInside = IsInsideBackgroundArea(EditShape);

                    if (IsInside)
                    {
                        JObject EditShapeJson = new JObject();

                        EditShapeJson["X"] = (int)EditShape.Position.X - (EditShapeInfos.BackgroundArea.Position.X);
                        EditShapeJson["Y"] = (int)EditShape.Position.Y - (EditShapeInfos.BackgroundArea.Position.Y);
                        EditShapeJson["Width"] = (int)EditShape.Width;
                        EditShapeJson["Height"] = (int)EditShape.Height;

                        if ((EditShape as ESEventFigure).EventType == EventFigureType.Picture)
                            PictureArea.Add(EditShapeJson);
                        else if ((EditShape as ESEventFigure).EventType == EventFigureType.Speed)
                        {
                            EditShapeJson["FontFamily"] = (EditShape as ESEventFigure).FontFamily.ToString();
                            EditShapeJson["FontWeight"] = (EditShape as ESEventFigure).FontWeight.ToString();
                            EditShapeJson["TextColor"] = (EditShape as ESEventFigure).TextColor.Color.ToString();
                            EditShapeJson["BackgroundColor"] = (EditShape as ESEventFigure).BackgroundColor.Color.ToString();

                            SpeedArea.Add(EditShapeJson);
                        }
                        else if ((EditShape as ESEventFigure).EventType == EventFigureType.Speed2)
                        {
                            EditShapeJson["FontFamily"] = (EditShape as ESEventFigure).FontFamily.ToString();
                            EditShapeJson["FontWeight"] = (EditShape as ESEventFigure).FontWeight.ToString();
                            EditShapeJson["TextColor"] = (EditShape as ESEventFigure).TextColor.Color.ToString();
                            EditShapeJson["BackgroundColor"] = (EditShape as ESEventFigure).BackgroundColor.Color.ToString();

                            SpeedArea2.Add(EditShapeJson);
                        }
                        else if ((EditShape as ESEventFigure).EventType == EventFigureType.LicensePlate)
                        {
                            EditShapeJson["FontFamily"] = (EditShape as ESEventFigure).FontFamily.ToString();
                            EditShapeJson["FontWeight"] = (EditShape as ESEventFigure).FontWeight.ToString();
                            EditShapeJson["TextColor"] = (EditShape as ESEventFigure).TextColor.Color.ToString();
                            EditShapeJson["BackgroundColor"] = (EditShape as ESEventFigure).BackgroundColor.Color.ToString();

                            LicensePlateArea.Add(EditShapeJson);
                        }
                        else if ((EditShape as ESEventFigure).EventType == EventFigureType.LicensePlate2)
                        {
                            EditShapeJson["FontFamily"] = (EditShape as ESEventFigure).FontFamily.ToString();
                            EditShapeJson["FontWeight"] = (EditShape as ESEventFigure).FontWeight.ToString();
                            EditShapeJson["TextColor"] = (EditShape as ESEventFigure).TextColor.Color.ToString();
                            EditShapeJson["BackgroundColor"] = (EditShape as ESEventFigure).BackgroundColor.Color.ToString();

                            LicensePlateArea2.Add(EditShapeJson);
                        }
                        else if ((EditShape as ESEventFigure).EventType == EventFigureType.Sound_dB)
                        {
                            EditShapeJson["FontFamily"] = (EditShape as ESEventFigure).FontFamily.ToString();
                            EditShapeJson["FontWeight"] = (EditShape as ESEventFigure).FontWeight.ToString();
                            EditShapeJson["TextColor"] = (EditShape as ESEventFigure).TextColor.Color.ToString();
                            EditShapeJson["BackgroundColor"] = (EditShape as ESEventFigure).BackgroundColor.Color.ToString();

                            Sound_dBArea.Add(EditShapeJson);
                        }
                    }
                }
            }

            Json["Picture"] = PictureArea;
            Json["Speed"] = SpeedArea;
            Json["Speed2"] = SpeedArea2;
            Json["LicensePlate"] = LicensePlateArea;
            Json["LicensePlate2"] = LicensePlateArea2;
            Json["Sound_dB"] = Sound_dBArea;


            //return PathInfo.WriteNewFile($@"{Path}\{PathInfo.EventScreen.EventAreaJson}", Json.ToString());
            EScreenCopy.EventArea = Json;
        }

        bool IsInsideBackgroundArea(NodeViewModelBase EditShape)
        {
            bool IsInside = false;

            try
            {
                System.Drawing.Point B_Point = new System.Drawing.Point((int)EditShapeInfos.BackgroundArea.Position.X, (int)EditShapeInfos.BackgroundArea.Position.Y);
                System.Drawing.Size B_Size = new System.Drawing.Size((int)EditShapeInfos.BackgroundArea.Width, (int)EditShapeInfos.BackgroundArea.Height);
                Rectangle BackgroundRect = new Rectangle(B_Point, B_Size);

                System.Drawing.Point S_Point = new System.Drawing.Point((int)EditShape.Position.X, (int)EditShape.Position.Y);
                System.Drawing.Size S_Size = new System.Drawing.Size((int)EditShape.Width, (int)EditShape.Height);
                Rectangle ShapeRect = new Rectangle(S_Point, S_Size);

                IsInside = BackgroundRect.Contains(ShapeRect);
            }
            catch
            {
                IsInside = false;
            }

            return IsInside;
        }

        void SaveBackgroundImage(/*AddEventWin win, string Path*/)
        {
            GraphSource InnerBackgroundShapes = new GraphSource();
            GraphSource CopyShapes = new GraphSource();

            foreach (NodeViewModelBase EditShape in EditShapeInfos.Items)
            {
                bool IsInside = IsInsideBackgroundArea(EditShape);

                if (IsInside)
                {
                    InnerBackgroundShapes.AddNode(EditShape);
                }

                CopyShapes.AddNode(EditShape);
            }

            EditShapeInfos.Clear();
            EditShapeInfos.AddNode(EditShapeInfos.BackgroundArea);

            foreach (NodeViewModelBase EditShape in InnerBackgroundShapes.Items)
            {
                EditShapeInfos.AddNode(EditShape);
            }

            using (var stream = new MemoryStream())
            {
                System.Windows.Point pos = EditShapeInfos.BackgroundArea.Position;
                System.Windows.Size size = new System.Windows.Size(EditShapeInfos.BackgroundArea.Width, EditShapeInfos.BackgroundArea.Height);

                OwnerWin.RootDiagram.ExportToImage(stream, null, new Rect(pos, size), size);

                //IsSuccess = PathInfo.WriteNewFile($@"{Path}\{PathInfo.EventScreen.BackgroundImage}", stream);
                EScreenCopy.BackgroundImage = stream.ToArray();
            }

            EditShapeInfos.Clear();

            foreach (NodeViewModelBase EditShape in CopyShapes.Items)
            {
                EditShapeInfos.AddNode(EditShape);
            }
        }

        #endregion

        public AddEventWinViewModel(AddEventWin owner, Action<Action, Action, string> _AddDiagramUndoRedoService, EventScreenCopy EScreenCopy)
        {
            OwnerWin = owner;
            this.EScreenCopy = EScreenCopy;
            AddDiagramUndoRedoService = _AddDiagramUndoRedoService;

            InitUI();

            /// Load 구간
            /// 

            

            //for (int i = 100; i < 200; i += 10)
            //{
            //    ESText fig = new ESText(_AddDiagramUndoRedoService);
            //    fig.BackgroundColor = System.Windows.Media.Brushes.Black;
            //    fig.StrokeThickness = 2;
            //    fig.BorderBrushColor = System.Windows.Media.Brushes.Yellow;
            //    fig.FontFamily = "맑은 고딕";
            //    fig.FontWeight = "보통";
            //    fig.FontSize = 10;
            //    fig.Position = new System.Windows.Point(i, i);
            //    fig.Text = $"P ({i}),({i})";
            //    EditShapeInfos.AddNode(fig);
            //}

            //ESFigure fig2 = new ESFigure(_AddDiagramUndoRedoService);
            //fig2.BackgroundColor = System.Windows.Media.Brushes.Black;
            //fig2.StrokeThickness = 2;
            //fig2.BorderBrushColor = System.Windows.Media.Brushes.Yellow;
            //EditShapeInfos.AddNode(fig2);

            ///

            
            

            //EditShapeInfos.Clear(AddDiagramUndoRedoService);



        }
    }
}
