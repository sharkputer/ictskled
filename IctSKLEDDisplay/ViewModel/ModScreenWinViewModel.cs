using IctSkCommon;
using IctSkCommon.Dialog;
using IctSkCommon.LED;
using IctSkCommon.Utils;
using IctSKLEDDisplay.Model;
using IctSKLEDDisplay.Model.EventInfo;
using IctSKLEDDisplay.Model.ScreenConfig;
using IctSKLEDDisplay.Window;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls;

namespace IctSKLEDDisplay.ViewModel
{
    public class FileTile : Notifier
    {

        #region [ Prop ]

        ModScreenWin OwnerWin = null;
        public PCLED.SignInfo Sign = null;

        #region [ Tile ]

        int _Position = 0;
        public int Position
        {
            get { return _Position; }
            set { _Position = value; OnPropertyChanged("Position"); }
        }

        BitmapImage _ThumbNail = null;
        public BitmapImage ThumbNail
        {
            get { return _ThumbNail; }
            set { _ThumbNail = value; OnPropertyChanged("ThumbNail"); }
        }

        #endregion

        #region [ PropertyGrid ]

        string _FileForm = "";
        public string FileForm
        {
            get { return _FileForm; }
            set { _FileForm = value; OnPropertyChanged("FileForm"); }
        }

        string _FileTail = "";
        public string FileTail
        {
            get { return _FileTail; }
            set { _FileTail = value; OnPropertyChanged("FileTail"); }
        }

        int _SelectedIndexImageType = 0;
        public int SelectedIndexImageType
        {
            get { return _SelectedIndexImageType; }
            set
            {
                _SelectedIndexImageType = value;

                OwnerWin?.vm?.RefreshPropertyGrid(Sign.IsImage, (PCLED.ImageType)value);

                OnPropertyChanged("SelectedIndexImageType");
            }
        }

        double _ViewHoldingTimeSec = 0;
        public double ViewHoldingTimeSec
        {
            get { return _ViewHoldingTimeSec; }
            set { _ViewHoldingTimeSec = value; OnPropertyChanged("ViewHoldingTimeSec"); }
        }

        int _SlideSpeed = 0;
        public int SlideSpeed
        {
            get { return _SlideSpeed; }
            set { _SlideSpeed = value; OnPropertyChanged("SlideSpeed"); }
        }

        double _VideoSpeed = 0;
        public double VideoSpeed
        {
            get { return _VideoSpeed; }
            set { _VideoSpeed = value; OnPropertyChanged("VideoSpeed"); }
        }

        #endregion

        #endregion

        #region [ Evt ]

        //RelayCommand _ViewOrg = null;
        //public RelayCommand ViewOrg
        //{
        //    get { return _ViewOrg ?? (_ViewOrg = new RelayCommand(OnViewOrg)); }
        //}

        //void OnViewOrg()
        //{
        //    try
        //    {
        //        System.Diagnostics.Process.Start(FileCfg.FilePath);
        //    }
        //    catch (Exception ex)
        //    {
        //        string header = "아래의 오류로 인해 파일을 열 수 없습니다.";
        //        string content = $"{ex.Message}";
        //        string okbuttoncontent = "확인";

        //        IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

        //        return;
        //    }
        //}

        #endregion

        #region [ Func ]

        void InitUI()
        {
            FileForm = Sign.IsImage ? "이미지" : "영상";
            FileTail = Sign.SignFile.Extension;
            SelectedIndexImageType = (int)Sign.Itype;
            ViewHoldingTimeSec = Sign.ViewHoldingTimeSec;
            SlideSpeed = PCLED.CollectConverter.SlideTime2Value(Sign.ViewSlideSpeed);
            VideoSpeed = PCLED.CollectConverter.VideoSpeedRatio2Value(Sign.VideoSpeed);
            ThumbNail = ImageUtils.Byte2ControlsImage(Sign.ThumbNail);
        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public FileTile(int index, PCLED.SignInfo sign, ModScreenWin owner)
        {
            OwnerWin = owner;
            this.Sign = sign;

            Position = index;
            Init();
        }
    }

    public class EventTile : Notifier
    {
        #region [ Prop ]

        public BaseViewConfig ViewCfg = null;
        bool IsOptionEvent = false;

        int _Position = 0;
        public int Position
        {
            get { return _Position; }
            set { _Position = value; OnPropertyChanged("Position"); }
        }

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        bool _IsActivate = false;
        public bool IsActivate
        {
            get { return _IsActivate; }
            set { _IsActivate = value; OnPropertyChanged("IsActivate"); }
        }

        ObservableCollection<EventTile> _EventOptionTiles = new ObservableCollection<EventTile>();
        public ObservableCollection<EventTile> EventOptionTiles
        {
            get { return _EventOptionTiles; }
        }

        EventTile _SelectedEventOptionTile = null;
        public EventTile SelectedEventOptionTile
        {
            get { return _SelectedEventOptionTile; }
            set { _SelectedEventOptionTile = value; OnPropertyChanged("SelectedEventOptionTile"); }
        }

        #endregion

        #region [ Func ]

        void InitUI()
        {
            Position = ViewCfg.ZIndex;
            Name = IsOptionEvent ? $"{Data.RequestInfo.GetEventCodeToName(ViewCfg.EventType)}_{ViewCfg.OptionIndex}" :  Data.RequestInfo.GetEventCodeToName(ViewCfg.EventType);
            IsActivate = ViewCfg.IsActivate;
        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public EventTile(BaseViewConfig viewcfg, bool IsOptionEvent = false)
        {
            ViewCfg = viewcfg;
            this.IsOptionEvent = IsOptionEvent;
            Init();
        }
    }

    public class EventScreenCopy : Notifier
    {
        #region [ Prop ]

        public string ScreenName = "";
        public string EventName = "";

        public JObject AllJson = new JObject();
        public JObject EventArea = new JObject();

        byte[] _BackgroundImage = null;
        public byte[] BackgroundImage
        {
            get { return _BackgroundImage; }
            set { _BackgroundImage = value; OnPropertyChanged("EventScreenThumbNail"); }
        }

        //BitmapImage _EventScreenThumbNail = null;
        public BitmapImage EventScreenThumbNail
        {
            get { return ImageUtils.Byte2ControlsImage(BaseViewConfig.MakeEventImage(PathInfo.Resource.ExampleRoad, BackgroundImage, EventArea)); }
            //set { _EventScreenThumbNail = value; OnPropertyChanged($"EventScreenThumbNail"); }
        }

        #endregion

        #region [ Func ]



        #endregion

        void Init()
        {

        }

        public EventScreenCopy(string screenname, string eventname, JObject alljson, JObject eventarea, byte[] backgroundimage)
        {
            ScreenName = screenname;
            EventName = eventname;
            AllJson = alljson.DeepClone() as JObject;
            EventArea = eventarea.DeepClone() as JObject;

            BackgroundImage = new byte[backgroundimage.Length];
            Array.Copy(backgroundimage, BackgroundImage, backgroundimage.Length);
            //OnPropertyChanged($"EventScreenThumbNail");
            //EventScreenThumbNail = ImageUtils.Byte2ControlsImage(BaseViewConfig.MakeEventImage(PathInfo.Resource.ExampleRoad, BackgroundImage, EventArea));
        }
    }

    public class OptionView : Notifier
    {
        #region [ Prop ]

        private int _Index;
        public int Index
        {
            get { return _Index; }
            set { _Index = value; OnPropertyChanged("Index"); }
        }

        private double _EventViewHoldingTimeSec = 7;
        public double EventViewHoldingTimeSec
        {
            get { return _EventViewHoldingTimeSec; }
            set { _EventViewHoldingTimeSec = value; OnPropertyChanged("EventViewHoldingTimeSec"); }
        }

        private EventScreenCopy _EventScreen;
        public EventScreenCopy EventScreen
        {
            get { return _EventScreen; }
            set { _EventScreen = value; OnPropertyChanged("EventScreen"); }
        }

        #endregion
    }

    public class ModScreenWinViewModel : Notifier
    {
        #region [ Prop ]

        ScreenInfo SelectedScreen = null;

        ModScreenWin OwnerWin = null;
        

        #region [ 일반 ]

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        bool _IsActivate = false;
        public bool IsActivate
        {
            get { return _IsActivate; }
            set { _IsActivate = value; OnPropertyChanged("IsActivate"); }
        }

        ObservableCollection<string> _MonitorInfos = null;
        public ObservableCollection<string> MonitorInfos
        {
            get
            {
                if (_MonitorInfos == null)
                {
                    _MonitorInfos = new ObservableCollection<string>();

                    for (int i = 0; i < IctSkCommon.Display.Screen.Count(); i++)
                    {
                        Rectangle rect = IctSkCommon.Display.Screen.Size(i);

                        MonitorInfos.Add($"{i + 1}번째 ({rect.Width} X {rect.Height})");
                    }
                }

                return _MonitorInfos;
            }
        }

        int _SelectedMonitorInfoIndex = 0;
        public int SelectedMonitorInfoIndex
        {
            get { return _SelectedMonitorInfoIndex; }
            set { _SelectedMonitorInfoIndex = value; OnPropertyChanged("SelectedMonitorInfoIndex"); }
        }

        int _PointX;
        public int PointX
        {
            get { return _PointX; }
            set { _PointX = value; OnPropertyChanged("PointX"); }
        }

        int _PointY;
        public int PointY
        {
            get { return _PointY; }
            set { _PointY = value; OnPropertyChanged("PointY"); }
        }

        int _SizeWidth;
        public int SizeWidth
        {
            get { return _SizeWidth; }
            set { _SizeWidth = value; OnPropertyChanged("SizeWidth"); }
        }

        int _SizeHeight;
        public int SizeHeight
        {
            get { return _SizeHeight; }
            set { _SizeHeight = value; OnPropertyChanged("SizeHeight"); }
        }

        #endregion

        #region [ 밝기 ]

        int _Brightness = 100;
        public int Brightness
        {
            get { return _Brightness; }
            set { _Brightness = value; OnPropertyChanged("Brightness"); }
        }

        bool _IsActivateBrightnessSchedule = false;
        public bool IsActivateBrightnessSchedule
        {
            get { return _IsActivateBrightnessSchedule; }
            set { _IsActivateBrightnessSchedule = value; OnPropertyChanged("IsActivateBrightnessSchedule"); }
        }

        TimeSpan _BrightnessScheduleStartTime = new TimeSpan(21,0,0);
        public TimeSpan BrightnessScheduleStartTime
        {
            get { return _BrightnessScheduleStartTime; }
            set { _BrightnessScheduleStartTime = value; OnPropertyChanged("BrightnessScheduleStartTime"); }
        }

        TimeSpan _BrightnessScheduleEndTime = new TimeSpan(7, 0, 0);
        public TimeSpan BrightnessScheduleEndTime
        {
            get { return _BrightnessScheduleEndTime; }
            set { _BrightnessScheduleEndTime = value; OnPropertyChanged("BrightnessScheduleEndTime"); }
        }

        int _BrightnessScheduleValue = 100;
        public int BrightnessScheduleValue
        {
            get { return _BrightnessScheduleValue; }
            set { _BrightnessScheduleValue = value; OnPropertyChanged("BrightnessScheduleValue"); }
        }

        #endregion

        #region [ 기본 문구 ]

        ObservableCollection<FileTile> _BasicPictureTiles = new ObservableCollection<FileTile>();
        public ObservableCollection<FileTile> BasicPictureTiles
        {
            get { return _BasicPictureTiles; }
            set { _BasicPictureTiles = value; OnPropertyChanged("BasicPictureTiles"); }
        }

        FileTile _SelectedBasicPictureTile = null;
        public FileTile SelectedBasicPictureTile
        {
            get { return _SelectedBasicPictureTile; }
            set
            {
                _SelectedBasicPictureTile = value;

                if (value != null)
                {
                    RefreshPropertyGrid(value.Sign.IsImage, (PCLED.ImageType)value.SelectedIndexImageType);
                }

                OnPropertyChanged("SelectedBasicPictureTile");
            }
        }

        #endregion

        #region [ 이벤트 ]

        #region [ 일반 ]

        ObservableCollection<EventTile> _EventTiles = new ObservableCollection<EventTile>();
        public ObservableCollection<EventTile> EventTiles
        {
            get { return _EventTiles; }
            set { _EventTiles = value; OnPropertyChanged("EventTiles"); }
        }

        EventTile _SelectedEventTile = null;
        public EventTile SelectedEventTile
        {
            get { return _SelectedEventTile; }
            set { _SelectedEventTile = value; OnPropertyChanged("SelectedEventTile"); }
        }

        #endregion

        #region [ 정지선 위반 단속 ]

        double _StopLine_EventViewHoldingTimeSec = 0;
        public double StopLine_EventViewHoldingTimeSec
        {
            get { return _StopLine_EventViewHoldingTimeSec; }
            set { _StopLine_EventViewHoldingTimeSec = value; OnPropertyChanged("StopLine_EventViewHoldingTimeSec"); }
        }

        double _StopLine_SignalDataCheckTimeSec = 0;
        public double StopLine_SignalDataCheckTimeSec
        {
            get { return _StopLine_SignalDataCheckTimeSec; }
            set { _StopLine_SignalDataCheckTimeSec = value; OnPropertyChanged("StopLine_SignalDataCheckTimeSec"); }
        }

        EventScreenCopy _StopLine_EventScreen = null;
        public EventScreenCopy StopLine_EventScreen
        {
            get { return _StopLine_EventScreen; }
            set { _StopLine_EventScreen = value; OnPropertyChanged("StopLine_EventScreen"); }
        }

        bool _StopLine_IsActivateStopSignPicture = false;
        public bool StopLine_IsActivateStopSignPicture
        {
            get { return _StopLine_IsActivateStopSignPicture; }
            set { _StopLine_IsActivateStopSignPicture = value; OnPropertyChanged("StopLine_IsActivateStopSignPicture"); }
        }

        ObservableCollection<FileTile> _StopLine_StopSignPictureTiles = new ObservableCollection<FileTile>();
        public ObservableCollection<FileTile> StopLine_StopSignPictureTiles
        {
            get { return _StopLine_StopSignPictureTiles; }
            set { _StopLine_StopSignPictureTiles = value; OnPropertyChanged("StopLine_StopSignPictureTiles"); }
        }

        FileTile _StopLine_StopSignSelectedPictureTile = null;
        public FileTile StopLine_StopSignSelectedPictureTile
        {
            get { return _StopLine_StopSignSelectedPictureTile; }
            set
            {
                _StopLine_StopSignSelectedPictureTile = value;

                if (value != null)
                {
                    RefreshPropertyGrid(value.Sign.IsImage, (PCLED.ImageType)value.SelectedIndexImageType);
                }

                OnPropertyChanged("StopLine_StopSignSelectedPictureTile");
            }
        }

        bool _StopLine_IsActivateNoIntrudeCarSignPicture = false;
        public bool StopLine_IsActivateNoIntrudeCarSignPicture
        {
            get { return _StopLine_IsActivateNoIntrudeCarSignPicture; }
            set { _StopLine_IsActivateNoIntrudeCarSignPicture = value; OnPropertyChanged("StopLine_IsActivateNoIntrudeCarSignPicture"); }
        }

        ObservableCollection<FileTile> _StopLine_NoIntrudeCarSignPictureTiles = new ObservableCollection<FileTile>();
        public ObservableCollection<FileTile> StopLine_NoIntrudeCarSignPictureTiles
        {
            get { return _StopLine_NoIntrudeCarSignPictureTiles; }
            set { _StopLine_NoIntrudeCarSignPictureTiles = value; OnPropertyChanged("StopLine_NoIntrudeCarSignPictureTiles"); }
        }

        FileTile _StopLine_NoIntrudeCarSignSelectedPictureTile = null;
        public FileTile StopLine_NoIntrudeCarSignSelectedPictureTile
        {
            get { return _StopLine_NoIntrudeCarSignSelectedPictureTile; }
            set
            {
                _StopLine_NoIntrudeCarSignSelectedPictureTile = value;

                if (value != null)
                {
                    RefreshPropertyGrid(value.Sign.IsImage, (PCLED.ImageType)value.SelectedIndexImageType);
                }

                OnPropertyChanged("StopLine_NoIntrudeCarSignSelectedPictureTile");
            }
        }

        #endregion

        #region [ DFS ]

        double _DFS_EventViewHoldingTimeSec = 0;
        public double DFS_EventViewHoldingTimeSec
        {
            get { return _DFS_EventViewHoldingTimeSec; }
            set { _DFS_EventViewHoldingTimeSec = value; OnPropertyChanged("DFS_EventViewHoldingTimeSec"); }
        }

        double _DFS_RadarWaitTimeSec = 0;
        public double DFS_RadarWaitTimeSec
        {
            get { return _DFS_RadarWaitTimeSec; }
            set { _DFS_RadarWaitTimeSec = value; OnPropertyChanged("DFS_RadarWaitTimeSec"); }
        }

        int _DFS_EventViewMinimum = 0;
        public int DFS_EventViewMinimum
        {
            get { return _DFS_EventViewMinimum; }
            set { _DFS_EventViewMinimum = value; OnPropertyChanged("DFS_EventViewMinimum"); }
        }

        int _DFS_EventWarningViewMinimum = 0;
        public int DFS_EventWarningViewMinimum
        {
            get { return _DFS_EventWarningViewMinimum; }
            set { _DFS_EventWarningViewMinimum = value; OnPropertyChanged("DFS_EventWarningViewMinimum"); }
        }

        //BitmapImage _DFS_EventViewThumbNail = null;
        //public BitmapImage DFS_EventViewThumbNail
        //{
        //    get { return _DFS_EventViewThumbNail; }
        //    set { _DFS_EventViewThumbNail = value; OnPropertyChanged("DFS_EventViewThumbNail"); }
        //}

        //BitmapImage _DFS_EventWarningViewThumbNail = null;
        //public BitmapImage DFS_EventWarningViewThumbNail
        //{
        //    get { return _DFS_EventWarningViewThumbNail; }
        //    set { _DFS_EventWarningViewThumbNail = value; OnPropertyChanged("DFS_EventWarningViewThumbNail"); }
        //}

        EventScreenCopy _DFS_EventScreen = null;
        public EventScreenCopy DFS_EventScreen
        {
            get { return _DFS_EventScreen; }
            set { _DFS_EventScreen = value; OnPropertyChanged("DFS_EventScreen"); }
        }

        EventScreenCopy _DFS_EventWarningScreen = null;
        public EventScreenCopy DFS_EventWarningScreen
        {
            get { return _DFS_EventWarningScreen; }
            set { _DFS_EventWarningScreen = value; OnPropertyChanged("DFS_EventWarningScreen"); }
        }

        #endregion

        #region [ 불법주정차 ]

        double _IlligalParking_EventViewHoldingTimeSec = 0;
        public double IlligalParking_EventViewHoldingTimeSec
        {
            get { return _IlligalParking_EventViewHoldingTimeSec; }
            set { _IlligalParking_EventViewHoldingTimeSec = value; OnPropertyChanged("IlligalParking_EventViewHoldingTimeSec"); }
        }

        double _IlligalParking_EventOneParkingView_HoldingTimeMilliSec = 0;
        public double IlligalParking_EventOneParkingView_HoldingTimeMilliSec
        {
            get { return _IlligalParking_EventOneParkingView_HoldingTimeMilliSec; }
            set { _IlligalParking_EventOneParkingView_HoldingTimeMilliSec = value; OnPropertyChanged("IlligalParking_EventOneParkingView_HoldingTimeMilliSec"); }
        }

        bool _IlligalParking_IsActivateEventSound = false;
        public bool IlligalParking_IsActivateEventSound
        {
            get { return _IlligalParking_IsActivateEventSound; }
            set { _IlligalParking_IsActivateEventSound = value; OnPropertyChanged("IlligalParking_IsActivateEventSound"); }
        }

        string _IlligalParking_EventSoundPath = "";
        public string IlligalParking_EventSoundPath
        {
            get { return _IlligalParking_EventSoundPath; }
            set { _IlligalParking_EventSoundPath = value; OnPropertyChanged("IlligalParking_EventSoundPath_Name"); }
        }

        public string IlligalParking_EventSoundPath_Name
        {
            get
            {
                string Name = "";

                string[] pathsplit = IlligalParking_EventSoundPath.Split('\\');
                Name = pathsplit[pathsplit.Length - 1];
                string[] realpathsplit = PathInfo.Root.Screen.Event.IlligalParking.EventSoundPath(SelectedScreen.Name, Name).Split('\\');
                Name = realpathsplit[realpathsplit.Length - 1];

                return Name;
            }
            set { _IlligalParking_EventSoundPath = value; }
        }

        EventScreenCopy _IlligalParking_EventScreen = null;
        public EventScreenCopy IlligalParking_EventScreen
        {
            get { return _IlligalParking_EventScreen; }
            set { _IlligalParking_EventScreen = value; OnPropertyChanged("IlligalParking_EventScreen"); }
        }

        bool _IlligalParking_IsActivateOnlyShowRedSign = false;
        public bool IlligalParking_IsActivateOnlyShowRedSign
        {
            get { return _IlligalParking_IsActivateOnlyShowRedSign; }
            set { _IlligalParking_IsActivateOnlyShowRedSign = value; OnPropertyChanged("IlligalParking_IsActivateOnlyShowRedSign"); }
        }

        #endregion

        #region [ 무단횡단 검지 ]

        double _DetectJayWalk_EventViewHoldingTimeSec = 0;
        public double DetectJayWalk_EventViewHoldingTimeSec
        {
            get { return _DetectJayWalk_EventViewHoldingTimeSec; }
            set { _DetectJayWalk_EventViewHoldingTimeSec = value; OnPropertyChanged("DetectJayWalk_EventViewHoldingTimeSec"); }
        }

        EventScreenCopy _DetectJayWalk_EventScreen = null;
        public EventScreenCopy DetectJayWalk_EventScreen
        {
            get { return _DetectJayWalk_EventScreen; }
            set { _DetectJayWalk_EventScreen = value; OnPropertyChanged("DetectJayWalk_EventScreen"); }
        }

        private ObservableCollection<OptionView> _DetectJayWalk_OptionViews = new ObservableCollection<OptionView>();
        public ObservableCollection<OptionView> DetectJayWalk_OptionViews
        {
            get { return _DetectJayWalk_OptionViews; }
        }

        private OptionView _DetectJayWalk_SelectedOptionview = null;
        public OptionView DetectJayWalk_SelectedOptionview
        {
            get { return _DetectJayWalk_SelectedOptionview; }
            set { _DetectJayWalk_SelectedOptionview = value; OnPropertyChanged("DetectJayWalk_SelectedOptionview"); }
        }

        #endregion

        #region [ 운전자 검지 ]

        double _DetectCar_EventViewHoldingTimeSec = 0;
        public double DetectCar_EventViewHoldingTimeSec
        {
            get { return _DetectCar_EventViewHoldingTimeSec; }
            set { _DetectCar_EventViewHoldingTimeSec = value; OnPropertyChanged("DetectCar_EventViewHoldingTimeSec"); }
        }

        EventScreenCopy _DetectCar_EventScreen = null;
        public EventScreenCopy DetectCar_EventScreen
        {
            get { return _DetectCar_EventScreen; }
            set { _DetectCar_EventScreen = value; OnPropertyChanged("DetectCar_EventScreen"); }
        }

        private ObservableCollection<OptionView> _DetectCar_OptionViews = new ObservableCollection<OptionView>();
        public ObservableCollection<OptionView> DetectCar_OptionViews
        {
            get { return _DetectCar_OptionViews; }
        }

        private OptionView _DetectCar_SelectedOptionview = null;
        public OptionView DetectCar_SelectedOptionview
        {
            get { return _DetectCar_SelectedOptionview; }
            set { _DetectCar_SelectedOptionview = value; OnPropertyChanged("DetectCar_SelectedOptionview"); }
        }

        #endregion

        #region [ 보행자 검지 ]

        double _DetectPerson_EventViewHoldingTimeSec = 0;
        public double DetectPerson_EventViewHoldingTimeSec
        {
            get { return _DetectPerson_EventViewHoldingTimeSec; }
            set { _DetectPerson_EventViewHoldingTimeSec = value; OnPropertyChanged("DetectPerson_EventViewHoldingTimeSec"); }
        }

        EventScreenCopy _DetectPerson_EventScreen = null;
        public EventScreenCopy DetectPerson_EventScreen
        {
            get { return _DetectPerson_EventScreen; }
            set { _DetectPerson_EventScreen = value; OnPropertyChanged("DetectPerson_EventScreen"); }
        }

        private ObservableCollection<OptionView> _DetectPerson_OptionViews = new ObservableCollection<OptionView>();
        public ObservableCollection<OptionView> DetectPerson_OptionViews
        {
            get { return _DetectPerson_OptionViews; }
        }

        private OptionView _DetectPerson_SelectedOptionview = null;
        public OptionView DetectPerson_SelectedOptionview
        {
            get { return _DetectPerson_SelectedOptionview; }
            set { _DetectPerson_SelectedOptionview = value; OnPropertyChanged("DetectPerson_SelectedOptionview"); }
        }

        bool _DetectPerson_IsEventScreenBlink = false;
        public bool DetectPerson_IsEventScreenBlink
        {
            get { return _DetectPerson_IsEventScreenBlink; }
            set { _DetectPerson_IsEventScreenBlink = value; OnPropertyChanged("DetectPerson_IsEventScreenBlink"); }
        }

        double _DetectPerson_EventScreenBlinkIntervalMilliSec = 0;
        public double DetectPerson_EventScreenBlinkIntervalMilliSec
        {
            get { return _DetectPerson_EventScreenBlinkIntervalMilliSec; }
            set { _DetectPerson_EventScreenBlinkIntervalMilliSec = value; OnPropertyChanged("DetectPerson_EventScreenBlinkIntervalMilliSec"); }
        }

        EventScreenCopy _DetectPerson_EventScreenBlink = null;
        public EventScreenCopy DetectPerson_EventScreenBlink
        {
            get { return _DetectPerson_EventScreenBlink; }
            set { _DetectPerson_EventScreenBlink = value; OnPropertyChanged("DetectPerson_EventScreenBlink"); }
        }

        #endregion

        #region [ 자전거 검지 ]

        double _DetectBicycle_EventViewHoldingTimeSec = 0;
        public double DetectBicycle_EventViewHoldingTimeSec
        {
            get { return _DetectBicycle_EventViewHoldingTimeSec; }
            set { _DetectBicycle_EventViewHoldingTimeSec = value; OnPropertyChanged("DetectBicycle_EventViewHoldingTimeSec"); }
        }

        EventScreenCopy _DetectBicycle_EventScreen = null;
        public EventScreenCopy DetectBicycle_EventScreen
        {
            get { return _DetectBicycle_EventScreen; }
            set { _DetectBicycle_EventScreen = value; OnPropertyChanged("DetectBicycle_EventScreen"); }
        }

        #endregion

        #region [ 이륜차 검지 ]

        double _DetectMotorBike_EventViewHoldingTimeSec = 0;
        public double DetectMotorBike_EventViewHoldingTimeSec
        {
            get { return _DetectMotorBike_EventViewHoldingTimeSec; }
            set { _DetectMotorBike_EventViewHoldingTimeSec = value; OnPropertyChanged("DetectMotorBike_EventViewHoldingTimeSec"); }
        }

        bool _DetectMotorBike_IsDoubleInfoMode = false;
        public bool DetectMotorBike_IsDoubleInfoMode
        {
            get { return _DetectMotorBike_IsDoubleInfoMode; }
            set { _DetectMotorBike_IsDoubleInfoMode = value; OnPropertyChanged("DetectMotorBike_IsDoubleInfoMode"); }
        }

        EventScreenCopy _DetectMotorBike_EventScreen = null;
        public EventScreenCopy DetectMotorBike_EventScreen
        {
            get { return _DetectMotorBike_EventScreen; }
            set { _DetectMotorBike_EventScreen = value; OnPropertyChanged("DetectMotorBike_EventScreen"); }
        }

        bool _DetectMotorBike_IsEventScreenBlink = false;
        public bool DetectMotorBike_IsEventScreenBlink
        {
            get { return _DetectMotorBike_IsEventScreenBlink; }
            set { _DetectMotorBike_IsEventScreenBlink = value; OnPropertyChanged("DetectMotorBike_IsEventScreenBlink"); }
        }

        double _DetectMotorBike_EventScreenBlinkIntervalMilliSec = 0;
        public double DetectMotorBike_EventScreenBlinkIntervalMilliSec
        {
            get { return _DetectMotorBike_EventScreenBlinkIntervalMilliSec; }
            set { _DetectMotorBike_EventScreenBlinkIntervalMilliSec = value; OnPropertyChanged("DetectMotorBike_EventScreenBlinkIntervalMilliSec"); }
        }

        EventScreenCopy _DetectMotorBike_EventScreenBlink = null;
        public EventScreenCopy DetectMotorBike_EventScreenBlink
        {
            get { return _DetectMotorBike_EventScreenBlink; }
            set { _DetectMotorBike_EventScreenBlink = value; OnPropertyChanged("DetectMotorBike_EventScreenBlink"); }
        }

        EventScreenCopy _DetectMotorBike_EventDoubleInfoScreen = null;
        public EventScreenCopy DetectMotorBike_EventDoubleInfoScreen
        {
            get { return _DetectMotorBike_EventDoubleInfoScreen; }
            set { _DetectMotorBike_EventDoubleInfoScreen = value; OnPropertyChanged("DetectMotorBike_EventDoubleInfoScreen"); }
        }

        bool _DetectMotorBike_IsEventDoubleInfoScreenBlink = false;
        public bool DetectMotorBike_IsEventDoubleInfoScreenBlink
        {
            get { return _DetectMotorBike_IsEventDoubleInfoScreenBlink; }
            set { _DetectMotorBike_IsEventDoubleInfoScreenBlink = value; OnPropertyChanged("DetectMotorBike_IsEventDoubleInfoScreenBlink"); }
        }

        double _DetectMotorBike_EventDoubleInfoScreenBlinkIntervalMilliSec = 0;
        public double DetectMotorBike_EventDoubleInfoScreenBlinkIntervalMilliSec
        {
            get { return _DetectMotorBike_EventDoubleInfoScreenBlinkIntervalMilliSec; }
            set { _DetectMotorBike_EventDoubleInfoScreenBlinkIntervalMilliSec = value; OnPropertyChanged("DetectMotorBike_EventDoubleInfoScreenBlinkIntervalMilliSec"); }
        }

        EventScreenCopy _DetectMotorBike_EventDoubleInfoScreenBlink = null;
        public EventScreenCopy DetectMotorBike_EventDoubleInfoScreenBlink
        {
            get { return _DetectMotorBike_EventDoubleInfoScreenBlink; }
            set { _DetectMotorBike_EventDoubleInfoScreenBlink = value; OnPropertyChanged("DetectMotorBike_EventDoubleInfoScreenBlink"); }
        }

        bool _DetectMotorBike_IsActivateAfterSignPicture = false;
        public bool DetectMotorBike_IsActivateAfterSignPicture
        {
            get { return _DetectMotorBike_IsActivateAfterSignPicture; }
            set { _DetectMotorBike_IsActivateAfterSignPicture = value; OnPropertyChanged("DetectMotorBike_IsActivateAfterSignPicture"); }
        }

        ObservableCollection<FileTile> _DetectMotorBike_AfterSignPictureTiles = new ObservableCollection<FileTile>();
        public ObservableCollection<FileTile> DetectMotorBike_AfterSignPictureTiles
        {
            get { return _DetectMotorBike_AfterSignPictureTiles; }
            set { _DetectMotorBike_AfterSignPictureTiles = value; OnPropertyChanged("DetectMotorBike_AfterSignPictureTiles"); }
        }

        FileTile _DetectMotorBike_AfterSignSelectedPictureTile = null;
        public FileTile DetectMotorBike_AfterSignSelectedPictureTile
        {
            get { return _DetectMotorBike_AfterSignSelectedPictureTile; }
            set
            {
                _DetectMotorBike_AfterSignSelectedPictureTile = value;

                if (value != null)
                {
                    RefreshPropertyGrid(value.Sign.IsImage, (PCLED.ImageType)value.SelectedIndexImageType);
                }

                OnPropertyChanged("DetectMotorBike_AfterSignSelectedPictureTile");
            }
        }

        #endregion

        #endregion

        #endregion

        #region [ Evt ]

        #region [ 기본 문구 ]

        RelayCommand _AddBasicPictureCmd = null;
        public RelayCommand AddBasicPictureCmd
        {
            get { return _AddBasicPictureCmd ?? (_AddBasicPictureCmd = new RelayCommand(OnAddBasicPicture)); }
        }

        void OnAddBasicPicture()
        {
            string Path = SimpleFileDialog.ToPath(new List<SimpleFileDialog.FileFilterList> { SimpleFileDialog.FileFilterList.SharkImageSet , SimpleFileDialog.FileFilterList.SharkVideoSet});

            if (Path != "")
            {
                //PCLED.FileConfig filecfg = new PCLED.FileConfig();
                //filecfg.LoadData(Path);

                PCLED.SignInfo sign = new PCLED.SignInfo(Path);            

                FileTile ftile = new FileTile(BasicPictureTiles.Count, sign, OwnerWin);
                BasicPictureTiles.Add(ftile);

                SelectedBasicPictureTile = ftile;
            }
        }

        RelayCommand _AddWeatherPictureCmd = null;
        public RelayCommand AddWeatherPictureCmd
        {
            get { return _AddWeatherPictureCmd ?? (_AddWeatherPictureCmd = new RelayCommand(OnAddWeatherPicture)); }
        }

        void OnAddWeatherPicture()
        {
            File.WriteAllBytes(PathInfo.Root.ExData.ExWeatherImage, PathInfo.Resource.ExWeatherImage);

            PCLED.SignInfo sign = new PCLED.SignInfo(PathInfo.Root.ExData.ExWeatherImage);
            sign.SignType = PCLED.SignTypes.Weather;

            FileTile ftile = new FileTile(BasicPictureTiles.Count, sign, OwnerWin);
            BasicPictureTiles.Add(ftile);

            SelectedBasicPictureTile = ftile;
        }

        RelayCommand _AddFineDustPictureCmd = null;
        public RelayCommand AddFineDustPictureCmd
        {
            get { return _AddFineDustPictureCmd ?? (_AddFineDustPictureCmd = new RelayCommand(OnAddFineDustPicture)); }
        }

        void OnAddFineDustPicture()
        {
            File.WriteAllBytes(PathInfo.Root.ExData.ExFineDustImage, PathInfo.Resource.ExFineDustImage);

            PCLED.SignInfo sign = new PCLED.SignInfo(PathInfo.Root.ExData.ExFineDustImage);
            sign.SignType = PCLED.SignTypes.FineDust;

            FileTile ftile = new FileTile(BasicPictureTiles.Count, sign, OwnerWin);
            BasicPictureTiles.Add(ftile);

            SelectedBasicPictureTile = ftile;
        }

        RelayCommand _AddMicroFineDustPictureCmd = null;
        public RelayCommand AddMicroFineDustPictureCmd
        {
            get { return _AddMicroFineDustPictureCmd ?? (_AddMicroFineDustPictureCmd = new RelayCommand(OnAddMicroFineDustPicture)); }
        }

        void OnAddMicroFineDustPicture()
        {
            File.WriteAllBytes(PathInfo.Root.ExData.ExMicroFineDustImage, PathInfo.Resource.ExMicroFineDustImage);

            PCLED.SignInfo sign = new PCLED.SignInfo(PathInfo.Root.ExData.ExMicroFineDustImage);
            sign.SignType = PCLED.SignTypes.MicroFineDust;

            FileTile ftile = new FileTile(BasicPictureTiles.Count, sign, OwnerWin);
            BasicPictureTiles.Add(ftile);

            SelectedBasicPictureTile = ftile;
        }

        RelayCommand _DelBasicPictureCmd = null;
        public RelayCommand DelBasicPictureCmd
        {
            get { return _DelBasicPictureCmd ?? (_DelBasicPictureCmd = new RelayCommand(OnDelBasicPictureCmd)); }
        }

        void OnDelBasicPictureCmd()
        {
            if (SelectedBasicPictureTile == null)
            {
                string header = "경고";
                string content = $"삭제하시려는 문구를 선택하여 주십시오.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            {
                string header = "경고";
                string content = $"해당 문구 데이터가 전부 삭제됩니다.\n정말로 삭제하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    return;
                }

                BasicPictureTiles.Remove(SelectedBasicPictureTile);
            }
        }

        #endregion

        #region [ 이벤트 ]

        #region [ 일반 ]



        #endregion

        #region [ 정지선 위반 단속 ]

        RelayCommand _StopLine_SetEventScreen = null;
        public RelayCommand StopLine_SetEventScreen
        {
            get { return _StopLine_SetEventScreen ?? (_StopLine_SetEventScreen = new RelayCommand(OnStopLine_SetEventScreen)); }
        }

        void OnStopLine_SetEventScreen()
        {
            AddEventWin win = new AddEventWin(StopLine_EventScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        RelayCommand _StopLine_AddStopSignPictureCmd = null;
        public RelayCommand StopLine_AddStopSignPictureCmd
        {
            get { return _StopLine_AddStopSignPictureCmd ?? (_StopLine_AddStopSignPictureCmd = new RelayCommand(OnStopLine_AddStopSignPictureCmd)); }
        }

        void OnStopLine_AddStopSignPictureCmd()
        {
            string Path = SimpleFileDialog.ToPath(new List<SimpleFileDialog.FileFilterList> { SimpleFileDialog.FileFilterList.SharkImageSet, SimpleFileDialog.FileFilterList.SharkVideoSet });

            if (Path != "")
            {
                //PCLED.FileConfig filecfg = new PCLED.FileConfig();
                //filecfg.LoadData(Path);

                PCLED.SignInfo sign = new PCLED.SignInfo(Path);

                FileTile ftile = new FileTile(StopLine_StopSignPictureTiles.Count, sign, OwnerWin);
                StopLine_StopSignPictureTiles.Add(ftile);

                StopLine_StopSignSelectedPictureTile = ftile;
            }
        }

        RelayCommand _StopLine_DelStopSignPictureCmd = null;
        public RelayCommand StopLine_DelStopSignPictureCmd
        {
            get { return _StopLine_DelStopSignPictureCmd ?? (_DelBasicPictureCmd = new RelayCommand(OnStopLine_DelStopSignPictureCmd)); }
        }

        void OnStopLine_DelStopSignPictureCmd()
        {
            if (StopLine_StopSignSelectedPictureTile == null)
            {
                string header = "경고";
                string content = $"삭제하시려는 문구를 선택하여 주십시오.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            {
                string header = "경고";
                string content = $"해당 문구 데이터가 전부 삭제됩니다.\n정말로 삭제하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    return;
                }

                StopLine_StopSignPictureTiles.Remove(StopLine_StopSignSelectedPictureTile);
            }
        }

        RelayCommand _StopLine_AddNoIntrudeCarSignPictureCmd = null;
        public RelayCommand StopLine_AddNoIntrudeCarSignPictureCmd
        {
            get { return _StopLine_AddNoIntrudeCarSignPictureCmd ?? (_StopLine_AddNoIntrudeCarSignPictureCmd = new RelayCommand(OnStopLine_AddNoIntrudeCarSignPictureCmd)); }
        }

        void OnStopLine_AddNoIntrudeCarSignPictureCmd()
        {
            string Path = SimpleFileDialog.ToPath(new List<SimpleFileDialog.FileFilterList> { SimpleFileDialog.FileFilterList.SharkImageSet, SimpleFileDialog.FileFilterList.SharkVideoSet });

            if (Path != "")
            {
                //PCLED.FileConfig filecfg = new PCLED.FileConfig();
                //filecfg.LoadData(Path);

                PCLED.SignInfo sign = new PCLED.SignInfo(Path);

                FileTile ftile = new FileTile(StopLine_NoIntrudeCarSignPictureTiles.Count, sign, OwnerWin);
                StopLine_NoIntrudeCarSignPictureTiles.Add(ftile);

                StopLine_NoIntrudeCarSignSelectedPictureTile = ftile;
            }
        }

        RelayCommand _StopLine_DelNoIntrudeCarSignPictureCmd = null;
        public RelayCommand StopLine_DelNoIntrudeCarSignPictureCmd
        {
            get { return _StopLine_DelNoIntrudeCarSignPictureCmd ?? (_StopLine_DelNoIntrudeCarSignPictureCmd = new RelayCommand(OnStopLine_DelNoIntrudeCarSignPictureCmd)); }
        }

        void OnStopLine_DelNoIntrudeCarSignPictureCmd()
        {
            if (StopLine_NoIntrudeCarSignSelectedPictureTile == null)
            {
                string header = "경고";
                string content = $"삭제하시려는 문구를 선택하여 주십시오.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            {
                string header = "경고";
                string content = $"해당 문구 데이터가 전부 삭제됩니다.\n정말로 삭제하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    return;
                }

                StopLine_NoIntrudeCarSignPictureTiles.Remove(StopLine_NoIntrudeCarSignSelectedPictureTile);
            }
        }

        #endregion

        #region [ DFS ]

        RelayCommand _DFS_SetEventScreen = null;
        public RelayCommand DFS_SetEventScreen
        {
            get { return _DFS_SetEventScreen ?? (_DFS_SetEventScreen = new RelayCommand(OnDFS_SetEventScreen)); }
        }

        void OnDFS_SetEventScreen()
        {
            AddEventWin win = new AddEventWin(DFS_EventScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        RelayCommand _DFS_SetEventWarningScreen = null;
        public RelayCommand DFS_SetEventWarningScreen
        {
            get { return _DFS_SetEventWarningScreen ?? (_DFS_SetEventWarningScreen = new RelayCommand(OnDFS_SetEventWarningScreen)); }
        }

        void OnDFS_SetEventWarningScreen()
        {
            AddEventWin win = new AddEventWin(DFS_EventWarningScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        #endregion

        #region [ 불법주정차 ]

        RelayCommand _IlligalParking_SetEventScreen = null;
        public RelayCommand IlligalParking_SetEventScreen
        {
            get { return _IlligalParking_SetEventScreen ?? (_IlligalParking_SetEventScreen = new RelayCommand(OnIlligalParking_SetEventScreen)); }
        }

        void OnIlligalParking_SetEventScreen()
        {
            AddEventWin win = new AddEventWin(IlligalParking_EventScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        RelayCommand _IlligalParking_EventSoundChangeCmd = null;
        public RelayCommand IlligalParking_EventSoundChangeCmd
        {
            get { return _IlligalParking_EventSoundChangeCmd ?? (_IlligalParking_EventSoundChangeCmd = new RelayCommand(OnIlligalParking_EventSoundChange)); }
        }

        void OnIlligalParking_EventSoundChange()
        {
            string Path = SimpleFileDialog.ToPath(new List<SimpleFileDialog.FileFilterList> { SimpleFileDialog.FileFilterList.SharkSoundSet });

            if (Path != "")
            {
                IlligalParking_EventSoundPath = Path;
            }
        }

        #endregion

        #region [ 무단횡단 단속 ]

        RelayCommand _DetectJayWalk_SetEventScreen = null;
        public RelayCommand DetectJayWalk_SetEventScreen
        {
            get { return _DetectJayWalk_SetEventScreen ?? (_DetectJayWalk_SetEventScreen = new RelayCommand(OnDetectJayWalk_SetEventScreen)); }
        }

        void OnDetectJayWalk_SetEventScreen()
        {
            AddEventWin win = new AddEventWin(DetectJayWalk_EventScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        // DetectJayWalk_OptionView_AddCmd
        private RelayCommand _DetectJayWalk_OptionView_AddCmd = null;
        public RelayCommand DetectJayWalk_OptionView_AddCmd
        {
            get { return _DetectJayWalk_OptionView_AddCmd ?? (_DetectJayWalk_OptionView_AddCmd = new RelayCommand(OnDetectJayWalk_OptionView_AddCmd)); }
        }
        void OnDetectJayWalk_OptionView_AddCmd()
        {
            AddOptionEventWin win = new AddOptionEventWin(DetectJayWalk_OptionViews);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            if (win.DialogResult == true)
            {
                OptionView view = new OptionView();

                string name = $"OptionView_DetectJayWalk_{win.VM.Index}";                

                PathInfo.ConfirmAndCreateFolder(PathInfo.Root.DisposableData.NameFolder(name));
                PathInfo.ConfirmAndCreateFolder(PathInfo.Root.DisposableData.NameResultFolder(name));
                PathInfo.ConfirmAndCreateFolder(PathInfo.Root.DisposableData.NameEventScreenFolder(name));
                File.WriteAllBytes(PathInfo.Root.DisposableData.NameEventScreenBackgroundImage(name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
                File.WriteAllText(PathInfo.Root.DisposableData.NameEventScreenAllJson(name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
                File.WriteAllText(PathInfo.Root.DisposableData.NameEventScreenEventAreaJson(name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

                view.Index = win.VM.Index;
                view.EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectJayWalk),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.DisposableData.NameEventScreenAllJson(name))),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.DisposableData.NameEventScreenEventAreaJson(name))),
                                                        File.ReadAllBytes(PathInfo.Root.DisposableData.NameEventScreenBackgroundImage(name)));

                EventTile et = EventTiles.First((e) => e.ViewCfg.EventType == Data.RequestInfo.EventCodeType.DetectJayWalk);

                DetectJayWalkView view_v = new DetectJayWalkView(SelectedScreen);
                view_v.OptionIndex = view.Index;
                EventTile op_et = new EventTile(view_v, true);
                op_et.Position = et.EventOptionTiles.Count;
                et.EventOptionTiles.Add(op_et);

                DetectJayWalk_OptionViews.Add(view);
            }
        }

        // DetectJayWalk_OptionView_DelCmd
        private RelayCommand _DetectJayWalk_OptionView_DelCmd = null;
        public RelayCommand DetectJayWalk_OptionView_DelCmd
        {
            get { return _DetectJayWalk_OptionView_DelCmd ?? (_DetectJayWalk_OptionView_DelCmd = new RelayCommand(OnDetectJayWalk_OptionView_DelCmd)); }
        }
        void OnDetectJayWalk_OptionView_DelCmd()
        {
            if (DetectJayWalk_SelectedOptionview == null)
            {
                {
                    string header = "경고";
                    string content = "옵션 화면을 선택하여 주시기 바랍니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                    return;
                }
            }

            {
                string header = "확인";
                string content = $"옵션 번호 : {DetectJayWalk_SelectedOptionview.Index}에 해당하는 화면을 삭제하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    return;
                }

                DetectJayWalk_OptionViews.Remove(DetectJayWalk_SelectedOptionview);
            }
        }

        // DetectJayWalk_OptionView_ModCmd
        private RelayCommand _DetectJayWalk_OptionView_ModCmd = null;
        public RelayCommand DetectJayWalk_OptionView_ModCmd
        {
            get { return _DetectJayWalk_OptionView_ModCmd ?? (_DetectJayWalk_OptionView_ModCmd = new RelayCommand(OnDetectJayWalk_OptionView_ModCmd)); }
        }
        void OnDetectJayWalk_OptionView_ModCmd()
        {
            if (DetectJayWalk_SelectedOptionview == null)
            {
                {
                    string header = "경고";
                    string content = "옵션 화면을 선택하여 주시기 바랍니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                    return;
                }
            }

            AddEventWin win = new AddEventWin(DetectJayWalk_SelectedOptionview.EventScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();

        }

        #endregion

        #region [ 운전자 단속 ]

        RelayCommand _DetectCar_SetEventScreen = null;
        public RelayCommand DetectCar_SetEventScreen
        {
            get { return _DetectCar_SetEventScreen ?? (_DetectCar_SetEventScreen = new RelayCommand(OnDetectCar_SetEventScreen)); }
        }

        void OnDetectCar_SetEventScreen()
        {
            AddEventWin win = new AddEventWin(DetectCar_EventScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        // DetectCar_OptionView_AddCmd
        private RelayCommand _DetectCar_OptionView_AddCmd = null;
        public RelayCommand DetectCar_OptionView_AddCmd
        {
            get { return _DetectCar_OptionView_AddCmd ?? (_DetectCar_OptionView_AddCmd = new RelayCommand(OnDetectCar_OptionView_AddCmd)); }
        }
        void OnDetectCar_OptionView_AddCmd()
        {
            AddOptionEventWin win = new AddOptionEventWin(DetectCar_OptionViews);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            if (win.DialogResult == true)
            {
                OptionView view = new OptionView();

                string name = $"OptionView_DetectCar_{win.VM.Index}";

                PathInfo.ConfirmAndCreateFolder(PathInfo.Root.DisposableData.NameFolder(name));
                PathInfo.ConfirmAndCreateFolder(PathInfo.Root.DisposableData.NameResultFolder(name));
                PathInfo.ConfirmAndCreateFolder(PathInfo.Root.DisposableData.NameEventScreenFolder(name));
                File.WriteAllBytes(PathInfo.Root.DisposableData.NameEventScreenBackgroundImage(name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
                File.WriteAllText(PathInfo.Root.DisposableData.NameEventScreenAllJson(name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
                File.WriteAllText(PathInfo.Root.DisposableData.NameEventScreenEventAreaJson(name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

                view.Index = win.VM.Index;
                view.EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectCar),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.DisposableData.NameEventScreenAllJson(name))),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.DisposableData.NameEventScreenEventAreaJson(name))),
                                                        File.ReadAllBytes(PathInfo.Root.DisposableData.NameEventScreenBackgroundImage(name)));

                EventTile et = EventTiles.First((e) => e.ViewCfg.EventType == Data.RequestInfo.EventCodeType.DetectCar);

                DetectCarView view_v = new DetectCarView(SelectedScreen);
                view_v.OptionIndex = view.Index;
                EventTile op_et = new EventTile(view_v, true);
                op_et.Position = et.EventOptionTiles.Count;
                et.EventOptionTiles.Add(op_et);

                DetectCar_OptionViews.Add(view);
            }
        }

        // DetectCar_OptionView_DelCmd
        private RelayCommand _DetectCar_OptionView_DelCmd = null;
        public RelayCommand DetectCar_OptionView_DelCmd
        {
            get { return _DetectCar_OptionView_DelCmd ?? (_DetectCar_OptionView_DelCmd = new RelayCommand(OnDetectCar_OptionView_DelCmd)); }
        }
        void OnDetectCar_OptionView_DelCmd()
        {
            if (DetectCar_SelectedOptionview == null)
            {
                {
                    string header = "경고";
                    string content = "옵션 화면을 선택하여 주시기 바랍니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                    return;
                }
            }

            {
                string header = "확인";
                string content = $"옵션 번호 : {DetectCar_SelectedOptionview.Index}에 해당하는 화면을 삭제하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    return;
                }

                DetectCar_OptionViews.Remove(DetectCar_SelectedOptionview);
            }
        }

        // DetectCar_OptionView_ModCmd
        private RelayCommand _DetectCar_OptionView_ModCmd = null;
        public RelayCommand DetectCar_OptionView_ModCmd
        {
            get { return _DetectCar_OptionView_ModCmd ?? (_DetectCar_OptionView_ModCmd = new RelayCommand(OnDetectCar_OptionView_ModCmd)); }
        }
        void OnDetectCar_OptionView_ModCmd()
        {
            if (DetectCar_SelectedOptionview == null)
            {
                {
                    string header = "경고";
                    string content = "옵션 화면을 선택하여 주시기 바랍니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                    return;
                }
            }

            AddEventWin win = new AddEventWin(DetectCar_SelectedOptionview.EventScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();

        }

        #endregion

        #region [ 보행자 단속 ]

        RelayCommand _DetectPerson_SetEventScreen = null;
        public RelayCommand DetectPerson_SetEventScreen
        {
            get { return _DetectPerson_SetEventScreen ?? (_DetectPerson_SetEventScreen = new RelayCommand(OnDetectPerson_SetEventScreen)); }
        }

        void OnDetectPerson_SetEventScreen()
        {
            AddEventWin win = new AddEventWin(DetectPerson_EventScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        // DetectPerson_OptionView_AddCmd
        private RelayCommand _DetectPerson_OptionView_AddCmd = null;
        public RelayCommand DetectPerson_OptionView_AddCmd
        {
            get { return _DetectPerson_OptionView_AddCmd ?? (_DetectPerson_OptionView_AddCmd = new RelayCommand(OnDetectPerson_OptionView_AddCmd)); }
        }
        void OnDetectPerson_OptionView_AddCmd()
        {
            AddOptionEventWin win = new AddOptionEventWin(DetectPerson_OptionViews);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            if (win.DialogResult == true)
            {
                OptionView view = new OptionView();

                string name = $"OptionView_DetectPerson_{win.VM.Index}";

                PathInfo.ConfirmAndCreateFolder(PathInfo.Root.DisposableData.NameFolder(name));
                PathInfo.ConfirmAndCreateFolder(PathInfo.Root.DisposableData.NameResultFolder(name));
                PathInfo.ConfirmAndCreateFolder(PathInfo.Root.DisposableData.NameEventScreenFolder(name));
                File.WriteAllBytes(PathInfo.Root.DisposableData.NameEventScreenBackgroundImage(name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
                File.WriteAllText(PathInfo.Root.DisposableData.NameEventScreenAllJson(name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
                File.WriteAllText(PathInfo.Root.DisposableData.NameEventScreenEventAreaJson(name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

                view.Index = win.VM.Index;
                view.EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectPerson),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.DisposableData.NameEventScreenAllJson(name))),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.DisposableData.NameEventScreenEventAreaJson(name))),
                                                        File.ReadAllBytes(PathInfo.Root.DisposableData.NameEventScreenBackgroundImage(name)));

                EventTile et = EventTiles.First((e) => e.ViewCfg.EventType == Data.RequestInfo.EventCodeType.DetectPerson);

                DetectPersonView view_v = new DetectPersonView(SelectedScreen);
                view_v.OptionIndex = view.Index;
                EventTile op_et = new EventTile(view_v, true);
                op_et.Position = et.EventOptionTiles.Count;
                et.EventOptionTiles.Add(op_et);

                DetectPerson_OptionViews.Add(view);
            }
        }

        // DetectPerson_OptionView_DelCmd
        private RelayCommand _DetectPerson_OptionView_DelCmd = null;
        public RelayCommand DetectPerson_OptionView_DelCmd
        {
            get { return _DetectPerson_OptionView_DelCmd ?? (_DetectPerson_OptionView_DelCmd = new RelayCommand(OnDetectPerson_OptionView_DelCmd)); }
        }
        void OnDetectPerson_OptionView_DelCmd()
        {
            if (DetectPerson_SelectedOptionview == null)
            {
                {
                    string header = "경고";
                    string content = "옵션 화면을 선택하여 주시기 바랍니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                    return;
                }
            }

            {
                string header = "확인";
                string content = $"옵션 번호 : {DetectPerson_SelectedOptionview.Index}에 해당하는 화면을 삭제하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    return;
                }

                DetectPerson_OptionViews.Remove(DetectPerson_SelectedOptionview);
            }
        }

        // DetectPerson_OptionView_ModCmd
        private RelayCommand _DetectPerson_OptionView_ModCmd = null;
        public RelayCommand DetectPerson_OptionView_ModCmd
        {
            get { return _DetectPerson_OptionView_ModCmd ?? (_DetectPerson_OptionView_ModCmd = new RelayCommand(OnDetectPerson_OptionView_ModCmd)); }
        }
        void OnDetectPerson_OptionView_ModCmd()
        {
            if (DetectPerson_SelectedOptionview == null)
            {
                {
                    string header = "경고";
                    string content = "옵션 화면을 선택하여 주시기 바랍니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                    return;
                }
            }

            AddEventWin win = new AddEventWin(DetectPerson_SelectedOptionview.EventScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();

        }

        RelayCommand _DetectPerson_SetEventScreenBlink = null;
        public RelayCommand DetectPerson_SetEventScreenBlink
        {
            get { return _DetectPerson_SetEventScreenBlink ?? (_DetectPerson_SetEventScreenBlink = new RelayCommand(OnDetectPerson_SetEventScreenBlink)); }
        }

        void OnDetectPerson_SetEventScreenBlink()
        {
            AddEventWin win = new AddEventWin(DetectPerson_EventScreenBlink);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        #endregion

        #region [ 자전거 단속 ]

        RelayCommand _DetectBicycle_SetEventScreen = null;
        public RelayCommand DetectBicycle_SetEventScreen
        {
            get { return _DetectBicycle_SetEventScreen ?? (_DetectBicycle_SetEventScreen = new RelayCommand(OnDetectBicycle_SetEventScreen)); }
        }

        void OnDetectBicycle_SetEventScreen()
        {
            AddEventWin win = new AddEventWin(DetectBicycle_EventScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }



        #endregion

        #region [ 이륜차 단속 ]

        RelayCommand _DetectMotorBike_SetEventScreen = null;
        public RelayCommand DetectMotorBike_SetEventScreen
        {
            get { return _DetectMotorBike_SetEventScreen ?? (_DetectMotorBike_SetEventScreen = new RelayCommand(OnDetectMotorBike_SetEventScreen)); }
        }

        void OnDetectMotorBike_SetEventScreen()
        {
            AddEventWin win = new AddEventWin(DetectMotorBike_EventScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        RelayCommand _DetectMotorBike_SetEventScreenBlink = null;
        public RelayCommand DetectMotorBike_SetEventScreenBlink
        {
            get { return _DetectMotorBike_SetEventScreenBlink ?? (_DetectMotorBike_SetEventScreenBlink = new RelayCommand(OnDetectMotorBike_SetEventScreenBlink)); }
        }

        void OnDetectMotorBike_SetEventScreenBlink()
        {
            AddEventWin win = new AddEventWin(DetectMotorBike_EventScreenBlink);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        RelayCommand _DetectMotorBike_SetEventDoubleInfoScreen = null;
        public RelayCommand DetectMotorBike_SetEventDoubleInfoScreen
        {
            get { return _DetectMotorBike_SetEventDoubleInfoScreen ?? (_DetectMotorBike_SetEventDoubleInfoScreen = new RelayCommand(OnDetectMotorBike_SetEventDoubleInfoScreen)); }
        }

        void OnDetectMotorBike_SetEventDoubleInfoScreen()
        {
            AddEventWin win = new AddEventWin(DetectMotorBike_EventDoubleInfoScreen);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        RelayCommand _DetectMotorBike_SetEventDoubleInfoScreenBlink = null;
        public RelayCommand DetectMotorBike_SetEventDoubleInfoScreenBlink
        {
            get { return _DetectMotorBike_SetEventDoubleInfoScreenBlink ?? (_DetectMotorBike_SetEventDoubleInfoScreenBlink = new RelayCommand(OnDetectMotorBike_SetEventDoubleInfoScreenBlink)); }
        }

        void OnDetectMotorBike_SetEventDoubleInfoScreenBlink()
        {
            AddEventWin win = new AddEventWin(DetectMotorBike_EventDoubleInfoScreenBlink);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            win.ShowDialog();
        }

        RelayCommand _DetectMotorBike_AddAfterSignPictureCmd = null;
        public RelayCommand DetectMotorBike_AddAfterSignPictureCmd
        {
            get { return _DetectMotorBike_AddAfterSignPictureCmd ?? (_DetectMotorBike_AddAfterSignPictureCmd = new RelayCommand(OnDetectMotorBike_AddAfterSignPictureCmd)); }
        }

        void OnDetectMotorBike_AddAfterSignPictureCmd()
        {
            string Path = SimpleFileDialog.ToPath(new List<SimpleFileDialog.FileFilterList> { SimpleFileDialog.FileFilterList.SharkImageSet, SimpleFileDialog.FileFilterList.SharkVideoSet });

            if (Path != "")
            {
                //PCLED.FileConfig filecfg = new PCLED.FileConfig();
                //filecfg.LoadData(Path);

                PCLED.SignInfo sign = new PCLED.SignInfo(Path);

                FileTile ftile = new FileTile(DetectMotorBike_AfterSignPictureTiles.Count, sign, OwnerWin);
                DetectMotorBike_AfterSignPictureTiles.Add(ftile);

                DetectMotorBike_AfterSignSelectedPictureTile = ftile;
            }
        }

        RelayCommand _DetectMotorBike_DelAfterSignPictureCmd = null;
        public RelayCommand DetectMotorBike_DelAfterSignPictureCmd
        {
            get { return _DetectMotorBike_DelAfterSignPictureCmd ?? (_DetectMotorBike_DelAfterSignPictureCmd = new RelayCommand(OnDetectMotorBike_DelAfterSignPictureCmd)); }
        }

        void OnDetectMotorBike_DelAfterSignPictureCmd()
        {
            if (DetectMotorBike_AfterSignSelectedPictureTile == null)
            {
                string header = "경고";
                string content = $"삭제하시려는 문구를 선택하여 주십시오.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            {
                string header = "경고";
                string content = $"해당 문구 데이터가 전부 삭제됩니다.\n정말로 삭제하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    return;
                }

                DetectMotorBike_AfterSignPictureTiles.Remove(DetectMotorBike_AfterSignSelectedPictureTile);
            }
        }

        #endregion

        #endregion

        RelayCommand<ModScreenWin> _ModCmd;
        public RelayCommand<ModScreenWin> ModCmd
        {
            get { return _ModCmd ?? (_ModCmd = new RelayCommand<ModScreenWin>(OnMod)); }
        }

        void OnMod(ModScreenWin win)
        {
            if (Name == "")
            {
                string header = "경고";
                string content = "이름을 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }


            {
                string header = "확인";
                string content = "화면 정보를 저장하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";


                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    win.DialogResult = true;
                    win.Close();
                }
            }

        }

        RelayCommand<ModScreenWin> _CloseCmd;
        public RelayCommand<ModScreenWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<ModScreenWin>(OnClose)); }
        }

        void OnClose(ModScreenWin win)
        {
            win.Close();
        }

        #endregion

        #region [ Func ]

        public void RefreshPropertyGrid(bool IsImage, PCLED.ImageType itype)
        {
            OwnerWin.PG_ImageFormat.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageStop_HoldingTime.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageSlide_Speed.Visibility = Visibility.Collapsed;
            OwnerWin.PG_VideoSpeed.Visibility = Visibility.Collapsed;

            OwnerWin.PG_ImageFormat_StopLine.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageStop_HoldingTime_StopLine.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageSlide_Speed_StopLine.Visibility = Visibility.Collapsed;
            OwnerWin.PG_VideoSpeed_StopLine.Visibility = Visibility.Collapsed;

            OwnerWin.PG_ImageFormat_StopLine_NoIntrudeCar.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageStop_HoldingTime_StopLine_NoIntrudeCar.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageSlide_Speed_StopLine_NoIntrudeCar.Visibility = Visibility.Collapsed;
            OwnerWin.PG_VideoSpeed_StopLine_NoIntrudeCar.Visibility = Visibility.Collapsed;

            OwnerWin.PG_ImageFormat_DetectMotorBike.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageStop_HoldingTime_DetectMotorBike.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageSlide_Speed_DetectMotorBike.Visibility = Visibility.Collapsed;
            OwnerWin.PG_VideoSpeed_DetectMotorBike.Visibility = Visibility.Collapsed;

            if (IsImage)
            {
                OwnerWin.PG_ImageFormat.Visibility = Visibility.Visible;
                OwnerWin.PG_ImageFormat_StopLine.Visibility = Visibility.Visible;
                OwnerWin.PG_ImageFormat_StopLine_NoIntrudeCar.Visibility = Visibility.Visible;
                OwnerWin.PG_ImageFormat_DetectMotorBike.Visibility = Visibility.Visible;

                switch (itype)
                {
                    case PCLED.ImageType.Stop:
                        {
                            OwnerWin.PG_ImageStop_HoldingTime.Visibility = Visibility.Visible;
                            OwnerWin.PG_ImageStop_HoldingTime_StopLine.Visibility = Visibility.Visible;
                            OwnerWin.PG_ImageStop_HoldingTime_StopLine_NoIntrudeCar.Visibility = Visibility.Visible;
                            OwnerWin.PG_ImageStop_HoldingTime_DetectMotorBike.Visibility = Visibility.Visible;

                            break;
                        }
                    case PCLED.ImageType.Slide:
                        {
                            OwnerWin.PG_ImageSlide_Speed.Visibility = Visibility.Visible;
                            OwnerWin.PG_ImageSlide_Speed_StopLine.Visibility = Visibility.Visible;
                            OwnerWin.PG_ImageSlide_Speed_StopLine_NoIntrudeCar.Visibility = Visibility.Visible;
                            OwnerWin.PG_ImageSlide_Speed_DetectMotorBike.Visibility = Visibility.Visible;

                            break;
                        }
                }
            }
            else
            {
                OwnerWin.PG_VideoSpeed.Visibility = Visibility.Visible;
                OwnerWin.PG_VideoSpeed_StopLine.Visibility = Visibility.Visible;
                OwnerWin.PG_VideoSpeed_StopLine_NoIntrudeCar.Visibility = Visibility.Visible;
                OwnerWin.PG_VideoSpeed_DetectMotorBike.Visibility = Visibility.Visible;

            }
        }

        void InitUI()
        {
            

            #region [ 일반 ]

            Name = SelectedScreen.Name;
            IsActivate = SelectedScreen.IsActivate;
            SelectedMonitorInfoIndex = SelectedScreen.ScreenRect.MonitorIndex;
            PointX = SelectedScreen.ScreenRect.ScreenRect.Left;
            PointY = SelectedScreen.ScreenRect.ScreenRect.Top;
            SizeWidth = SelectedScreen.ScreenRect.ScreenRect.Width;
            SizeHeight = SelectedScreen.ScreenRect.ScreenRect.Height;

            #endregion

            SelectedScreen.IsActivate = false; // 수정 전 화면 동작 멈춤

            #region [ 밝기 ]

            Brightness = SelectedScreen.Brightness;
            IsActivateBrightnessSchedule = SelectedScreen.IsActivateBrightnessSchedule;
            BrightnessScheduleStartTime = new TimeSpan(SelectedScreen.BrightnessScheduleStartTime.Hours, SelectedScreen.BrightnessScheduleStartTime.Minutes, 0);
            BrightnessScheduleEndTime = new TimeSpan(SelectedScreen.BrightnessScheduleEndTime.Hours, SelectedScreen.BrightnessScheduleEndTime.Minutes, 0);
            BrightnessScheduleValue = SelectedScreen.BrightnessScheduleValue;

            #endregion

            #region [ 기본문구 ]

            for (int i = 0; i < SelectedScreen.ViewBasicPicture.Signs.Count; i++)
            {
                FileTile filetile = new FileTile(i, SelectedScreen.ViewBasicPicture.Signs[i], OwnerWin);
                BasicPictureTiles.Add(filetile);
            }

            #endregion

            #region [ 이벤트 ]

            #region [ 일반 ]

            EventTile StopLineTile = new EventTile(SelectedScreen.ViewStopLine);
            EventTiles.Add(StopLineTile);

            EventTile DFSTile = new EventTile(SelectedScreen.ViewDFS);
            EventTiles.Add(DFSTile);

            EventTile IllgalParkingTile = new EventTile(SelectedScreen.ViewIlligalParking);
            EventTiles.Add(IllgalParkingTile);

            EventTile DetectJayWalkTile = new EventTile(SelectedScreen.ViewDetectJayWalk);
            foreach (var optionview in SelectedScreen.ViewDetectJayWalk.OptionViewers)
            {
                EventTile op_et = new EventTile(optionview, true);
                DetectJayWalkTile.EventOptionTiles.Add(op_et);
            }
            EventTiles.Add(DetectJayWalkTile);

            EventTile DetectCarTile = new EventTile(SelectedScreen.ViewDetectCar);
            foreach (var optionview in SelectedScreen.ViewDetectCar.OptionViewers)
            {
                EventTile op_et = new EventTile(optionview, true);
                DetectCarTile.EventOptionTiles.Add(op_et);
            }
            EventTiles.Add(DetectCarTile);

            EventTile DetectPersonTile = new EventTile(SelectedScreen.ViewDetectPerson);
            foreach (var optionview in SelectedScreen.ViewDetectPerson.OptionViewers)
            {
                EventTile op_et = new EventTile(optionview, true);
                DetectPersonTile.EventOptionTiles.Add(op_et);
            }
            EventTiles.Add(DetectPersonTile);

            EventTile DetectBicyclenTile = new EventTile(SelectedScreen.ViewDetectBicycle);
            EventTiles.Add(DetectBicyclenTile);

            EventTile DetectMotorBikeTile = new EventTile(SelectedScreen.ViewDetectMotorBike);
            EventTiles.Add(DetectMotorBikeTile);

            #endregion

            #region [ 정지선 위반 단속 ]

            StopLine_EventViewHoldingTimeSec = SelectedScreen.ViewStopLine.ViewHoldingTimeSec;
            StopLine_SignalDataCheckTimeSec = SelectedScreen.ViewStopLine.SignalDataCheckTimeSec;
            StopLine_EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.StopLine),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.StopLine.EventScreenBackgroundImage(SelectedScreen.Name)));

            /// 이벤트 미리보기 표출 안되서 확인함
            /// 결과적으로 데이터는 잘 불러왔음

            //string json = PathInfo.Root.Screen.Event.StopLine.EventScreenAllJson(SelectedScreen.Name);
            //string area = PathInfo.Root.Screen.Event.StopLine.EventScreenEventAreaJson(SelectedScreen.Name);
            //string pic = PathInfo.Root.Screen.Event.StopLine.EventScreenBackgroundImage(SelectedScreen.Name);

            //string json_t = File.ReadAllText(json);
            //string json_a = File.ReadAllText(area);
            //byte[] pic_b = File.ReadAllBytes(pic);

            //LogFile.WriteLog($"json_t_path : {json}, json_t : {json_t}", "testLog");
            //LogFile.WriteLog($"json_a_path : {area}, json_a : {json_a}", "testLog");
            //LogFile.WriteLog($"pic_b_path : {json}, pic_b : {pic_b.Length}", "testLog");

            ///

            StopLine_IsActivateStopSignPicture = SelectedScreen.ViewStopLine.IsActivateStopSignPicture;

            for (int i = 0; i < SelectedScreen.ViewStopLine.StopSignalSigns.Count; i++)
            {
                FileTile filetile = new FileTile(i, SelectedScreen.ViewStopLine.StopSignalSigns[i], OwnerWin);
                StopLine_StopSignPictureTiles.Add(filetile);
            }

            StopLine_IsActivateNoIntrudeCarSignPicture = SelectedScreen.ViewStopLine.IsActivateNoIntrudeCarPicture;

            for (int i = 0; i < SelectedScreen.ViewStopLine.NoIntrudeCarSigns.Count; i++)
            {
                FileTile filetile = new FileTile(i, SelectedScreen.ViewStopLine.NoIntrudeCarSigns[i], OwnerWin);
                StopLine_NoIntrudeCarSignPictureTiles.Add(filetile);
            }

            #endregion

            #region [ DFS ]

            DFS_EventViewHoldingTimeSec = SelectedScreen.ViewDFS.ViewHoldingTimeSec;
            DFS_RadarWaitTimeSec = SelectedScreen.ViewDFS.RadarWaitTimeSec;
            DFS_EventViewMinimum = SelectedScreen.ViewDFS.EventViewMinimum;
            DFS_EventWarningViewMinimum = SelectedScreen.ViewDFS.EventWarningViewMinimum;
            DFS_EventScreen = new EventScreenCopy(SelectedScreen.Name, $"{Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DFS)} (일반 이벤트)",
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DFS.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DFS.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DFS.EventScreenBackgroundImage(SelectedScreen.Name)));

            DFS_EventWarningScreen = new EventScreenCopy(SelectedScreen.Name, $"{Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DFS)} (과속 이벤트)",
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DFS.EventWarningScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DFS.EventWarningScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DFS.EventWarningScreenBackgroundImage(SelectedScreen.Name)));

            #endregion

            #region [ 불법주정차 ]

            IlligalParking_EventViewHoldingTimeSec = SelectedScreen.ViewIlligalParking.ViewHoldingTimeSec;
            IlligalParking_EventOneParkingView_HoldingTimeMilliSec = SelectedScreen.ViewIlligalParking.EventOneParkingView_HoldingTimeMilliSec;
            IlligalParking_EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.Illigalparking),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.IlligalParking.EventScreenBackgroundImage(SelectedScreen.Name)));
            IlligalParking_IsActivateEventSound = SelectedScreen.ViewIlligalParking.IsActivateEventSound;
            IlligalParking_EventSoundPath = SelectedScreen.ViewIlligalParking.EventSoundPath;
            SelectedScreen.ViewIlligalParking.EventSound.Close();
            SelectedScreen.ViewIlligalParking.EventSound = new System.Windows.Media.MediaPlayer();
            IlligalParking_IsActivateOnlyShowRedSign = SelectedScreen.ViewIlligalParking.IsActivateOnlyShowRedSign;

            #endregion

            #region [ 무단횡단 검지 ]

            DetectJayWalk_EventViewHoldingTimeSec = SelectedScreen.ViewDetectJayWalk.ViewHoldingTimeSec;
            DetectJayWalk_EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectJayWalk),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectJayWalk  .EventScreenBackgroundImage(SelectedScreen.Name)));

            foreach (var optionview in SelectedScreen.ViewDetectJayWalk.OptionViewers)
            {
                OptionView op_view = new OptionView();
                op_view.Index = optionview.OptionIndex;
                op_view.EventViewHoldingTimeSec = optionview.GetOptionView_ViewHoldingTimeSec();
                op_view.EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectJayWalk),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenAllJson(SelectedScreen.Name, optionview.OptionIndex))),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenEventAreaJson(SelectedScreen.Name, optionview.OptionIndex))),
                                                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenBackgroundImage(SelectedScreen.Name, optionview.OptionIndex)));

                DetectJayWalk_OptionViews.Add(op_view);
            }

            #endregion

            #region [ 운전자 검지 ]

            DetectCar_EventViewHoldingTimeSec = SelectedScreen.ViewDetectCar.ViewHoldingTimeSec;
            DetectCar_EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectCar),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectCar.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectCar.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectCar.EventScreenBackgroundImage(SelectedScreen.Name)));

            foreach (var optionview in SelectedScreen.ViewDetectCar.OptionViewers)
            {
                OptionView op_view = new OptionView();
                op_view.Index = optionview.OptionIndex;
                op_view.EventViewHoldingTimeSec = optionview.GetOptionView_ViewHoldingTimeSec();
                op_view.EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectCar),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenAllJson(SelectedScreen.Name, optionview.OptionIndex))),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenEventAreaJson(SelectedScreen.Name, optionview.OptionIndex))),
                                                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenBackgroundImage(SelectedScreen.Name, optionview.OptionIndex)));

                DetectCar_OptionViews.Add(op_view);
            }

            #endregion

            #region [ 보행자 검지 ]

            DetectPerson_EventViewHoldingTimeSec = SelectedScreen.ViewDetectPerson.ViewHoldingTimeSec;
            DetectPerson_EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectPerson),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBackgroundImage(SelectedScreen.Name)));

            DetectPerson_IsEventScreenBlink = SelectedScreen.ViewDetectPerson.IsScreenBlink;
            DetectPerson_EventScreenBlinkIntervalMilliSec = SelectedScreen.ViewDetectPerson.ScreenBlinkIntervalMilliSec;
            DetectPerson_EventScreenBlink = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectPerson),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkBackgroundImage(SelectedScreen.Name)));

            foreach (var optionview in SelectedScreen.ViewDetectPerson.OptionViewers)
            {
                OptionView op_view = new OptionView();
                op_view.Index = optionview.OptionIndex;
                op_view.EventViewHoldingTimeSec = optionview.GetOptionView_ViewHoldingTimeSec();
                op_view.EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectPerson),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenAllJson(SelectedScreen.Name, optionview.OptionIndex))),
                                                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenEventAreaJson(SelectedScreen.Name, optionview.OptionIndex))),
                                                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenBackgroundImage(SelectedScreen.Name, optionview.OptionIndex)));

                DetectPerson_OptionViews.Add(op_view);
            }

            #endregion

            #region [ 자전거 검지 ]

            DetectBicycle_EventViewHoldingTimeSec = SelectedScreen.ViewDetectBicycle.ViewHoldingTimeSec;
            DetectBicycle_EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectBicycle),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenBackgroundImage(SelectedScreen.Name)));

            #endregion

            #region [ 이륜차 검지 ]

            DetectMotorBike_EventViewHoldingTimeSec = SelectedScreen.ViewDetectMotorBike.ViewHoldingTimeSec;
            DetectMotorBike_IsDoubleInfoMode = SelectedScreen.ViewDetectMotorBike.IsDoubleInfoMode;
            DetectMotorBike_EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectMotorBike),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBackgroundImage(SelectedScreen.Name)));
            DetectMotorBike_EventDoubleInfoScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectMotorBike),
               JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenAllJson(SelectedScreen.Name))),
               JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenEventAreaJson(SelectedScreen.Name))),
               File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBackgroundImage(SelectedScreen.Name)));

            DetectMotorBike_IsEventScreenBlink = SelectedScreen.ViewDetectMotorBike.IsScreenBlink;
            DetectMotorBike_EventScreenBlinkIntervalMilliSec = SelectedScreen.ViewDetectMotorBike.ScreenBlinkIntervalMilliSec;
            DetectMotorBike_EventScreenBlink = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectMotorBike),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkBackgroundImage(SelectedScreen.Name)));

            DetectMotorBike_IsEventDoubleInfoScreenBlink = SelectedScreen.ViewDetectMotorBike.IsDoubleScreenBlink;
            DetectMotorBike_EventDoubleInfoScreenBlinkIntervalMilliSec = SelectedScreen.ViewDetectMotorBike.DoubleScreenBlinkIntervalMilliSec;
            DetectMotorBike_EventDoubleInfoScreenBlink = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectMotorBike),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkBackgroundImage(SelectedScreen.Name)));

            DetectMotorBike_IsActivateAfterSignPicture = SelectedScreen.ViewDetectMotorBike.IsActivateAfterSignPicture;

            for (int i = 0; i < SelectedScreen.ViewDetectMotorBike.AfterSigns.Count; i++)
            {
                FileTile filetile = new FileTile(i, SelectedScreen.ViewDetectMotorBike.AfterSigns[i], OwnerWin);
                DetectMotorBike_AfterSignPictureTiles.Add(filetile);
            }

            #endregion

            #endregion

        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public ModScreenWinViewModel(ModScreenWin owner, ScreenInfo selectedscreen)
        {
            OwnerWin = owner;

            SelectedScreen = selectedscreen;


            Init();

            //for (int i = 0; i < 10; i++)
            //{
            //    BasicPictureTiles.Add(new FileTile(i, new FileConfig(), OwnerWin));
            //}

            //SelectedBasicPictureTile = BasicPictureTiles[0];
        }
    }
}
