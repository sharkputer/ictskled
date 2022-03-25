using IctSkCommon;
using IctSkCommon.Dialog;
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
        public FileConfig FileCfg = null;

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

                OwnerWin?.vm?.RefreshPropertyGrid(FileCfg.Ftype, (ImageType)value);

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
            FileForm = CollectConverter.FileType2String(FileCfg.Ftype);
            FileTail = FileCfg.FileTail;
            SelectedIndexImageType = (int)FileCfg.Itype;
            ViewHoldingTimeSec = FileCfg.ViewHoldingTimeSec;
            SlideSpeed = CollectConverter.SlideTime2Value(FileCfg.ViewSlideSpeed);
            VideoSpeed = CollectConverter.VideoSpeedRatio2Value(FileCfg.VideoSpeed);
            ThumbNail = ImageUtils.Byte2ControlsImage(FileCfg.GetThumbNail());
        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public FileTile(int index, FileConfig FileCfg, ModScreenWin owner)
        {
            OwnerWin = owner;
            this.FileCfg = FileCfg;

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
                    RefreshPropertyGrid(value.FileCfg.Ftype, (ImageType)value.SelectedIndexImageType);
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

        //BitmapImage _StopLine_EventScreenThumbNail = null;
        //public BitmapImage StopLine_EventScreenThumbNail
        //{
        //    get { return _StopLine_EventScreenThumbNail; }
        //    set { _StopLine_EventScreenThumbNail = value; OnPropertyChanged("StopLine_EventScreenThumbNail"); }
        //}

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
                    RefreshPropertyGrid(value.FileCfg.Ftype, (ImageType)value.SelectedIndexImageType);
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

        //BitmapImage _IlligalParking_EventWarningViewThumbNail = null;
        //public BitmapImage IlligalParking_EventWarningViewThumbNail
        //{
        //    get { return _IlligalParking_EventWarningViewThumbNail; }
        //    set { _IlligalParking_EventWarningViewThumbNail = value; OnPropertyChanged("IlligalParking_EventWarningViewThumbNail"); }
        //}

        EventScreenCopy _IlligalParking_EventScreen = null;
        public EventScreenCopy IlligalParking_EventScreen
        {
            get { return _IlligalParking_EventScreen; }
            set { _IlligalParking_EventScreen = value; OnPropertyChanged("IlligalParking_EventScreen"); }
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
                FileConfig filecfg = new FileConfig();
                filecfg.LoadData(Path);

                FileTile ftile = new FileTile(BasicPictureTiles.Count, filecfg, OwnerWin);
                BasicPictureTiles.Add(ftile);

                SelectedBasicPictureTile = ftile;
            }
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
                FileConfig filecfg = new FileConfig();
                filecfg.LoadData(Path);

                FileTile ftile = new FileTile(StopLine_StopSignPictureTiles.Count, filecfg, OwnerWin);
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

        public void RefreshPropertyGrid(FileType ftype, ImageType itype)
        {
            OwnerWin.PG_ImageFormat.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageStop_HoldingTime.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageSlide_Speed.Visibility = Visibility.Collapsed;
            OwnerWin.PG_VideoSpeed.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageFormat_StopLine.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageStop_HoldingTime_StopLine.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageSlide_Speed_StopLine.Visibility = Visibility.Collapsed;
            OwnerWin.PG_VideoSpeed_StopLine.Visibility = Visibility.Collapsed;

            switch (ftype)
            {
                case FileType.Image:
                    {
                        OwnerWin.PG_ImageFormat.Visibility = Visibility.Visible;
                        OwnerWin.PG_ImageFormat_StopLine.Visibility = Visibility.Visible;

                        switch (itype)
                        {
                            case ImageType.Stop:
                                {
                                    OwnerWin.PG_ImageStop_HoldingTime.Visibility = Visibility.Visible;
                                    OwnerWin.PG_ImageStop_HoldingTime_StopLine.Visibility = Visibility.Visible;
                                    break;
                                }
                            case ImageType.Slide:
                                {
                                    OwnerWin.PG_ImageSlide_Speed.Visibility = Visibility.Visible;
                                    OwnerWin.PG_ImageSlide_Speed_StopLine.Visibility = Visibility.Visible;
                                    break;
                                }
                        }

                        break;
                    }
                case FileType.Video:
                    {
                        OwnerWin.PG_VideoSpeed.Visibility = Visibility.Visible;
                        OwnerWin.PG_VideoSpeed_StopLine.Visibility = Visibility.Visible;
                        break;
                    }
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

            for (int i = 0; i < SelectedScreen.ViewBasicPicture.Files.Count; i++)
            {
                FileTile filetile = new FileTile(i, SelectedScreen.ViewBasicPicture.Files[i], OwnerWin);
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

            #endregion

            #region [ 정지선 위반 단속 ]

            StopLine_EventViewHoldingTimeSec = SelectedScreen.ViewStopLine.ViewHoldingTimeSec;
            StopLine_SignalDataCheckTimeSec = SelectedScreen.ViewStopLine.SignalDataCheckTimeSec;
            StopLine_EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.StopLine),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.StopLine.EventScreenBackgroundImage(SelectedScreen.Name)));

            StopLine_IsActivateStopSignPicture = SelectedScreen.ViewStopLine.IsActivateStopSignPicture;

            for (int i = 0; i < SelectedScreen.ViewStopLine.StopSignFiles.Count; i++)
            {
                FileTile filetile = new FileTile(i, SelectedScreen.ViewStopLine.StopSignFiles[i], OwnerWin);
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
            IlligalParking_EventScreen = new EventScreenCopy(SelectedScreen.Name, Data.RequestInfo.GetEventCodeToName(Data.RequestInfo.EventCodeType.StopLine),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenAllJson(SelectedScreen.Name))),
                JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenEventAreaJson(SelectedScreen.Name))),
                File.ReadAllBytes(PathInfo.Root.Screen.Event.IlligalParking.EventScreenBackgroundImage(SelectedScreen.Name)));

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
