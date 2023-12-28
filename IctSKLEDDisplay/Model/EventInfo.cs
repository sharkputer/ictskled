using IctSkCommon;
using IctSkCommon.Utils;
using IctSkCommon.Utils.ThreadSafe;
using IctSKLEDDisplay.Model.ScreenConfig;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using static IctSKLEDDisplay.Model.ServerInfo;

namespace IctSKLEDDisplay.Model
{
    namespace EventInfo
    {
        //public class EventScreen : Notifier
        //{
        //    #region [ Prop ]

        //    ScreenInfo Screen = null;

        //    //string _Name = "";
        //    //public string Name
        //    //{
        //    //    get { return _Name; }
        //    //    set { _Name = value; OnPropertyChanged("Name"); }
        //    //}

        //    Data.RequestInfo.EventCodeType _EventType = Data.RequestInfo.EventCodeType.StopLine;
        //    public Data.RequestInfo.EventCodeType EventType
        //    {
        //        get { return _EventType; }
        //        set { _EventType = value; OnPropertyChanged("EventType"); }
        //    }

        //    string _Msg = "";
        //    public string Msg
        //    {
        //        get { return _Msg; }
        //        set { _Msg = value; OnPropertyChanged("Msg"); }
        //    }

        //    string EventScreenFolder { get; set; }


        //    public JObject AllJson
        //    {
        //        get
        //        {
        //            string FilePath = $@"{PathInfo.EventScreen.MainFolder}\{Name}\{PathInfo.EventScreen.AllJson}";
        //            string JsonStr = System.IO.File.ReadAllText(FilePath);

        //            return JObject.Parse(JsonStr);
        //        }
        //    }

        //    //public string BackgroundImagePath
        //    //{
        //    //    get { return $@"{PathInfo.EventScreen.MainFolder}\{Name}\{PathInfo.EventScreen.BackgroundImage}"; }
        //    //}

        //    //public byte[] BackgroundImage
        //    //{
        //    //    get
        //    //    {
        //    //        string FilePath = $@"{PathInfo.EventScreen.MainFolder}\{Name}\{PathInfo.EventScreen.BackgroundImage}";
        //    //        return System.IO.File.ReadAllBytes(FilePath);
        //    //    }
        //    //}

        //    //public string EventAreaPath
        //    //{
        //    //    get { return $@"{PathInfo.EventScreen.MainFolder}\{Name}\{PathInfo.EventScreen.EventAreaJson}"; }
        //    //}

        //    //public JObject EventArea
        //    //{
        //    //    get
        //    //    {
        //    //        string FilePath = $@"{PathInfo.EventScreen.MainFolder}\{Name}\{PathInfo.EventScreen.EventAreaJson}";
        //    //        string JsonStr = System.IO.File.ReadAllText(FilePath);

        //    //        return JObject.Parse(JsonStr);
        //    //    }
        //    //}

        //    //public BitmapImage ThumbNail
        //    //{
        //    //    get
        //    //    {
        //    //        BitmapImage image = new BitmapImage();
        //    //        return image;
        //    //    }
        //    //}


        //    #endregion

        //    #region [ Func ]


        //    #endregion

        //    public EventScreen(string escreenfolder)
        //    {
        //        EventScreenFolder = escreenfolder;
        //    }
        //}

        public class Data
        {
            #region [ Prop ]

            public RequestInfo Request;
            public ResponseInfo Response;
            public RequestConfirmType ReqConfirm;
            public List<EventState> ServerEventStates = new List<EventState>(); 

            #endregion

            #region [ Func ]

            void Confirm(string request)
            {
                JObject Root = new JObject();

                try
                {
                    Root = JObject.Parse(request);
                }
                catch
                {
                    ReqConfirm = RequestConfirmType.JsonParseError;
                    Request = new RequestInfo(request);
                    Response = new ResponseInfo(ReqConfirm);
                    return;
                }

                try
                {
                    Request = JsonConvert.DeserializeObject<RequestInfo>(request);
                    ReqConfirm = Request.ConfirmDetail(ServerEventStates);
                    Response = new ResponseInfo(ReqConfirm);
                }
                catch
                {
                    ReqConfirm = RequestConfirmType.Fail;
                    Request = new RequestInfo(request);
                    Response = new ResponseInfo(ReqConfirm);
                    return;
                }

            }

            #endregion

            public Data(string request, List<EventState> ServerEventStates)
            {
                this.ServerEventStates = ServerEventStates;
                Confirm(request);
            }

            public Data()
            {

            }

            #region [ Req & Res ]

            public class RequestInfo
            {
                #region [ Prop ]

                public string Root { get; set; }

                public EventCodeType EventCodeEventType = EventCodeType.None;

                [JsonProperty("event_code")]
                public string EventCode { get; set; }

                #region [ EventCode Prop ]

                public enum EventCodeType
                {
                    DeveloperTest = -1,
                    None = 0,
                    JejuShinkwang1 = 1,
                    JejuShinkwang2 = 2,
                    JejuShinkwang3 = 3,
                    JejuShinkwang4 = 4,
                    JejuAra = 11,
                    JejuSueCo = 21,
                    JejuSueCoTruck45 = 22,
                    Eunpyeong_Jaywalk = 31,
                    Illigalparking = 40,
                    DetectJayWalk = 50,
                    DetectCar = 51,
                    DetectPerson = 52,
                    DetectBicycle = 54,
                    DetectMotorBike = 53,
                    NaizDetect = 102,
                    StopLine = 1000,
                    DFS = 1001,
                    PassNet = 1002,
                    WeatherFineDust = 2000,
                }

                [JsonProperty("traffic_status")]
                public string EC_TrafficStatus { get; set; }

                [JsonProperty("image")]
                public string EC_Image_Base64 { get; set; }

                [JsonProperty("car_image")]
                public string EC_CarImage_Base64 { get; set; }

                [JsonProperty("car_text")]
                public string EC_CarText { get; set; }

                [JsonProperty("car_text2")]
                public string EC_CarText2 { get; set; }

                [JsonProperty("car_speed")]
                public string EC_CarSpeed { get; set; }

                [JsonProperty("detect")]
                public string EC_NaizDetect { get; set; }

                [JsonProperty("car_decibel")]
                public string EC_CarDecibel { get; set; }

                [JsonProperty("weather_code")]
                public string Weather_Code { get; set; }

                [JsonProperty("finedust_code")]
                public string FineDust_Code { get; set; }

                [JsonProperty("microfinedust_code")]
                public string MicroFineDust_Code { get; set; }

                [JsonProperty("weather_temp")]
                public string Weather_Temp { get; set; }

                [JsonProperty("waitsec")]
                public string WaitSec { get; set; }

                [JsonProperty("useonce")]
                public string UseOnce { get; set; }

                [JsonProperty("useslide")]
                public string UseSlide { get; set; }

                [JsonProperty("slidespeed")]
                public string SlideSpeed { get; set; }

                [JsonProperty("mode")]
                public string Mode { get; set; }

                [JsonProperty("option")]
                public string Option { get; set; }

                [JsonProperty("parkingspace_name1")]
                public string ParkingSpace_Name1 { get; set; }

                [JsonProperty("parkingspace_picture1")]
                public string ParkingSpace_Picture1 { get; set; }

                [JsonProperty("parkingspace_remainingcount1")]
                public string ParkingSpace_RemainingCount1 { get; set; }

                [JsonProperty("parkingspace_name2")]
                public string ParkingSpace_Name2 { get; set; }

                [JsonProperty("parkingspace_picture2")]
                public string ParkingSpace_Picture2 { get; set; }

                [JsonProperty("parkingspace_remainingcount2")]
                public string ParkingSpace_RemainingCount2 { get; set; }



                #endregion

                [JsonProperty("led_mode")]
                public string LedMode { get; set; }

                [JsonProperty("Road")]
                public List<Road> Roads { get; set; }

                public EventCodeType RoadsEventType = EventCodeType.None;

                #region [ Road Prop ]

                public class Road
                {
                    [JsonProperty("Road_speed")]
                    public string CarSpeed { get; set; }

                    [JsonProperty("Road_pic")]
                    public string Image_Base64 { get; set; }

                    [JsonProperty("Road_text")]
                    public string CarText { get; set; }
                }

                #endregion

                [JsonProperty("Send_Form")]
                public string SendForm { get; set; }


                #endregion

                #region [ Func ]

                public static string GetEventCodeToName(EventCodeType eventcode)
                {
                    string Name = null;

                    switch(eventcode)
                    {
                        case EventCodeType.StopLine:
                            {
                                Name = "정지선 위반 단속";
                                break;
                            }
                        case EventCodeType.DFS:
                            {
                                Name = "DFS";
                                break;
                            }
                        case EventCodeType.Illigalparking:
                            {
                                Name = "불법주정차";
                                break;
                            }
                        case EventCodeType.DetectCar:
                            {
                                Name = "운전자 검지";
                                break;
                            }
                        case EventCodeType.DetectJayWalk:
                            {
                                Name = "무단횡단 검지";
                                break;
                            }
                        case EventCodeType.DetectMotorBike:
                            {
                                Name = "이륜차 검지";
                                break;
                            }
                        case EventCodeType.DetectPerson:
                            {
                                Name = "보행자 검지";
                                break;
                            }
                        case EventCodeType.DetectBicycle:
                            {
                                Name = "자전거 검지";
                                break;
                            }
                        case EventCodeType.WeatherFineDust:
                            {
                                Name = "지오멕스";
                                break;
                            }
                        case EventCodeType.DeveloperTest:
                            {
                                Name = "개발자 화면";
                                break;
                            }
                    }

                    return Name;
                }

                public static EventCodeType GetNameToEventCode(string Name)
                {
                    EventCodeType EventCode = EventCodeType.None;

                    switch (Name)
                    {
                        case "정지선 위반 단속":
                            {
                                EventCode = EventCodeType.StopLine;
                                break;
                            }
                        case "DFS":
                            {
                                EventCode = EventCodeType.DFS;
                                break;
                            }
                        case "불법주정차":
                            {
                                EventCode = EventCodeType.Illigalparking;
                                break;
                            }
                        case "운전자 검지":
                            {
                                EventCode = EventCodeType.DetectCar;
                                break;
                            }
                        case "무단횡단 검지":
                            {
                                EventCode = EventCodeType.DetectJayWalk;
                                break;
                            }
                        case "이륜차 검지":
                            {
                                EventCode = EventCodeType.DetectMotorBike;
                                break;
                            }
                        case "보행자 검지":
                            {
                                EventCode = EventCodeType.DetectPerson;
                                break;
                            }
                        case "자전거 검지":
                            {
                                EventCode = EventCodeType.DetectBicycle;
                                break;
                            }
                        case "지오멕스":
                            {
                                EventCode = EventCodeType.WeatherFineDust;
                                break;
                            }
                        case "개발자 화면":
                            {
                                EventCode = EventCodeType.DeveloperTest;
                                break;
                            }
                    }

                    return EventCode;
                }

                public RequestConfirmType ConfirmDetail(List<EventState> ServerEventStates)
                {
                    bool Confirm_EventCode = false;
                    bool Confirm_LedMode = false;
                    bool Confirm_Road = false;
                    bool Confirm_SendForm = false;

                    #region [ Check EventCode ]

                    if (EventCode != null)
                    {
                        EventCodeType Code = (EventCodeType)int.Parse(EventCode);

                        if (!IsServerActivateEvent(Code, ServerEventStates))
                        {
                            return RequestConfirmType.NonActivateEvent;
                        }

                        if (Code == EventCodeType.JejuAra)
                        {
                            if ((EC_TrafficStatus == null) &&
                                (EC_Image_Base64 == null))
                                return RequestConfirmType.NotFoundKey;
                        }
                        else if (Code == EventCodeType.JejuSueCo)
                        {
                            if ((EC_Image_Base64 == null)) 
                                return RequestConfirmType.NotFoundKey;
                        }
                        else if (Code == EventCodeType.JejuSueCoTruck45)
                        {
                            if ((EC_CarImage_Base64 == null) ||
                                (EC_CarText == null))
                                return RequestConfirmType.NotFoundKey;
                        }
                        else if (Code == EventCodeType.NaizDetect)
                        {
                            if ((EC_NaizDetect == null))
                                return RequestConfirmType.NotFoundKey;
                        }
                        else if (Code == EventCodeType.Illigalparking)
                        {
                            if ((EC_CarText == null))
                                return RequestConfirmType.NotFoundKey;
                        }
                        else if (Code == EventCodeType.DetectMotorBike)
                        {
                            if ((EC_Image_Base64 == null) && ((EC_CarText == null) || (EC_CarSpeed == null)))
                                return RequestConfirmType.NotFoundKey;
                        }

                        EventCodeEventType = Code;
                        Confirm_EventCode = true;
                    }

                    #endregion

                    #region [ Check LedMode ]

                    if (LedMode != null)
                    {
                        Confirm_LedMode = true;
                    }

                    #endregion

                    #region [ Check Road ]

                    if (Roads != null)
                    {
                        foreach (Road road in Roads)
                        {
                            if (road.CarSpeed != null) // DFS
                            {
                                if (!IsServerActivateEvent(EventCodeType.DFS, ServerEventStates))
                                {
                                    return RequestConfirmType.NonActivateEvent;
                                }

                                if ((road.CarText == null) ^
                                    (road.Image_Base64 == null))
                                    return RequestConfirmType.NotFoundKey;

                                RoadsEventType = EventCodeType.DFS;
                            }
                            else // 정지선 위반
                            {
                                if (!IsServerActivateEvent(EventCodeType.StopLine, ServerEventStates))
                                {
                                    return RequestConfirmType.NonActivateEvent;
                                }

                                if ((road.CarText == null) ||
                                    (road.Image_Base64 == null))
                                    return RequestConfirmType.NotFoundKey;

                                RoadsEventType = EventCodeType.StopLine;
                            }
                        }

                        Confirm_Road = true;
                    }

                    #endregion

                    #region [ Check SendForm ]

                    // 컨트롤러 개발 시 추후 진행

                    #endregion

                    if ((Confirm_EventCode == false) &&
                        (Confirm_LedMode == false) &&
                        (Confirm_Road == false) &&
                        (Confirm_SendForm == false))
                        return RequestConfirmType.NotFoundKey;

                    return RequestConfirmType.Success;
                }

                bool IsServerActivateEvent(EventCodeType ConfirmEvent, List<EventState> ServerEventStates)
                {
                    if (ServerEventStates == null)
                        return true;
                    else
                        return ServerEventStates.Find(x => x.EventCode == ConfirmEvent)?.IsActivate ?? false;
                }

                

                #endregion

                public RequestInfo(string request)
                {
                    Root = request;
                }


            }

            public enum RequestConfirmType
            {
                Success,
                Fail,
                NotFoundKey,
                JsonParseError,
                NonActivateEvent,
            }

            public class ResponseInfo
            {
                #region [ Prop ]
                
                [JsonProperty("result_code", Order = 0)]
                public string ResultCode { get; set; }

                [JsonProperty("result_desc", Order = 1)]
                public string ResultDesc { get; set; }

                #endregion

                #region [ Func ]

                void SetResponse(RequestConfirmType confirm)
                {
                    switch(confirm)
                    {
                        case RequestConfirmType.Success:
                            {
                                ResultCode = ((int)confirm).ToString();
                                ResultDesc = "success";
                                break;
                            }
                        case RequestConfirmType.Fail:
                            {
                                ResultCode = ((int)confirm).ToString();
                                ResultDesc = "fail";
                                break;
                            }
                        case RequestConfirmType.NotFoundKey:
                            {
                                ResultCode = ((int)confirm).ToString();
                                ResultDesc = "not found key";
                                break;
                            }
                        case RequestConfirmType.JsonParseError:
                            {
                                ResultCode = ((int)confirm).ToString();
                                ResultDesc = "json parse error";
                                break;
                            }
                        case RequestConfirmType.NonActivateEvent:
                            {
                                ResultCode = ((int)confirm).ToString();
                                ResultDesc = "not activate this event";
                                break;
                            }
                    }
                }

                public override string ToString()
                {
                    return JsonConvert.SerializeObject(this, Formatting.Indented);
                }

                #endregion

                public ResponseInfo(RequestConfirmType confirm)
                {
                    SetResponse(confirm);
                }
            }

            

            #endregion
        }

        
    }
}
