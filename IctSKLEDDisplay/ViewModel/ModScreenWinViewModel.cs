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

        BaseViewConfig ViewCfg = null;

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

        #endregion

        #region [ Func ]

        void InitUI()
        {
            Position = ViewCfg.ZIndex;
            Name = Data.RequestInfo.GetEventCodeToName(ViewCfg.EventType);
            IsActivate = ViewCfg.IsActivate;
        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public EventTile(BaseViewConfig viewcfg)
        {
            ViewCfg = viewcfg;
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

        EventScreenCopy _DetectMotorBike_EventDoubleInfoScreen = null;
        public EventScreenCopy DetectMotorBike_EventDoubleInfoScreen
        {
            get { return _DetectMotorBike_EventDoubleInfoScreen; }
            set { _DetectMotorBike_EventDoubleInfoScreen = value; OnPropertyChanged("DetectMotorBike_EventDoubleInfoScreen"); }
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

            OwnerWin.PG_ImageFormat_DetectMotorBike.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageStop_HoldingTime_DetectMotorBike.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageSlide_Speed_DetectMotorBike.Visibility = Visibility.Collapsed;
            OwnerWin.PG_VideoSpeed_DetectMotorBike.Visibility = Visibility.Collapsed;

            if (IsImage)
            {
                OwnerWin.PG_ImageFormat.Visibility = Visibility.Visible;
                OwnerWin.PG_ImageFormat_StopLine.Visibility = Visibility.Visible;
                OwnerWin.PG_ImageFormat_DetectMotorBike.Visibility = Visibility.Visible;

                switch (itype)
                {
                    case PCLED.ImageType.Stop:
                        {
                            OwnerWin.PG_ImageStop_HoldingTime.Visibility = Visibility.Visible;
                            OwnerWin.PG_ImageStop_HoldingTime_StopLine.Visibility = Visibility.Visible;
                            OwnerWin.PG_ImageStop_HoldingTime_DetectMotorBike.Visibility = Visibility.Visible;

                            break;
                        }
                    case PCLED.ImageType.Slide:
                        {
                            OwnerWin.PG_ImageSlide_Speed.Visibility = Visibility.Visible;
                            OwnerWin.PG_ImageSlide_Speed_StopLine.Visibility = Visibility.Visible;
                            OwnerWin.PG_ImageSlide_Speed_DetectMotorBike.Visibility = Visibility.Visible;

                            break;
                        }
                }
            }
            else
            {
                OwnerWin.PG_VideoSpeed.Visibility = Visibility.Visible;
                OwnerWin.PG_VideoSpeed_StopLine.Visibility = Visibility.Visible;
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
            EventTiles.Add(DetectJayWalkTile);

            EventTile DetectCarTile = new EventTile(SelectedScreen.ViewDetectCar);
            EventTiles.Add(DetectCarTile);

            EventTile DetectPersonTile = new EventTile(SelectedScreen.ViewDetectPerson);
            EventTiles.Add(DetectPersonTile);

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

            #endregion

            #region [ 운전자 검지 ]

            DetectCar_EventViewHoldingTimeSec = SelectedScreen.ViewDetectCar.ViewHoldingTimeSec;
            DetectCar_EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectCar),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectCar.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectCar.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectCar.EventScreenBackgroundImage(SelectedScreen.Name)));

            #endregion

            #region [ 보행자 검지 ]

            DetectPerson_EventViewHoldingTimeSec = SelectedScreen.ViewDetectPerson.ViewHoldingTimeSec;
            DetectPerson_EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.DetectPerson),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBackgroundImage(SelectedScreen.Name)));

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
