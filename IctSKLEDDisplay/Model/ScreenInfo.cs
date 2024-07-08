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
using IctSkCommon.LED;
using IctSKLEDCommon.Proxy;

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

        ScreenRectangle _ScreenRect = null;
        public ScreenRectangle ScreenRect
        {
            get { return _ScreenRect; }
            set { _ScreenRect = value; OnPropertyChanged("ScreenRect"); }
        }

        public void RefreshScreenRect()
        {
            OnPropertyChanged("ScreenRect");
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
                    ViewDetectMotorBike.RestartRotation();
                    ViewDetectCar.RestartRotation();
                    ViewDetectPerson.RestartRotation();
                    ViewDetectJayWalk.RestartRotation();
                    ViewDetectBicycle.RestartRotation();
                    ViewBasicPicture.RestartRotation(0);
                    Msg = "표출 활성화 상태";
                }
                else
                {
                    ViewBasicPicture.StopRotation();
                    ViewStopLine.StopRotation();
                    ViewDFS.StopRotation();
                    ViewIlligalParking.StopRotation();
                    ViewDetectMotorBike.StopRotation();
                    ViewDetectCar.StopRotation();
                    ViewDetectPerson.StopRotation();
                    ViewDetectJayWalk.StopRotation();
                    ViewDetectBicycle.StopRotation();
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
        public ScreenConfig.DetectJayWalkView ViewDetectJayWalk = null;
        public ScreenConfig.DetectCarView ViewDetectCar = null;
        public ScreenConfig.DetectPersonView ViewDetectPerson = null;
        public ScreenConfig.DetectBicycleView ViewDetectBicycle = null;
        public ScreenConfig.DetectMotorBikeView ViewDetectMotorBike = null;
        public ScreenConfig.DeveloperTest ViewDeveloperTest = null;

        #endregion

        
        string _Msg = "준비중";
        [JsonIgnore]
        public string Msg
        {
            get { return _Msg; }
            set
            {
                _Msg = value;
                //Log($"(Msg)\n{value}");
                OnPropertyChanged("Msg");
            }
        }

        [JsonIgnore]
        public ConcurrentQueue<EventInfo.Data> EventDataQueue = new ConcurrentQueue<EventInfo.Data>();

        public Geomex.WeatherTypes LastWeatherType = Geomex.WeatherTypes.None;
        public Geomex.FineDustTypes LastFineDustType = Geomex.FineDustTypes.None;
        public Geomex.MicroFineDustTypes LastMicroFineDustType = Geomex.MicroFineDustTypes.None;
        public int LastWeatherTemp = 0;

        [JsonIgnore]
        public byte[] LastWeatherBytes = null;
        [JsonIgnore]
        public byte[] LastFineDustBytes = null;
        [JsonIgnore]
        public byte[] LastMicroFineDustBytes = null;

        void RefreshWeatherFineDust()
        {
            LastWeatherBytes = GetWeatherSign();
            LastFineDustBytes = GetFineDustSign();
            LastMicroFineDustBytes = GetMicroFineDustSign();

            SaveInfoJson();
        }

        #endregion

        #region [ Func ]

        #region [ Screen ]

        DispatcherTimer MonitorRefreshTimer = new DispatcherTimer();

        void InitMonitorRefreshTimer()
        {
            MonitorRefreshTimer.Interval = TimeSpan.FromSeconds(2);
            MonitorRefreshTimer.Tick += MonitorTimer_Tick;
            MonitorRefreshTimer.Start();
        }

        private void MonitorTimer_Tick(object sender, EventArgs e)
        {
            MonitorRefreshTimer.Stop();

            try
            {
                ScreenRect.RefreshMonitor(this);
            }
            catch(Exception ex)
            {
                Log($"MonitorTimer_Tick (Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
            }
            finally
            {
                MonitorRefreshTimer.Start();
            }
        }

        public byte[] GetFrameImage()
        {
            byte[] data = null;

            SaveAsPng(GetBitmapFromControl(Screen.Screen), data);

            return data;
        }

        public static RenderTargetBitmap GetBitmapFromControl(Grid view)
        {
            System.Windows.Size size = new System.Windows.Size(view.ActualWidth, view.ActualHeight);
            if (size.IsEmpty)
                return null;

            RenderTargetBitmap result = new RenderTargetBitmap((int)size.Width, (int)size.Height, 96, 96, PixelFormats.Pbgra32);

            DrawingVisual drawingvisual = new DrawingVisual();
            using (DrawingContext context = drawingvisual.RenderOpen())
            {
                context.DrawRectangle(new VisualBrush(view), null, new System.Windows.Rect(new System.Windows.Point(), size));
                context.Close();
            }

            result.Render(drawingvisual);

            return result;
        }

        // Bitmap 이미지를 png로 저장.
        public static void SaveAsPng(RenderTargetBitmap src, byte[] data)
        {
            //string filePath = "/*파일의 경로와 이름+확장자를 입력하세요*/";

            MemoryStream stream = new MemoryStream(data);

            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(src));

            encoder.Save(stream);

            stream.Close();

            stream.Dispose();
        }

        #endregion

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
                try { CheckEventDataThread.Join(); } // Abort() 사용 금지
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
                    catch(Exception ex)
                    {
                        Log($"DoCheckEventData (Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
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
                            Log($"(Illigalparking Event)\nCar Text : {GlobalVariable.GetCarTextString(ReqData.Request.EC_CarText)}");

                            if (ReqData.Request.ParkingSpace_Name1 != null)
                            {
                                ViewIlligalParking.AddParkingEvent(ReqData);
                            }
                            else
                            {
                                ViewIlligalParking.AddEvent(ReqData);
                            }


                            
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectJayWalk:
                        {
                            Log($"(DetectJayWalk Event)");

                            if (ReqData.Request.Option != null) 
                                ViewDetectJayWalk.AddOptionEvent(ReqData);
                            else
                                ViewDetectJayWalk.AddEvent(ReqData);


                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectCar:
                        {
                            Log($"(DetectCar Event)");
                            if (ReqData.Request.Option != null)
                                ViewDetectCar.AddOptionEvent(ReqData);
                            else
                                ViewDetectCar.AddEvent(ReqData);
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectPerson:
                        {
                            Log($"(DetectPerson Event)");
                            if (ReqData.Request.Option != null)
                                ViewDetectPerson.AddOptionEvent(ReqData);
                            else
                                ViewDetectPerson.AddEvent(ReqData);
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectMotorBike:
                        {
                            Log($"(DetectMotorBike Event)");
                            ViewDetectMotorBike.AddEvent(ReqData);
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectBicycle:
                        {
                            Log($"(DetectBicycle Event)");
                            ViewDetectBicycle.AddEvent(ReqData);
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.WeatherFineDust:
                        {
                            Log($"(WeatherFineDust Event)");
                            DoWeatherFineDust(ReqData);
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DeveloperTest:
                        {
                            Log($"(DeveloperTest Event)");

                            if (ReqData.Request.Mode == "1") 
                                ViewDeveloperTest.AddEvent(ReqData);
                            else if(ReqData.Request.Mode == "2")
                                ViewDeveloperTest.Clear(ReqData);
                            break;
                        }
                }
            }
            catch(Exception ex)
            {
                Log($"DoEventCode (Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                return;
            }
        }

        void DoLedMode(EventInfo.Data ReqData)
        {
            try
            {
                if (ReqData.Request.LedMode == "1")  // 차량 정지 신호
                {
                    Log($"(LedMode(Car Stop Sign) Event)\nLedMode : {ReqData.Request.LedMode}");
                    ViewStopLine.IsStopSign = true;
                    ViewStopLine.LastStopSignTime = DateTime.Now;

                    if (ViewStopLine.IsActivateStopSignPicture) 
                        ViewStopLine.DoStopSign();

                    if (ViewIlligalParking.IsActivateOnlyShowRedSign)
                    {
                        ViewIlligalParking.Signs.Clear();
                        ViewIlligalParking.StopRotation();
                    }
                }
                else if (ReqData.Request.LedMode == "0")  // 차량 주행 신호
                {
                    Log($"(LedMode(Car Go Sign) Event)\nLedMode : {ReqData.Request.LedMode}");
                    ViewStopLine.IsStopSign = false;
                    ViewBasicPicture.RestartRotation(0);
                    ViewStopLine.Signs.Clear();              
                    ViewStopLine.StopRotation();                    
                }
                else if (ReqData.Request.LedMode == "-1")  // 정지차선위반 미 검지 신호
                {
                    Log($"(LedMode(NoIntrudeCar) Event)\nLedMode : {ReqData.Request.LedMode}");
                    ViewStopLine.IsStopSign = true;

                    if (ViewStopLine.IsActivateNoIntrudeCarPicture) 
                        ViewStopLine.DoNoIntrudeCar();
                }
            }
            catch(Exception ex)
            {
                Log($"DoLedMode (Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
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
                            string RoadStr = "";
                            foreach (var roaddata in ReqData.Request.Roads)
                            {
                                RoadStr += $"Car Text : {GlobalVariable.GetCarTextString(roaddata.CarText)}\n";
                            }
                            RoadStr = RoadStr.Substring(0, RoadStr.Length);

                            Log($"(StopLine Event)\n(Road Datas)\n{RoadStr}");
                            ViewStopLine.IsStopSign = true;
                            ViewStopLine.LastStopSignTime = DateTime.Now;
                            ViewStopLine.AddEvent(ReqData);
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DFS:
                        {
                            string RoadStr = "";
                            foreach (var roaddata in ReqData.Request.Roads)
                            {
                                RoadStr += $"Car Text : {GlobalVariable.GetCarTextString(roaddata.CarText ?? ("Radar"))}, Car Speed : {roaddata.CarSpeed}\n";
                            }
                            RoadStr = RoadStr.Substring(0, RoadStr.Length);

                            Log($"(DFS Event)\n(Road Datas)\n{RoadStr}");

                            ViewDFS.AddEvent(ReqData);
                            break;
                        }
                }
            }
            catch(Exception ex)
            {
                Log($"DoRoads (Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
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

        void DoWeatherFineDust(EventInfo.Data ReqData)
        {
            try
            {
                if (ReqData.Request.Weather_Code != null)
                    LastWeatherType = (Geomex.WeatherTypes)int.Parse(ReqData.Request.Weather_Code);

                if (ReqData.Request.FineDust_Code != null)
                    LastFineDustType = (Geomex.FineDustTypes)int.Parse(ReqData.Request.FineDust_Code);

                if (ReqData.Request.MicroFineDust_Code != null)
                    LastMicroFineDustType = (Geomex.MicroFineDustTypes)int.Parse(ReqData.Request.MicroFineDust_Code);

                if (ReqData.Request.Weather_Temp != null)
                    LastWeatherTemp = int.Parse(ReqData.Request.Weather_Temp);

                RefreshWeatherFineDust();
            }
            catch(Exception ex)
            {
                Log($"DoWeatherFineDust (Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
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

        public void ModBrightness(JObject Jreq)
        {
            Brightness = int.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Brightness].ToString());
            IsActivateBrightnessSchedule = bool.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.BrightnessIsActivateSchedule].ToString());
            BrightnessScheduleStartTime = TimeSpan.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.BrightnessScheduleStartTime].ToString());
            BrightnessScheduleEndTime = TimeSpan.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.BrightnessScheduleEndTime].ToString());
            BrightnessScheduleValue = int.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.BrightnessScheduleValue].ToString());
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

            ViewDetectJayWalk = new DetectJayWalkView(this);
            ViewDetectJayWalk.ZIndex = 3;
            Viewers.Add(ViewDetectJayWalk);

            ViewDetectCar = new DetectCarView(this);
            ViewDetectCar.ZIndex = 4;
            Viewers.Add(ViewDetectCar);

            ViewDetectPerson = new DetectPersonView(this);
            ViewDetectPerson.ZIndex = 5;
            Viewers.Add(ViewDetectPerson);

            ViewDetectBicycle = new DetectBicycleView(this);
            ViewDetectBicycle.ZIndex = 6;
            Viewers.Add(ViewDetectBicycle);

            ViewDetectMotorBike = new DetectMotorBikeView(this);
            ViewDetectMotorBike.ZIndex = 7;
            Viewers.Add(ViewDetectMotorBike);

            ViewDeveloperTest = new DeveloperTest(this);
            ViewDeveloperTest.ZIndex = 8;
            Viewers.Add(ViewDeveloperTest);
        }

        public void ModEvent(JObject Jreq)
        {
            JArray EventArray = Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventArray] as JArray;          

            foreach (JObject eventinfo in EventArray)
            {
                string typename = eventinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventTypeName].ToString();
                int position = int.Parse(eventinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventPosition].ToString());
                bool isactivate = bool.Parse(eventinfo[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventIsActivate].ToString());

                if (typename == PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_StopLine)
                {
                    ViewStopLine.IsActivate = isactivate;
                    ViewStopLine.ZIndex = position;

                }
                else if (typename == PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_DFS)
                {
                    ViewDFS.IsActivate = isactivate;
                    ViewDFS.ZIndex = position;
                }
                else if (typename == PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_IlligalParking)
                {
                    ViewIlligalParking.IsActivate = isactivate;
                    ViewIlligalParking.ZIndex = position;
                }
                else if (typename == PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_DetectJayWalk)
                {
                    ViewDetectJayWalk.IsActivate = isactivate;
                    ViewDetectJayWalk.ZIndex = position;
                }
                else if (typename == PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_DetectCar)
                {
                    ViewDetectCar.IsActivate = isactivate;
                    ViewDetectCar.ZIndex = position;
                }
                else if (typename == PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_DetectPerson)
                {
                    ViewDetectPerson.IsActivate = isactivate;
                    ViewDetectPerson.ZIndex = position;
                }
                else if (typename == PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_DetectBicycle)
                {
                    ViewDetectPerson.IsActivate = isactivate;
                    ViewDetectPerson.ZIndex = position;
                }
                else if (typename == PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_DetectMotorBike)
                {
                    ViewDetectMotorBike.IsActivate = isactivate;
                    ViewDetectMotorBike.ZIndex = position;
                }
            }

            string log = "(Event Setting : Default)\n";
            log += $"(StopLine) -> IsActivate : {ViewStopLine.IsActivate}, ZIndex : {ViewStopLine.ZIndex}";
            log += $"(DFS) -> IsActivate : {ViewDFS.IsActivate}, ZIndex : {ViewDFS.ZIndex}";
            log += $"(IlligalParking) -> IsActivate : {ViewIlligalParking.IsActivate}, ZIndex : {ViewIlligalParking.ZIndex}";
            log += $"(DetectJayWalk) -> IsActivate : {ViewDetectJayWalk.IsActivate}, ZIndex : {ViewDetectJayWalk.ZIndex}";
            log += $"(DetectCar) -> IsActivate : {ViewDetectCar.IsActivate}, ZIndex : {ViewDetectCar.ZIndex}";
            log += $"(DetectPerson) -> IsActivate : {ViewDetectPerson.IsActivate}, ZIndex : {ViewDetectPerson.ZIndex}";
            log += $"(DetectBicycle) -> IsActivate : {ViewDetectBicycle.IsActivate}, ZIndex : {ViewDetectBicycle.ZIndex}";
            log += $"(DetectMotorBike) -> IsActivate : {ViewDetectMotorBike.IsActivate}, ZIndex : {ViewDetectMotorBike.ZIndex}";

            Log(log);

        }

        public void ModStopLine(JObject Jreq)
        {
            ViewStopLine.ViewHoldingTimeSec = double.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.StopLine_HoldingTimeSec].ToString());
            ViewStopLine.SignalDataCheckTimeSec = double.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.StopLine_SignalDataCheckTimeSec].ToString());
            ViewStopLine.IsActivateStopSignPicture = bool.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.StopLine_IsActivateStopSignalPicture].ToString());

            string log = "(Event Setting : StopLine)\n";
            log += $"ViewHoldingTimeSec : {ViewStopLine.ViewHoldingTimeSec}";
            log += $"SignalDataCheckTimeSec : {ViewStopLine.SignalDataCheckTimeSec}";
            log += $"IsActivateStopSignPicture : {ViewStopLine.IsActivateStopSignPicture}";

            Log(log);
        }

        public void ModDFS(JObject Jreq)
        {
            ViewDFS.ViewHoldingTimeSec = double.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DFS_HoldingTimeSec].ToString());
            ViewDFS.RadarWaitTimeSec = double.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DFS_RadarWaitTimeSec].ToString());
            ViewDFS.EventViewMinimum = int.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DFS_EventMinSpeed].ToString());
            ViewDFS.EventWarningViewMinimum = int.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DFS_WarningEventMinSpeed].ToString());

            string log = "(Event Setting : DFS)\n";
            log += $"ViewHoldingTimeSec : {ViewDFS.ViewHoldingTimeSec}";
            log += $"RadarWaitTimeSec : {ViewDFS.RadarWaitTimeSec}";
            log += $"EventViewMinimum : {ViewDFS.EventViewMinimum}";
            log += $"EventWarningViewMinimum : {ViewDFS.EventWarningViewMinimum}";

            Log(log);
        }

        public void ModIlligalParking(JObject Jreq)
        {
            ViewIlligalParking.ViewHoldingTimeSec = double.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.IlligalParking_HoldingTimeSec].ToString());

            string log = "(Event Setting : IlligalParking)\n";
            log += $"ViewHoldingTimeSec : {ViewIlligalParking.ViewHoldingTimeSec}";

            Log(log);
        }

        public void ModDetectJayWalk(JObject Jreq)
        {
            ViewDetectJayWalk.ViewHoldingTimeSec = double.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DetectJayWalk_HoldingTimeSec].ToString());

            string log = "(Event Setting : DetectJayWalk)\n";
            log += $"DetectJayWalk : {ViewDetectJayWalk.ViewHoldingTimeSec}";

            Log(log);
        }

        public void ModDetectCar(JObject Jreq)
        {
            ViewDetectCar.ViewHoldingTimeSec = double.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DetectCar_HoldingTimeSec].ToString());

            string log = "(Event Setting : DetectCar)\n";
            log += $"DetectCar : {ViewDetectCar.ViewHoldingTimeSec}";

            Log(log);
        }

        public void ModDetectPerson(JObject Jreq)
        {
            ViewDetectPerson.ViewHoldingTimeSec = double.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DetectPerson_HoldingTimeSec].ToString());

            string log = "(Event Setting : DetectPerson)\n";
            log += $"DetectPerson : {ViewDetectPerson.ViewHoldingTimeSec}";

            Log(log);
        }

        public void ModDetectBicycle(JObject Jreq)
        {
            ViewDetectBicycle.ViewHoldingTimeSec = double.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DetectBicycle_HoldingTimeSec].ToString());

            string log = "(Event Setting : DetectBicycle)\n";
            log += $"DetectBicycle : {ViewDetectBicycle.ViewHoldingTimeSec}";

            Log(log);
        }

        public void ModDetectMotorBike(JObject Jreq)
        {
            ViewDetectMotorBike.ViewHoldingTimeSec = double.Parse(Jreq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DetectMotorBike_HoldingTimeSec].ToString());

            string log = "(Event Setting : DetectMotorBike)\n";
            log += $"DetectMotorBike : {ViewDetectMotorBike.ViewHoldingTimeSec}";

            Log(log);
        }

        #region [ 단속 데이터 삭제 ]

        TimeSpan SaveResultTimeSpan = TimeSpan.FromDays(-7);

        #region [ 단속 데이터 삭제 타이머 ]

        TimeSpan DeleteInterval = TimeSpan.FromHours(1);
        DateTime ThreadDeleteResultLastStart = DateTime.Now;

        public void StartDeleteResult()
        {

            Task t = Task.Run(() => CheckDeleteResult());

        }

        public void StopDeleteResult()
        {
            ThreadDeleteResultLastStart = DateTime.Now;
        }

        public void RestartDeleteResult()
        {
            StopDeleteResult();
            StartDeleteResult();
        }

        async void CheckDeleteResult()
        {
            DateTime CurrentThreadStartTime = DateTime.Now;

            while (DateTime.Compare(ThreadDeleteResultLastStart, CurrentThreadStartTime) <= 0)
            {
                try
                {
                    ConfirmStopLineResult();
                    ConfirmDFSResult();
                    ConfirmIlligalParkingResult();
                    ConfirmDetectJayWalkResult();
                    ConfirmDetectCarResult();
                    ConfirmDetectPersonResult();
                    ConfirmDetectMotorBikeResult();
                }
                catch (Exception ex)
                {
                    Log($"CheckDeleteResult (Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                }

                await Task.Delay(DeleteInterval);
            }
        }

        #endregion

        void ConfirmStopLineResult()
        {
            string ResultFolder = $@"{PathInfo.Root.Screen.Event.StopLine.ResultFolder(Name)}";
            //Log($"Debug : {ResultFolder}");
            ConfirmResult(ResultFolder);
        }

        void ConfirmDFSResult()
        {
            string ResultFolder = $@"{PathInfo.Root.Screen.Event.DFS.ResultFolder(Name)}";
            ConfirmResult(ResultFolder);
        }

        void ConfirmIlligalParkingResult()
        {
            string ResultFolder = $@"{PathInfo.Root.Screen.Event.IlligalParking.ResultFolder(Name)}";
            ConfirmResult(ResultFolder);
        }

        void ConfirmDetectJayWalkResult()
        {
            string ResultFolder = $@"{PathInfo.Root.Screen.Event.DetectJayWalk.ResultFolder(Name)}";
            ConfirmResult(ResultFolder);

            foreach (var op_view in ViewDetectJayWalk.OptionViewers)
            {
                string Op_ResultFolder = $@"{PathInfo.Root.Screen.Event.DetectJayWalk.ResultFolder(Name)}";
                ConfirmResult(Op_ResultFolder);
            }
        }

        void ConfirmDetectCarResult()
        {
            string ResultFolder = $@"{PathInfo.Root.Screen.Event.DetectCar.ResultFolder(Name)}";
            ConfirmResult(ResultFolder);

            foreach (var op_view in ViewDetectCar.OptionViewers)
            {
                string Op_ResultFolder = $@"{PathInfo.Root.Screen.Event.DetectCar.ResultFolder(Name)}";
                ConfirmResult(Op_ResultFolder);
            }
        }

        void ConfirmDetectPersonResult()
        {
            string ResultFolder = $@"{PathInfo.Root.Screen.Event.DetectPerson.ResultFolder(Name)}";
            ConfirmResult(ResultFolder);

            foreach (var op_view in ViewDetectPerson.OptionViewers)
            {
                string Op_ResultFolder = $@"{PathInfo.Root.Screen.Event.DetectPerson.ResultFolder(Name)}";
                ConfirmResult(Op_ResultFolder);
            }
        }

        void ConfirmDetectMotorBikeResult()
        {
            string ResultFolder = $@"{PathInfo.Root.Screen.Event.DetectMotorBike.ResultFolder(Name)}";
            ConfirmResult(ResultFolder);
        }

        void ConfirmResult(string folderpath)
        {
            DirectoryInfo di = new DirectoryInfo(folderpath);

            foreach (DirectoryInfo in_di in di.GetDirectories()) 
            {
                DateTime FolderDate = DateTime.ParseExact(in_di.Name, "yyyy-MM-dd", null);

                if (DateTime.Compare(DateTime.Now.Add(SaveResultTimeSpan), FolderDate) > 0)
                {
                    Log($"Delete Result Date : {in_di.FullName}");
                    in_di.Delete(true);
                }
            }
        }

        #endregion

        #endregion

        #region [ Util ]

        byte[] GetWeatherSign()
        {
            if (LastWeatherType == Geomex.WeatherTypes.None)
                return null;

            JObject TempArea = new JObject();
            TempArea["X"] = "136";
            TempArea["Y"] = "97";
            TempArea["Width"] = "63";
            TempArea["Height"] = "46";
            TempArea["FontFamily"] = "휴먼둥근헤드라인";
            TempArea["FontWeight"] = "보통";
            TempArea["TextColor"] = "#FF68FCF1";
            TempArea["BackgroundColor"] = "#FF000000";

            byte[] frame = PathInfo.Resource.WeatherImage(LastWeatherType);

            Mat m_frame = Mat.FromImageData(frame);

            BaseViewConfig.AddSpeed(m_frame, TempArea, LastWeatherTemp.ToString());

            return m_frame.ToBytes();
        }

        byte[] GetFineDustSign()
        {
            return PathInfo.Resource.FineDustImage(LastFineDustType);
        }
        byte[] GetMicroFineDustSign()
        {
            return PathInfo.Resource.MicroFineDustImage(LastMicroFineDustType);
        }

        #endregion

        public void CreateDatas()
        {
            // 기본 데이터
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Folder(Name));
            PathInfo.ConfirmAndCreateFile(PathInfo.Root.Screen.ScreenInfoJson(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.BasicPictureFolder(Name));

            // 정지선 위반
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.StopLine.ResultFolder(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.StopLine.EventScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.StopLine.EventScreenBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.StopLine.StopSignPictureFolder(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.StopLine.NoIntrudeCarPictureFolder(Name));

            // DFS
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DFS.ResultFolder(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DFS.EventScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DFS.EventScreenBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventScreenAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventScreenEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DFS.EventWarningScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DFS.EventWarningScreenBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventWarningScreenAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DFS.EventWarningScreenEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            // 불법주정차
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.IlligalParking.ResultFolder(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.IlligalParking.EventScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.IlligalParking.EventScreenBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            // 무단횡단
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectJayWalk.ResultFolder(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            // 운전자
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectCar.ResultFolder(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectCar.EventScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectCar.EventScreenBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectCar.EventScreenAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectCar.EventScreenEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            // 보행자
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectPerson.ResultFolder(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectPerson.EventScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            // 자전거
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectBicycle.ResultFolder(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            // 이륜차
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectMotorBike.ResultFolder(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenFolder(Name));            
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectMotorBike.AfterSignPictureFolder(Name));

            // 개발자 전용 테스트 화면
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DeveloperTest.ResultFolder(Name));
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DeveloperTest.EventScreenFolder(Name));
            File.WriteAllBytes(PathInfo.Root.Screen.Event.DeveloperTest.EventScreenBackgroundImage(Name), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
            File.WriteAllText(PathInfo.Root.Screen.Event.DeveloperTest.EventScreenAllJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
            File.WriteAllText(PathInfo.Root.Screen.Event.DeveloperTest.EventScreenEventAreaJson(Name), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);

            SaveInfoJson();
        }

        public void SaveAll()
        {
            SaveInfoJson();
            SaveBasicPictures();
            SaveStopSignPictures();
            SaveNoIntrudeCarPictures();
            SaveAfterSignPictures();
        }

        public void SaveJson()
        {
            SaveInfoJson();
        }

        public void LoadFiles(JObject Json)
        {
            Init();
            Deserialize(Json);
            LoadBasicPictures();
            LoadStopSignPictures();
            LoadNoIntrudeCarPictures();
            LoadAfterSignPictures();
            RestartDeleteResult();

            RefreshWeatherFineDust();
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
            Json["MonitorIndex"] = ScreenRect.SetMonitorIndex.ToString();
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
            Json["LastWeatherType"] = LastWeatherType.ToString();
            Json["LastFineDustType"] = LastFineDustType.ToString();
            Json["LastMicroFineDustType"] = LastMicroFineDustType.ToString();
            Json["LastWeatherTemp"] = LastWeatherTemp.ToString();

            JObject J_ViewBasicPicture = new JObject();
            J_ViewBasicPicture["EventType"] = ViewBasicPicture.EventType.ToString();
            J_ViewBasicPicture["ZIndex"] = ViewBasicPicture.ZIndex.ToString();
            Json["J_ViewBasicPicture"] = J_ViewBasicPicture;

            JObject J_ViewStopLine = new JObject();
            J_ViewStopLine["ViewHoldingTimeSec"] = ViewStopLine.ViewHoldingTimeSec.ToString();
            J_ViewStopLine["SignalDataCheckTimeSec"] = ViewStopLine.SignalDataCheckTimeSec.ToString();
            J_ViewStopLine["IsActivateStopSignPicture"] = ViewStopLine.IsActivateStopSignPicture.ToString();
            J_ViewStopLine["IsActivateNoIntrudeCarPicture"] = ViewStopLine.IsActivateNoIntrudeCarPicture.ToString();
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
            J_ViewIlligalParking["EventOneParkingView_HoldingTimeMilliSec"] = ViewIlligalParking.EventOneParkingView_HoldingTimeMilliSec.ToString();
            J_ViewIlligalParking["EventType"] = ViewIlligalParking.EventType.ToString();
            J_ViewIlligalParking["ZIndex"] = ViewIlligalParking.ZIndex.ToString();
            J_ViewIlligalParking["IsActivate"] = ViewIlligalParking.IsActivate.ToString();
            J_ViewIlligalParking["IsActivateEventSound"] = ViewIlligalParking.IsActivateEventSound.ToString();
            J_ViewIlligalParking["EventSoundPath"] = ViewIlligalParking.EventSoundPath.ToString();
            J_ViewIlligalParking["IsActivateOnlyShowRedSign"] = ViewIlligalParking.IsActivateOnlyShowRedSign.ToString();
            Json["J_ViewIlligalParking"] = J_ViewIlligalParking;

            JObject J_ViewDetectJayWalk = new JObject();
            J_ViewDetectJayWalk["ViewHoldingTimeSec"] = ViewDetectJayWalk.ViewHoldingTimeSec.ToString();
            J_ViewDetectJayWalk["EventType"] = ViewDetectJayWalk.EventType.ToString();
            J_ViewDetectJayWalk["ZIndex"] = ViewDetectJayWalk.ZIndex.ToString();
            J_ViewDetectJayWalk["IsActivate"] = ViewDetectJayWalk.IsActivate.ToString();
            J_ViewDetectJayWalk["OptionViews"] = ViewDetectJayWalk.SaveOpViewer();
            Json["J_ViewDetectJayWalk"] = J_ViewDetectJayWalk;

            JObject J_ViewDetectCar = new JObject();
            J_ViewDetectCar["ViewHoldingTimeSec"] = ViewDetectCar.ViewHoldingTimeSec.ToString();
            J_ViewDetectCar["EventType"] = ViewDetectCar.EventType.ToString();
            J_ViewDetectCar["ZIndex"] = ViewDetectCar.ZIndex.ToString();
            J_ViewDetectCar["IsActivate"] = ViewDetectCar.IsActivate.ToString();
            J_ViewDetectCar["OptionViews"] = ViewDetectCar.SaveOpViewer();
            Json["J_ViewDetectCar"] = J_ViewDetectCar;

            JObject J_ViewDetectPerson = new JObject();
            J_ViewDetectPerson["ViewHoldingTimeSec"] = ViewDetectPerson.ViewHoldingTimeSec.ToString();
            J_ViewDetectPerson["EventType"] = ViewDetectPerson.EventType.ToString();
            J_ViewDetectPerson["ZIndex"] = ViewDetectPerson.ZIndex.ToString();
            J_ViewDetectPerson["IsActivate"] = ViewDetectPerson.IsActivate.ToString();
            J_ViewDetectPerson["IsScreenBlink"] = ViewDetectPerson.IsScreenBlink.ToString();
            J_ViewDetectPerson["ScreenBlinkIntervalMilliSec"] = ViewDetectPerson.ScreenBlinkIntervalMilliSec.ToString();
            J_ViewDetectPerson["OptionViews"] = ViewDetectPerson.SaveOpViewer();
            Json["J_ViewDetectPerson"] = J_ViewDetectPerson;

            JObject J_ViewDetectBicycle = new JObject();
            J_ViewDetectBicycle["ViewHoldingTimeSec"] = ViewDetectBicycle.ViewHoldingTimeSec.ToString();
            J_ViewDetectBicycle["EventType"] = ViewDetectBicycle.EventType.ToString();
            J_ViewDetectBicycle["ZIndex"] = ViewDetectBicycle.ZIndex.ToString();
            J_ViewDetectBicycle["IsActivate"] = ViewDetectBicycle.IsActivate.ToString();
            Json["J_ViewDetectBicycle"] = J_ViewDetectBicycle;

            JObject J_ViewDetectMotorBike = new JObject();
            J_ViewDetectMotorBike["ViewHoldingTimeSec"] = ViewDetectMotorBike.ViewHoldingTimeSec.ToString();
            J_ViewDetectMotorBike["IsDoubleInfoMode"] = ViewDetectMotorBike.IsDoubleInfoMode.ToString();
            J_ViewDetectMotorBike["EventType"] = ViewDetectMotorBike.EventType.ToString();
            J_ViewDetectMotorBike["ZIndex"] = ViewDetectMotorBike.ZIndex.ToString();
            J_ViewDetectMotorBike["IsActivate"] = ViewDetectMotorBike.IsActivate.ToString();
            J_ViewDetectMotorBike["IsScreenBlink"] = ViewDetectMotorBike.IsScreenBlink.ToString();
            J_ViewDetectMotorBike["ScreenBlinkIntervalMilliSec"] = ViewDetectMotorBike.ScreenBlinkIntervalMilliSec.ToString();
            J_ViewDetectMotorBike["IsDoubleScreenBlink"] = ViewDetectMotorBike.IsDoubleScreenBlink.ToString();
            J_ViewDetectMotorBike["DoubleScreenBlinkIntervalMilliSec"] = ViewDetectMotorBike.DoubleScreenBlinkIntervalMilliSec.ToString();
            J_ViewDetectMotorBike["IsActivateAfterSignPicture"] = ViewDetectMotorBike.IsActivateAfterSignPicture.ToString();
            Json["J_ViewDetectMotorBike"] = J_ViewDetectMotorBike;

            JObject J_ViewDeveloperTest = new JObject();
            J_ViewDeveloperTest["EventType"] = ViewDeveloperTest.EventType.ToString();
            J_ViewDeveloperTest["ZIndex"] = ViewDeveloperTest.ZIndex.ToString();
            J_ViewDeveloperTest["IsActivate"] = ViewDeveloperTest.IsActivate.ToString();
            Json["J_ViewDeveloperTest"] = J_ViewDeveloperTest;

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
            LastWeatherType = (Geomex.WeatherTypes)Enum.Parse(typeof(Geomex.WeatherTypes), Json["LastWeatherType"].ToString());
            LastFineDustType = (Geomex.FineDustTypes)Enum.Parse(typeof(Geomex.FineDustTypes), Json["LastFineDustType"].ToString());
            LastMicroFineDustType = (Geomex.MicroFineDustTypes)Enum.Parse(typeof(Geomex.MicroFineDustTypes), Json["LastMicroFineDustType"].ToString());
            LastWeatherTemp = int.Parse(Json["LastWeatherTemp"].ToString());

            JObject J_ViewBasicPicture = Json["J_ViewBasicPicture"] as JObject;
            ViewBasicPicture.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewBasicPicture["EventType"].ToString());
            ViewBasicPicture.ZIndex = int.Parse(J_ViewBasicPicture["ZIndex"].ToString());

            JObject J_ViewStopLine = Json["J_ViewStopLine"] as JObject;
            ViewStopLine.ViewHoldingTimeSec = double.Parse(J_ViewStopLine["ViewHoldingTimeSec"].ToString());
            ViewStopLine.SignalDataCheckTimeSec = double.Parse(J_ViewStopLine["SignalDataCheckTimeSec"].ToString());
            ViewStopLine.IsActivateStopSignPicture = bool.Parse(J_ViewStopLine["IsActivateStopSignPicture"].ToString());
            ViewStopLine.IsActivateNoIntrudeCarPicture = bool.Parse(J_ViewStopLine["IsActivateNoIntrudeCarPicture"].ToString());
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
            ViewIlligalParking.EventOneParkingView_HoldingTimeMilliSec = double.Parse(J_ViewIlligalParking["EventOneParkingView_HoldingTimeMilliSec"].ToString());
            ViewIlligalParking.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewIlligalParking["EventType"].ToString());
            ViewIlligalParking.ZIndex = int.Parse(J_ViewIlligalParking["ZIndex"].ToString());
            ViewIlligalParking.IsActivate = bool.Parse(J_ViewIlligalParking["IsActivate"].ToString());
            ViewIlligalParking.IsActivateEventSound = bool.Parse(J_ViewIlligalParking["IsActivateEventSound"].ToString());
            ViewIlligalParking.EventSoundPath = J_ViewIlligalParking["EventSoundPath"].ToString();
            ViewIlligalParking.IsActivateOnlyShowRedSign = J_ViewIlligalParking.ContainsKey("IsActivateOnlyShowRedSign") ? bool.Parse(J_ViewIlligalParking.ContainsKey("IsActivateOnlyShowRedSign").ToString()) : false;

            JObject J_ViewDetectJayWalk = Json["J_ViewDetectJayWalk"] as JObject;
            ViewDetectJayWalk.ViewHoldingTimeSec = double.Parse(J_ViewDetectJayWalk["ViewHoldingTimeSec"].ToString());
            ViewDetectJayWalk.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewDetectJayWalk["EventType"].ToString());
            ViewDetectJayWalk.ZIndex = int.Parse(J_ViewDetectJayWalk["ZIndex"].ToString());
            ViewDetectJayWalk.LoadOpViewer(JArray.Parse(J_ViewDetectJayWalk["OptionViews"].ToString()));
            ViewDetectJayWalk.IsActivate = bool.Parse(J_ViewDetectJayWalk["IsActivate"].ToString());

            JObject J_ViewDetectCar = Json["J_ViewDetectCar"] as JObject;
            ViewDetectCar.ViewHoldingTimeSec = double.Parse(J_ViewDetectCar["ViewHoldingTimeSec"].ToString());
            ViewDetectCar.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewDetectCar["EventType"].ToString());
            ViewDetectCar.ZIndex = int.Parse(J_ViewDetectCar["ZIndex"].ToString());
            ViewDetectCar.LoadOpViewer(JArray.Parse(J_ViewDetectCar["OptionViews"].ToString()));
            ViewDetectCar.IsActivate = bool.Parse(J_ViewDetectCar["IsActivate"].ToString());

            JObject J_ViewDetectPerson = Json["J_ViewDetectPerson"] as JObject;
            ViewDetectPerson.ViewHoldingTimeSec = double.Parse(J_ViewDetectPerson["ViewHoldingTimeSec"].ToString());
            ViewDetectPerson.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewDetectPerson["EventType"].ToString());
            ViewDetectPerson.ZIndex = int.Parse(J_ViewDetectPerson["ZIndex"].ToString());
            ViewDetectPerson.IsScreenBlink = bool.Parse(J_ViewDetectPerson["IsScreenBlink"].ToString());
            ViewDetectPerson.ScreenBlinkIntervalMilliSec = double.Parse(J_ViewDetectPerson["ScreenBlinkIntervalMilliSec"].ToString());
            ViewDetectPerson.LoadOpViewer(JArray.Parse(J_ViewDetectPerson["OptionViews"].ToString()));
            ViewDetectPerson.IsActivate = bool.Parse(J_ViewDetectPerson["IsActivate"].ToString());

            JObject J_ViewDetectBicycle = Json["J_ViewDetectBicycle"] as JObject;
            ViewDetectBicycle.ViewHoldingTimeSec = double.Parse(J_ViewDetectBicycle["ViewHoldingTimeSec"].ToString());
            ViewDetectBicycle.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewDetectBicycle["EventType"].ToString());
            ViewDetectBicycle.ZIndex = int.Parse(J_ViewDetectBicycle["ZIndex"].ToString());
            ViewDetectBicycle.IsActivate = bool.Parse(J_ViewDetectBicycle["IsActivate"].ToString());

            JObject J_ViewDetectMotorBike = Json["J_ViewDetectMotorBike"] as JObject;
            ViewDetectMotorBike.ViewHoldingTimeSec = double.Parse(J_ViewDetectMotorBike["ViewHoldingTimeSec"].ToString());
            ViewDetectMotorBike.IsDoubleInfoMode = J_ViewDetectMotorBike.ContainsKey("IsDoubleInfoMode") ? bool.Parse(J_ViewDetectMotorBike["IsDoubleInfoMode"].ToString()) : false;
            ViewDetectMotorBike.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewDetectMotorBike["EventType"].ToString());
            ViewDetectMotorBike.ZIndex = int.Parse(J_ViewDetectMotorBike["ZIndex"].ToString());
            ViewDetectMotorBike.IsActivate = bool.Parse(J_ViewDetectMotorBike["IsActivate"].ToString());
            ViewDetectMotorBike.IsScreenBlink = bool.Parse(J_ViewDetectMotorBike["IsScreenBlink"].ToString());
            ViewDetectMotorBike.ScreenBlinkIntervalMilliSec = double.Parse(J_ViewDetectMotorBike["ScreenBlinkIntervalMilliSec"].ToString());
            ViewDetectMotorBike.IsDoubleScreenBlink = bool.Parse(J_ViewDetectMotorBike["IsDoubleScreenBlink"].ToString());
            ViewDetectMotorBike.DoubleScreenBlinkIntervalMilliSec = double.Parse(J_ViewDetectMotorBike["DoubleScreenBlinkIntervalMilliSec"].ToString());
            ViewDetectMotorBike.IsActivateAfterSignPicture = bool.Parse(J_ViewDetectMotorBike["IsActivateAfterSignPicture"].ToString());

            JObject J_ViewDeveloperTest = Json["J_ViewDeveloperTest"] as JObject;
            ViewDeveloperTest.EventType = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), J_ViewDeveloperTest["EventType"].ToString());
            ViewDeveloperTest.ZIndex = int.Parse(J_ViewDeveloperTest["ZIndex"].ToString());
            ViewDeveloperTest.IsActivate = bool.Parse(J_ViewDeveloperTest["IsActivate"].ToString());

        }

        #region [ BasicPicture ]

        void SaveBasicPictures()
        {
            string FolderPath = PathInfo.Root.Screen.BasicPictureFolder(Name);
            JObject Json = new JObject();

            for (int i = 0; i < ViewBasicPicture.Signs.Count; i++)
            {
                // FileInfo 사용
                //string FilePath = $@"{FolderPath}\{i}.{ViewBasicPicture.Files[i].FileTail}";
                //JObject info = ViewBasicPicture.Files[i].SaveData(FilePath);
                JObject info = ViewBasicPicture.Signs[i].SerializeJson();
                Json[i.ToString()] = info;
            }

            Json["count"] = ViewBasicPicture.Signs.Count.ToString();

            PathInfo.WriteNewFile(PathInfo.Root.Screen.BasicPictureInfoJson(Name), Json.ToString());
        }

        public void LoadBasicPictures()
        {
            ViewBasicPicture.Signs = new ConcurrentList<PCLED.SignInfo>();
            string FolderPath = PathInfo.Root.Screen.BasicPictureFolder(Name);
            JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.BasicPictureInfoJson(Name)));

            int count = int.Parse(Json["count"].ToString());
            string[] files = Directory.GetFiles(FolderPath);

            for (int i = 0; i < count; i++)
            {
                string filepath = files.FirstOrDefault(x => x.Contains($@"{FolderPath}\{i}."));
                JObject info = Json[i.ToString()] as JObject;

                PCLED.SignInfo signinfo = new PCLED.SignInfo(filepath, info);
                //filecfg.LoadData(filepath, info);
                ViewBasicPicture.Signs.Add(signinfo);
            }
        }

        public void ClearBasicPictures()
        {
            ViewBasicPicture.Signs = new ConcurrentList<PCLED.SignInfo>();
            string BasicPictureFolder = PathInfo.Root.Screen.BasicPictureFolder(Name);
            Directory.Delete(BasicPictureFolder, true);
            PathInfo.ConfirmAndCreateFolder(BasicPictureFolder);
        }

        public void BasicPictureExceptionDoProc()
        {
            IsActivate = false;

            string BasicPictureFolderPath = PathInfo.Root.Screen.BasicPictureFolder(Name);

            if (!Directory.Exists(BasicPictureFolderPath))
                Directory.CreateDirectory(BasicPictureFolderPath);

            string BasicPictureInfoJson = PathInfo.Root.Screen.BasicPictureInfoJson(Name);

            if (!File.Exists(BasicPictureInfoJson))
            {
                JObject json = new JObject();
                json["count"] = "0";
                File.WriteAllText(BasicPictureInfoJson, json.ToString());
            }

            LoadBasicPictures();
            IsActivate = true;
        }

        #endregion

        #region [ StopSignalPicture ] 

        public void SaveStopSignPictures()
        {
            string FolderPath = PathInfo.Root.Screen.Event.StopLine.StopSignPictureFolder(Name);
            JObject Json = new JObject();

            for (int i = 0; i < ViewStopLine.StopSignalSigns.Count; i++)
            {
                //string FilePath = $@"{FolderPath}\{i}.{ViewStopLine.StopSignFiles[i].FileTail}";
                //JObject info = ViewStopLine.StopSignFiles[i].SaveData(FilePath);
                JObject info = ViewStopLine.StopSignalSigns[i].SerializeJson();
                Json[i.ToString()] = info;
            }

            Json["count"] = ViewStopLine.StopSignalSigns.Count.ToString();

            PathInfo.WriteNewFile(PathInfo.Root.Screen.Event.StopLine.StopSignPictureInfoJson(Name), Json.ToString());
        }

        public void SaveNoIntrudeCarPictures()
        {
            string FolderPath = PathInfo.Root.Screen.Event.StopLine.NoIntrudeCarPictureFolder(Name);
            JObject Json = new JObject();

            for (int i = 0; i < ViewStopLine.NoIntrudeCarSigns.Count; i++)
            {
                //string FilePath = $@"{FolderPath}\{i}.{ViewStopLine.StopSignFiles[i].FileTail}";
                //JObject info = ViewStopLine.StopSignFiles[i].SaveData(FilePath);
                JObject info = ViewStopLine.NoIntrudeCarSigns[i].SerializeJson();
                Json[i.ToString()] = info;
            }

            Json["count"] = ViewStopLine.NoIntrudeCarSigns.Count.ToString();

            PathInfo.WriteNewFile(PathInfo.Root.Screen.Event.StopLine.NoIntrudeCarPictureInfoJson(Name), Json.ToString());
        }

        public void LoadStopSignPictures()
        {
            string FolderPath = PathInfo.Root.Screen.Event.StopLine.StopSignPictureFolder(Name);
            JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.StopLine.StopSignPictureInfoJson(Name)));

            int count = int.Parse(Json["count"].ToString());
            string[] files = Directory.GetFiles(FolderPath);

            for (int i = 0; i < count; i++)
            {
                string filepath = files.FirstOrDefault(x => x.Contains($@"{FolderPath}\{i}."));
                JObject info = Json[i.ToString()] as JObject;

                PCLED.SignInfo signinfo = new PCLED.SignInfo(filepath, info);
                //filecfg.LoadData(filepath, info);
                ViewStopLine.StopSignalSigns.Add(signinfo);
            }
        }

        public void LoadNoIntrudeCarPictures()
        {
            string FolderPath = PathInfo.Root.Screen.Event.StopLine.NoIntrudeCarPictureFolder(Name);
            JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.StopLine.NoIntrudeCarPictureInfoJson(Name)));

            int count = int.Parse(Json["count"].ToString());
            string[] files = Directory.GetFiles(FolderPath);

            for (int i = 0; i < count; i++)
            {
                string filepath = files.FirstOrDefault(x => x.Contains($@"{FolderPath}\{i}."));
                JObject info = Json[i.ToString()] as JObject;

                PCLED.SignInfo signinfo = new PCLED.SignInfo(filepath, info);
                //filecfg.LoadData(filepath, info);
                ViewStopLine.NoIntrudeCarSigns.Add(signinfo);
            }
        }

        public void ClearStopSignalPictures()
        {
            ViewStopLine.StopSignalSigns = new ConcurrentList<PCLED.SignInfo>();
            string StopSignalPictureFolder = PathInfo.Root.Screen.Event.StopLine.StopSignPictureFolder(Name);
            Directory.Delete(StopSignalPictureFolder, true);
            PathInfo.ConfirmAndCreateFolder(StopSignalPictureFolder);
        }

        public void ClearNoIntrudeCarPictures()
        {
            ViewStopLine.NoIntrudeCarSigns = new ConcurrentList<PCLED.SignInfo>();
            string NoIntrudeCarPictureFolder = PathInfo.Root.Screen.Event.StopLine.NoIntrudeCarPictureFolder(Name);
            Directory.Delete(NoIntrudeCarPictureFolder, true);
            PathInfo.ConfirmAndCreateFolder(NoIntrudeCarPictureFolder);
        }

        #endregion

        #region [ DetectMotorBike AfterPicture]

        public void SaveAfterSignPictures()
        {
            string FolderPath = PathInfo.Root.Screen.Event.DetectMotorBike.AfterSignPictureFolder(Name);
            JObject Json = new JObject();

            for (int i = 0; i < ViewDetectMotorBike.AfterSigns.Count; i++)
            {
                //string FilePath = $@"{FolderPath}\{i}.{ViewStopLine.StopSignFiles[i].FileTail}";
                //JObject info = ViewStopLine.StopSignFiles[i].SaveData(FilePath);
                JObject info = ViewDetectMotorBike.AfterSigns[i].SerializeJson();
                Json[i.ToString()] = info;
            }

            Json["count"] = ViewDetectMotorBike.AfterSigns.Count.ToString();

            PathInfo.WriteNewFile(PathInfo.Root.Screen.Event.DetectMotorBike.AfterSignPictureInfoJson(Name), Json.ToString());
        }

        public void LoadAfterSignPictures()
        {
            string FolderPath = PathInfo.Root.Screen.Event.DetectMotorBike.AfterSignPictureFolder(Name);
            JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.AfterSignPictureInfoJson(Name)));

            int count = int.Parse(Json["count"].ToString());
            string[] files = Directory.GetFiles(FolderPath);

            for (int i = 0; i < count; i++)
            {
                string filepath = files.FirstOrDefault(x => x.Contains($@"{FolderPath}\{i}."));
                JObject info = Json[i.ToString()] as JObject;

                PCLED.SignInfo signinfo = new PCLED.SignInfo(filepath, info);
                //filecfg.LoadData(filepath, info);
                ViewDetectMotorBike.AfterSigns.Add(signinfo);
            }
        }

        public void ClearAfterPictures()
        {
            ViewDetectMotorBike.AfterSigns = new ConcurrentList<PCLED.SignInfo>();
            string AfterPictureFolder = PathInfo.Root.Screen.Event.DetectMotorBike.AfterSignPictureFolder(Name);
            Directory.Delete(AfterPictureFolder, true);
            PathInfo.ConfirmAndCreateFolder(AfterPictureFolder);
        }

        #endregion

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

        public void ClearEvent()
        {
            ViewStopLine.IsStopSign = false;
            ViewStopLine.Signs.Clear();
            ViewStopLine.StopRotation();

            ViewDFS.Signs.Clear();

            ViewIlligalParking.Signs.Clear();

            ViewDetectJayWalk.Signs.Clear();

            ViewDetectCar.Signs.Clear();

            ViewDetectPerson.Signs.Clear();

            ViewDetectBicycle.Signs.Clear();

            ViewDetectMotorBike.Signs.Clear();

            ViewDeveloperTest.Signs.Clear();

            ViewBasicPicture.RestartRotation(0);
        }

        #region [ ZIndex ]

        DispatcherTimer TimerZIndexSetting = new DispatcherTimer();

        void InitTimerZIndexSetting()
        {
            TimerZIndexSetting.Interval = TimeSpan.FromSeconds(1);
            TimerZIndexSetting.Tick += TimerZIndexSetting_Tick;
            TimerZIndexSetting.Start();
        }

        private void TimerZIndexSetting_Tick(object sender, EventArgs e)
        {
            TimerZIndexSetting.Stop();

            if (IsNotCorrectZIndex())
            {
                ObservableCollection<BaseViewConfig> NewCollect = new ObservableCollection<BaseViewConfig>();

                for (int i = 0; i < Viewers.Count; i++)
                {
                    if (i == 0)
                        NewCollect.Add(Viewers[i]);
                    else
                    {
                        int searchindex = i - 1;
                        BaseViewConfig searchview = Viewers.FirstOrDefault(x => x.ZIndex == searchindex);
                        NewCollect.Add(searchview);
                    }
                }

                Viewers = NewCollect;
            }

            TimerZIndexSetting.Start();
        }

        bool IsNotCorrectZIndex()
        {
            bool Result = false;

            for (int i = 0; i < Viewers.Count; i++)
            {
                // 기본 문구
                if (i == 0)
                    continue;

                if ((i - 1) != Viewers[i].ZIndex)
                {
                    Result = true;
                    break;
                }
            }

            return Result;
        }

        #endregion

        #endregion

        void Init()
        {
            Screen = new ScreenFrame(this);

            InitBrightness();
            InitBasicPicture();
            InitEventPicture();


            StartCheckEventData();

            InitMonitorRefreshTimer();
            
        }
        
        void Deinit()
        {
            IsActivate = false;

            StopCheckEventData();

            StopDeleteResult();
        }

        public void Log(string msg)
        {
            string LogStr = $"\n< Screen Log >\nScreen Name : {Name}\n< Message >\n{msg}";
            LogFile.WriteLog(LogStr);
        }

        public ScreenInfo()
        {
            InitTimerZIndexSetting();
        }

        public ScreenInfo(string name, ScreenRectangle screenrect)
        {
            Name = name;
            ScreenRect = screenrect;

            Init();
            RestartDeleteResult();

            InitTimerZIndexSetting();
        }

    }

    public class ScreenRectangle
    {

        #region [ Prop ]

        public int SetMonitorIndex = 0;
        public int MonitorIndex = 0;
        public Rectangle MonitorRect = new Rectangle();
        public Rectangle ScreenRect = new Rectangle();

        #endregion

        public ScreenRectangle(int monitorindex, int x, int y, int width, int height)
        {
            SetMonitor(monitorindex);
            SetScreen(x, y, width, height);
        }        

        void SetMonitor(int monitorindex)
        {
            SetMonitorIndex = monitorindex;
            int Mcount = IctSkCommon.Display.Screen.Count();

            if ((Mcount - 1) >= monitorindex)
            {
                MonitorIndex = monitorindex;
                MonitorRect = IctSkCommon.Display.Screen.Size(monitorindex);
                
            }
            else
            {
                MonitorIndex = Mcount - 1;
                MonitorRect = IctSkCommon.Display.Screen.Size(Mcount - 1);
            }

            
        }

        public void RefreshMonitor(ScreenInfo screen)
        {
            SetMonitor(SetMonitorIndex);
            screen.RefreshScreenRect();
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
                    if (Enum.GetName(typeof(VideoSpeedRatio), vs).Contains(string.Format("{0:D3}", (int)(speed * 100))))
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

        

        public class StopLineView : BaseViewConfig
        {
            #region [ Prop ]

            public double ViewHoldingTimeSec = 3;
            public double SignalDataCheckTimeSec = 180;

            public bool IsActivateStopSignPicture = false;
            public bool IsActivateNoIntrudeCarPicture = false;

            [JsonIgnore]
            public ConcurrentList<PCLED.SignInfo> StopSignalSigns = new ConcurrentList<PCLED.SignInfo>();

            [JsonIgnore]
            public ConcurrentList<PCLED.SignInfo> NoIntrudeCarSigns = new ConcurrentList<PCLED.SignInfo>();

            //public EventScreen EScreen = new EventScreen();

            bool IsRunStopSign = false;

            int _TempIdx = 0;
            public int TempIdx
            {
                get { return _TempIdx++; }
            }

            bool _IsStopSign = false;
            public bool IsStopSign
            {
                get { return _IsStopSign; }
                set { _IsStopSign = value; OnPropertyChanged("IsStopSign"); }
            }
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
                        Screen.ViewStopLine.Signs.Clear();
                        Screen.ViewStopLine.StopRotation();
                        Screen.ViewBasicPicture.RestartRotation(0);
                        IsStopSign = false;
                        ClearTemp();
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

            void ClearTemp()
            {
                try
                {
                    _TempIdx = 0;
                    string ResultFolder = $@"{PathInfo.Root.Screen.Event.StopLine.ResultFolder(Screen.Name)}";
                    DirectoryInfo di = new DirectoryInfo(ResultFolder);

                    foreach (FileInfo fi in di.GetFiles())
                    {
                        if (fi.FullName.Contains("LastTemp_"))
                        {
                            fi.Delete();
                        }
                    }
                }
                catch(Exception ex)
                {
                    Screen.Log($"ClearTemp (Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    return;
                }
            }

            public void DoStopSign()
            {
                ClearTemp();
                Signs.Clear();
                IsRunStopSign = true;

                if (StopSignalSigns.Count == 0)
                    return;

                StopRotation();
                

                for (int i = 0; i < StopSignalSigns.Count; i++)
                {
                    Signs.Add(StopSignalSigns[i]);
                }

                RestartRotation(0);

            }

            public void DoNoIntrudeCar()
            {
                if (!IsActivateStopSignPicture)
                {
                    ClearTemp();
                    Signs.Clear();
                    IsRunStopSign = true;

                    if (NoIntrudeCarSigns.Count == 0)
                        return;

                    StopRotation();


                    for (int i = 0; i < NoIntrudeCarSigns.Count; i++)
                    {
                        Signs.Add(NoIntrudeCarSigns[i]);
                    }

                    RestartRotation(0);
                }
                else
                {
                    if (NoIntrudeCarSigns.Count == 0)
                        return;

                    for (int i = 0; i < NoIntrudeCarSigns.Count; i++)
                    {
                        Signs.Add(NoIntrudeCarSigns[i]);
                    }
                }


            }

            public void AddEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;

                if (!IsStopSign)
                    return;

                bool RestartRotationFlag = false;
                if (IsRunStopSign)
                {
                    //StopRotation();
                    //Signs.Clear();
                    RestartRotationFlag = true;
                }
                else if ((!IsRunStopSign) &&
                    (Signs.Count == 0)) 
                {
                    RestartRotationFlag = true;
                }


                ConcurrentList<PCLED.SignInfo> SignsTemp = new ConcurrentList<PCLED.SignInfo>();
                foreach (Data.RequestInfo.Road RoadInfo in ReqData.Request.Roads)
                {

                    //string filepath = $@"{PathInfo.Root.Screen.Event.StopLine.ResultFolder(Screen.Name)}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.png";

                    //byte[] filedata = MakeEventImage(RoadInfo,
                    //        File.ReadAllBytes(PathInfo.Root.Screen.Event.StopLine.EventScreenBackgroundImage(Screen.Name)),
                    //        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenEventAreaJson(Screen.Name))));

                    //File.WriteAllBytes(filepath, filedata);

                    string LastTempPath = $@"{PathInfo.Root.Screen.Event.StopLine.ResultFolder(Screen.Name)}\LastTemp_{TempIdx}.png";

                    DateTime Now = DateTime.Now;
                    string SaveFolder = $@"{PathInfo.Root.Screen.Event.StopLine.ResultFolder(Screen.Name)}\{Now.ToString("yyyy-MM-dd")}";
                    string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                    PathInfo.ConfirmAndCreateFolder(SaveFolder);


                    byte[] filedata = MakeEventImage(RoadInfo,
                            File.ReadAllBytes(PathInfo.Root.Screen.Event.StopLine.EventScreenBackgroundImage(Screen.Name)),
                            JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.StopLine.EventScreenEventAreaJson(Screen.Name))));


                    File.WriteAllBytes(LastTempPath, filedata);


                    // 암호화 데이터 저장
                    string Base64Str = Convert.ToBase64String(filedata);
                    //AESEncrypt aes = new AESEncrypt();
                    //string AESEnc = aes.Enc(Base64Str); // 현장 전광판 PC 에서는 암호화 시 5초 소요
                    File.WriteAllText(SaveFilePath, Base64Str);

                    //DB 업로드 부분
                    if (GlobalVariable.Instance().UseUploadDBStatus)
                    {
                        foreach (UploadStatusInfo uinfo in GlobalVariable.Instance().UploadStatusInfos)
                        {
                            Task.Run(() => uinfo.UpdateLEDEvent(Base64Str));
                        }
                    }
                    

                    PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                    eventsign.UseOnce = false;
                    eventsign.ViewHoldingTimeSec = ViewHoldingTimeSec;

                    
                    SignsTemp.Add(eventsign);

                    
                }

                if (RestartRotationFlag)
                {
                    Signs.Clear();

                    for (int i = 0; i < SignsTemp.Count; i++)
                    {
                        Signs.Add(SignsTemp[i]);
                    }
                    RestartRotation();
                    IsRunStopSign = false;
                }
                else
                {
                    for (int i = 0; i < SignsTemp.Count; i++)
                    {
                        Signs.Add(SignsTemp[i]);
                    }
                }
            }

            public void ModEventScreen(JObject JReq)
            {
                JObject AllJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignAllJson] as JObject;
                JObject EventJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignEventJson] as JObject;
                byte[] BackgroundImage = Convert.FromBase64String(JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignBackgroundImageBase64].ToString());

                string AllJsonPath = PathInfo.Root.Screen.Event.StopLine.EventScreenAllJson(Screen.Name);
                string EventJsonPath = PathInfo.Root.Screen.Event.StopLine.EventScreenEventAreaJson(Screen.Name);
                string BackgroundImagePath = PathInfo.Root.Screen.Event.StopLine.EventScreenBackgroundImage(Screen.Name);

                File.WriteAllText(AllJsonPath, AllJson.ToString());
                File.WriteAllText(EventJsonPath, EventJson.ToString());
                File.WriteAllBytes(BackgroundImagePath, BackgroundImage);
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

            public DateTime LastNonRadarEventTime = DateTime.Now;
            public EventInfo.Data.RequestInfo.Road LastRoadData = null;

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

                //StopRotation();

                bool RestartRotationFlag = false;

                DateTime Now_L = DateTime.Now;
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

                    //string filepath = $@"{PathInfo.Root.Screen.Event.DFS.ResultFolder(Screen.Name)}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.png";

                    byte[] filedata = null;

                    Data.RequestInfo.Road RoadInfoTemp = new Data.RequestInfo.Road();

                    if ((RoadInfo.CarText == null) &&
                        (RoadInfo.Image_Base64 == null))
                    {
                        if (LastRoadData == null)
                            continue;

                        if (DateTime.Compare(DateTime.Now, LastNonRadarEventTime.Add(TimeSpan.FromSeconds(RadarWaitTimeSec))) > 0)
                            continue;

                        RoadInfoTemp.CarSpeed = RoadInfo.CarSpeed;
                        RoadInfoTemp.CarText = LastRoadData.CarText;
                        RoadInfoTemp.Image_Base64 = LastRoadData.Image_Base64;
                    }
                    else
                    {
                        RoadInfoTemp = RoadInfo;
                        LastNonRadarEventTime = DateTime.Now;
                    }

                    if (IsWarningSpeed)
                        filedata = MakeEventImage(RoadInfoTemp,
                            File.ReadAllBytes(PathInfo.Root.Screen.Event.DFS.EventWarningScreenBackgroundImage(Screen.Name)),
                            JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DFS.EventWarningScreenEventAreaJson(Screen.Name))));
                    else
                        filedata = MakeEventImage(RoadInfoTemp,
                             File.ReadAllBytes(PathInfo.Root.Screen.Event.DFS.EventScreenBackgroundImage(Screen.Name)),
                             JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DFS.EventScreenEventAreaJson(Screen.Name))));

                    //File.WriteAllBytes(filepath, filedata);

                    string LastTempPath = $@"{PathInfo.Root.Screen.Event.DFS.ResultFolder(Screen.Name)}\LastTemp.png";

                    DateTime Now = DateTime.Now;
                    Now_L = Now;
                    string SaveFolder = $@"{PathInfo.Root.Screen.Event.DFS.ResultFolder(Screen.Name)}\{Now.ToString("yyyy-MM-dd")}";
                    string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                    PathInfo.ConfirmAndCreateFolder(SaveFolder);

                    File.WriteAllBytes(LastTempPath, filedata);

                    // 암호화 데이터 저장
                    string Base64Str = Convert.ToBase64String(filedata);
                    //AESEncrypt aes = new AESEncrypt();
                    //string AESEnc = aes.Enc(Base64Str); // 표출 지연 5초
                    File.WriteAllText(SaveFilePath, Base64Str);

                    //DB 업로드 부분
                    if (GlobalVariable.Instance().UseUploadDBStatus)
                    {
                        foreach (UploadStatusInfo uinfo in GlobalVariable.Instance().UploadStatusInfos)
                        {
                            Task.Run(() => uinfo.UpdateLEDEvent(Base64Str));
                        }
                    }

                    PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                    eventsign.UseOnce = true;
                    eventsign.ViewHoldingTimeSec = ViewHoldingTimeSec;
                    Signs.Add(eventsign);


                    if ((RoadInfo.CarText != null) &&
                        (RoadInfo.Image_Base64 != null))
                    {
                        LastRoadData = RoadInfo;
                    }

                    RestartRotationFlag = true;


                }

                if (RestartRotationFlag) 
                    RestartRotation(true);

                LogFile.WriteLog($"Screen : {Screen.Name} DFSView  AddEvent  DateTime : {Now_L.ToString("yyyy-MM-dd HH-mm-dd-fff")}");
                LastAddEvent = Now_L;
            }

            public void ModEventScreen(JObject JReq)
            {
                JObject AllJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignAllJson] as JObject;
                JObject EventJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignEventJson] as JObject;
                byte[] BackgroundImage = Convert.FromBase64String(JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignBackgroundImageBase64].ToString());

                string AllJsonPath = PathInfo.Root.Screen.Event.DFS.EventScreenAllJson(Screen.Name);
                string EventJsonPath = PathInfo.Root.Screen.Event.DFS.EventScreenEventAreaJson(Screen.Name);
                string BackgroundImagePath = PathInfo.Root.Screen.Event.DFS.EventScreenBackgroundImage(Screen.Name);

                File.WriteAllText(AllJsonPath, AllJson.ToString());
                File.WriteAllText(EventJsonPath, EventJson.ToString());
                File.WriteAllBytes(BackgroundImagePath, BackgroundImage);
            }

            public void ModWarningEventScreen(JObject JReq)
            {
                JObject AllJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignAllJson] as JObject;
                JObject EventJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignEventJson] as JObject;
                byte[] BackgroundImage = Convert.FromBase64String(JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignBackgroundImageBase64].ToString());

                string AllJsonPath = PathInfo.Root.Screen.Event.DFS.EventWarningScreenAllJson(Screen.Name);
                string EventJsonPath = PathInfo.Root.Screen.Event.DFS.EventWarningScreenEventAreaJson(Screen.Name);
                string BackgroundImagePath = PathInfo.Root.Screen.Event.DFS.EventWarningScreenBackgroundImage(Screen.Name);

                File.WriteAllText(AllJsonPath, AllJson.ToString());
                File.WriteAllText(EventJsonPath, EventJson.ToString());
                File.WriteAllBytes(BackgroundImagePath, BackgroundImage);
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
            public double EventOneParkingView_HoldingTimeMilliSec = 2000;
            public bool IsActivateEventSound = false;
            public string _EventSoundPath = "";
            public string EventSoundPath
            {
                get { return _EventSoundPath; }
                set
                {
                    _EventSoundPath = value;
                    EventSound = new MediaPlayer();
                    EventSound.Open(new Uri(value, UriKind.Relative));
                }
            }

            public MediaPlayer EventSound { get; set; } = new MediaPlayer();

            public bool IsActivateOnlyShowRedSign { get; set; } = false;

            #endregion

            #region [ Func ]

            public void AddEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;

                if (IsActivateOnlyShowRedSign)
                {
                    if (Screen.ViewStopLine.IsStopSign)
                        return;
                }

                string LastTempPath = $@"{PathInfo.Root.Screen.Event.IlligalParking.ResultFolder(Screen.Name)}\LastTemp.png";

                DateTime Now = DateTime.Now;
                string SaveFolder = $@"{PathInfo.Root.Screen.Event.IlligalParking.ResultFolder(Screen.Name)}\{Now.ToString("yyyy-MM-dd")}";
                string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                PathInfo.ConfirmAndCreateFolder(SaveFolder);

                byte[] filedata = null;

                if (ReqData.Request.EC_CarText2 == null)
                {
                    // 일반 주정차
                    filedata = MakeEventImage(ReqData.Request.EC_CarImage_Base64, null, ReqData.Request.EC_CarText, 
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.IlligalParking.EventScreenBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenEventAreaJson(Screen.Name))));
                }
                else
                {
                    // 주차 지도명 까지 표시
                    filedata = MakeEventImage(ReqData.Request.EC_CarImage_Base64, null, ReqData.Request.EC_CarText, ReqData.Request.EC_CarText2, null,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.IlligalParking.EventScreenBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenEventAreaJson(Screen.Name))));
                }

              

                File.WriteAllBytes(LastTempPath, filedata);

                // 암호화 데이터 저장
                string Base64Str = Convert.ToBase64String(filedata);
                //AESEncrypt aes = new AESEncrypt();
                //string AESEnc = aes.Enc(Base64Str); // 표출 지연
                File.WriteAllText(SaveFilePath, Base64Str);

                //DB 업로드 부분
                if (GlobalVariable.Instance().UseUploadDBStatus)
                {
                    foreach (UploadStatusInfo uinfo in GlobalVariable.Instance().UploadStatusInfos)
                    {
                        Task.Run(() => uinfo.UpdateLEDEvent(Base64Str));
                    }
                }

                PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                eventsign.UseOnce = true;
                eventsign.ViewHoldingTimeSec = ViewHoldingTimeSec;
                Signs.Add(eventsign);

                RestartRotation(true);

                if (IsActivateEventSound) 
                    StartEventSound();
            }

            public void AddParkingEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;

                if (IsActivateOnlyShowRedSign)
                {
                    if (Screen.ViewStopLine.IsStopSign)
                        return;
                }

                string LastTempPath = $@"{PathInfo.Root.Screen.Event.IlligalParking.ResultFolder(Screen.Name)}\LastTemp.png";
                string LastBlinkTempPath = $@"{PathInfo.Root.Screen.Event.IlligalParking.ResultFolder(Screen.Name)}\LastBlinkTemp.png";

                DateTime Now = DateTime.Now;
                string SaveFolder = $@"{PathInfo.Root.Screen.Event.IlligalParking.ResultFolder(Screen.Name)}\{Now.ToString("yyyy-MM-dd")}";
                string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                PathInfo.ConfirmAndCreateFolder(SaveFolder);

                byte[] filedata = null;
                byte[] fileblinkdata = null;
                double blinkinterval = 0;

                filedata = MakeEventImage(ReqData.Request.ParkingSpace_Picture1, ReqData.Request.ParkingSpace_RemainingCount1, ReqData.Request.EC_CarText, ReqData.Request.ParkingSpace_Name1, null,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.IlligalParking.EventScreenBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenEventAreaJson(Screen.Name))), true);

                fileblinkdata = MakeEventImage(ReqData.Request.ParkingSpace_Picture2, ReqData.Request.ParkingSpace_RemainingCount2, ReqData.Request.EC_CarText, ReqData.Request.ParkingSpace_Name2, null,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.IlligalParking.EventScreenBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.IlligalParking.EventScreenEventAreaJson(Screen.Name))), true);

                blinkinterval = EventOneParkingView_HoldingTimeMilliSec;


                File.WriteAllBytes(LastTempPath, filedata);
                File.WriteAllBytes(LastBlinkTempPath, fileblinkdata);

                // 암호화 데이터 저장
                string Base64Str = Convert.ToBase64String(filedata);
                //AESEncrypt aes = new AESEncrypt();
                //string AESEnc = aes.Enc(Base64Str); // 표출 지연
                File.WriteAllText(SaveFilePath, Base64Str);

                Signs.Clear();

                PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                eventsign.UseOnce = true;
                eventsign.ViewHoldingTimeSec = ViewHoldingTimeSec;
                eventsign.SignBlinkFile = fileblinkdata == null ? null : new FileInfo(LastBlinkTempPath);
                eventsign.Itype = fileblinkdata == null ? PCLED.ImageType.Stop : PCLED.ImageType.Blink;
                eventsign.BlinkIntervalMilliSec = blinkinterval;
                Signs.Add(eventsign);

                RestartRotation(true);
            }

            public void ModEventScreen(JObject JReq)
            {
                JObject AllJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignAllJson] as JObject;
                JObject EventJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignEventJson] as JObject;
                byte[] BackgroundImage = Convert.FromBase64String(JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignBackgroundImageBase64].ToString());

                string AllJsonPath = PathInfo.Root.Screen.Event.IlligalParking.EventScreenAllJson(Screen.Name);
                string EventJsonPath = PathInfo.Root.Screen.Event.IlligalParking.EventScreenEventAreaJson(Screen.Name);
                string BackgroundImagePath = PathInfo.Root.Screen.Event.IlligalParking.EventScreenBackgroundImage(Screen.Name);

                File.WriteAllText(AllJsonPath, AllJson.ToString());
                File.WriteAllText(EventJsonPath, EventJson.ToString());
                File.WriteAllBytes(BackgroundImagePath, BackgroundImage);
            }

            public void StartEventSound()
            {

                EventSound.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                {
                    EventSound.Position = TimeSpan.FromSeconds(0);
                    EventSound.Play();
                }));
                
            }

            #endregion

            public IlligalParkingView(ScreenInfo screen) : base(screen)
            {
                EventType = Data.RequestInfo.EventCodeType.Illigalparking;
            }
        }

        public class DetectJayWalkView : BaseViewConfig
        {
            #region [ Prop ]

            public double ViewHoldingTimeSec = 7;

            #endregion

            #region [ Func ]

            public void AddEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;

                string LastTempPath = $@"{PathInfo.Root.Screen.Event.DetectJayWalk.ResultFolder(Screen.Name)}\LastTemp.png"; 

                DateTime Now = DateTime.Now;
                string SaveFolder = $@"{PathInfo.Root.Screen.Event.DetectJayWalk.ResultFolder(Screen.Name)}\{Now.ToString("yyyy-MM-dd")}"; 
                string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                PathInfo.ConfirmAndCreateFolder(SaveFolder);

                byte[] filedata = MakeEventImage(ReqData.Request.EC_CarImage_Base64, null, ReqData.Request.EC_CarText,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenBackgroundImage(Screen.Name)), 
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenEventAreaJson(Screen.Name)))); 

                File.WriteAllBytes(LastTempPath, filedata);

                // 암호화 데이터 저장 (Base64)
                string Base64Str = Convert.ToBase64String(filedata);
                File.WriteAllText(SaveFilePath, Base64Str);

                //DB 업로드 부분
                if (GlobalVariable.Instance().UseUploadDBStatus)
                {
                    foreach (UploadStatusInfo uinfo in GlobalVariable.Instance().UploadStatusInfos)
                    {
                        Task.Run(() => uinfo.UpdateLEDEvent(Base64Str));
                    }
                }

                PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                eventsign.UseOnce = true;
                eventsign.ViewHoldingTimeSec = ViewHoldingTimeSec;
                Signs.Add(eventsign);

                RestartRotation(true);
            }

            public void AddOptionEvent(EventInfo.Data ReqData)
            {
                DetectJayWalkView view = (DetectJayWalkView)OptionViewers.FirstOrDefault((e) => e.OptionIndex.ToString() == ReqData.Request.Option);
                if (view == null)
                    return;

                int index = view.OptionIndex;

                if (!view.IsActivate)
                    return;

                string LastTempPath = $@"{PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenResultFolder(Screen.Name, index)}\LastTemp.png";

                DateTime Now = DateTime.Now;
                string SaveFolder = $@"{PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenResultFolder(Screen.Name, index)}\{Now.ToString("yyyy-MM-dd")}";
                string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                PathInfo.ConfirmAndCreateFolder(SaveFolder);

                byte[] filedata = MakeEventImage(ReqData.Request.EC_CarImage_Base64, null, ReqData.Request.EC_CarText,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenBackgroundImage(Screen.Name, index)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenEventAreaJson(Screen.Name, index))));

                File.WriteAllBytes(LastTempPath, filedata);

                // 암호화 데이터 저장 (Base64)
                string Base64Str = Convert.ToBase64String(filedata);
                File.WriteAllText(SaveFilePath, Base64Str);

                //DB 업로드 부분
                if (GlobalVariable.Instance().UseUploadDBStatus)
                {
                    foreach (UploadStatusInfo uinfo in GlobalVariable.Instance().UploadStatusInfos)
                    {
                        Task.Run(() => uinfo.UpdateLEDEvent(Base64Str));
                    }
                }

                PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                eventsign.UseOnce = true;
                eventsign.ViewHoldingTimeSec = view.ViewHoldingTimeSec;
                view.Signs.Add(eventsign);

                view.RestartRotation(true);
            }

            public void ModEventScreen(JObject JReq)
            {
                JObject AllJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignAllJson] as JObject;
                JObject EventJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignEventJson] as JObject;
                byte[] BackgroundImage = Convert.FromBase64String(JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignBackgroundImageBase64].ToString());

                string AllJsonPath = PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenAllJson(Screen.Name); 
                string EventJsonPath = PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenEventAreaJson(Screen.Name); 
                string BackgroundImagePath = PathInfo.Root.Screen.Event.DetectJayWalk.EventScreenBackgroundImage(Screen.Name); 

                File.WriteAllText(AllJsonPath, AllJson.ToString());
                File.WriteAllText(EventJsonPath, EventJson.ToString());
                File.WriteAllBytes(BackgroundImagePath, BackgroundImage);
            }

            #endregion

            public DetectJayWalkView(ScreenInfo screen) : base(screen)
            {
                EventType = Data.RequestInfo.EventCodeType.DetectJayWalk;
            }
        }

        public class DetectCarView : BaseViewConfig
        {
            #region [ Prop ]

            public double ViewHoldingTimeSec = 7;

            #endregion

            #region [ Func ]

            public void AddEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;

                string LastTempPath = $@"{PathInfo.Root.Screen.Event.DetectCar.ResultFolder(Screen.Name)}\LastTemp.png";

                DateTime Now = DateTime.Now;
                string SaveFolder = $@"{PathInfo.Root.Screen.Event.DetectCar.ResultFolder(Screen.Name)}\{Now.ToString("yyyy-MM-dd")}";
                string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                PathInfo.ConfirmAndCreateFolder(SaveFolder);

                byte[] filedata = MakeEventImage(ReqData.Request.EC_CarImage_Base64, null, ReqData.Request.EC_CarText,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectCar.EventScreenBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectCar.EventScreenEventAreaJson(Screen.Name))));

                File.WriteAllBytes(LastTempPath, filedata);

                // 암호화 데이터 저장 (Base64)
                string Base64Str = Convert.ToBase64String(filedata);
                File.WriteAllText(SaveFilePath, Base64Str);

                //DB 업로드 부분
                if (GlobalVariable.Instance().UseUploadDBStatus)
                {
                    foreach (UploadStatusInfo uinfo in GlobalVariable.Instance().UploadStatusInfos)
                    {
                        Task.Run(() => uinfo.UpdateLEDEvent(Base64Str));
                    }
                }

                PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                eventsign.UseOnce = true;
                eventsign.ViewHoldingTimeSec = ViewHoldingTimeSec;
                Signs.Add(eventsign);

                RestartRotation(true);
            }

            public void AddOptionEvent(EventInfo.Data ReqData)
            {
                DetectCarView view = (DetectCarView)OptionViewers.FirstOrDefault((e) => e.OptionIndex.ToString() == ReqData.Request.Option);
                if (view == null)
                    return;

                int index = view.OptionIndex;

                if (!view.IsActivate)
                    return;

                string LastTempPath = $@"{PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenResultFolder(Screen.Name, index)}\LastTemp.png";

                DateTime Now = DateTime.Now;
                string SaveFolder = $@"{PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenResultFolder(Screen.Name, index)}\{Now.ToString("yyyy-MM-dd")}";
                string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                PathInfo.ConfirmAndCreateFolder(SaveFolder);

                byte[] filedata = MakeEventImage(ReqData.Request.EC_CarImage_Base64, null, ReqData.Request.EC_CarText,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenBackgroundImage(Screen.Name, index)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenEventAreaJson(Screen.Name, index))));

                File.WriteAllBytes(LastTempPath, filedata);

                // 암호화 데이터 저장 (Base64)
                string Base64Str = Convert.ToBase64String(filedata);
                File.WriteAllText(SaveFilePath, Base64Str);

                //DB 업로드 부분
                if (GlobalVariable.Instance().UseUploadDBStatus)
                {
                    foreach (UploadStatusInfo uinfo in GlobalVariable.Instance().UploadStatusInfos)
                    {
                        Task.Run(() => uinfo.UpdateLEDEvent(Base64Str));
                    }
                }

                PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                eventsign.UseOnce = true;
                eventsign.ViewHoldingTimeSec = view.ViewHoldingTimeSec;
                view.Signs.Add(eventsign);

                view.RestartRotation(true);

               
            }

            public void ModEventScreen(JObject JReq)
            {
                JObject AllJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignAllJson] as JObject;
                JObject EventJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignEventJson] as JObject;
                byte[] BackgroundImage = Convert.FromBase64String(JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignBackgroundImageBase64].ToString());

                string AllJsonPath = PathInfo.Root.Screen.Event.DetectCar.EventScreenAllJson(Screen.Name);
                string EventJsonPath = PathInfo.Root.Screen.Event.DetectCar.EventScreenEventAreaJson(Screen.Name);
                string BackgroundImagePath = PathInfo.Root.Screen.Event.DetectCar.EventScreenBackgroundImage(Screen.Name);

                File.WriteAllText(AllJsonPath, AllJson.ToString());
                File.WriteAllText(EventJsonPath, EventJson.ToString());
                File.WriteAllBytes(BackgroundImagePath, BackgroundImage);
            }

            #endregion

            public DetectCarView(ScreenInfo screen) : base(screen)
            {
                EventType = Data.RequestInfo.EventCodeType.DetectCar;
            }
        }

        public class DetectPersonView : BaseViewConfig
        {
            #region [ Prop ]

            public double ViewHoldingTimeSec = 7;

            #region [ Blink ]

            public bool IsScreenBlink = false;
            public double ScreenBlinkIntervalMilliSec = 500;

            #endregion

            #endregion

            #region [ Func ]

            public void AddEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;

                string LastTempPath = $@"{PathInfo.Root.Screen.Event.DetectPerson.ResultFolder(Screen.Name)}\LastTemp.png";
                string LastBlinkTempPath = $@"{PathInfo.Root.Screen.Event.DetectPerson.ResultFolder(Screen.Name)}\LastBlinkTemp.png";

                DateTime Now = DateTime.Now;
                string SaveFolder = $@"{PathInfo.Root.Screen.Event.DetectPerson.ResultFolder(Screen.Name)}\{Now.ToString("yyyy-MM-dd")}";
                string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                PathInfo.ConfirmAndCreateFolder(SaveFolder);

                byte[] filedata = MakeEventImage(ReqData.Request.EC_CarImage_Base64, null, ReqData.Request.EC_CarText,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenEventAreaJson(Screen.Name))));
                byte[] fileblinkdata = null;
                double blinkinterval = 0;

                if (IsScreenBlink)
                {
                    fileblinkdata = MakeEventImage(ReqData.Request.EC_CarImage_Base64, null, ReqData.Request.EC_CarText,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectPerson.EventScreenBlinkEventAreaJson(Screen.Name))));
                    blinkinterval = ScreenBlinkIntervalMilliSec;
                }

                File.WriteAllBytes(LastTempPath, filedata);

                if (fileblinkdata != null)
                {
                    File.WriteAllBytes(LastBlinkTempPath, fileblinkdata);
                }

                // 암호화 데이터 저장 (Base64)
                string Base64Str = Convert.ToBase64String(filedata);
                File.WriteAllText(SaveFilePath, Base64Str);

                //DB 업로드 부분
                if (GlobalVariable.Instance().UseUploadDBStatus)
                {
                    foreach (UploadStatusInfo uinfo in GlobalVariable.Instance().UploadStatusInfos)
                    {
                        Task.Run(() => uinfo.UpdateLEDEvent(Base64Str));
                    }
                }

                Signs.Clear();

                //PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                //eventsign.UseOnce = true;
                //eventsign.ViewHoldingTimeSec = ViewHoldingTimeSec;
                //Signs.Add(eventsign);

                PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                eventsign.UseOnce = true;
                eventsign.ViewHoldingTimeSec = ViewHoldingTimeSec;
                eventsign.SignBlinkFile = fileblinkdata == null ? null : new FileInfo(LastBlinkTempPath);
                eventsign.Itype = fileblinkdata == null ? PCLED.ImageType.Stop : PCLED.ImageType.Blink;
                eventsign.BlinkIntervalMilliSec = blinkinterval;
                Signs.Add(eventsign);

                RestartRotation(true);
            }

            public void AddOptionEvent(EventInfo.Data ReqData)
            {
                DetectPersonView view = (DetectPersonView)OptionViewers.FirstOrDefault((e) => e.OptionIndex.ToString() == ReqData.Request.Option);
                if (view == null)
                    return;

                int index = view.OptionIndex;

                if (!view.IsActivate)
                    return;

                string LastTempPath = $@"{PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenResultFolder(Screen.Name, index)}\LastTemp.png";

                DateTime Now = DateTime.Now;
                string SaveFolder = $@"{PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenResultFolder(Screen.Name, index)}\{Now.ToString("yyyy-MM-dd")}";
                string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                PathInfo.ConfirmAndCreateFolder(SaveFolder);

                byte[] filedata = MakeEventImage(ReqData.Request.EC_CarImage_Base64, null, ReqData.Request.EC_CarText,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenBackgroundImage(Screen.Name, index)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenEventAreaJson(Screen.Name, index))));

                File.WriteAllBytes(LastTempPath, filedata);

                // 암호화 데이터 저장 (Base64)
                string Base64Str = Convert.ToBase64String(filedata);
                File.WriteAllText(SaveFilePath, Base64Str);

                //DB 업로드 부분
                if (GlobalVariable.Instance().UseUploadDBStatus)
                {
                    foreach (UploadStatusInfo uinfo in GlobalVariable.Instance().UploadStatusInfos)
                    {
                        Task.Run(() => uinfo.UpdateLEDEvent(Base64Str));
                    }
                }

                PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                eventsign.UseOnce = true;
                eventsign.ViewHoldingTimeSec = view.ViewHoldingTimeSec;
                view.Signs.Add(eventsign);

                view.RestartRotation(true);

                LogFile.WriteLog($"Screen : {Screen.Name} DetectPersonView  AddOptionEvent Index : {index}, DateTime : {Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}");
                LastAddEvent = Now;
            }

            public void ModEventScreen(JObject JReq)
            {
                JObject AllJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignAllJson] as JObject;
                JObject EventJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignEventJson] as JObject;
                byte[] BackgroundImage = Convert.FromBase64String(JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignBackgroundImageBase64].ToString());

                string AllJsonPath = PathInfo.Root.Screen.Event.DetectPerson.EventScreenAllJson(Screen.Name);
                string EventJsonPath = PathInfo.Root.Screen.Event.DetectPerson.EventScreenEventAreaJson(Screen.Name);
                string BackgroundImagePath = PathInfo.Root.Screen.Event.DetectPerson.EventScreenBackgroundImage(Screen.Name);

                File.WriteAllText(AllJsonPath, AllJson.ToString());
                File.WriteAllText(EventJsonPath, EventJson.ToString());
                File.WriteAllBytes(BackgroundImagePath, BackgroundImage);
            }

            #endregion

            public DetectPersonView(ScreenInfo screen) : base(screen)
            {
                EventType = Data.RequestInfo.EventCodeType.DetectPerson;
            }
        }

        public class DetectBicycleView : BaseViewConfig
        {
            #region [ Prop ]

            public double ViewHoldingTimeSec = 7;

            #endregion

            #region [ Func ]

            public void AddEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;

                string LastTempPath = $@"{PathInfo.Root.Screen.Event.DetectBicycle.ResultFolder(Screen.Name)}\LastTemp.png";

                DateTime Now = DateTime.Now;
                string SaveFolder = $@"{PathInfo.Root.Screen.Event.DetectBicycle.ResultFolder(Screen.Name)}\{Now.ToString("yyyy-MM-dd")}";
                string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                PathInfo.ConfirmAndCreateFolder(SaveFolder);

                byte[] filedata = MakeEventImage(ReqData.Request.EC_Image_Base64, null, ReqData.Request.EC_CarText,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectBicycle.EventScreenEventAreaJson(Screen.Name))));

                File.WriteAllBytes(LastTempPath, filedata);

                // 암호화 데이터 저장 (Base64)
                string Base64Str = Convert.ToBase64String(filedata);
                File.WriteAllText(SaveFilePath, Base64Str);

                //DB 업로드 부분
                if (GlobalVariable.Instance().UseUploadDBStatus)
                {
                    foreach (UploadStatusInfo uinfo in GlobalVariable.Instance().UploadStatusInfos)
                    {
                        Task.Run(() => uinfo.UpdateLEDEvent(Base64Str));
                    }
                }

                PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                eventsign.UseOnce = true;
                eventsign.ViewHoldingTimeSec = ViewHoldingTimeSec;
                Signs.Add(eventsign);

                RestartRotation(true);
            }

            public void ModEventScreen(JObject JReq)
            {
                JObject AllJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignAllJson] as JObject;
                JObject EventJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignEventJson] as JObject;
                byte[] BackgroundImage = Convert.FromBase64String(JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignBackgroundImageBase64].ToString());

                string AllJsonPath = PathInfo.Root.Screen.Event.DetectBicycle.EventScreenAllJson(Screen.Name);
                string EventJsonPath = PathInfo.Root.Screen.Event.DetectBicycle.EventScreenEventAreaJson(Screen.Name);
                string BackgroundImagePath = PathInfo.Root.Screen.Event.DetectBicycle.EventScreenBackgroundImage(Screen.Name);

                File.WriteAllText(AllJsonPath, AllJson.ToString());
                File.WriteAllText(EventJsonPath, EventJson.ToString());
                File.WriteAllBytes(BackgroundImagePath, BackgroundImage);
            }

            #endregion

            public DetectBicycleView(ScreenInfo screen) : base(screen)
            {
                EventType = Data.RequestInfo.EventCodeType.DetectBicycle;
            }
        }

        public class DetectMotorBikeView : BaseViewConfig
        {
            #region [ Prop ]

            public double ViewHoldingTimeSec = 7;

            #region [ Blink ]

            public bool IsScreenBlink = false;
            public double ScreenBlinkIntervalMilliSec = 500;

            public bool IsDoubleScreenBlink = false;
            public double DoubleScreenBlinkIntervalMilliSec = 500;

            #endregion

            #region [ DoubleInfoMode ]

            /// <summary>
            /// 2대 지나갈 경우 다른 형태 표출
            /// </summary>
            public bool IsDoubleInfoMode = false;

            private string Prev_CarText { get; set; }
            private string Prev_CatSpeed { get; set; }
            private DateTime LastEventDT { get; set; } = DateTime.Now;

            #endregion

            public bool IsActivateAfterSignPicture = false;

            [JsonIgnore]
            public ConcurrentList<PCLED.SignInfo> AfterSigns = new ConcurrentList<PCLED.SignInfo>();

            #endregion

            #region [ Func ]

            public void AddEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;

                DateTime Now = DateTime.Now;

                if ((GlobalVariable.GetCarTextString(Prev_CarText) ==
                    GlobalVariable.GetCarTextString(ReqData.Request.EC_CarText)) &&
                    (DateTime.Compare(LastEventDT.AddSeconds(ViewHoldingTimeSec), Now) >= 0))
                    return;

                string LastTempPath = $@"{PathInfo.Root.Screen.Event.DetectMotorBike.ResultFolder(Screen.Name)}\LastTemp.png";
                string LastBlinkTempPath = $@"{PathInfo.Root.Screen.Event.DetectMotorBike.ResultFolder(Screen.Name)}\LastBlinkTemp.png";


                string SaveFolder = $@"{PathInfo.Root.Screen.Event.DetectMotorBike.ResultFolder(Screen.Name)}\{Now.ToString("yyyy-MM-dd")}";
                string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";                

                PathInfo.ConfirmAndCreateFolder(SaveFolder);

                byte[] filedata = null;
                byte[] fileblinkdata = null;
                double blinkinterval = 0;

                if (IsDoubleInfoMode)
                {
                    // 표출 시간 안에 1대 더 지나갈 경우
                    if ((DateTime.Compare(LastEventDT.AddSeconds(ViewHoldingTimeSec), Now) >= 0) &&
                        (Prev_CarText != null)) 
                    {
                        filedata = MakeEventImage(ReqData.Request.EC_Image_Base64, Prev_CatSpeed, ReqData.Request.EC_CarSpeed, Prev_CarText, ReqData.Request.EC_CarText, null,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenEventAreaJson(Screen.Name))));


                        if (IsDoubleScreenBlink)
                        {
                            fileblinkdata = MakeEventImage(ReqData.Request.EC_Image_Base64, Prev_CatSpeed, ReqData.Request.EC_CarSpeed, Prev_CarText, ReqData.Request.EC_CarText, null,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventDoubleInfoScreenBlinkEventAreaJson(Screen.Name))));
                            blinkinterval = DoubleScreenBlinkIntervalMilliSec;
                        }
                        
                    }
                    // 1대가 지나갈 경우
                    else
                    {
                        filedata = MakeEventImage(ReqData.Request.EC_Image_Base64, ReqData.Request.EC_CarSpeed, ReqData.Request.EC_CarText, ReqData.Request.EC_CarDecibel,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenEventAreaJson(Screen.Name))));

                        if (IsScreenBlink)
                        {
                            fileblinkdata = MakeEventImage(ReqData.Request.EC_Image_Base64, ReqData.Request.EC_CarSpeed, ReqData.Request.EC_CarText, ReqData.Request.EC_CarDecibel,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkEventAreaJson(Screen.Name))));
                            blinkinterval = ScreenBlinkIntervalMilliSec;
                        }

                            
                    }

                    LastEventDT = Now;
                    Prev_CarText = ReqData.Request.EC_CarText;
                    Prev_CatSpeed = ReqData.Request.EC_CarSpeed;
                }
                else
                {
                    filedata = MakeEventImage(ReqData.Request.EC_Image_Base64, ReqData.Request.EC_CarSpeed, ReqData.Request.EC_CarText, ReqData.Request.EC_CarDecibel,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenEventAreaJson(Screen.Name))));

                    if (IsScreenBlink)
                    {
                        fileblinkdata = MakeEventImage(ReqData.Request.EC_Image_Base64, ReqData.Request.EC_CarSpeed, ReqData.Request.EC_CarText, ReqData.Request.EC_CarDecibel,
                        File.ReadAllBytes(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkBackgroundImage(Screen.Name)),
                        JObject.Parse(File.ReadAllText(PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBlinkEventAreaJson(Screen.Name))));
                        blinkinterval = ScreenBlinkIntervalMilliSec;
                    }
                    
                }

                File.WriteAllBytes(LastTempPath, filedata);

                if (fileblinkdata != null)
                {
                    File.WriteAllBytes(LastBlinkTempPath, fileblinkdata);
                }

                // 암호화 데이터 저장 (Base64)
                string Base64Str = Convert.ToBase64String(filedata);
                File.WriteAllText(SaveFilePath, Base64Str);

                //DB 업로드 부분
                if (GlobalVariable.Instance().UseUploadDBStatus)
                {
                    foreach (UploadStatusInfo uinfo in GlobalVariable.Instance().UploadStatusInfos)
                    {
                        Task.Run(() => uinfo.UpdateLEDEvent(Base64Str));
                    }
                }

                Signs.Clear();

                PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                eventsign.UseOnce = true;
                eventsign.ViewHoldingTimeSec = ViewHoldingTimeSec;
                eventsign.SignBlinkFile = fileblinkdata == null ? null : new FileInfo(LastBlinkTempPath);
                eventsign.Itype = fileblinkdata == null ? PCLED.ImageType.Stop : PCLED.ImageType.Blink;
                eventsign.BlinkIntervalMilliSec = blinkinterval;
                Signs.Add(eventsign);

                if (IsActivateAfterSignPicture)
                {
                    for (int i = 0; i < AfterSigns.Count; i++)
                    {
                        PCLED.SignInfo sign = AfterSigns[i];
                        sign.UseOnce = true;
                        Signs.Add(sign);
                    }
                }

                RestartRotation(true);

            }

            public void ModEventScreen(JObject JReq)
            {
                JObject AllJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignAllJson] as JObject;
                JObject EventJson = JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignEventJson] as JObject;
                byte[] BackgroundImage = Convert.FromBase64String(JReq[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventSignBackgroundImageBase64].ToString());

                string AllJsonPath = PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenAllJson(Screen.Name);
                string EventJsonPath = PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenEventAreaJson(Screen.Name);
                string BackgroundImagePath = PathInfo.Root.Screen.Event.DetectMotorBike.EventScreenBackgroundImage(Screen.Name);

                File.WriteAllText(AllJsonPath, AllJson.ToString());
                File.WriteAllText(EventJsonPath, EventJson.ToString());
                File.WriteAllBytes(BackgroundImagePath, BackgroundImage);
            }

            #endregion

            public DetectMotorBikeView(ScreenInfo screen) : base(screen)
            {
                EventType = Data.RequestInfo.EventCodeType.DetectMotorBike;
            }
        }

        public class DeveloperTest : BaseViewConfig
        {
            public void AddEvent(EventInfo.Data ReqData)
            {
                if (!IsActivate)
                    return;

                string LastTempPath = $@"{PathInfo.Root.Screen.Event.DeveloperTest.ResultFolder(Screen.Name)}\LastTemp.png";

                DateTime Now = DateTime.Now;
                string SaveFolder = $@"{PathInfo.Root.Screen.Event.DeveloperTest.ResultFolder(Screen.Name)}\{Now.ToString("yyyy-MM-dd")}";
                string SaveFilePath = $@"{SaveFolder}\{DateTime.Now.ToString("yyyy-MM-dd HH-mm-dd-fff")}.SKDATA";

                PathInfo.ConfirmAndCreateFolder(SaveFolder);

                byte[] filedata = Convert.FromBase64String(ReqData.Request.EC_Image_Base64);

                File.WriteAllBytes(LastTempPath, filedata);

                // 암호화 데이터 저장 (Base64)
                string Base64Str = Convert.ToBase64String(filedata);
                File.WriteAllText(SaveFilePath, Base64Str);

                PCLED.SignInfo eventsign = new PCLED.SignInfo(LastTempPath);
                eventsign.UseOnce = bool.Parse(ReqData.Request.UseOnce);
                eventsign.ViewHoldingTimeSec = int.Parse(ReqData.Request.WaitSec);
                eventsign.Itype = bool.Parse(ReqData.Request.UseSlide) ? PCLED.ImageType.Slide : PCLED.ImageType.Stop;
                if (eventsign.Itype == PCLED.ImageType.Slide)
                    eventsign.ViewSlideSpeed = (PCLED.SlideTime)int.Parse(ReqData.Request.SlideSpeed);
                Signs.Add(eventsign);

                RestartRotation(true);

            }

            public void Clear(EventInfo.Data ReqData)
            {
                Screen.ViewBasicPicture.RestartRotation(0);
                Signs.Clear();
                StopRotation();
            }


            public DeveloperTest(ScreenInfo screen) : base(screen)
            {
                EventType = Data.RequestInfo.EventCodeType.DeveloperTest;
            }
        }

        public class BaseViewConfig : Notifier
        {
            #region [ Prop ]

            VideoCapture VideoBuffer = null;
            public DateTime LastAddEvent = DateTime.Now;

            public bool IsActivate = true;

            Data.RequestInfo.EventCodeType _EventType = Data.RequestInfo.EventCodeType.None;
            public Data.RequestInfo.EventCodeType EventType
            {
                get { return _EventType; }
                set { _EventType = value; OnPropertyChanged("EventType"); }
            }           
            
            [JsonIgnore]
            public ConcurrentList<PCLED.SignInfo> Signs = new ConcurrentList<PCLED.SignInfo>();
            bool IsRotate = true;

            //public EventScreen EScreen = new EventScreen();

            [JsonIgnore]
            public ScreenInfo Screen = null;

            #region [ ZIndex ]

            int _ZIndex;
            public int ZIndex
            {
                get { return _ZIndex; }
                set
                {
                    _ZIndex = value;                 
                    
                    //OnPropertyChanged("ZIndex");
                }
            }

            //DispatcherTimer TimerZindexSetting = new DispatcherTimer();

            //void InitTimerZindexSetting()
            //{
            //    TimerZindexSetting.Interval = TimeSpan.FromSeconds(1);
            //    TimerZindexSetting.Tick += TimerZindexSetting_Tick;
            //    TimerZindexSetting.Start();
            //}

            //private void TimerZindexSetting_Tick(object sender, EventArgs e)
            //{
            //    TimerZindexSetting.Stop();

            //    if (View == null)
            //        return;

            //    if (View.Parent != null)
            //    {
            //        int current_val = Panel.GetZIndex((ContentControl)View.Parent);

            //        if (current_val != ZIndex)
            //        {
            //            Panel.SetZIndex((ContentControl)View.Parent, ZIndex);
            //        }

            //    }

            //    TimerZindexSetting.Start();
            //}

            #endregion

            bool _IsShow = true;
            public bool IsShow
            {
                get { return _IsShow; }
                set
                {
                    if (value == _IsShow)
                        return;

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

            #region [ OptionViewer ]
            // 특정 이벤트 코드의 옵션 문구를 표출하기 위한 뷰어 리스트

            private int _OptionIndex = -1;
            public int OptionIndex
            {
                get { return _OptionIndex; }
                set { _OptionIndex = value; OnPropertyChanged("OptionIndex"); }
            }

            ObservableCollection<ScreenConfig.BaseViewConfig> _OptionViewers = new ObservableCollection<ScreenConfig.BaseViewConfig>();
            [JsonIgnore]
            public ObservableCollection<ScreenConfig.BaseViewConfig> OptionViewers
            {
                get { return _OptionViewers; }
                set { _OptionViewers = value; OnPropertyChanged("OptionViewers"); }
            }

            #endregion

            #endregion

            #region [ Func ]

            #region [ OptionViewer ]

            public void CreateOpViewer(int index)
            {
                OptionIndex = index;

                switch(EventType)
                {
                    case Data.RequestInfo.EventCodeType.DetectJayWalk:
                        {
                            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenResultFolder(Screen.Name, OptionIndex));
                            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenFolder(Screen.Name, OptionIndex));
                            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenBackgroundImage(Screen.Name, OptionIndex), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
                            File.WriteAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenAllJson(Screen.Name, OptionIndex), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
                            File.WriteAllText(PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenEventAreaJson(Screen.Name, OptionIndex), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);
                            break;
                        }

                    case Data.RequestInfo.EventCodeType.DetectCar:
                        {
                            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenResultFolder(Screen.Name, OptionIndex));
                            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenFolder(Screen.Name, OptionIndex));
                            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenBackgroundImage(Screen.Name, OptionIndex), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
                            File.WriteAllText(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenAllJson(Screen.Name, OptionIndex), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
                            File.WriteAllText(PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenEventAreaJson(Screen.Name, OptionIndex), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);
                            break;
                        }

                    case Data.RequestInfo.EventCodeType.DetectPerson:
                        {
                            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenResultFolder(Screen.Name, OptionIndex));
                            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenFolder(Screen.Name, OptionIndex));
                            File.WriteAllBytes(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenBackgroundImage(Screen.Name, OptionIndex), IctSKLEDCommon.PathInfo.Resource.BaseBackground);
                            File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenAllJson(Screen.Name, OptionIndex), IctSKLEDCommon.PathInfo.Resource.BaseAllJson);
                            File.WriteAllText(PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenEventAreaJson(Screen.Name, OptionIndex), IctSKLEDCommon.PathInfo.Resource.BaseEventArea);
                            break;
                        }
                }
            }

            public void DeleteOpViewer()
            {
                string path = "";

                switch(EventType)
                {
                    case Data.RequestInfo.EventCodeType.DetectJayWalk:
                        {
                            path = PathInfo.Root.Screen.Event.DetectJayWalk.EventOptionScreenFolder(Screen.Name, OptionIndex);
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectCar:
                        {
                            path = PathInfo.Root.Screen.Event.DetectCar.EventOptionScreenFolder(Screen.Name, OptionIndex);
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectPerson:
                        {
                            path = PathInfo.Root.Screen.Event.DetectPerson.EventOptionScreenFolder(Screen.Name, OptionIndex);
                            break;
                        }
                }
                DirectoryInfo di = new DirectoryInfo(path);
                di.Delete(true);
            }

            public JArray SaveOpViewer()
            {
                JArray jarray = new JArray();

                foreach (var view in OptionViewers)
                {
                    JObject viewjson = new JObject();

                    double ViewHoldingTimeSec = 0;

                    switch(view)
                    {
                        case DetectPersonView person:
                            {
                                ViewHoldingTimeSec = person.ViewHoldingTimeSec;
                                break;
                            }
                        case DetectCarView car:
                            {
                                ViewHoldingTimeSec = car.ViewHoldingTimeSec;
                                break;
                            }
                        case DetectJayWalkView jaywalk:
                            {
                                ViewHoldingTimeSec = jaywalk.ViewHoldingTimeSec;
                                break;
                            }
                    }

                    viewjson["ViewHoldingTimeSec"] = ViewHoldingTimeSec.ToString();
                    viewjson["EventType"] = view.EventType.ToString();
                    viewjson["ZIndex"] = view.ZIndex.ToString();
                    viewjson["IsActivate"] = view.IsActivate.ToString();

                    viewjson["OptionIndex"] = view.OptionIndex.ToString();

                    jarray.Add(viewjson);
                }

                return jarray;
            }

            public void LoadOpViewer(JArray jarray)
            {
                foreach (JObject json in jarray)
                {
                    Data.RequestInfo.EventCodeType etype = (Data.RequestInfo.EventCodeType)Enum.Parse(typeof(Data.RequestInfo.EventCodeType), json["EventType"].ToString());

                    switch(etype)
                    {
                        case Data.RequestInfo.EventCodeType.DetectCar:
                            {
                                DetectCarView view = new DetectCarView(Screen);
                                view.ViewHoldingTimeSec = double.Parse(json["ViewHoldingTimeSec"].ToString());
                                view.EventType = etype;
                                view.ZIndex = int.Parse(json["ZIndex"].ToString());
                                view.IsActivate = bool.Parse(json["IsActivate"].ToString());
                                view.OptionIndex = int.Parse(json["OptionIndex"].ToString());

                                OptionViewers.Add(view);
                                break;
                            }

                        case Data.RequestInfo.EventCodeType.DetectPerson:
                            {
                                DetectPersonView view = new DetectPersonView(Screen);
                                view.ViewHoldingTimeSec = double.Parse(json["ViewHoldingTimeSec"].ToString());
                                view.EventType = etype;
                                view.ZIndex = int.Parse(json["ZIndex"].ToString());
                                view.IsActivate = bool.Parse(json["IsActivate"].ToString());
                                view.OptionIndex = int.Parse(json["OptionIndex"].ToString());

                                OptionViewers.Add(view);

                                break;
                            }

                        case Data.RequestInfo.EventCodeType.DetectJayWalk:
                            {
                                DetectJayWalkView view = new DetectJayWalkView(Screen);
                                view.ViewHoldingTimeSec = double.Parse(json["ViewHoldingTimeSec"].ToString());
                                view.EventType = etype;
                                view.ZIndex = int.Parse(json["ZIndex"].ToString());
                                view.IsActivate = bool.Parse(json["IsActivate"].ToString());
                                view.OptionIndex = int.Parse(json["OptionIndex"].ToString());

                                OptionViewers.Add(view);

                                break;
                            }
                    }
                }
            }

            public double GetOptionView_ViewHoldingTimeSec()
            {
                double ret = -1;

                switch(EventType)
                {
                    case Data.RequestInfo.EventCodeType.DetectJayWalk:
                        {
                            ret = ((DetectJayWalkView)this).ViewHoldingTimeSec;
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectCar:
                        {
                            ret = ((DetectCarView)this).ViewHoldingTimeSec;
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectPerson:
                        {
                            ret = ((DetectPersonView)this).ViewHoldingTimeSec;
                            break;
                        }
                }

                return ret;
            }

            #endregion

            #region [ Rotation Thread ]

            int _RotationIndex = 0;
            [JsonIgnore]
            public int RotationIndex
            {
                get
                {

                    if (Signs.Count == 0)
                        return -1;

                    if (Signs.Count <= _RotationIndex ||
                        _RotationIndex < 0)
                        _RotationIndex = 0;

                    int index = _RotationIndex;
                    _RotationIndex++;

                    return index;
                }
            }

            public void SetRotationIndex(int index) { _RotationIndex = index; }

            Thread RotationThread = null;
            bool IsRotationThreadContinue = false;

            public void StartRotation()
            {
                _RotationIndex = 0;
                IsRotate = true;
                IsRotationThreadContinue = true;

                if (RotationThread == null)
                {
                    RotationThread = new Thread(DoRotation);
                    RotationThread.IsBackground = true;
                }

                RotationThread.Start();
            }

            public void StopRotation(bool? is_show = false)
            {
                IsRotate = false;
                IsRotationThreadContinue = false;

                if (RotationThread != null)
                {
                    if (RotationThread.IsAlive)
                    {
                        try { RotationThread.Join(); } // abort 사용 경고
                        catch { }
                    }

                    RotationThread = null;
                }

                if (VideoBuffer != null)
                {
                    try { VideoBuffer.Release(); }
                    catch { }
                    finally { VideoBuffer = null; }
                }

                if (is_show != null) 
                    IsShow = (bool)is_show;
            }

            bool _RestartNotHideFlag = false;
            bool RestartNotHideFlag
            {
                get { return _RestartNotHideFlag; }
                set
                {
                    _RestartNotHideFlag = value;
                }
            }

            public void RestartRotation(bool ReNotHideFlag = false)
            {
                RestartNotHideFlag = ReNotHideFlag;
                StopRotation(null);
                RestartNotHideFlag = false;
                StartRotation();
            }
          
            public void RestartRotation(int StartIdx/*, bool ReNotHideFlag = false*/)
            {
                //RestartNotHideFlag = ReNotHideFlag;
                StopRotation();
                _RotationIndex = StartIdx;
                //RestartNotHideFlag = false;
                StartRotation();
            }

            bool IsSkipFlag = false;
            public void SkipRotation()
            {
                IsSkipFlag = true;
            }

            

            void DoRotation()
            {
                while (IsRotate && IsRotationThreadContinue)
                {
                    try
                    {
                        int index = RotationIndex;

                        if (index != -1)
                        {
                            IsShow = true;
                            PCLED.SignInfo sign = Signs[index];

                            //View.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                            //{
                            //    if (View.Parent == null)
                            //        return;

                            //    int zindex = Panel.GetZIndex((ContentControl)View.Parent);
                            //    string msg = $"Event : {Enum.GetName(typeof(Data.RequestInfo.EventCodeType), EventType)}, ZIndex : {zindex}";
                            //    Console.WriteLine(msg);
                            //}));



                            if (sign.UseOnce)
                                Signs.Remove(sign);

                            if (sign.IsImage)
                            {
                                switch (sign.Itype)
                                {
                                    case PCLED.ImageType.Stop:
                                        { 
                                            ShowImage(sign);
                                            break;
                                        }
                                    case PCLED.ImageType.Slide:
                                        {
                                            ShowSlide(sign);
                                            break;
                                        }
                                    case PCLED.ImageType.Blink:
                                        {
                                            ShowImageBlink(sign);
                                            break;
                                        }
                                }
                            }
                            else
                            {
                                ShowVideo(sign);
                            }
                        }
                        else
                        {
                            // 화면을 끄는 트리거
                            if(!RestartNotHideFlag)
                                IsShow = false;

                            //RestartNotHideFlag = false;
                            break;
                        }
                    }
                    catch(Exception ex)
                    {
                        Screen.Log($"DoRotation (Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                    }                   
                }
            }

            void LogInvoke()
            {
                switch (EventType)
                {
                    case Data.RequestInfo.EventCodeType.DFS:
                        {
                            LogFile.WriteLog($"Proc Invoke DFS LastDate : {LastAddEvent.ToString("yyyy-MM-dd HH-mm-dd-fff")}");
                            break;
                        }
                    case Data.RequestInfo.EventCodeType.DetectPerson:
                        {
                            LogFile.WriteLog($"Proc Invoke DetectPerson LastDate : {LastAddEvent.ToString("yyyy-MM-dd HH-mm-dd-fff")}");
                            break;
                        }
                }
                
            }

            void ShowImage(PCLED.SignInfo sign)
            {
                byte[] signfile = null;

                if (sign.SignType == PCLED.SignTypes.None) 
                    signfile = File.ReadAllBytes(sign.SignFile.FullName);
                else
                {
                    switch(sign.SignType)
                    {
                        case PCLED.SignTypes.Weather:
                            {
                                signfile = Screen.LastWeatherBytes;
                                break;
                            }
                        case PCLED.SignTypes.FineDust:
                            {
                                signfile = Screen.LastFineDustBytes;
                                break;
                            }
                        case PCLED.SignTypes.MicroFineDust:
                            {
                                signfile = Screen.LastMicroFineDustBytes;
                                break;
                            }
                    }
                }

                if (signfile == null)
                    return;

                //WriteableBitmap img = ImageUtils.Byte2ControlsWriteableBitmap(signfile);

                View.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                {
                    View.Source = ImageUtils.Byte2ControlsWriteableBitmap(signfile);
                    LogInvoke();
                    //img = null;                 
                }));

                GC.Collect();

                WaitNextImage(TimeSpan.FromSeconds(sign.ViewHoldingTimeSec));
            }

            void ShowImageBlink(PCLED.SignInfo sign)
            {
                byte[] signfile = null;
                byte[] signblinkfile = null;

                if (sign.SignType == PCLED.SignTypes.None)
                {
                    signfile = File.ReadAllBytes(sign.SignFile.FullName);
                    signblinkfile = File.ReadAllBytes(sign.SignBlinkFile.FullName);

                }
                else
                {
                    switch (sign.SignType)
                    {
                        case PCLED.SignTypes.Weather:
                            {
                                signfile = Screen.LastWeatherBytes;
                                break;
                            }
                        case PCLED.SignTypes.FineDust:
                            {
                                signfile = Screen.LastFineDustBytes;
                                break;
                            }
                        case PCLED.SignTypes.MicroFineDust:
                            {
                                signfile = Screen.LastMicroFineDustBytes;
                                break;
                            }
                    }
                }

                if (signfile == null)
                    return;

                DateTime EndTime = DateTime.Now.AddSeconds(sign.ViewHoldingTimeSec);

                while(true)
                {
                    View.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                    {
                        View.Source = ImageUtils.Byte2ControlsWriteableBitmap(signfile);
                        //img = null;                 
                    }));

                    if (WaitNextImage(TimeSpan.FromMilliseconds((int)sign.BlinkIntervalMilliSec), EndTime))
                        break;

                    View.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                    {
                        View.Source = ImageUtils.Byte2ControlsWriteableBitmap(signblinkfile);
                        //img = null;                 
                    }));

                    if (WaitNextImage(TimeSpan.FromMilliseconds((int)sign.BlinkIntervalMilliSec), EndTime))
                        break;
                }

                GC.Collect();

            }

            void ShowSlide(PCLED.SignInfo sign)
            {
                byte[] signfile = null;

                if (sign.SignType == PCLED.SignTypes.None)
                    signfile = File.ReadAllBytes(sign.SignFile.FullName);
                else
                {
                    switch (sign.SignType)
                    {
                        case PCLED.SignTypes.Weather:
                            {
                                signfile = Screen.LastWeatherBytes;
                                break;
                            }
                        case PCLED.SignTypes.FineDust:
                            {
                                signfile = Screen.LastFineDustBytes;
                                break;
                            }
                        case PCLED.SignTypes.MicroFineDust:
                            {
                                signfile = Screen.LastMicroFineDustBytes;
                                break;
                            }
                    }
                }

                if (signfile == null)
                    return;

                Mat MatImage = Mat.FromImageData(signfile);

                //화면의 세로 크기에 따라 비율에 맞춰 축소 or 확대

                double ratio = (double)Screen.ScreenRect.ScreenRect.Height / (double)MatImage.Height;

                Cv2.Resize(MatImage, MatImage, new OpenCvSharp.Size((int)((double)MatImage.Width * ratio), (int)((double)MatImage.Height * ratio)), 0, 0, InterpolationFlags.Linear);
                Mat LR_Background = new Mat(new OpenCvSharp.Size(Screen.ScreenRect.ScreenRect.Width, Screen.ScreenRect.ScreenRect.Height), MatType.CV_8UC3, new Scalar(0));
                Mat SlideImage = new Mat();

                Cv2.HConcat(new Mat[] { LR_Background, MatImage, LR_Background }, SlideImage);

                for (int i = 0; i < MatImage.Width * 2; i++)
                {
                    Mat ViewImage = SlideImage.SubMat(new OpenCvSharp.Rect(i, 0, Screen.ScreenRect.ScreenRect.Width, Screen.ScreenRect.ScreenRect.Height));
                    //WriteableBitmap img = ImageUtils.Byte2ControlsWriteableBitmap(ViewImage.ToBytes());

                    View.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                    {
                        View.Source = ImageUtils.Byte2ControlsWriteableBitmap(ViewImage.ToBytes()); 
                        //img = null;
                    }));

                   

                    if (WaitNextImage(TimeSpan.FromMilliseconds((int)sign.ViewSlideSpeed)))
                        break;
                }
                GC.Collect();
            }

            void ShowVideo(PCLED.SignInfo sign)
            {
                VideoBuffer = new VideoCapture(sign.SignFile.FullName);
                double FrameWait = (1000 / VideoBuffer.Fps) / PCLED.CollectConverter.VideoSpeedRatio2Value(sign.VideoSpeed);
                Mat frame = new Mat();

                while (VideoBuffer.PosFrames != VideoBuffer.FrameCount)
                {
                    VideoBuffer.Read(frame);
                    //WriteableBitmap img = ImageUtils.Byte2ControlsWriteableBitmap(frame.ToBytes());


                    View.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                    {
                        View.Source = ImageUtils.Byte2ControlsWriteableBitmap(frame.ToBytes());
                        //img = null;
                    }));

                    

                    if (WaitNextImage(TimeSpan.FromMilliseconds(FrameWait)))
                        break;
                }

                GC.Collect();
                //for (int i = 0; i < ImageData.Count; i++)
                //{
                //    View.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                //    {
                //        View.Source = ImageUtils.Byte2ControlsImage(file.FileDatas[i]);
                //    }));


                //    WaitNextImage(TimeSpan.FromMilliseconds(FrameWait));
                //}

            }

            

            bool WaitNextImage(TimeSpan time)
            {
                bool IsSignFinish = false;

                DateTime EndTime = DateTime.Now.Add(time);
                while (DateTime.Compare(DateTime.Now, EndTime) <= 0)
                {
                    if (IsSkipFlag)
                    {
                        IsSkipFlag = false;
                        IsSignFinish = true;
                        break;
                    }

                    if (!IsRotationThreadContinue)
                    {
                        IsSignFinish = true;
                        break;
                    }

                    Task.Delay(TimeSpan.FromMilliseconds(10));
                }

                return IsSignFinish;
            }

            bool WaitNextImage(TimeSpan time, DateTime EndTimeMain)
            {
                bool IsSignFinish = false;

                DateTime EndTime = DateTime.Now.Add(time);
                while (DateTime.Compare(DateTime.Now, EndTime) <= 0)
                {
                    if (IsSkipFlag)
                    {
                        IsSkipFlag = false;
                        IsSignFinish = true;
                        break;
                    }

                    if (!IsRotationThreadContinue)
                    {
                        IsSignFinish = true;
                        break;
                    }

                    if (DateTime.Compare(DateTime.Now, EndTimeMain) >= 0)
                    {
                        IsSignFinish = true;
                        break;
                    }
                }

                return IsSignFinish;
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

            public static void AddPicture(Mat BackgroundImage, JObject PictureArea, byte[] picture)
            {
                int X = int.Parse(PictureArea["X"].ToString());
                int Y = int.Parse(PictureArea["Y"].ToString());
                int Width = int.Parse(PictureArea["Width"].ToString());
                int Height = int.Parse(PictureArea["Height"].ToString());

                Mat Image = Mat.FromImageData(picture);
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

                string LicensePlate = GlobalVariable.GetCarTextString(LicensePlateBase64);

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

            public static byte[] MakeEventImage(string Image_Base64, string CarSpeed, string CarText_Base64, string CarSound_dB_Base64, byte[] BackgroundImageBytes, JObject EventArea)
            {
                Mat BackgroundImage = Mat.FromImageData(BackgroundImageBytes);
                JArray PictureAreas = JArray.Parse(EventArea["Picture"].ToString());
                JArray SpeedAreas = JArray.Parse(EventArea["Speed"].ToString());
                JArray LicensePlateAreas = JArray.Parse(EventArea["LicensePlate"].ToString());
                JArray Sound_dBAreas = JArray.Parse(EventArea["Sound_dB"].ToString());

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

                if (CarSound_dB_Base64 != null)
                {
                    foreach (JObject Sound_dBArea in Sound_dBAreas)
                    {
                        AddLicensePlate(BackgroundImage, Sound_dBArea, CarSound_dB_Base64);
                    }
                }

                return BackgroundImage.ToBytes();
            }

            public static byte[] MakeEventImage(string Image_Base64, string CarSpeed, string CarText_Base64, string CarText2_Base64, string Sound_dB_Base64, byte[] BackgroundImageBytes, JObject EventArea, bool IsOnlyText = false)
            {
                Mat BackgroundImage = Mat.FromImageData(BackgroundImageBytes);
                JArray PictureAreas = JArray.Parse(EventArea["Picture"].ToString());
                JArray SpeedAreas = JArray.Parse(EventArea["Speed"].ToString());
                JArray LicensePlateAreas = JArray.Parse(EventArea["LicensePlate"].ToString());
                JArray LicensePlate2Areas = JArray.Parse(EventArea["LicensePlate2"].ToString());
                JArray Sound_dBAreas = JArray.Parse(EventArea["Sound_dB"].ToString());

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
                        if (IsOnlyText)
                            AddLicensePlate(BackgroundImage, SpeedArea, CarSpeed);
                        else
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

                if (CarText2_Base64 != null)
                {
                    foreach (JObject LicensePlate2Area in LicensePlate2Areas)
                    {
                        AddLicensePlate(BackgroundImage, LicensePlate2Area, CarText2_Base64);
                    }
                }

                if (Sound_dB_Base64 != null)
                {
                    foreach (JObject Sound_dBArea in Sound_dBAreas)
                    {
                        AddLicensePlate(BackgroundImage, Sound_dBArea, Sound_dB_Base64);
                    }
                }

                return BackgroundImage.ToBytes();
            }

            public static byte[] MakeEventImage(string Image_Base64, string CarSpeed, string CarSpeed2, string CarText_Base64, string CarText2_Base64, string Sound_dB_Base64, byte[] BackgroundImageBytes, JObject EventArea)
            {
                Mat BackgroundImage = Mat.FromImageData(BackgroundImageBytes);
                JArray PictureAreas = JArray.Parse(EventArea["Picture"].ToString());
                JArray SpeedAreas = JArray.Parse(EventArea["Speed"].ToString());
                JArray SpeedAreas2 = JArray.Parse(EventArea["Speed2"].ToString());
                JArray LicensePlateAreas = JArray.Parse(EventArea["LicensePlate"].ToString());
                JArray LicensePlate2Areas = JArray.Parse(EventArea["LicensePlate2"].ToString());
                JArray Sound_dBAreas = JArray.Parse(EventArea["Sound_dB"].ToString());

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

                if (CarSpeed2 != null)
                {
                    foreach (JObject SpeedArea2 in SpeedAreas2)
                    {
                        AddSpeed(BackgroundImage, SpeedArea2, CarSpeed2);
                    }
                }

                if (CarText_Base64 != null)
                {
                    foreach (JObject LicensePlateArea in LicensePlateAreas)
                    {
                        AddLicensePlate(BackgroundImage, LicensePlateArea, CarText_Base64);
                    }
                }

                if (CarText2_Base64 != null)
                {
                    foreach (JObject LicensePlate2Area in LicensePlate2Areas)
                    {
                        AddLicensePlate(BackgroundImage, LicensePlate2Area, CarText2_Base64);
                    }
                }

                if (Sound_dB_Base64 != null)
                {
                    foreach (JObject Sound_dBArea in Sound_dBAreas)
                    {
                        AddLicensePlate(BackgroundImage, Sound_dBArea, Sound_dB_Base64);
                    }
                }

                return BackgroundImage.ToBytes();
            }

            

            #endregion

            public BaseViewConfig(ScreenInfo screen)
            {
                Screen = screen;

                #region [ Binding ]

                Binding ViewVisibilityBinding = new Binding("IsShow");
                ViewVisibilityBinding.Converter = new Telerik.Windows.Controls.BooleanToVisibilityConverter();
                View.SetBinding(System.Windows.Controls.Image.VisibilityProperty, ViewVisibilityBinding);

                #endregion

                //InitTimerZindexSetting();
            }
        }
    }

    
    
}
