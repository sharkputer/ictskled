using IctSkCommon;
using IctSKLEDDisplay.Screen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Drawing;
using System.Windows.Controls;
using System.Collections.Concurrent;
using System.Windows.Media;
using System.Collections.ObjectModel;
using System.Windows.Media.Imaging;
using IctSKLEDDisplay.Model.EventInfo;
using System.IO;
using IctSkCommon.Utils.ThreadSafe;
using System.Threading;
using System.Windows.Threading;
using IctSkCommon.Utils;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.Windows.Data;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using IctSkCommon.Dialog;
using IctSKLEDDisplay.Model.ScreenConfig;
using static IctSKLEDDisplay.Model.ServerInfo;

namespace IctSKLEDDisplay.Model
{
    public class ScreenInfo : Notifier
    {

        #region [ Prop ]

        ObservableCollection<ScreenConfig.BaseViewConfig> _Viewers = new ObservableCollection<ScreenConfig.BaseViewConfig>();
        [JsonIgnore]
        public ObservableCollection<ScreenConfig.BaseViewConfig> Viewers
        {
            get { return _Viewers; }
            set { _Viewers = value; OnPropertyChanged("Viewers"); }
        }

        [JsonIgnore]
        public ScreenFrame Screen = null;

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        ScreenRectangle _ScreenRect = new ScreenRectangle();
        public ScreenRectangle ScreenRect
        {
            get { return _ScreenRect; }
            set { _ScreenRect = value; OnPropertyChanged("ScreenRect"); }
        }

        bool _IsActivate = false;
        public bool IsActivate
        {
            get { return _IsActivate; }
            set
            {
                _IsActivate = value;

                if (_IsActivate)
                {
                    ViewStopLine.RestartRotation();
                    ViewDFS.RestartRotation();
                    ViewIlligalParking.RestartRotation();
                    ViewBasicPicture.RestartRotation();
                    Msg = "표출 활성화 상태";
                }
                else
                {
                    ViewBasicPicture.StopRotation();
                    ViewStopLine.StopRotation();
                    ViewDFS.StopRotation();
                    ViewIlligalParking.StopRotation();
                    Msg = "표출 비활성화 상태";
                }

                OnPropertyChanged("IsActivate");
            }
        }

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

        TimeSpan _BrightnessScheduleStartTime = new TimeSpan(21, 0, 0);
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

        double _CurrentBrightness = 1;
        [JsonIgnore]
        public double CurrentBrightness
        {
            get { return _CurrentBrightness; }
            set { _CurrentBrightness = value; OnPropertyChanged("CurrentBrightness"); }
        }

        #endregion

        #region [ 기본 문구 ]

        public ScreenConfig.BaseViewConfig ViewBasicPicture = null;

        #endregion

        #region [ 이벤트 ]

        public ScreenConfig.StopLineView ViewStopLine = null;
        public ScreenConfig.DFSView ViewDFS = null;
        public ScreenConfig.IlligalParkingView ViewIlligalParking = null;

        #endregion

        
        string _Msg = "준비중";
        [JsonIgnore]
        public string Msg
        {
            get { return _Msg; }
            set { _Msg = value; OnPropertyChanged("Msg"); }
        }

        [JsonIgnore]
        public ConcurrentQueue<EventInfo.Data> EventDataQueue = new ConcurrentQueue<EventInfo.Data>();

        #endregion

        #region [ Func ]

        #region [ Req ]

        Thread CheckEventDataThread = null;
        bool IsCheckEventDataThreadContinue = false;

        public void StartCheckEventData()
        {
            IsCheckEventDataThreadContinue = true;

            if (CheckEventDataThread == null)
            {
                CheckEventDataThread = new Thread(DoCheckEventData);
                CheckEventDataThread.IsBackground = true;
            }

            CheckEventDataThread.Start();
        }

        public void StopCheckEventData()
        {
            IsCheckEventDataThreadContinue = false;

            if (CheckEventDataThread.IsAlive)
            {
                try { CheckEventDataThread.Abort(); }
                catch { }
            }
        }

        void DoCheckEventData()
        {
            while (IsCheckEventDataThreadContinue)
            {
                if (EventDataQueue.Count > 0)
                {
                    try
                    {
                        EventInfo.Data ReqData = new Data();
                        if (EventDataQueue.TryDequeue(out ReqData))
                        {
                            if (ReqData.Request.EventCode != null)
                                DoEventCode(ReqData);
                            if (ReqData.Request.LedMode != null)
                                DoLedMode(ReqData);
                            if (ReqData.Request.Roads != null)
                                DoRoads(ReqData);
                            if (ReqData.Request.SendForm != null)
                                DoSendForm(ReqData);
                        }
                    }
                    catch
                    {
                        
                    }                 
                }
                else
                {
                    Thread.Sleep(TimeSpan.FromMilliseconds(300));
                }
            }
        }

        void DoEventCode(EventInfo.Data ReqData)
        {
            try
            {
                //foreach (ScreenConfig.BaseViewConfig View in Viewers)
                //{
                //    if (ReqData.Request.EventCodeEventType == View.EventType)
                //    {
                //        View.AddEvent(ReqData);
                //    }
                //}
                switch (ReqData.Request.EventCodeEventType)
                {
                    case Data.RequestInfo.EventCodeType.Illigalparking:
                        {
                            ViewIlligalParking.AddEvent(ReqData);

                            break;
                        }
                }
            }
            catch
            {
                return;
            }
        }

        void DoLedMode(EventInfo.Data ReqData)
        {
            try
            {
                if (ReqData.Request.LedMode == "1")  // 차량 정지 신호
                {
                    ViewStopLine.IsStopSign = true;
                    ViewStopLine.LastStopSignTime = DateTime.Now;
                    ViewStopLine.DoStopSign();
                }
                else if (ReqData.Request.LedMode == "0")  // 차량 주행 신호
                {
                    ViewStopLine.IsStopSign = false;
                    ViewStopLine.Files.Clear();
                    ViewStopLine.StopRotation();
                    ViewBasicPicture.SetRotationIndex(0);
                }
            }
            catch
            {
                return;
            }
        }

        void DoRoads(EventInfo.Data ReqData)
        {
            try
            {
                //foreach (ScreenConfig.ViewConfig View in Viewers)
                //{
                //    if (ReqData.Request.RoadsEventType == View.EventType)
                //    {
                //        View.AddEvent(ReqData);
                //    }
                //}

                switch(ReqData.Request.RoadsEventType)
                {
                    case Data.RequestInfo.EventCodeType.StopLine:
                        {
                            ViewStopLine.IsStopSign = true;
                            ViewStopLine.LastStopSignTime = DateTime.Now;
                            ViewStopLine.AddEvent(ReqData);
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DFS:
                        {
                            ViewDFS.AddEvent(ReqData);
                            break;
                        }
                }
            }
            catch(Exception ex)
            {
                return;
            }
        }

        void DoSendForm(EventInfo.Data ReqData)
        {
            try
            {

            }
            catch
            {
                return;
            }
        }

        #endregion

        #region [ 밝기 ]

        DispatcherTimer TimerCheckBrightness = new DispatcherTimer();

        void InitBrightness()
        {
            TimerCheckBrightness.Interval = TimeSpan.FromMilliseconds(500);
            TimerCheckBrightness.Tick += TimerCheckBrightness_Tick;
            TimerCheckBrightness.Start();
        }

        private void TimerCheckBrightness_Tick(object sender, EventArgs e)
        {
            TimerCheckBrightness.Stop();

            try
            {
                SetBrightness();
            }
            catch
            {
                return;
            }
            finally
            {
                TimerCheckBrightness.Start();
            }
        }

        void SetBrightness()
        {
            if (IsActivateBrightnessSchedule)
            {
                TimeSpan NowTime = DateTime.Now.TimeOfDay;

                if (TimeSpan.Compare(BrightnessScheduleStartTime, BrightnessScheduleEndTime) == 1) // 시작 시간이 종료 시간보다 나중일 경우
                {
                    if ((TimeSpan.Compare(BrightnessScheduleStartTime, NowTime) <= 0) ||
                        (TimeSpan.Compare(BrightnessScheduleEndTime, NowTime) > 0)) // 시작 시간보다 길거나, 종료 시간보다 짧을 경우
                    {
                        CurrentBrightness = BrightnessScheduleValue / 100.0;
                    }
                    else
                    {
                        CurrentBrightness = Brightness / 100.0;
                    }
                }
                else // 종료 시간이 시작 시간보다 나중일 경우, 같을 경우
                {
                    if ((TimeSpan.Compare(BrightnessScheduleStartTime, NowTime) <= 0) &&
                        (TimeSpan.Compare(BrightnessScheduleEndTime, NowTime) > 0)) // 시작 시간보다 길면서, 종료 시간보다 짧을 경우
                    {
                        CurrentBrightness = BrightnessScheduleValue / 100.0;
                    }
                    else
                    {
                        CurrentBrightness = Brightness / 100.0;
                    }
                }
            }
            else
            {
                CurrentBrightness = Brightness / 100.0;
            }

        }

        #endregion

        #region [ 기본 문구 ]

        void InitBasicPicture()
        {
            ViewBasicPicture = new ScreenConfig.BaseViewConfig(this);
            ViewBasicPicture.ZIndex = -1;
            Viewers.Add(ViewBasicPicture);
        }

        #endregion

        #region [ 이벤트 ]

        void InitEventPicture()
        {
            ViewStopLine = new ScreenConfig.StopLineView(this);
            ViewStopLine.ZIndex = 0;
            Viewers.Add(ViewStopLine);

            ViewDFS = new ScreenConfig.DFSView(this);
            ViewDFS.ZIndex = 1;
            Viewers.Add(ViewDFS);

            ViewIlligalParking = new ScreenConfig.IlligalParkingView(this);
            ViewIlligalParking.ZIndex = 2;
            Viewers.Add(ViewIlligalParking);
        }

        #endregion

        public void CreateDatas()
        {
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Folder(Name));
            PathInfo.ConfirmAndCreateFile(PathInfo.Root.Screen.ScreenInfoJson(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.BasicPictureFolder(Name));

            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.StopLine.EventScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.StopLine.EventScreenBackgroundImage(Name), PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenAllJson(Name), PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenEventAreaJson(Name), PathInfo.Resource.BaseEventArea);
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.StopLine.StopSignPictureFolder(Name));

            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DFS.EventScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DFS.EventScreenBackgroundImage(Name), PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventScreenAllJson(Name), PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventScreenEventAreaJson(Name), PathInfo.Resource.BaseEventArea);
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DFS.EventWarningScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DFS.EventWarningScreenBackgroundImage(Name), PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventWarningScreenAllJson(Name), PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventWarningScreenEventAreaJson(Name), PathInfo.Resource.BaseEventArea);

            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.IlligalParking.EventScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.IlligalParking.EventScreenBackgroundImage(Name), PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenAllJson(Name), PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenEventAreaJson(Name), PathInfo.Resource.BaseEventArea);



            SaveInfoJson();
        }

        public void SaveAll()
        {
            SaveInfoJson();
            SaveBasicPictures();
            SaveStopSignPictures();
        }

        public void LoadFiles(JObject Json)
        {
            Init();
            Deserialize(Json);
            LoadBasicPictures();
            LoadStopSignPictures();
        }

        void SaveInfoJson()
        {
            string Json = Serialize().ToString();
            PathInfo.WriteNewFile(PathInfo.Root.Screen.ScreenInfoJson(Name), Json);
        }

        JObject Serialize()
        {
            JObject Json = new JObject();

            Json["Name"] = Name.ToString();
            Json["MonitorIndex"] = ScreenRect.MonitorIndex.ToString();
            Json["X"] = ScreenRect.ScreenRect.X.ToString();
            Json["Y"] = ScreenRect.ScreenRect.Y.ToString();
            Json["Width"] = ScreenRect.ScreenRect.Width.ToString();
            Json["Height"] = ScreenRect.ScreenRect.Height.ToString();
            Json["IsActivate"] = IsActivate.ToString();
            Json["Brightness"] = Brightness.ToString();
            Json["IsActivateBrightnessSchedule"] = IsActivateBrightnessSchedule.ToString();
            Json["BrightnessScheduleStartTime_H"] = BrightnessScheduleStartTime.Hours.ToString();
            Json["BrightnessScheduleStartTime_M"] = BrightnessScheduleStartTime.Minutes.ToString();
            Json["BrightnessScheduleEndTime_H"] = BrightnessScheduleEndTime.Hours.ToString();
            Json["BrightnessScheduleEndTime_M"] = BrightnessScheduleEndTime.Minutes.ToString();
            Json["BrightnessScheduleValue"] = BrightnessScheduleValue.ToString();

            JObject J_ViewBasicPicture = new JObject();
            J_ViewBasicPicture["EventType"] = ViewBasicPicture.EventType.ToString();
            J_ViewBasicPicture["ZIndex"] = ViewBasicPicture.ZIndex.ToString();
            Json["J_ViewBasicPicture"] = J_ViewBasicPicture;

            JObject J_ViewStopLine = new JObject();
            J_ViewStopLine["ViewHoldingTimeSec"] = ViewStopLine.ViewHoldingTimeSec.ToString();
            J_ViewStopLine["SignalDataCheckTimeSec"] = ViewStopLine.SignalDataCheckTimeSec.ToString();
            J_ViewStopLine["IsActivateStopSignPicture"] = ViewStopLine.IsActivateStopSignPicture.ToString();
            J_ViewStopLine["EventType"] = ViewStopLine.EventType.ToString();
            J_ViewStopLine["ZIndex"] = ViewStopLine.ZIndex.ToString();
            J_ViewStopLine["IsActivate"] = ViewStopLine.IsActivate.ToString();
            Json["J_ViewStopLine"] = J_ViewStopLine;

            JObject J_ViewDFS = new JObject();
            J_ViewDFS["ViewHoldingTimeSec"] = ViewDFS.ViewHoldingTimeSec.ToString();
            J_ViewDFS["RadarWaitTimeSec"] = ViewDFS.RadarWaitTimeSec.ToString();
            J_ViewDFS["EventViewMinimum"] = ViewDFS.EventViewMinimum.ToString();
            J_ViewDFS["EventWarningViewMinimum"] = ViewDFS.EventWarningViewMinimum.ToString();
            J_ViewDFS["EventType"] = ViewDFS.EventType.ToString();
            J_ViewDFS["ZIndex"] = ViewDFS.ZIndex.ToString();
            J_ViewDFS["IsActivate"] = ViewDFS.IsActivate.ToString();
            Json["J_ViewDFS"] = J_ViewDFS;

            JObject J_ViewIlligalParking = new JObject();
            J_ViewIlligalParking["ViewHoldingTimeSec"] = ViewIlligalParking.ViewHoldingTimeSec.ToString();
            J_ViewIlligalParking["EventType"] = ViewIlligalParking.EventType.ToString();
            J_ViewIlligalParking["ZIndex"] = ViewIlligalParking.ZIndex.ToString();
            J_ViewIlligalParking["IsActivate"] = ViewIlligalParking.IsActivate.ToString();
            Json["J_ViewIlligalParking"] = J_ViewIlligalParking;

            return Json;
        }

        void Deserialize(JObject Json)
        {
            Name = Json["Name"].ToString();

            int MonitorIndex = int.Parse(Json["MonitorIndex"].ToString());
            int X = int.Parse(Json["X"].ToString());
            int Y = int.Parse(Json["Y"].ToString());
            int Width = int.Parse(Json["Width"].ToString());
            int Height = int.Parse(Json["Height"].ToString());
            ScreenRect = new ScreenRectangle(MonitorIndex, X, Y, Width, Height);

            IsActivate = bool.Parse(Json["IsActivate"].ToString());
            Brightness = int.Parse(Json["Brightness"].ToString());
            IsActivateBrightnessSchedule = bool.Parse(Json["IsActivateBrightnessSchedule"].ToString());
            int ScheduleStart_H = int.Parse(Json["BrightnessScheduleStartTime_H"].ToString());
            int ScheduleStart_M = int.Parse(Json["BrightnessScheduleStartTime_M"].ToString());
            BrightnessScheduleStartTime = new TimeSpan(ScheduleStart_H, ScheduleStart_M, 0);
            int ScheduleEnd_H = int.Parse(Json["BrightnessScheduleEndTime_H"].ToString());
            int ScheduleEnd_M = int.Parse(Json["BrightnessScheduleEndTime_M"].ToString());
            BrightnessScheduleEndTime = new TimeSpan(ScheduleEnd_H, ScheduleEnd_M, 0);
            BrightnessScheduleValue = int.Parse(Json["BrightnessScheduleValue"].ToString());

            JObject J_ViewBasicPicture = Json["J_ViewBasicPicture"] as JObject;
            ViewBasicPicture.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewBasicPicture["EventType"].ToString());
            ViewBasicPicture.ZIndex = int.Parse(J_ViewBasicPicture["ZIndex"].ToString());

            JObject J_ViewStopLine = Json["J_ViewStopLine"] as JObject;
            ViewStopLine.ViewHoldingTimeSec = double.Parse(J_ViewStopLine["ViewHoldingTimeSec"].ToString());
            ViewStopLine.SignalDataCheckTimeSec = double.Parse(J_ViewStopLine["SignalDataCheckTimeSec"].ToString());
            ViewStopLine.IsActivateStopSignPicture = bool.Parse(J_ViewStopLine["IsActivateStopSignPicture"].ToString());
            ViewStopLine.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewStopLine["EventType"].ToString());
            ViewStopLine.ZIndex = int.Parse(J_ViewStopLine["ZIndex"].ToString());
            ViewStopLine.IsActivate = bool.Parse(J_ViewStopLine["IsActivate"].ToString());

            JObject J_ViewDFS = Json["J_ViewDFS"] as JObject;
            ViewDFS.ViewHoldingTimeSec = double.Parse(J_ViewDFS["ViewHoldingTimeSec"].ToString());
            ViewDFS.RadarWaitTimeSec = double.Parse(J_ViewDFS["RadarWaitTimeSec"].ToString());
            ViewDFS.EventViewMinimum = int.Parse(J_ViewDFS["EventViewMinimum"].ToString());
            ViewDFS.EventWarningViewMinimum = int.Parse(J_ViewDFS["EventWarningViewMinimum"].ToString());
            ViewDFS.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewDFS["EventType"].ToString());
            ViewDFS.ZIndex = int.Parse(J_ViewDFS["ZIndex"].ToString());
            ViewDFS.IsActivate = bool.Parse(J_ViewDFS["IsActivate"].ToString());

            JObject J_ViewIlligalParking = Json["J_ViewIlligalParking"] as JObject;
            ViewIlligalParking.ViewHoldingTimeSec = double.Parse(J_ViewIlligalParking["ViewHoldingTimeSec"].ToString());
            ViewIlligalParking.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewIlligalParking["EventType"].ToString());
            ViewIlligalParking.ZIndex = int.Parse(J_ViewIlligalParking["ZIndex"].ToString());
            ViewIlligalParking.IsActivate = bool.Parse(J_ViewIlligalParking["IsActivate"].ToString());

        }

        void SaveBasicPictures()
        {
            string FolderPath = PathInfo.Root.Screen.BasicPictureFolder(Name);
            JObject Json = new JObject();

            for (int i = 0; i < ViewBasicPicture.Files.Count; i++)
            {
                string FilePath = $@"{FolderPath}\{i}.{ViewBasicPicture.Files[i].FileTail}";
                JObject info = ViewBasicPicture.Files[i].SaveData(FilePath);
                Json[i.ToString()] = info;
            }

            Json["count"] = ViewBasicPicture.Files.Count.ToString();

            PathInfo.WriteNewFile(PathInfo.Root.Screen.BasicPictureInfoJson(Name), Json.ToString());
        }

        void LoadBasicPictures()
        {
            string FolderPath = PathInfo.Root.Screen.BasicPictureFolder(Name);
            JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.BasicPictureInfoJson(Name)));

            int count = int.Parse(Json["count"].ToString());
            string[] files = Directory.GetFiles(FolderPath);

            for (int i = 0; i < count; i++)
            {
                string filepath = files.FirstOrDefault(x => x.Contains($@"{FolderPath}\{i}."));
                JObject info = Json[i.ToString()] as JObject;

                FileConfig filecfg = new FileConfig();
                filecfg.LoadData(filepath, info);
                ViewBasicPicture.Files.Add(filecfg);
            }
        }

        void SaveStopSignPictures()
        {
            string FolderPath = PathInfo.Root.Screen.Event.StopLine.StopSignPictureFolder(Name);
            JObject Json = new JObject();

            for (int i = 0; i < ViewStopLine.StopSignFiles.Count; i++)
            {
                string FilePath = $@"{FolderPath}\{i}.{ViewStopLine.StopSignFiles[i].FileTail}";
                JObject info = ViewStopLine.StopSignFiles[i].SaveData(FilePath);
                Json[i.ToString()] = info;
            }

            Json["count"] = ViewStopLine.StopSignFiles.Count.ToString();

            PathInfo.WriteNewFile(PathInfo.Root.Screen.Event.StopLine.StopSignPictureInfoJson(Name), Json.ToString());
        }

        void LoadStopSignPictures()
        {
            string FolderPath = PathInfo.Root.Screen.Event.StopLine.StopSignPictureFolder(Name);
            JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.StopLine.StopSignPictureInfoJson(Name)));

            int count = int.Parse(Json["count"].ToString());
            string[] files = Directory.GetFiles(FolderPath);

            for (int i = 0; i < count; i++)
            {
                string filepath = files.FirstOrDefault(x => x.Contains($@"{FolderPath}\{i}."));
                JObject info = Json[i.ToString()] as JObject;

                FileConfig filecfg = new FileConfig();
                filecfg.LoadData(filepath, info);
                ViewStopLine.StopSignFiles.Add(filecfg);
            }
        }

        public void RemoveAll()
        {
            Deinit();
            PathInfo.ConfirmAndDeleteFolder(PathInfo.Root.Screen.Folder(Name));
        }

        string GetFileTail(string Path)
        {
            string[] path = Path.Split('.');
            return path[path.Length];
        }

        #endregion

        void Init()
        {
            Screen = new ScreenFrame(this);

            InitBrightness();
            InitBasicPicture();
            InitEventPicture();


            StartCheckEventData();
        }

        void Deinit()
        {
            IsActivate = false;

            StopCheckEventData();
        }

        public ScreenInfo() { }

        public ScreenInfo(string name, ScreenRectangle screenrect)
        {
            Name = name;
            ScreenRect = screenrect;

            Init();
        }

    }

    public class ScreenRectangle
    {

        #region [ Prop ]

        public int MonitorIndex = 0;
        public Rectangle MonitorRect = new Rectangle();
        public Rectangle ScreenRect = new Rectangle();

        #endregion

        public ScreenRectangle()
        {

        }

        public ScreenRectangle(int monitorindex, int x, int y, int width, int height)
        {
            SetMonitor(monitorindex);
            SetScreen(x, y, width, height);
        }

        void SetMonitor(int monitorindex)
        {
            int Mcount = IctSkCommon.Display.Screen.Count();

            if (Mcount >= monitorindex)
            {
                MonitorIndex = monitorindex;
                MonitorRect = IctSkCommon.Display.Screen.Size(monitorindex);
            }
            else
            {
                MonitorIndex = Mcount;
                MonitorRect = IctSkCommon.Display.Screen.Size(Mcount);
            }
        }

        void SetScreen(int x, int y, int width, int height)
        {
            ScreenRect = new Rectangle(x, y, width, height);
        }


    }

    namespace ScreenConfig
    {
        public enum FileType
        {
            Image,
            Video,
        }

        public enum ImageType
        {
            Stop = 0,
            Slide = 1,
        }

        public enum VideoSpeedRatio
        {
            Ratio025,
            Ratio050,
            Ratio075,
            Ratio100,
            Ratio125,
            Ratio150,
            Ratio175,
            Ratio200,
        }

        public enum SlideTime
        {
            Speed1 = 14,
            Speed2 = 12,
            Speed3 = 10,
            Speed4 = 8,
            Speed5 = 6,
        }

        public static class CollectConverter
        {
            public static string FileType2String(FileType type)
            {
                string str = "";

                switch (type)
                {
                    case FileType.Image:
                        {
                            str = "이미지";
                            break;
                        }
                    case FileType.Video:
                        {
                            str = "영상";
                            break;
                        }
                }

                return str;
            }

            public static double VideoSpeedRatio2Value(VideoSpeedRatio speed)
            {
                string valuestr = Enum.GetName(typeof(VideoSpeedRatio), speed).Substring(5);

                double value = Double.Parse(valuestr) / 100;

                return value;
            }

            public static VideoSpeedRatio Value2VideoSpeedRatio(double speed)
            {
                VideoSpeedRatio vspeed = VideoSpeedRatio.Ratio100;

                foreach (VideoSpeedRatio vs in Enum.GetValues(typeof(VideoSpeedRatio)))
                {
                    if (Enum.GetName(typeof(VideoSpeedRatio), vs).Contains(string.Format("{0:D3}", (speed * 100))))
                    {
                        vspeed = vs;
                    }
                }

                return vspeed;
            }

            public static int SlideTime2Value(SlideTime time)
            {
                return ((int)time - 16) / -2;
            }

            public static SlideTime Value2SlideTime(int value)
            {
                return (SlideTime)(16 + (value * -2));
            }
        }

        public class CollectTypes
        {
            ObservableCollection<string> _ImageTypes = null;
            public ObservableCollection<string> ImageTypes
            {
                get
                {
                    if (_ImageTypes == null)
                    {
                        _ImageTypes = new ObservableCollection<string>();

                        foreach (ImageType type in Enum.GetValues(typeof(ImageType)))
                        {
                            string typename = "";

                            switch(type)
                            {
                                case ImageType.Stop:
                                    {
                                        typename = "정지";
                                        break;
                                    }
                                case ImageType.Slide:
                                    {
                                        typename = "오른쪽에서 왼쪽으로 슬라이드";
                                        break;
                                    }
                            }

                            _ImageTypes.Add(typename);
                        }
                    }

                    return _ImageTypes;
                }
            }

            ObservableCollection<double> _VideoSpeedRatios = null;
            public ObservableCollection<double> VideoSpeedRatios
            {
                get
                {
                    if (_VideoSpeedRatios == null)
                    {
                        _VideoSpeedRatios = new ObservableCollection<double>();

                        foreach (VideoSpeedRatio speed in Enum.GetValues(typeof(VideoSpeedRatio)))
                        {
                            _VideoSpeedRatios.Add(CollectConverter.VideoSpeedRatio2Value(speed));
                        }
                    }

                    return _VideoSpeedRatios;
                }
            }
        }

        public class FileConfig : Notifier
        {
            #region [ Prop ]

            public double ViewHoldingTimeSec { get; set; }
            public SlideTime ViewSlideSpeed = SlideTime.Speed1;
            public VideoSpeedRatio VideoSpeed = VideoSpeedRatio.Ratio100;

            public FileType Ftype = FileType.Image;

            public ImageType Itype = ImageType.Stop;

            public bool UseOnce { get; set; }

            public double VideoFPS { get; set; }

            public ConcurrentList<byte[]> FileDatas = new ConcurrentList<byte[]>();

            public string FileTail { get; set; }

            public bool IsImage
            {
                get
                {
                    bool Result = false;

                    if (SimpleFileDialog.FileFilter.SharkImageSet.Contains(FileTail))
                        Result = true;
                    else
                        Result = false;

                    return Result;
                }
            }

            #endregion

            #region [ Func ]

            public void LoadData(string FilePath, JObject info = null)
            {
                string[] path = FilePath.Split('.');
                FileTail = path[path.Length - 1];

                LoadFile(FilePath);
                DeserializeJson(info);
            }

            public JObject SaveData(string FilePath)
            {
                SaveFile(FilePath);
                return SerializeJson();
            }

            void LoadFile(string FilePath)
            {
                if (IsImage)
                {
                    FileDatas.Add(File.ReadAllBytes(FilePath));
                    Ftype = FileType.Image;
                }
                else
                {
                    VideoCapture cap = new VideoCapture(FilePath);

                    while (cap.PosFrames < cap.FrameCount)
                    {
                        Mat mat = new Mat();
                        cap.Read(mat);

                        FileDatas.Add(mat.ToBytes());
                    }

                    VideoFPS = cap.Fps;
                    Ftype = FileType.Video;
                }
            }

            void SaveFile(string FilePath)
            {
                Mat FirstImage = Mat.FromImageData(FileDatas[0]);

                if (IsImage)
                {
                    FirstImage.SaveImage(FilePath);
                }
                else
                {
                    VideoWriter Writer = new VideoWriter(FilePath, FourCC.XVID, VideoFPS, new OpenCvSharp.Size(FirstImage.Width, FirstImage.Height));

                    for (int i = 0; i < FileDatas.Count; i++)
                    {
                        Writer.Write(Mat.FromImageData(FileDatas[i]));
                    }

                    Writer.Dispose();
                }
            }

            JObject SerializeJson()
            {
                JObject Json = new JObject();

                Json["ViewHoldingTimeSec"] = ViewHoldingTimeSec.ToString();
                Json["ViewSlideSpeed"] = ViewSlideSpeed.ToString();
                Json["VideoSpeed"] = VideoSpeed.ToString();

                return Json;
            }

            void DeserializeJson(JObject info)
            {
                if (info != null)
                {
                    ViewHoldingTimeSec = double.Parse(info["ViewHoldingTimeSec"].ToString());
                    ViewSlideSpeed = (SlideTime)Enum.Parse(typeof(SlideTime), info["ViewSlideSpeed"].ToString());
                    VideoSpeed = (VideoSpeedRatio)Enum.Parse(typeof(VideoSpeedRatio), info["VideoSpeed"].ToString());
                }
                else
                {
                    ViewHoldingTimeSec = 5;
                    ViewSlideSpeed = SlideTime.Speed3;
                    VideoSpeed = VideoSpeedRatio.Ratio100;
                }
            }

            public byte[] GetThumbNail()
            {
                if (FileDatas.Count == 1)
                {
                    return FileDatas[0];
                }
                else
                {
                    double Ratio = 0.2;

                    int index = (int)Math.Round((FileDatas.Count - 1) * Ratio);
                    return FileDatas[index];
                }
            }

            #endregion

            public FileConfig()
            {

            }
        }

        public class StopLineView : BaseViewConfig
        {
            #region [ Prop ]

            public double ViewHoldingTimeSec = 3;
            public double SignalDataCheckTimeSec = 180;

            public bool IsActivateStopSignPicture = false;

            [JsonIgnore]
            public ConcurrentList<FileConfig> StopSignFiles = new ConcurrentList<FileConfig>();

            //public EventScreen EScreen = new EventScreen();

            bool IsRunStopSign = false;

            public bool IsStopSign = false;
            public DateTime LastStopSignTime = DateTime.Now;

            #endregion

            #region [ Func ]

            #region [ 신호 데이터 못 받을 시 ]

            DispatcherTimer TimerCheckSignalData = new DispatcherTimer();

            void InitCheckSignalData()
            {
                TimerCheckSignalData.Interval = TimeSpan.FromSeconds(3);
                TimerCheckSignalData.Tick += TimerCheckSignalData_Tick;
                TimerCheckSignalData.Start();
            }

            private void TimerCheckSignalData_Tick(object sender, EventArgs e)
            {
                TimerCheckSignalData.Stop();

                try
                {
                    if (CheckNoSignalData())
                    {
                        Screen.ViewStopLine.Files.Clear();
                        Screen.ViewStopLine.StopRotation();
                        Screen.ViewBasicPicture.SetRotationIndex(0);
                        IsStopSign = false;
                    }
                }
                catch
                {

                }
                finally
                {
                    TimerCheckSignalData.Start();
                }
            }

            bool CheckNoSignalData()
            {
                bool IsNoSiganl = false;

                if(IsStopSign)
                {
                    if (DateTime.Compare(LastStopSignTime.AddSeconds(SignalDataCheckTimeSec), DateTime.Now) <= 0)
                        IsNoSiganl = true;
                }

                return IsNoSiganl;
            }

            #endregion

            public void DoStopSign()
            {
                IsRunStopSign = true;

                if (StopSignFiles.Count == 0)
                    return;

                StopRotation();
                Files.Clear();

                for (int i = 0; i < StopSignFiles.Count; i++)
                {
                    FileConfig FileDataInfo = new FileConfig();

                    Files.Add(FileDataInfo);
                }

                RestartRotation();

            }

            public void AddEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;


                bool RestartRotationFlag = false;
                if (IsRunStopSign)
                {
                    StopRotation();
                    Files.Clear();
                    RestartRotationFlag = true;
                }
                else if ((!IsRunStopSign) &&
                    (Files.Count == 0)) 
                {
                    RestartRotationFlag = true;
                }

                foreach (Data.RequestInfo.Road RoadInfo in ReqData.Request.Roads)
                {                  
                    FileConfig FileDataInfo = new FileConfig();

                    FileDataInfo.FileDatas.Add(MakeEventImage(RoadInfo,
                            File.ReadAllBytes(PathInfo.Root.Screen.Event.StopLine.EventScreenBackgroundImage(Screen.Name)),
                            JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenEventAreaJson(Screen.Name)))));

                    FileDataInfo.Ftype = FileType.Image;
                    FileDataInfo.UseOnce = false;
                    FileDataInfo.ViewHoldingTimeSec = ViewHoldingTimeSec;

                    Files.Add(FileDataInfo);
                }

                if (RestartRotationFlag)
                {
                    RestartRotation();
                    IsRunStopSign = false;
                }
            }

            #endregion

            public StopLineView(ScreenInfo screen) : base(screen)
            {
                EventType = Data.RequestInfo.EventCodeType.StopLine;
                InitCheckSignalData();
            }
        }

        public class DFSView : BaseViewConfig
        {
            #region [ Prop ]

            public double ViewHoldingTimeSec = 7;
            public double RadarWaitTimeSec = 10;
            public int EventViewMinimum = 10;
            public int EventWarningViewMinimum = 30;

            //public EventScreen EScreen = new EventScreen();
            //public EventScreen EWarningScreen = new EventScreen();

            #endregion

            #region [ Func ]

            public void AddEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;

                int eventcnt = 0;
                foreach (Data.RequestInfo.Road RoadInfo in ReqData.Request.Roads)
                {
                    if (int.Parse(RoadInfo.CarSpeed) >= EventViewMinimum)
                        eventcnt++;
                }

                if (eventcnt == 0)
                    return;

                StopRotation();

                foreach (Data.RequestInfo.Road RoadInfo in ReqData.Request.Roads)
                {
                    bool IsWarningSpeed = true;

                    if (int.Parse(RoadInfo.CarSpeed) >= EventWarningViewMinimum)
                    {
                        IsWarningSpeed = true;
                    }
                    else if (int.Parse(RoadInfo.CarSpeed) >= EventViewMinimum)
                    {
                        IsWarningSpeed = false;
                    }
                    else
                        continue;

                    FileConfig FileDataInfo = new FileConfig();

                    if (IsWarningSpeed)
                        FileDataInfo.FileDatas.Add(MakeEventImage(RoadInfo, 
                            File.ReadAllBytes(PathInfo.Root.Screen.Event.DFS.EventWarningScreenBackgroundImage(Screen.Name)),
                            JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DFS.EventWarningScreenEventAreaJson(Screen.Name)))));
                    else
                        FileDataInfo.FileDatas.Add(MakeEventImage(RoadInfo,
                             File.ReadAllBytes(PathInfo.Root.Screen.Event.DFS.EventScreenBackgroundImage(Screen.Name)),
                             JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DFS.EventScreenEventAreaJson(Screen.Name)))));

                    FileDataInfo.Ftype = FileType.Image;
                    FileDataInfo.UseOnce = true;
                    FileDataInfo.ViewHoldingTimeSec = ViewHoldingTimeSec;

                    Files.Add(FileDataInfo);
                }


                RestartRotation();
            }

            #endregion

            public DFSView(ScreenInfo screen) : base(screen)
            {
                EventType = Data.RequestInfo.EventCodeType.DFS;
            }
        }

        public class IlligalParkingView : BaseViewConfig
        {
            #region [ Prop ]

            public double ViewHoldingTimeSec = 7;
            
            //public EventScreen EScreen = new EventScreen();

            #endregion

            #region [ Func ]

            public void AddEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;

                StopRotation();

                FileConfig FileDataInfo = new FileConfig();

                FileDataInfo.FileDatas.Add(MakeEventImage(ReqData.Request.EC_CarImage_Base64, null, ReqData.Request.EC_CarText,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.IlligalParking.EventScreenBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenEventAreaJson(Screen.Name)))));

                FileDataInfo.Ftype = FileType.Image;
                FileDataInfo.UseOnce = true;
                FileDataInfo.ViewHoldingTimeSec = ViewHoldingTimeSec;

                Files.Add(FileDataInfo);


                RestartRotation();
            }

            #endregion

            public IlligalParkingView(ScreenInfo screen) : base(screen)
            {
                EventType = Data.RequestInfo.EventCodeType.Illigalparking;
            }
        }

        public class BaseViewConfig : Notifier
        {
            #region [ Prop ]

            public bool IsActivate = true;

            Data.RequestInfo.EventCodeType _EventType = Data.RequestInfo.EventCodeType.None;
            public Data.RequestInfo.EventCodeType EventType
            {
                get { return _EventType; }
                set { _EventType = value; OnPropertyChanged("EventType"); }
            }
            
            [JsonIgnore]
            public ConcurrentList<FileConfig> Files = new ConcurrentList<FileConfig>();
            bool IsRotate = true;

            //public EventScreen EScreen = new EventScreen();

            [JsonIgnore]
            public ScreenInfo Screen = null;

            int _ZIndex;
            public int ZIndex
            {
                get { return _ZIndex; }
                set
                {
                    _ZIndex = value;
                    Panel.SetZIndex(View, value);
                    OnPropertyChanged("ZIndex");
                }
            }

            bool _IsShow = true;
            public bool IsShow
            {
                get { return _IsShow; }
                set
                {
                    _IsShow = value;
                    OnPropertyChanged("IsShow");
                }
            }

            System.Windows.Controls.Image _View = new System.Windows.Controls.Image() { Stretch = System.Windows.Media.Stretch.Fill };
            [JsonIgnore]
            public System.Windows.Controls.Image View
            {
                get { return _View; }
                set { _View = value; OnPropertyChanged("View"); }
            }

            #endregion

            #region [ Func ]

            #region [ Rotation Thread ]

            int _RotationIndex = 0;
            [JsonIgnore]
            public int RotationIndex
            {
                get
                {

                    if (Files.Count == 0)
                        return -1;

                    if (Files.Count <= _RotationIndex ||
                        _RotationIndex < 0)
                        _RotationIndex = 0;

                    int index = _RotationIndex;
                    _RotationIndex++;

                    return index;
                }
            }

            public void SetRotationIndex(int index) { _RotationIndex = index; }

            Thread RotationThread = null;

            public void StartRotation()
            {
                IsRotate = true;

                if (RotationThread == null)
                {
                    RotationThread = new Thread(DoRotation);
                    RotationThread.IsBackground = true;
                }

                RotationThread.Start();
            }

            public void StopRotation()
            {
                IsRotate = false;

                if (RotationThread != null)
                {
                    if (RotationThread.IsAlive)
                    {
                        try { RotationThread.Abort(); }
                        catch { }
                    }

                    RotationThread = null;
                }

                IsShow = false;
            }

            public void RestartRotation()
            {
                StopRotation();
                StartRotation();
            }

            

            void DoRotation()
            {
                while (IsRotate)
                {
                    int index = RotationIndex;

                    if (index != -1)
                    {
                        IsShow = true;
                        FileConfig file = Files[index];

                        if (file.UseOnce)
                            Files.Remove(file);

                        switch (file.Ftype)
                        {
                            case FileType.Image:
                                {

                                    switch (file.Itype)
                                    {
                                        case ImageType.Stop:
                                            {
                                                ShowImage(file);
                                                break;
                                            }
                                        case ImageType.Slide:
                                            {
                                                ShowSlide(file);
                                                break;
                                            }
                                    }
                                    
                                    break;
                                }
                            case FileType.Video:
                                {
                                    ShowVideo(file);
                                    break;
                                }
                        }
                    }
                    else
                    {
                        IsShow = false;
                        break;
                    }
                }
            }

            void ShowImage(FileConfig file)
            {
                ConcurrentList<byte[]> ImageData = file.FileDatas;

                View.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                {
                    View.Source = ImageUtils.Byte2ControlsImage(file.FileDatas[0]);

                }));

                //View.Source.Dispatcher.Invoke(() => View.Source = ImageUtils.Byte2ControlsImage(file.FileDatas[0]));

                //Mat mat = Mat.FromImageData(file.FileDatas[0]);

                //App.Current.Dispatcher.BeginInvoke(new Action(() => {
                //    View.Source = mat.ToWriteableBitmap();

                //}), DispatcherPriority.Background, null);

                WaitNextImage(TimeSpan.FromSeconds(file.ViewHoldingTimeSec));
                //Thread.Sleep(TimeSpan.FromSeconds(file.ViewHoldingTimeSec));
            }

            void ShowVideo(FileConfig file)
            {
                ConcurrentList<byte[]> ImageData = file.FileDatas;
                double FrameWait = (1000 / file.VideoFPS) / CollectConverter.VideoSpeedRatio2Value(file.VideoSpeed);

                for (int i = 0; i < ImageData.Count; i++)
                {
                    View.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                    {
                        View.Source = ImageUtils.Byte2ControlsImage(file.FileDatas[i]);
                    }));


                    WaitNextImage(TimeSpan.FromMilliseconds(FrameWait));
                }

            }

            void ShowSlide(FileConfig file)
            {
                Mat Image = Mat.FromImageData(file.FileDatas[0]);
                Cv2.Resize(Image, Image, new OpenCvSharp.Size(Screen.ScreenRect.ScreenRect.Width, Screen.ScreenRect.ScreenRect.Height), 0, 0, InterpolationFlags.Linear);
                Mat LR_Background = new Mat(new OpenCvSharp.Size(Image.Width, Image.Height), MatType.CV_8UC3, new Scalar(0));
                Mat SlideImage = new Mat();

                Cv2.HConcat(new Mat[] { LR_Background, Image, LR_Background }, SlideImage);

                for (int i = 0; i < Image.Width * 2; i++)
                {
                    Mat ViewImage = SlideImage.SubMat(new OpenCvSharp.Rect(i, 0, Image.Width, Image.Height));

                    View.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                    {
                        View.Source = ImageUtils.Byte2ControlsImage(ViewImage.ToBytes());
                    }));

                    WaitNextImage(TimeSpan.FromMilliseconds((int)file.ViewSlideSpeed));
                }
            }

            void WaitNextImage(TimeSpan time)
            {
                DateTime EndTime = DateTime.Now.Add(time);
                while (DateTime.Compare(DateTime.Now, EndTime) <= 0) ;
            }

            #endregion

            #region [ OPENCV ]

            public static Mat TextToMat(string Text, JObject Option)
            {
                Mat TextMat = new Mat();

                string FontFamily = Option["FontFamily"].ToString();
                FontWeight FontWeight = IctSkCommon.Display.Font.GetFontWeightFromWeightName(Option["FontWeight"].ToString());
                System.Drawing.Brush TextColor = new SolidBrush(ColorTranslator.FromHtml(Option["TextColor"].ToString()));
                System.Drawing.Brush BackgroundColor = new SolidBrush(ColorTranslator.FromHtml(Option["BackgroundColor"].ToString()));

                Bitmap MeasureBitmap = new Bitmap(300, 300); // 길이를 측정하기 위한 임시 비트맵
                var MeasureGraphics = Graphics.FromImage(MeasureBitmap);

                int FontSize = 50;
                System.Drawing.FontStyle FontW = System.Drawing.FontStyle.Regular;

                if (FontWeight == FontWeights.Thin ||
                    FontWeight == FontWeights.Normal)
                {
                    FontW = System.Drawing.FontStyle.Regular;
                }
                else
                {
                    FontW = System.Drawing.FontStyle.Bold;
                }

                Font DrawFont = new Font(FontFamily, FontSize, FontW);

                var TextSize = MeasureGraphics.MeasureString(Text, DrawFont);

                int HeightMargin = 15;
                Bitmap SaveBitmap = new Bitmap(Convert.ToInt32(TextSize.Width), Convert.ToInt32(TextSize.Height) - HeightMargin);
                var SaveGraphics = Graphics.FromImage(SaveBitmap);
                SaveGraphics.FillRectangle(BackgroundColor, MeasureGraphics.ClipBounds);

                SaveGraphics.DrawString(Text, DrawFont, TextColor, new PointF());

                TextMat = OpenCvSharp.Extensions.BitmapConverter.ToMat(SaveBitmap);
                //Save_Bitmap.Save(Save_Path, System.Drawing.Imaging.ImageFormat.Png);

                MeasureBitmap.Dispose();
                MeasureBitmap = null;
                MeasureGraphics.Dispose();
                MeasureGraphics = null;
                DrawFont.Dispose();
                DrawFont = null;
                SaveBitmap.Dispose();
                SaveBitmap = null;

                return TextMat;
            }

            #endregion

            //public void AddEvent(EventInfo.Data ReqData)
            //{
            //    JObject EventAreaJson = EScreen.EventArea;

            //    switch(EventType)
            //    {
            //        case Data.RequestInfo.EventCodeType.StopLine:
            //            {
            //                AddStopLine(ReqData, EventAreaJson);
            //                break;
            //            }
            //        case Data.RequestInfo.EventCodeType.DFS:
            //            {
            //                AddDFS(ReqData, EventAreaJson);
            //                break;
            //            }
            //        case Data.RequestInfo.EventCodeType.Illigalparking:
            //            {
            //                AddIlligalparking(ReqData, EventAreaJson);
            //                break;
            //            }
            //    }
            //}

            //public void AddStopLine(EventInfo.Data ReqData, JObject EventAreaJson)
            //{
            //    foreach (Data.RequestInfo.Road RoadInfo in ReqData.Request.Roads)
            //    {
                    
            //    }
            //}

            //public void AddDFS(EventInfo.Data ReqData, JObject EventAreaJson)
            //{
            //    StopRotation();

            //    foreach (Data.RequestInfo.Road RoadInfo in ReqData.Request.Roads)
            //    {
            //        Mat BackgroundImage = Mat.FromImageData(EScreen.BackgroundImage);

            //        JArray PictureAreas = JArray.Parse(EventAreaJson["Picture"].ToString());
            //        JArray SpeedAreas = JArray.Parse(EventAreaJson["Speed"].ToString());
            //        JArray LicensePlateAreas = JArray.Parse(EventAreaJson["LicensePlate"].ToString());

            //        foreach (JObject PictureArea in PictureAreas)
            //        {
            //            AddPicture(BackgroundImage, PictureArea, RoadInfo.Image_Base64);
            //        }

            //        foreach (JObject SpeedArea in SpeedAreas)
            //        {
            //            AddSpeed(BackgroundImage, SpeedArea, RoadInfo.CarSpeed);
            //        }

            //        foreach (JObject LicensePlateArea in LicensePlateAreas)
            //        {
            //            AddLicensePlate(BackgroundImage, LicensePlateArea, RoadInfo.CarText);
            //        }

            //        FileConfig File = new FileConfig();
            //        File.FileDatas.Add(BackgroundImage.ToBytes());
            //        File.Ftype = FileType.Image;
            //        File.UseOnce = true;
            //        File.ViewHoldingTimeSec = 5;

            //        Files.Add(File);
            //    }

                
            //    StartRotation();
            //}

            //public void AddIlligalparking(EventInfo.Data ReqData, JObject EventAreaJson)
            //{

            //}

            public static void AddPicture(Mat BackgroundImage, JObject PictureArea, string PictureBase64)
            {
                int X = int.Parse(PictureArea["X"].ToString());
                int Y = int.Parse(PictureArea["Y"].ToString());
                int Width = int.Parse(PictureArea["Width"].ToString());
                int Height = int.Parse(PictureArea["Height"].ToString());

                Mat Image = Mat.FromImageData(Convert.FromBase64String(PictureBase64));
                Image = Image.Resize(new OpenCvSharp.Size(Width, Height));

                OverlayImage(BackgroundImage, Image, X, Y, Width, Height);
            }

            public static void AddSpeed(Mat BackgroundImage, JObject SpeedArea, string Speed)
            {
                int X = int.Parse(SpeedArea["X"].ToString());
                int Y = int.Parse(SpeedArea["Y"].ToString());
                int Width = int.Parse(SpeedArea["Width"].ToString());
                int Height = int.Parse(SpeedArea["Height"].ToString());

                Mat Image = TextToMat(Speed, SpeedArea);
                Image = Image.Resize(new OpenCvSharp.Size(Width, Height));

                OverlayImage(BackgroundImage, Image, X, Y, Width, Height);
            }

            public static void AddLicensePlate(Mat BackgroundImage, JObject LicensePlateArea, string LicensePlateBase64)
            {
                int X = int.Parse(LicensePlateArea["X"].ToString());
                int Y = int.Parse(LicensePlateArea["Y"].ToString());
                int Width = int.Parse(LicensePlateArea["Width"].ToString());
                int Height = int.Parse(LicensePlateArea["Height"].ToString());

                string LicensePlate = Encoding.Default.GetString(Convert.FromBase64String(LicensePlateBase64));
                Mat Image = TextToMat(LicensePlate, LicensePlateArea);
                Image = Image.Resize(new OpenCvSharp.Size(Width, Height));

                OverlayImage(BackgroundImage, Image, X, Y, Width, Height);

            }

            public static void OverlayImage(Mat BaseImage, Mat OverlayImage, int x, int y, int width, int height)
            {
                for (int i = 0; i < BaseImage.Rows; i++)
                {
                    for (int j = 0; j < BaseImage.Cols; j++)
                    {
                        if ((i >= y &&
                            i < (y + height)) &&
                            (j >= x &&
                            j < (x + width)))
                        {
                            var Matvec3b = OverlayImage.At<Vec3b>(i - y, j - x);
                            //Matvec3b.Item0 = (byte)(0);
                            //Matvec3b.Item1 = (byte)(0);
                            //Matvec3b.Item2 = (byte)(0);
                            BaseImage.Set<Vec3b>(i, j, Matvec3b);
                        }

                        
                    }
                }
            }

            public static byte[] MakeEventImage(Data.RequestInfo.Road RoadInfo, byte[] BackgroundImageBytes, JObject EventArea)
            {
                Mat BackgroundImage = Mat.FromImageData(BackgroundImageBytes);
                JArray PictureAreas = JArray.Parse(EventArea["Picture"].ToString());
                JArray SpeedAreas = JArray.Parse(EventArea["Speed"].ToString());
                JArray LicensePlateAreas = JArray.Parse(EventArea["LicensePlate"].ToString());

                if (RoadInfo.Image_Base64 != null)
                {
                    foreach (JObject PictureArea in PictureAreas)
                    {
                        AddPicture(BackgroundImage, PictureArea, RoadInfo.Image_Base64);
                    }
                }

                if (RoadInfo.CarSpeed != null)
                {
                    foreach (JObject SpeedArea in SpeedAreas)
                    {
                        AddSpeed(BackgroundImage, SpeedArea, RoadInfo.CarSpeed);
                    }
                }

                if (RoadInfo.CarText != null)
                {
                    foreach (JObject LicensePlateArea in LicensePlateAreas)
                    {
                        AddLicensePlate(BackgroundImage, LicensePlateArea, RoadInfo.CarText);
                    }
                }

                return BackgroundImage.ToBytes();
            }

            public static byte[] MakeEventImage(string Image_Base64, string CarSpeed, string CarText_Base64, byte[] BackgroundImageBytes, JObject EventArea)
            {
                Mat BackgroundImage = Mat.FromImageData(BackgroundImageBytes);
                JArray PictureAreas = JArray.Parse(EventArea["Picture"].ToString());
                JArray SpeedAreas = JArray.Parse(EventArea["Speed"].ToString());
                JArray LicensePlateAreas = JArray.Parse(EventArea["LicensePlate"].ToString());

                if (Image_Base64 != null)
                {
                    foreach (JObject PictureArea in PictureAreas)
                    {
                        AddPicture(BackgroundImage, PictureArea, Image_Base64);
                    }
                }

                if (CarSpeed != null)
                {
                    foreach (JObject SpeedArea in SpeedAreas)
                    {
                        AddSpeed(BackgroundImage, SpeedArea, CarSpeed);
                    }
                }

                if (CarText_Base64 != null)
                {
                    foreach (JObject LicensePlateArea in LicensePlateAreas)
                    {
                        AddLicensePlate(BackgroundImage, LicensePlateArea, CarText_Base64);
                    }
                }

                return BackgroundImage.ToBytes();
            }

            //public static byte[] MakeEventImage(Data.RequestInfo.Road RoadInfo, EventScreen EScreen)
            //{
            //    Mat BackgroundImage = Mat.FromImageData(EScreen.BackgroundImage);
            //    JArray PictureAreas = JArray.Parse(EScreen.EventArea["Picture"].ToString());
            //    JArray SpeedAreas = JArray.Parse(EScreen.EventArea["Speed"].ToString());
            //    JArray LicensePlateAreas = JArray.Parse(EScreen.EventArea["LicensePlate"].ToString());

            //    foreach (JObject PictureArea in PictureAreas)
            //    {
            //        AddPicture(BackgroundImage, PictureArea, RoadInfo.Image_Base64);
            //    }

            //    foreach (JObject SpeedArea in SpeedAreas)
            //    {
            //        AddSpeed(BackgroundImage, SpeedArea, RoadInfo.CarSpeed);
            //    }

            //    foreach (JObject LicensePlateArea in LicensePlateAreas)
            //    {
            //        AddLicensePlate(BackgroundImage, LicensePlateArea, RoadInfo.CarText);
            //    }

            //    return BackgroundImage.ToBytes();
            //}

            #endregion

            public BaseViewConfig(ScreenInfo screen)
            {
                Screen = screen;

                #region [ Binding ]

                Binding ViewVisibilityBinding = new Binding("IsShow");
                ViewVisibilityBinding.Converter = new Telerik.Windows.Controls.BooleanToVisibilityConverter();
                View.SetBinding(System.Windows.Controls.Image.VisibilityProperty, ViewVisibilityBinding);

                #endregion
            }
        }
    }

    
    
}
