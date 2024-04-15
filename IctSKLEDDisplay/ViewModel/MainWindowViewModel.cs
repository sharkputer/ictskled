using IctSkCommon;
using IctSKLEDDisplay.Window;
using System.Collections.ObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls;
using IctSKLEDDisplay.Model;
using IctSKLEDDisplay.Model.EventInfo;
using System.Windows;
using IctSKLEDDisplay.Model.ScreenConfig;
using System.IO;
using IctSkCommon.LED;
using IctSkCommon.Utils;

namespace IctSKLEDDisplay.ViewModel
{
    public class MainWindowViewModel : Notifier
    {
        #region [ Prop ] 

        RadWindow OwnerWin = null;

        int _TabSelectedIndex = 0;
        public int TabSelectedIndex
        {
            get { return _TabSelectedIndex; }
            set
            {
                _TabSelectedIndex = value;
                OnPropertyChanged("TabSelectedIndex");
                OnPropertyChanged("AddToolTip");
                OnPropertyChanged("DelToolTip");
                OnPropertyChanged("ModToolTip");
            }
        }

        #region [ ToolTip ]

        public string AddToolTip
        {
            get
            {
                string ToolTip = "";

                switch(TabSelectedIndex)
                {
                    case 0:
                        {
                            ToolTip = "서버 추가";
                            break;
                        }
                    case 1:
                        {
                            ToolTip = "화면 추가";
                            break;
                        }
                }

                return ToolTip;
            }
        }

        public string DelToolTip
        {
            get
            {
                string ToolTip = "";

                switch (TabSelectedIndex)
                {
                    case 0:
                        {
                            ToolTip = "서버 삭제";
                            break;
                        }
                    case 1:
                        {
                            ToolTip = "화면 삭제";
                            break;
                        }
                }

                return ToolTip;
            }
        }

        public string ModToolTip
        {
            get
            {
                string ToolTip = "";

                switch (TabSelectedIndex)
                {
                    case 0:
                        {
                            ToolTip = "서버 수정";
                            break;
                        }
                    case 1:
                        {
                            ToolTip = "화면 수정";
                            break;
                        }
                }

                return ToolTip;
            }
        }

        #endregion

        ObservableCollection<ServerInfo> _ServerInfos = new ObservableCollection<ServerInfo>();
        public ObservableCollection<ServerInfo> ServerInfos
        {
            get { return _ServerInfos; }
            set { _ServerInfos = value; OnPropertyChanged("ServerInfos"); }
        }

        ServerInfo _SelectedServerInfo = null;
        public ServerInfo SelectedServerInfo
        {
            get { return _SelectedServerInfo; }
            set { _SelectedServerInfo = value; OnPropertyChanged("SelectedServerInfo"); }
        }

        ObservableCollection<ScreenInfo> _ScreenInfos = new ObservableCollection<ScreenInfo>();
        public ObservableCollection<ScreenInfo> ScreenInfos
        {
            get { return _ScreenInfos; }
            set { _ScreenInfos = value; OnPropertyChanged("ScreenInfos"); }
        }

        ScreenInfo _SelectedScreenInfo = null;
        public ScreenInfo SelectedScreenInfo
        {
            get { return _SelectedScreenInfo; }
            set { _SelectedScreenInfo = value; OnPropertyChanged("SelectedScreenInfo"); }
        }

        bool _IsLogin = false;
        public bool IsLogin
        {
            get { return _IsLogin; }
            set { _IsLogin = value; OnPropertyChanged("IsLogin"); }
        }

        //ObservableCollection<EventScreen> _EventScreenInfos = new ObservableCollection<EventScreen>();
        //public ObservableCollection<EventScreen> EventScreenInfos
        //{
        //    get { return _EventScreenInfos; }
        //    set { _EventScreenInfos = value; OnPropertyChanged("EventScreenInfos"); }
        //}

        //EventScreen _SelectedEventScreenInfo = null;
        //public EventScreen SelectedEventScreenInfo
        //{
        //    get { return _SelectedEventScreenInfo; }
        //    set { _SelectedEventScreenInfo = value; OnPropertyChanged("SelectedEventScreenInfo"); }
        //}

        #endregion

        #region [ Evt ]

        RelayCommand _LoginoutCmd;
        public RelayCommand LoginoutCmd
        {
            get { return _LoginoutCmd ?? (_LoginoutCmd = new RelayCommand(OnLoginout)); }
        }

        void OnLoginout()
        {
            if (IsLogin)
            {
                IsLogin = false;
            }
            else
            {
                LoginWin win = new LoginWin();
                win.Owner = OwnerWin;
                win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                win.ShowDialog();

                if (win.DialogResult == true)
                    IsLogin = true;
            }
        }

        RelayCommand _SystemCmd;
        public RelayCommand SystemCmd
        {
            get { return _SystemCmd ?? (_SystemCmd = new RelayCommand(OnSystem)); }
        }

        void OnSystem()
        {
            SystemWin win = new SystemWin(GlobalVariable.Instance().SysInfo);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            if (win.DialogResult == true)
            {
                ModSystem(win);
            }

            GlobalVariable.Instance().SysInfo.Save();
        }

        RelayCommand _AddCmd;
        public RelayCommand AddCmd
        {
            get { return _AddCmd ?? (_AddCmd = new RelayCommand(OnAdd)); }
        }

        void OnAdd()
        {
            switch(TabSelectedIndex)
            {
                case 0:
                    {
                        AddServerWin win = new AddServerWin();
                        win.Owner = OwnerWin;
                        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        win.ShowDialog();

                        if (win.DialogResult == true)
                        {
                            ServerInfo svr = new ServerInfo(win.vm.Name, win.vm.SelectedIP, win.vm.Port);
                            svr.IsActivate = true;
                            ServerInfos.Add(svr);
                            svr.CreateDatas();
                            svr.SaveAll();
                        }
                        break;
                    }
                case 1:
                    {
                        AddScreenWin win = new AddScreenWin();
                        win.Owner = OwnerWin;
                        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        win.ShowDialog();

                        if (win.DialogResult == true)
                        {
                            ScreenInfo screen = new ScreenInfo(win.vm.Name, new ScreenRectangle(win.vm.SelectedMonitorInfoIndex, win.vm.PointX, win.vm.PointY, win.vm.SizeWidth, win.vm.SizeHeight));
                            screen.IsActivate = true;
                            ScreenInfos.Add(screen);
                            screen.CreateDatas();
                            screen.SaveAll();

                            // 연결된 화면과의 정보를 지우기 위한 작업
                            foreach (ServerInfo svr in ServerInfos)
                                svr.SaveAll();
                        }

                        break;
                    }
                //case 2:
                //    {
                //        AddEventWin win = new AddEventWin();
                //        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
                //        win.ShowDialog();

                //        if (win.DialogResult == true)
                //        {
                //            EventScreen eventscreen = new EventScreen();
                //            eventscreen.Name = win.vm.Name;
                //            eventscreen.EventType = win.vm.EventType;

                //            EventScreenInfos.Add(eventscreen);
                //        }

                //        break;
                //    }
            }
            
        }

        RelayCommand _DelCmd;
        public RelayCommand DelCmd
        {
            get { return _DelCmd ?? (_DelCmd = new RelayCommand(OnDel)); }
        }

        void OnDel()
        {
            switch(TabSelectedIndex)
            {
                case 0:
                    {
                        if (SelectedServerInfo == null)
                        {
                            string header = "경고";
                            string content = "삭제하려는 서버를 선택해주시기 바랍니다.";
                            string okbuttoncontent = "확인";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                            return;
                        }

                        {
                            string header = "경고";
                            string content = $"해당 서버 데이터가 전부 삭제됩니다.\n정말로 삭제하시겠습니까?\n\n선택된 서버 명 : {SelectedServerInfo.Name}";
                            string okbuttoncontent = "확인";
                            string cancelbuttoncontent = "취소";

                            if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                            {
                                return;
                            }
                        }

                        SelectedServerInfo.RemoveAll();
                        ServerInfos.Remove(SelectedServerInfo);
                        
                        break;
                    }
                case 1:
                    {
                        if (SelectedScreenInfo == null)
                        {
                            string header = "경고";
                            string content = "삭제하려는 화면을 선택해주시기 바랍니다.";
                            string okbuttoncontent = "확인";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                            return;
                        }

                        {
                            string header = "경고";
                            string content = $"해당 화면과 데이터가 전부 삭제됩니다.\n정말로 삭제하시겠습니까?\n\n선택된 화면 명 : {SelectedScreenInfo.Name}";
                            string okbuttoncontent = "확인";
                            string cancelbuttoncontent = "취소";

                            if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                            {
                                return;
                            }
                        }

                        SelectedScreenInfo.Screen.Close();
                        SelectedScreenInfo.RemoveAll();
                        ScreenInfos.Remove(SelectedScreenInfo);

                        // 연결된 화면과의 정보를 지우기 위한 작업
                        foreach (ServerInfo svr in ServerInfos)
                            svr.SaveAll();
                        
                        break;
                    }
            }
            
        }

        RelayCommand _ModCmd;
        public RelayCommand ModCmd
        {
            get { return _ModCmd ?? (_ModCmd = new RelayCommand(OnMod)); }
        }

        void OnMod()
        {
            switch (TabSelectedIndex)
            {
                case 0:
                    {
                        if (SelectedServerInfo == null)
                        {
                            string header = "경고";
                            string content = "수정하려는 서버를 선택해주시기 바랍니다.";
                            string okbuttoncontent = "확인";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                            return;
                        }

                        ModServerWin win = new ModServerWin(SelectedServerInfo);
                        win.Owner = this.OwnerWin;
                        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        win.ShowDialog();

                        if (win.DialogResult == true)
                        {
                            ModServer(win);
                        }
                        
                        break;
                    }
                case 1:
                    {
                        if (SelectedScreenInfo == null)
                        {
                            string header = "경고";
                            string content = "수정하려는 화면을 선택해주시기 바랍니다.";
                            string okbuttoncontent = "확인";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                            return;
                        }

                        {
                            string header = "경고";
                            string content = $"화면을 수정하는 동안 해당 화면은 비활성화 처리됩니다.\n수정하시겠습니까?";
                            string okbuttoncontent = "확인";
                            string cancelbuttoncontent = "취소";

                            if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                            {
                                return;
                            }
                        }

                        bool IsActivate = SelectedScreenInfo.IsActivate;

                        ModScreenWin win = new ModScreenWin(SelectedScreenInfo);
                        win.Owner = this.OwnerWin;
                        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        win.ShowDialog();

                       

                        if (win.DialogResult == true)
                        {
                            ModScreen(win);
                        }
                        else
                        {
                            SelectedScreenInfo.IsActivate = IsActivate;
                        }

                        SelectedScreenInfo.ClearEvent();

                        break;
                    }
            }
        }

        RelayCommand _QuickLoginCmd;
        public RelayCommand QuickLoginCmd
        {
            get { return _QuickLoginCmd ?? (_QuickLoginCmd = new RelayCommand(OnQuickLoginCmd)); }
        }

        /// <summary>
        /// 자동 로그인 단축키
        /// </summary>
        void OnQuickLoginCmd()
        {
            IsLogin = true;
        }

        RelayCommand _QuickLogoutCmd;
        public RelayCommand QuickLogoutCmd
        {
            get { return _QuickLogoutCmd ?? (_QuickLogoutCmd = new RelayCommand(OnQuickLogoutCmd)); }
        }

        /// <summary>
        /// 자동 로그인 단축키
        /// </summary>
        void OnQuickLogoutCmd()
        {
            IsLogin = false;
        }



        #endregion

        #region [ Func ]

        void ModSystem(SystemWin win)
        {
            SystemInfo sysinfo = GlobalVariable.Instance().SysInfo;

            sysinfo.PCRestart_IsActivate = win.vm.PCRestart_IsActivate;
            sysinfo.PCRestart_RunTime = win.vm.PCRestart_RunTime;
            sysinfo.PCRestart_ProgramAutoStart = win.vm.PCRestart_ProgramAutoStart;
        }

        void ModServer(ModServerWin win)
        {
            SelectedServerInfo.IsActivate = false;

            SelectedServerInfo.Name = win.vm.Name;
            SelectedServerInfo.IP = win.vm.SelectedIP;
            SelectedServerInfo.Port = win.vm.Port;
            SelectedServerInfo.EventStates = win.vm.CopyEventStates;
            SelectedServerInfo.ServerScreenInfos = win.vm.CopyServerScreenInfos;

            SelectedServerInfo.IsActivate = win.vm.IsActivate;
            SelectedServerInfo.SaveAll();
            
        }

        void ModScreen(ModScreenWin win)
        {
            #region [ 일반 ]

            SelectedScreenInfo.Name = win.vm.Name;
            SelectedScreenInfo.ScreenRect = new ScreenRectangle(
                win.vm.SelectedMonitorInfoIndex,
                win.vm.PointX,
                win.vm.PointY,
                win.vm.SizeWidth,
                win.vm.SizeHeight);

            #endregion

            #region [ 밝기 ]

            SelectedScreenInfo.Brightness = win.vm.Brightness;
            SelectedScreenInfo.IsActivateBrightnessSchedule = win.vm.IsActivateBrightnessSchedule;
            SelectedScreenInfo.BrightnessScheduleStartTime = win.vm.BrightnessScheduleStartTime;
            SelectedScreenInfo.BrightnessScheduleEndTime = win.vm.BrightnessScheduleEndTime;
            SelectedScreenInfo.BrightnessScheduleValue = win.vm.BrightnessScheduleValue;

            #endregion

            #region [ 기본 문구 ]

            SelectedScreenInfo.ViewBasicPicture.Signs.Clear();
            for (int i = 0; i < win.vm.BasicPictureTiles.Count; i++)
            {
                FileTile ftile = win.vm.BasicPictureTiles.FirstOrDefault(x => x.Position == i);

                if (ftile != null)
                {
                    //PCLED.FileConfig fconfig = ftile.FileCfg;
                    //fconfig.FileTail = ftile.FileTail;
                    //fconfig.Itype = (PCLED.ImageType)ftile.SelectedIndexImageType;
                    //fconfig.ViewHoldingTimeSec = ftile.ViewHoldingTimeSec;
                    //fconfig.ViewSlideSpeed = PCLED.CollectConverter.Value2SlideTime(ftile.SlideSpeed);
                    //fconfig.VideoSpeed = PCLED.CollectConverter.Value2VideoSpeedRatio(ftile.VideoSpeed);
                    string filepath = $@"{PathInfo.Root.Screen.BasicPictureFolder(SelectedScreenInfo.Name)}\{i}{ftile.Sign.SignFile.Extension}";
                    if (!ftile.Sign.SignFile.FullName.Contains(filepath))
                    {
                        File.Copy(ftile.Sign.SignFile.FullName, filepath, true);
                    }

                    PCLED.SignInfo sign = new PCLED.SignInfo(filepath);
                    sign.Itype = (PCLED.ImageType)ftile.SelectedIndexImageType;
                    sign.ViewHoldingTimeSec = ftile.ViewHoldingTimeSec;
                    sign.ViewSlideSpeed = PCLED.CollectConverter.Value2SlideTime(ftile.SlideSpeed);
                    sign.VideoSpeed = PCLED.CollectConverter.Value2VideoSpeedRatio(ftile.VideoSpeed);
                    sign.SignType = ftile.Sign.SignType;

                    SelectedScreenInfo.ViewBasicPicture.Signs.Add(sign);
                    
                }
            }

            #endregion

            #region [ 이벤트 ]

            #region [ 일반 ]

            foreach(EventTile etile in win.vm.EventTiles)
            {
                switch(Data.RequestInfo.GetNameToEventCode(etile.Name))
                {
                    case Data.RequestInfo.EventCodeType.StopLine:
                        {
                            SelectedScreenInfo.ViewStopLine.ZIndex = etile.Position;
                            SelectedScreenInfo.ViewStopLine.IsActivate = etile.IsActivate;
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DFS:
                        {
                            SelectedScreenInfo.ViewDFS.ZIndex = etile.Position;
                            SelectedScreenInfo.ViewDFS.IsActivate = etile.IsActivate;
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.Illigalparking:
                        {
                            SelectedScreenInfo.ViewIlligalParking.ZIndex = etile.Position;
                            SelectedScreenInfo.ViewIlligalParking.IsActivate = etile.IsActivate;
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectJayWalk:
                        {
                            SelectedScreenInfo.ViewDetectJayWalk.ZIndex = etile.Position;
                            SelectedScreenInfo.ViewDetectJayWalk.IsActivate = etile.IsActivate;
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectCar:
                        {
                            SelectedScreenInfo.ViewDetectCar.ZIndex = etile.Position;
                            SelectedScreenInfo.ViewDetectCar.IsActivate = etile.IsActivate;
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectPerson:
                        {
                            SelectedScreenInfo.ViewDetectPerson.ZIndex = etile.Position;
                            SelectedScreenInfo.ViewDetectPerson.IsActivate = etile.IsActivate;
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectBicycle:
                        {
                            SelectedScreenInfo.ViewDetectBicycle.ZIndex = etile.Position;
                            SelectedScreenInfo.ViewDetectBicycle.IsActivate = etile.IsActivate;
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectMotorBike:
                        {
                            SelectedScreenInfo.ViewDetectMotorBike.ZIndex = etile.Position;
                            SelectedScreenInfo.ViewDetectMotorBike.IsActivate = etile.IsActivate;
                            break;
                        }
                }
            }

            #endregion

            #region [ 정지선 위반 단속 ]

            SelectedScreenInfo.ViewStopLine.ViewHoldingTimeSec = win.vm.StopLine_EventViewHoldingTimeSec;
            SelectedScreenInfo.ViewStopLine.SignalDataCheckTimeSec = win.vm.StopLine_SignalDataCheckTimeSec;

            //PathInfo.ConfirmAndDeleteFile(PathInfo.Root.Screen.Event.StopLine.EventScreenAllJson(SelectedScreenInfo.Name));
            File.WriteAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenAllJson(SelectedScreenInfo.Name), win.vm.StopLine_EventScreen.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenEventAreaJson(SelectedScreenInfo.Name), win.vm.StopLine_EventScreen.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.StopLine.EventScreenBackgroundImage(SelectedScreenInfo.Name), win.vm.StopLine_EventScreen.BackgroundImage);

            SelectedScreenInfo.ViewStopLine.IsActivateStopSignPicture = win.vm.StopLine_IsActivateStopSignPicture;

            SelectedScreenInfo.ViewStopLine.StopSignalSigns.Clear();
            for (int i = 0; i < win.vm.StopLine_StopSignPictureTiles.Count; i++)
            {
                FileTile ftile = win.vm.StopLine_StopSignPictureTiles.FirstOrDefault(x => x.Position == i);

                if (ftile != null)
                {
                    //PCLED.FileConfig fconfig = ftile.FileCfg;
                    //fconfig.FileTail = ftile.FileTail;
                    //fconfig.Itype = (PCLED.ImageType)ftile.SelectedIndexImageType;
                    //fconfig.ViewHoldingTimeSec = ftile.ViewHoldingTimeSec;
                    //fconfig.ViewSlideSpeed = PCLED.CollectConverter.Value2SlideTime(ftile.SlideSpeed);
                    //fconfig.VideoSpeed = PCLED.CollectConverter.Value2VideoSpeedRatio(ftile.VideoSpeed);

                    string filepath = $@"{PathInfo.Root.Screen.Event.StopLine.StopSignPictureFolder(SelectedScreenInfo.Name)}\{i}{ftile.Sign.SignFile.Extension}";
                    if (!ftile.Sign.SignFile.FullName.Contains(filepath))
                    {
                        File.Copy(ftile.Sign.SignFile.FullName, filepath, true);
                    }

                    PCLED.SignInfo sign = new PCLED.SignInfo(filepath);
                    sign.Itype = (PCLED.ImageType)ftile.SelectedIndexImageType;
                    sign.ViewHoldingTimeSec = ftile.ViewHoldingTimeSec;
                    sign.ViewSlideSpeed = PCLED.CollectConverter.Value2SlideTime(ftile.SlideSpeed);
                    sign.VideoSpeed = PCLED.CollectConverter.Value2VideoSpeedRatio(ftile.VideoSpeed);

                    SelectedScreenInfo.ViewStopLine.StopSignalSigns.Add(sign);
                }
            }

            SelectedScreenInfo.ViewStopLine.IsActivateNoIntrudeCarPicture = win.vm.StopLine_IsActivateNoIntrudeCarSignPicture;

            SelectedScreenInfo.ViewStopLine.NoIntrudeCarSigns.Clear();
            for (int i = 0; i < win.vm.StopLine_NoIntrudeCarSignPictureTiles.Count; i++)
            {
                FileTile ftile = win.vm.StopLine_NoIntrudeCarSignPictureTiles.FirstOrDefault(x => x.Position == i);

                if (ftile != null)
                {
                    //PCLED.FileConfig fconfig = ftile.FileCfg;
                    //fconfig.FileTail = ftile.FileTail;
                    //fconfig.Itype = (PCLED.ImageType)ftile.SelectedIndexImageType;
                    //fconfig.ViewHoldingTimeSec = ftile.ViewHoldingTimeSec;
                    //fconfig.ViewSlideSpeed = PCLED.CollectConverter.Value2SlideTime(ftile.SlideSpeed);
                    //fconfig.VideoSpeed = PCLED.CollectConverter.Value2VideoSpeedRatio(ftile.VideoSpeed);

                    string filepath = $@"{PathInfo.Root.Screen.Event.StopLine.NoIntrudeCarPictureFolder(SelectedScreenInfo.Name)}\{i}{ftile.Sign.SignFile.Extension}";
                    if (!ftile.Sign.SignFile.FullName.Contains(filepath))
                    {
                        File.Copy(ftile.Sign.SignFile.FullName, filepath, true);
                    }

                    PCLED.SignInfo sign = new PCLED.SignInfo(filepath);
                    sign.Itype = (PCLED.ImageType)ftile.SelectedIndexImageType;
                    sign.ViewHoldingTimeSec = ftile.ViewHoldingTimeSec;
                    sign.ViewSlideSpeed = PCLED.CollectConverter.Value2SlideTime(ftile.SlideSpeed);
                    sign.VideoSpeed = PCLED.CollectConverter.Value2VideoSpeedRatio(ftile.VideoSpeed);

                    SelectedScreenInfo.ViewStopLine.NoIntrudeCarSigns.Add(sign);
                }
            }

            #endregion

            #region [ DFS ]

            SelectedScreenInfo.ViewDFS.ViewHoldingTimeSec = win.vm.DFS_EventViewHoldingTimeSec;
            SelectedScreenInfo.ViewDFS.RadarWaitTimeSec = win.vm.DFS_RadarWaitTimeSec;
            SelectedScreenInfo.ViewDFS.EventViewMinimum = win.vm.DFS_EventViewMinimum;
            SelectedScreenInfo.ViewDFS.EventWarningViewMinimum = win.vm.DFS_EventWarningViewMinimum;

            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventScreenAllJson(SelectedScreenInfo.Name), win.vm.DFS_EventScreen.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventScreenEventAreaJson(SelectedScreenInfo.Name), win.vm.DFS_EventScreen.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DFS.EventScreenBackgroundImage(SelectedScreenInfo.Name), win.vm.DFS_EventScreen.BackgroundImage);

            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventWarningScreenAllJson(SelectedScreenInfo.Name), win.vm.DFS_EventWarningScreen.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventWarningScreenEventAreaJson(SelectedScreenInfo.Name), win.vm.DFS_EventWarningScreen.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DFS.EventWarningScreenBackgroundImage(SelectedScreenInfo.Name), win.vm.DFS_EventWarningScreen.BackgroundImage);

            #endregion

            #region [ 불법주정차 ]

            SelectedScreenInfo.ViewIlligalParking.ViewHoldingTimeSec = win.vm.IlligalParking_EventViewHoldingTimeSec;
            SelectedScreenInfo.ViewIlligalParking.EventOneParkingView_HoldingTimeMilliSec = win.vm.IlligalParking_EventOneParkingView_HoldingTimeMilliSec;

            File.WriteAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenAllJson(SelectedScreenInfo.Name), win.vm.IlligalParking_EventScreen.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenEventAreaJson(SelectedScreenInfo.Name), win.vm.IlligalParking_EventScreen.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.IlligalParking.EventScreenBackgroundImage(SelectedScreenInfo.Name), win.vm.IlligalParking_EventScreen.BackgroundImage);

            SelectedScreenInfo.ViewIlligalParking.IsActivateEventSound = win.vm.IlligalParking_IsActivateEventSound;

            if (win.vm.IlligalParking_EventSoundPath != null &&
                win.vm.IlligalParking_EventSoundPath != "")
            {
                string Name = "";
                string[] pathsplit = win.vm.IlligalParking_EventSoundPath.Split('\\');
                Name = pathsplit[pathsplit.Length - 1];
                string realpathsplit = PathInfo.Root.Screen.Event.IlligalParking.EventSoundPath(SelectedScreenInfo.Name, Name);
                File.Copy(win.vm.IlligalParking_EventSoundPath, realpathsplit, true);
                SelectedScreenInfo.ViewIlligalParking.EventSoundPath = realpathsplit;
            }

            SelectedScreenInfo.ViewIlligalParking.IsActivateOnlyShowRedSign = win.vm.IlligalParking_IsActivateOnlyShowRedSign;



            #endregion

            #region [ 무단횡단 ]

            SelectedScreenInfo.ViewDetectJayWalk.ViewHoldingTimeSec = win.vm.DetectJayWalk_EventViewHoldingTimeSec;

            File.WriteAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenAllJson(SelectedScreenInfo.Name), win.vm.DetectJayWalk_EventScreen.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenEventAreaJson(SelectedScreenInfo.Name), win.vm.DetectJayWalk_EventScreen.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenBackgroundImage(SelectedScreenInfo.Name), win.vm.DetectJayWalk_EventScreen.BackgroundImage);

            // 이벤트 옵션 화면 수정 후 결과는 3가지 (추가, 삭제, 수정)
            foreach (var op_view in win.vm.DetectJayWalk_OptionViews)
            {
                if (SelectedScreenInfo.ViewDetectJayWalk.OptionViewers.Any((e) => e.OptionIndex == op_view.Index))
                {
                    // 이미 있는 화면을 수정
                    DetectJayWalkView view = (DetectJayWalkView)SelectedScreenInfo.ViewDetectJayWalk.OptionViewers.First((e) => e.OptionIndex == op_view.Index);
                    view.ViewHoldingTimeSec = op_view.EventViewHoldingTimeSec;
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenAllJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.AllJson.ToString());
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenEventAreaJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.EventArea.ToString());
                    File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenBackgroundImage(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.BackgroundImage);
                }
                else
                {
                    // 화면 추가
                    DetectJayWalkView view = new DetectJayWalkView(SelectedScreenInfo);
                    view.CreateOpViewer(op_view.Index);
                    view.ViewHoldingTimeSec = op_view.EventViewHoldingTimeSec;
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenAllJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.AllJson.ToString());
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenEventAreaJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.EventArea.ToString());
                    File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenBackgroundImage(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.BackgroundImage);

                    SelectedScreenInfo.ViewDetectJayWalk.OptionViewers.Add(view);
                }
            }

            foreach (var op_view in SelectedScreenInfo.ViewDetectJayWalk.OptionViewers)
            {
                if (!win.vm.DetectJayWalk_OptionViews.Any((e) => e.Index == op_view.OptionIndex))
                {
                    // 화면 삭제
                    op_view.DeleteOpViewer();
                    SelectedScreenInfo.ViewDetectJayWalk.OptionViewers.Remove(op_view);
                }
            }



            #endregion

            #region [ 운전자 검지 ]

            SelectedScreenInfo.ViewDetectCar.ViewHoldingTimeSec = win.vm.DetectCar_EventViewHoldingTimeSec;

            File.WriteAllText(PathInfo.Root.Screen.Event.DetectCar.EventScreenAllJson(SelectedScreenInfo.Name), win.vm.DetectCar_EventScreen.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectCar.EventScreenEventAreaJson(SelectedScreenInfo.Name), win.vm.DetectCar_EventScreen.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectCar.EventScreenBackgroundImage(SelectedScreenInfo.Name), win.vm.DetectCar_EventScreen.BackgroundImage);

            // 이벤트 옵션 화면 수정 후 결과는 3가지 (추가, 삭제, 수정)
            foreach (var op_view in win.vm.DetectCar_OptionViews)
            {
                if (SelectedScreenInfo.ViewDetectCar.OptionViewers.Any((e) => e.OptionIndex == op_view.Index))
                {
                    // 이미 있는 화면을 수정
                    DetectCarView view = (DetectCarView)SelectedScreenInfo.ViewDetectCar.OptionViewers.First((e) => e.OptionIndex == op_view.Index);
                    view.ViewHoldingTimeSec = op_view.EventViewHoldingTimeSec;
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenAllJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.AllJson.ToString());
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenEventAreaJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.EventArea.ToString());
                    File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenBackgroundImage(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.BackgroundImage);
                }
                else
                {
                    // 화면 추가
                    DetectCarView view = new DetectCarView(SelectedScreenInfo);
                    view.CreateOpViewer(op_view.Index);
                    view.ViewHoldingTimeSec = op_view.EventViewHoldingTimeSec;
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenAllJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.AllJson.ToString());
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenEventAreaJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.EventArea.ToString());
                    File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenBackgroundImage(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.BackgroundImage);

                    SelectedScreenInfo.ViewDetectCar.OptionViewers.Add(view);
                }
            }

            foreach (var op_view in SelectedScreenInfo.ViewDetectCar.OptionViewers)
            {
                if (!win.vm.DetectCar_OptionViews.Any((e) => e.Index == op_view.OptionIndex))
                {
                    // 화면 삭제
                    op_view.DeleteOpViewer();
                    SelectedScreenInfo.ViewDetectCar.OptionViewers.Remove(op_view);
                }
            }

            #endregion

            #region [ 보행자 검지 ]

            SelectedScreenInfo.ViewDetectPerson.ViewHoldingTimeSec = win.vm.DetectPerson_EventViewHoldingTimeSec;

            File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenAllJson(SelectedScreenInfo.Name), win.vm.DetectPerson_EventScreen.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenEventAreaJson(SelectedScreenInfo.Name), win.vm.DetectPerson_EventScreen.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBackgroundImage(SelectedScreenInfo.Name), win.vm.DetectPerson_EventScreen.BackgroundImage);

            SelectedScreenInfo.ViewDetectPerson.IsScreenBlink = win.vm.DetectPerson_IsEventScreenBlink;
            SelectedScreenInfo.ViewDetectPerson.ScreenBlinkIntervalMilliSec = win.vm.DetectPerson_EventScreenBlinkIntervalMilliSec;
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkAllJson(SelectedScreenInfo.Name), win.vm.DetectPerson_EventScreenBlink.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkEventAreaJson(SelectedScreenInfo.Name), win.vm.DetectPerson_EventScreenBlink.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkBackgroundImage(SelectedScreenInfo.Name), win.vm.DetectPerson_EventScreenBlink.BackgroundImage);

            // 이벤트 옵션 화면 수정 후 결과는 3가지 (추가, 삭제, 수정)
            foreach (var op_view in win.vm.DetectPerson_OptionViews)
            {
                if (SelectedScreenInfo.ViewDetectPerson.OptionViewers.Any((e) => e.OptionIndex == op_view.Index))
                {
                    // 이미 있는 화면을 수정
                    DetectPersonView view = (DetectPersonView)SelectedScreenInfo.ViewDetectPerson.OptionViewers.First((e) => e.OptionIndex == op_view.Index);
                    view.ViewHoldingTimeSec = op_view.EventViewHoldingTimeSec;
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenAllJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.AllJson.ToString());
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenEventAreaJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.EventArea.ToString());
                    File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenBackgroundImage(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.BackgroundImage);
                }
                else
                {
                    // 화면 추가
                    DetectPersonView view = new DetectPersonView(SelectedScreenInfo);
                    view.CreateOpViewer(op_view.Index);
                    view.ViewHoldingTimeSec = op_view.EventViewHoldingTimeSec;
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenAllJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.AllJson.ToString());
                    File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenEventAreaJson(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.EventArea.ToString());
                    File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenBackgroundImage(SelectedScreenInfo.Name, op_view.Index), op_view.EventScreen.BackgroundImage);

                    SelectedScreenInfo.ViewDetectPerson.OptionViewers.Add(view);
                }
            }

            foreach (var op_view in SelectedScreenInfo.ViewDetectPerson.OptionViewers)
            {
                if (!win.vm.DetectPerson_OptionViews.Any((e) => e.Index == op_view.OptionIndex))
                {
                    // 화면 삭제
                    op_view.DeleteOpViewer();
                    SelectedScreenInfo.ViewDetectPerson.OptionViewers.Remove(op_view);
                }
            }

            #endregion

            #region [ 자전거 검지 ]

            SelectedScreenInfo.ViewDetectBicycle.ViewHoldingTimeSec = win.vm.DetectBicycle_EventViewHoldingTimeSec;

            File.WriteAllText(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenAllJson(SelectedScreenInfo.Name), win.vm.DetectBicycle_EventScreen.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenEventAreaJson(SelectedScreenInfo.Name), win.vm.DetectBicycle_EventScreen.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenBackgroundImage(SelectedScreenInfo.Name), win.vm.DetectBicycle_EventScreen.BackgroundImage);

            #endregion

            #region [ 이륜차 검지 ]

            SelectedScreenInfo.ViewDetectMotorBike.ViewHoldingTimeSec = win.vm.DetectMotorBike_EventViewHoldingTimeSec;
            SelectedScreenInfo.ViewDetectMotorBike.IsDoubleInfoMode = win.vm.DetectMotorBike_IsDoubleInfoMode;

            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenAllJson(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventScreen.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenEventAreaJson(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventScreen.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBackgroundImage(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventScreen.BackgroundImage);

            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenAllJson(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventDoubleInfoScreen.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenEventAreaJson(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventDoubleInfoScreen.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBackgroundImage(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventDoubleInfoScreen.BackgroundImage);

            SelectedScreenInfo.ViewDetectMotorBike.IsScreenBlink = win.vm.DetectMotorBike_IsEventScreenBlink;
            SelectedScreenInfo.ViewDetectMotorBike.ScreenBlinkIntervalMilliSec = win.vm.DetectMotorBike_EventScreenBlinkIntervalMilliSec;
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkAllJson(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventScreenBlink.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkEventAreaJson(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventScreenBlink.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkBackgroundImage(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventScreenBlink.BackgroundImage);

            SelectedScreenInfo.ViewDetectMotorBike.IsDoubleScreenBlink = win.vm.DetectMotorBike_IsEventDoubleInfoScreenBlink;
            SelectedScreenInfo.ViewDetectMotorBike.DoubleScreenBlinkIntervalMilliSec = win.vm.DetectMotorBike_EventDoubleInfoScreenBlinkIntervalMilliSec;
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkAllJson(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventDoubleInfoScreenBlink.AllJson.ToString());
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkEventAreaJson(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventDoubleInfoScreenBlink.EventArea.ToString());
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkBackgroundImage(SelectedScreenInfo.Name), win.vm.DetectMotorBike_EventDoubleInfoScreenBlink.BackgroundImage);

            SelectedScreenInfo.ViewDetectMotorBike.IsActivateAfterSignPicture = win.vm.DetectMotorBike_IsActivateAfterSignPicture;

            SelectedScreenInfo.ViewDetectMotorBike.AfterSigns.Clear();
            for (int i = 0; i < win.vm.DetectMotorBike_AfterSignPictureTiles.Count; i++)
            {
                
                FileTile ftile = win.vm.DetectMotorBike_AfterSignPictureTiles.FirstOrDefault(x => x.Position == i);

                if (ftile != null)
                {
                    

                    string filepath = $@"{PathInfo.Root.Screen.Event.DetectMotorBike.AfterSignPictureFolder(SelectedScreenInfo.Name)}\{i}{ftile.Sign.SignFile.Extension}";
                    FileInfo fi = new FileInfo(filepath);
                    if (!ftile.Sign.SignFile.FullName.Contains(fi.FullName))
                    {

                        File.Copy(ftile.Sign.SignFile.FullName, filepath, true);
                    }

                    PCLED.SignInfo sign = new PCLED.SignInfo(filepath);
                    sign.Itype = (PCLED.ImageType)ftile.SelectedIndexImageType;
                    sign.ViewHoldingTimeSec = ftile.ViewHoldingTimeSec;
                    sign.ViewSlideSpeed = PCLED.CollectConverter.Value2SlideTime(ftile.SlideSpeed);
                    sign.VideoSpeed = PCLED.CollectConverter.Value2VideoSpeedRatio(ftile.VideoSpeed);

                    SelectedScreenInfo.ViewDetectMotorBike.AfterSigns.Add(sign);
                }
            }

            #endregion

            #endregion

            SelectedScreenInfo.IsActivate = win.vm.IsActivate;
            SelectedScreenInfo.SaveAll();

            DirectoryInfo di = new DirectoryInfo(PathInfo.Root.DisposableData.MainFolder);

            foreach (var d_di in di.GetDirectories())
            {
                d_di.Delete(true);
            }
        }

        #endregion

        public MainWindowViewModel(RadWindow owner)
        {
            OwnerWin = owner;

            ServerInfos = GlobalVariable.Instance().ServerInfos;
            ScreenInfos = GlobalVariable.Instance().ScreenInfos;
            //EventScreenInfos = GlobalVariable.Instance().EventScreenInfos;

#if DEBUG
            IsLogin = true;
#endif
        }
    }
}
