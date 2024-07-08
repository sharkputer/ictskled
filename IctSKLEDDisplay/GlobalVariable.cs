using IctSkCommon;
using IctSkCommon.Utils;
using IctSKLEDCommon.Proxy;
using IctSKLEDDisplay.Model;
using IctSKLEDDisplay.Model.EventInfo;
using MySqlConnector;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace IctSKLEDDisplay
{
    public static class PathInfo
    {
        public static class Resource
        {
            public static JObject ExampleAllData
            {
                get
                {
                    return JObject.Parse(GetEmbeddedResource("ExampleData.json"));
                }
            }

            public static Data.RequestInfo.Road ExampleRoad
            {
                get
                {
                    Data data = new Data(ExampleAllData["EXRoadInfo"].ToString(), null);
                    return data.Request.Roads[0];
                }
            }

            public static string BaseAllJson
            {
                get
                {
                    return GetEmbeddedResource("BaseAllJson.json");
                }
            }

            public static string BaseEventArea
            {
                get
                {
                    return GetEmbeddedResource("BaseEventArea.json");
                }
            }

            public static byte[] BaseBackground
            {
                get
                {
                    return GetEmbeddedResourceToBytes("BaseBackground.png");
                }
            }

            public static byte[] ExWeatherImage
            {
                get
                {
                    return GetEmbeddedResourceToBytes("ExWeather.png");
                }
            }

            public static byte[] ExFineDustImage
            {
                get
                {
                    return GetEmbeddedResourceToBytes("ExFineDust.png");
                }
            }

            public static byte[] ExMicroFineDustImage
            {
                get
                {
                    return GetEmbeddedResourceToBytes("ExMicroFineDust.png");
                }
            }

            public static byte[] WeatherImage(Geomex.WeatherTypes weather)
            {
                switch(weather)
                {
                    case Geomex.WeatherTypes.SunCloud:
                        {
                            return GetEmbeddedResourceToBytes("Weather_SunCloud.png");
                        }
                    case Geomex.WeatherTypes.ManyCloud:
                        {
                            return GetEmbeddedResourceToBytes("Weather_ManyCloud.png");
                        }
                    case Geomex.WeatherTypes.Rain:
                        {
                            return GetEmbeddedResourceToBytes("Weather_Rain.png");
                        }
                    case Geomex.WeatherTypes.RainSnow:
                        {
                            return GetEmbeddedResourceToBytes("Weather_RainSnow.png");
                        }
                    case Geomex.WeatherTypes.Snow:
                        {
                            return GetEmbeddedResourceToBytes("Weather_Snow.png");
                        }
                    case Geomex.WeatherTypes.SomeCloud:
                        {
                            return GetEmbeddedResourceToBytes("Weather_Somecloud.png");
                        }
                    case Geomex.WeatherTypes.Sun:
                        {
                            return GetEmbeddedResourceToBytes("Weather_Sun.png");
                        }
                    default:
                        {
                            return null;
                        }
                }
            }

            public static byte[] FineDustImage(Geomex.FineDustTypes finedust)
            {
                switch(finedust)
                {
                    case Geomex.FineDustTypes.Bad:
                        {
                            return GetEmbeddedResourceToBytes("FineDust_Bad.png");
                        }
                    case Geomex.FineDustTypes.Normal:
                        {
                            return GetEmbeddedResourceToBytes("FineDust_Common.png");
                        }
                    case Geomex.FineDustTypes.Good:
                        {
                            return GetEmbeddedResourceToBytes("FineDust_Good.png");
                        }
                    case Geomex.FineDustTypes.VeryBad:
                        {
                            return GetEmbeddedResourceToBytes("FineDust_VeryBad.png");
                        }
                    default:
                        {
                            return null;
                        }
                }
            }

            public static byte[] MicroFineDustImage(Geomex.MicroFineDustTypes microfinedust)
            {
                switch (microfinedust)
                {
                    case Geomex.MicroFineDustTypes.Bad:
                        {
                            return GetEmbeddedResourceToBytes("MicroFineDust_Bad.png");
                        }
                    case Geomex.MicroFineDustTypes.Normal:
                        {
                            return GetEmbeddedResourceToBytes("MicroFineDust_Common.png");
                        }
                    case Geomex.MicroFineDustTypes.Good:
                        {
                            return GetEmbeddedResourceToBytes("MicroFineDust_Good.png");
                        }
                    case Geomex.MicroFineDustTypes.VeryBad:
                        {
                            return GetEmbeddedResourceToBytes("MicroFineDust_VeryBad.png");
                        }
                    default:
                        {
                            return null;
                        }
                }
            }

            static byte[] GetEmbeddedResourceToBytes(/*string namespacename,*/ string filename)
            {
                var assembly = Assembly.GetExecutingAssembly();
                var resourceName = "IctSKLEDDisplay.Resource" + "." + filename;

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                using (MemoryStream ms = new MemoryStream()) 
                {
                    stream.CopyTo(ms);
                    return ms.ToArray();
                }
            }

            static string GetEmbeddedResource(/*string namespacename,*/ string filename)
            {
                var assembly = Assembly.GetExecutingAssembly();
                var resourceName = "IctSKLEDDisplay.Resource" + "." + filename;

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                using (StreamReader reader = new StreamReader(stream))
                {
                    string result = reader.ReadToEnd();
                    return result;
                }
            }
        }

        public static class Root
        {
            public static readonly string Folder = @"Datas";

            public static void ConfirmRootDatas()
            {
                ConfirmAndCreateFolder(Folder);
                ConfirmAndCreateFolder(RootServer.Folder);
                ConfirmAndCreateFolder(RootScreen.Folder);
                ConfirmAndCreateFolder(RootServer.Folder);
                ConfirmAndCreateFolder(DisposableData.MainFolder);
                //ConfirmAndCreateFile(RootServer.ServerInfosJson);
                //ConfirmAndCreateFile(RootScreen.ScreenInfosJson);
            }

            /// <summary>
            /// 일회용 데이터
            /// </summary>
            public static class DisposableData
            {
                public static readonly string MainFolder = $@"{Root.Folder}\DisposableData";
                public static string NameFolder(string Name) { return $@"{DisposableData.MainFolder}\{Name}"; }
                public static string NameResultFolder(string Name) { return $@"{NameFolder(Name)}\Result"; }
                public static string NameEventScreenFolder(string Name) { return $@"{NameFolder(Name)}\EventScreen"; }
                public static string NameEventScreenAllJson(string Name) { return $@"{NameEventScreenFolder(Name)}\{Screen.Event.EventScreen.AllJson}"; }
                public static string NameEventScreenBackgroundImage(string Name) { return $@"{NameEventScreenFolder(Name)}\{Screen.Event.EventScreen.BackgroundImage}"; }
                public static string NameEventScreenEventAreaJson(string Name) { return $@"{NameEventScreenFolder(Name)}\{Screen.Event.EventScreen.EventAreaJson}"; }

            }

            public static class ExData
            {
                public static readonly string Folder = $@"{Root.Folder}\ExData";
                public static readonly string ExWeatherImage = $@"{Folder}\ExWeather.png";
                public static readonly string ExFineDustImage = $@"{Folder}\ExFineDust.png";
                public static readonly string ExMicroFineDustImage = $@"{Folder}\ExMicroFineDust.png";
            }

            public static class System
            {
                public static readonly string SystemInfoJson = $@"{Folder}\SystemInfo.json";
            }

            public static class RootServer
            {
                public static readonly string Folder = $@"{Root.Folder}\Servers";
                //public static readonly string ServerInfosJson = $@"{Root.Folder}\Servers\ServerInfos.json";
            }

            public static class RootScreen
            {
                public static readonly string Folder = $@"{Root.Folder}\Screens";
                //public static readonly string ScreenInfosJson = $@"{Root.Folder}\Screens\ScreenInfos.json";
            }

            public static class Server
            {
                public static string Folder(string Name) { return $@"{RootServer.Folder}\{Name}"; }
                public static string TempFolder(string Name) { return $@"{Folder(Name)}\Temp"; }               
                public static string ServerInfoJson(string Name) { return $@"{Folder(Name)}\ServerInfo.json"; }
            }

            public static class Screen
            {
                public static string Folder(string Name) { return $@"{RootScreen.Folder}\{Name}"; }
                public static string ScreenInfoJson(string Name) { return $@"{Folder(Name)}\ScreenInfo.json"; }               
                public static string BasicPictureFolder(string Name) { return $@"{Folder(Name)}\BasicPicture"; }
                public static string BasicPictureInfoJson(string Name) { return $@"{BasicPictureFolder(Name)}\BasicPictureInfo.json"; }
                //public static string BasicPictureInfo(string Name) { return $@"{BasicPictureFolder(Name)}\BasicPictureInfo.json"; }

                public static class Event
                {
                    static string Folder(string Name, Data.RequestInfo.EventCodeType ECode)
                    { return $@"{Screen.Folder(Name)}\Event\{Enum.GetName(typeof(Data.RequestInfo.EventCodeType), ECode)}"; }
                    //public static string EventInfoJson(string Name, Data.RequestInfo.EventCodeType ECode) { return $@"{Folder(Name, ECode)}\EventInfo.json"; }

                    public static class StopLine
                    {
                        public static string ResultFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.StopLine)}\Result"; }
                        public static string EventScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.StopLine)}\EventScreen"; }
                        public static string EventScreenAllJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventScreenBackgroundImage(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventScreenEventAreaJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }
                        public static string StopSignPictureFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.StopLine)}\StopSignPicture"; }
                        public static string StopSignPictureInfoJson(string Name) { return $@"{StopSignPictureFolder(Name)}\StopSignPictureInfo.json"; }
                        public static string NoIntrudeCarPictureFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.StopLine)}\NoIntrudeCarPicture"; }
                        public static string NoIntrudeCarPictureInfoJson(string Name) { return $@"{NoIntrudeCarPictureFolder(Name)}\NoIntrudeCarPictureInfo.json"; }
                    }

                    public static class DFS
                    {
                        public static string ResultFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DFS)}\Result"; }
                        public static string EventScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DFS)}\EventScreen"; }
                        public static string EventScreenAllJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventScreenBackgroundImage(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventScreenEventAreaJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }
                        public static string EventWarningScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DFS)}\EventWarningScreen"; }
                        public static string EventWarningScreenAllJson(string Name) { return $@"{EventWarningScreenFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventWarningScreenBackgroundImage(string Name) { return $@"{EventWarningScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventWarningScreenEventAreaJson(string Name) { return $@"{EventWarningScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }
                    }

                    public static class IlligalParking
                    {
                        public static string ResultFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.Illigalparking)}\Result"; }
                        public static string EventScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.Illigalparking)}\EventScreen"; }
                        public static string EventScreenAllJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventScreenBackgroundImage(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventScreenEventAreaJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }
                        public static string EventSoundPath(string Name, string SoundFileName) { return $@"{EventScreenFolder(Name)}\{SoundFileName}"; }
                    }

                    public static class DetectJayWalk
                    {
                        public static string ResultFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectJayWalk)}\Result"; }
                        public static string EventScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectJayWalk)}\EventScreen"; }
                        public static string EventScreenAllJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventScreenBackgroundImage(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventScreenEventAreaJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }

                        public static string EventOptionScreenResultFolder(string Name, int Index) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectJayWalk)}\EventOptionScreen\{Index}\Result"; }
                        public static string EventOptionScreenFolder(string Name, int Index) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectJayWalk)}\EventOptionScreen\{Index}\EventScreen"; }
                        public static string EventOptionScreenAllJson(string Name, int Index) { return $@"{EventOptionScreenFolder(Name, Index)}\{EventScreen.AllJson}"; }
                        public static string EventOptionScreenBackgroundImage(string Name, int Index) { return $@"{EventOptionScreenFolder(Name, Index)}\{EventScreen.BackgroundImage}"; }
                        public static string EventOptionScreenEventAreaJson(string Name, int Index) { return $@"{EventOptionScreenFolder(Name, Index)}\{EventScreen.EventAreaJson}"; }
                    }

                    public static class DetectCar
                    {
                        public static string ResultFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectCar)}\Result"; }
                        public static string EventScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectCar)}\EventScreen"; }
                        public static string EventScreenAllJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventScreenBackgroundImage(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventScreenEventAreaJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }

                        public static string EventOptionScreenResultFolder(string Name, int Index) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectCar)}\EventOptionScreen\{Index}\Result"; }
                        public static string EventOptionScreenFolder(string Name, int Index) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectCar)}\EventOptionScreen\{Index}\EventScreen"; }
                        public static string EventOptionScreenAllJson(string Name, int Index) { return $@"{EventOptionScreenFolder(Name, Index)}\{EventScreen.AllJson}"; }
                        public static string EventOptionScreenBackgroundImage(string Name, int Index) { return $@"{EventOptionScreenFolder(Name, Index)}\{EventScreen.BackgroundImage}"; }
                        public static string EventOptionScreenEventAreaJson(string Name, int Index) { return $@"{EventOptionScreenFolder(Name, Index)}\{EventScreen.EventAreaJson}"; }
                    }

                    public static class DetectPerson
                    {
                        public static string ResultFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectPerson)}\Result"; }
                        public static string EventScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectPerson)}\EventScreen"; }
                        public static string EventScreenAllJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventScreenBackgroundImage(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventScreenEventAreaJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }

                        public static string EventScreenBlinkFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectPerson)}\EventScreenBlink"; }
                        public static string EventScreenBlinkAllJson(string Name) { return $@"{EventScreenBlinkFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventScreenBlinkBackgroundImage(string Name) { return $@"{EventScreenBlinkFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventScreenBlinkEventAreaJson(string Name) { return $@"{EventScreenBlinkFolder(Name)}\{EventScreen.EventAreaJson}"; }

                        public static string EventOptionScreenResultFolder(string Name, int Index) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectPerson)}\EventOptionScreen\{Index}\Result"; }
                        public static string EventOptionScreenFolder(string Name, int Index) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectPerson)}\EventOptionScreen\{Index}\EventScreen"; }
                        public static string EventOptionScreenAllJson(string Name, int Index) { return $@"{EventOptionScreenFolder(Name, Index)}\{EventScreen.AllJson}"; }
                        public static string EventOptionScreenBackgroundImage(string Name, int Index) { return $@"{EventOptionScreenFolder(Name, Index)}\{EventScreen.BackgroundImage}"; }
                        public static string EventOptionScreenEventAreaJson(string Name, int Index) { return $@"{EventOptionScreenFolder(Name, Index)}\{EventScreen.EventAreaJson}"; }
                    }

                    public static class DetectBicycle
                    {
                        public static string ResultFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectBicycle)}\Result"; }
                        public static string EventScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectBicycle)}\EventScreen"; }
                        public static string EventScreenAllJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventScreenBackgroundImage(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventScreenEventAreaJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }
                    }

                    public static class DetectMotorBike
                    {
                        public static string ResultFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectMotorBike)}\Result"; }
                        public static string EventScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectMotorBike)}\EventScreen"; }
                        public static string EventScreenAllJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventScreenBackgroundImage(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventScreenEventAreaJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }

                        public static string EventScreenBlinkFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectMotorBike)}\EventScreenBlink"; }
                        public static string EventScreenBlinkAllJson(string Name) { return $@"{EventScreenBlinkFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventScreenBlinkBackgroundImage(string Name) { return $@"{EventScreenBlinkFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventScreenBlinkEventAreaJson(string Name) { return $@"{EventScreenBlinkFolder(Name)}\{EventScreen.EventAreaJson}"; }

                        public static string EventDoubleInfoScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectMotorBike)}\EventDoubleInfoScreen"; }
                        public static string EventDoubleInfoScreenAllJson(string Name) { return $@"{EventDoubleInfoScreenFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventDoubleInfoScreenBackgroundImage(string Name) { return $@"{EventDoubleInfoScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventDoubleInfoScreenEventAreaJson(string Name) { return $@"{EventDoubleInfoScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }

                        public static string EventDoubleInfoScreenBlinkFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectMotorBike)}\EventDoubleInfoScreenBlink"; }
                        public static string EventDoubleInfoScreenBlinkAllJson(string Name) { return $@"{EventDoubleInfoScreenBlinkFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventDoubleInfoScreenBlinkBackgroundImage(string Name) { return $@"{EventDoubleInfoScreenBlinkFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventDoubleInfoScreenBlinkEventAreaJson(string Name) { return $@"{EventDoubleInfoScreenBlinkFolder(Name)}\{EventScreen.EventAreaJson}"; }

                        public static string AfterSignPictureFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectMotorBike)}\AfterSignPicture"; }
                        public static string AfterSignPictureInfoJson(string Name) { return $@"{AfterSignPictureFolder(Name)}\AfterSignPictureInfo.json"; }

                    }

                    public static class DeveloperTest
                    {
                        public static string ResultFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectCar)}\Result"; }
                        public static string EventScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectCar)}\EventScreen"; }
                        public static string EventScreenAllJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.AllJson}"; }
                        public static string EventScreenBackgroundImage(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                        public static string EventScreenEventAreaJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }
                    }

                    //public static class DetectMotorBikeSpeed
                    //{
                    //    public static string ResultFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectMotorBikeSpeed)}\Result"; }
                    //    public static string EventScreenFolder(string Name) { return $@"{Folder(Name, Data.RequestInfo.EventCodeType.DetectMotorBikeSpeed)}\EventScreen"; }
                    //    public static string EventScreenAllJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.AllJson}"; }
                    //    public static string EventScreenBackgroundImage(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.BackgroundImage}"; }
                    //    public static string EventScreenEventAreaJson(string Name) { return $@"{EventScreenFolder(Name)}\{EventScreen.EventAreaJson}"; }
                    //}

                    public static class EventScreen
                    {
                        public static readonly string AllJson = "AllJson.json";
                        public static readonly string BackgroundImage = "Background.png";
                        public static readonly string EventAreaJson = "EventArea.json";
                    }
                }
            }
        }

        public static void ConfirmAndCreateFolder(string Path)
        {
            if (Directory.Exists(Path) == false)
                Directory.CreateDirectory(Path);
        }

        public static void ConfirmAndDeleteFolder(string Path)
        {
            if (Directory.Exists(Path))
                Directory.Delete(Path, true);
        }

        public static void ConfirmAndCreateFile(string Path)
        {

            try
            {
                using (var stream = new FileStream(Path, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    using (var writer = new StreamWriter(stream))
                    {
                        writer.Write("");
                    }
                }

                //IsSuccess = true;
            }
            catch (Exception ex)
            {
                //IsSuccess = false;
            }

            //return IsSuccess;
        }

        public static void ConfirmAndDeleteFile(string Path)
        {
            if (File.Exists(Path))
                File.Delete(Path);
        }

        public static bool WriteNewFile(string FilePath, string Write)
        {
            bool IsSuccess = false;


            try
            {
                using (var stream = new FileStream(FilePath, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    using (var writer = new StreamWriter(stream))
                    {
                        writer.Write(Write);
                    }
                }

                IsSuccess = true;
            }
            catch(Exception ex)
            {
                IsSuccess = false;
            }

            return IsSuccess;
        }

        public static bool WriteNewFile(string FilePath, MemoryStream Write)
        {
            bool IsSuccess = false;

            try
            {
                using (var stream = new FileStream(FilePath, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    Write.WriteTo(stream);
                }

                IsSuccess = true;
            }
            catch
            {
                IsSuccess = false;
            }

            return IsSuccess;
        }
    }

    public class GlobalVariable
    {
        #region [ Singleton ]

        private static GlobalVariable _Instance;
        private static readonly object locker = new object();

        public static GlobalVariable Instance()
        {
            lock (locker)
            {
                if (_Instance == null)
                    _Instance = new GlobalVariable();

                return _Instance;
            }
        }
        #endregion

        #region [ Prop ]

        private DatabaseInfo _DBInfo;
        public DatabaseInfo DBInfo
        {
            get { return (this._DBInfo) ?? (this._DBInfo = new DatabaseInfo()); }
        }

        SystemInfo _SysInfo;
        public SystemInfo SysInfo
        {
            get { return (this._SysInfo) ?? (this._SysInfo = new SystemInfo()); }
        }

        public bool UseUploadDBStatus { get; set; } = false;

        private ObservableCollection<ServerInfo> _ServerInfos;
        public ObservableCollection<ServerInfo> ServerInfos
        {
            get { return (this._ServerInfos) ?? (this._ServerInfos = new ObservableCollection<ServerInfo>()); }
        }

        private ObservableCollection<ScreenInfo> _ScreenInfos;
        public ObservableCollection<ScreenInfo> ScreenInfos
        {
            get { return (this._ScreenInfos) ?? (this._ScreenInfos = new ObservableCollection<ScreenInfo>()); }
        }

        private List<UploadStatusInfo> _UploadStatusInfos = null;
        public List<UploadStatusInfo> UploadStatusInfos
        {
            get { return _UploadStatusInfos ?? (_UploadStatusInfos = new List<UploadStatusInfo>()); }
        }

        //private ObservableCollection<EventScreen> _EventScreenInfos;
        //public ObservableCollection<EventScreen> EventScreenInfos
        //{
        //    get { return (this._EventScreenInfos) ?? (this._EventScreenInfos = new ObservableCollection<EventScreen>()); }
        //}

        #endregion

        #region [ Func ]

        public bool CheckDuplicatedServer(string name)
        {
            bool UseOK = false;

            UseOK = ServerInfos.FirstOrDefault(x => x.Name == name) == null ? true : false;

            return UseOK;
        }

        public bool CheckDuplicatedScreen(string name)
        {
            bool UseOK = false;

            UseOK = ScreenInfos.FirstOrDefault(x => x.Name == name) == null ? true : false;

            return UseOK;
        }

        //public bool CheckDuplicatedEventScreen(string name)
        //{
        //    bool UseOK = false;

        //    UseOK = EventScreenInfos.FirstOrDefault(x => x.Name == name) == null ? true : false;

        //    return UseOK;
        //}

        void ConfirmFolderExist()
        {
            PathInfo.Root.ConfirmRootDatas();

        }      

       

        public void LoadDatas()
        {
            LoadSystem();
            LoadScreen();
            LoadServer();
            LoadOptionSystem();
        }

        public void LoadSystem()
        {
            SysInfo.Load();


        }

        public void LoadServer()
        {
            DirectoryInfo ServersDir = new DirectoryInfo(PathInfo.Root.RootServer.Folder);

            foreach (DirectoryInfo serverdir in ServersDir.GetDirectories())
            {
                string jsonstr = File.ReadAllText(PathInfo.Root.Server.ServerInfoJson(serverdir.Name));
                ServerInfo serverinfo = JsonConvert.DeserializeObject<ServerInfo>(jsonstr);
                ServerInfos.Add(serverinfo);
            }
        }

        public void LoadScreen()
        {
            DirectoryInfo ServersDir = new DirectoryInfo(PathInfo.Root.RootScreen.Folder);

            foreach (DirectoryInfo screendir in ServersDir.GetDirectories())
            {
                string jsonstr = File.ReadAllText(PathInfo.Root.Screen.ScreenInfoJson(screendir.Name));
                ScreenInfo screeninfo = new ScreenInfo();
                screeninfo.LoadFiles(JObject.Parse(jsonstr));
                screeninfo.ViewBasicPicture.RestartRotation();
                ScreenInfos.Add(screeninfo);
            }
        }

        public void LoadOptionSystem()
        {
            // DB 상태 업데이트 관련 정보
            UseUploadDBStatus = bool.Parse(AppConfiguration.GetAppConfig("UseUploadDBStatus")) == null ? false : bool.Parse(AppConfiguration.GetAppConfig("UseUploadDBStatus"));
            if (UseUploadDBStatus)
            {
                DBInfo.LoadDBInfo();
                LoadUploadStatusInfo();
                StartPingProc();
            }
        }

        public void LoadUploadStatusInfo()
        {
            LogFile.WriteLog($"Load UploadStatusInfo Info ======> ");

            String strQuery = $"SELECT * FROM tb_device_info WHERE device_ip = '{IctSkCommon.Utils.IctSkUtils.GetMyIP()}';";

            String strCon = GlobalVariable.Instance().DBInfo.GetConnectString();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(strCon))
                {
                    conn.Open();

                    if (conn.State == System.Data.ConnectionState.Open)
                    {
                        MySqlCommand cmd = new MySqlCommand(strQuery, conn);
                        MySqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            string siteID = reader["site_id"].ToString();
                            string devId = reader["device_id"].ToString();

                            UploadStatusInfo uinfo = new UploadStatusInfo();

                            uinfo.SiteID = siteID;
                            uinfo.DevID = devId;

                            LogFile.WriteLog($"=> Site Name = {uinfo.SiteID}");

                            UploadStatusInfos.Add(uinfo);
                        }

                        reader.Close();

                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.WriteLog($"DB exception ==> {ex.Message}");
                return;
            }
        }

        #endregion

        public GlobalVariable()
        {

        }

        public void Init()
        {
            ConfirmFolderExist();

            //TestServer();
            //TestScreen();

            LoadDatas();
        }

        public void Deinit()
        {
            foreach (ServerInfo serverinfo in ServerInfos)
            {
                serverinfo.IsActivate = false;
            }

            StopPingProc();

            Environment.Exit(0);
        }

        void TestServer()
        {
            string ip = "192.168.219.40";

            ScreenInfo screen = new ScreenInfo($"화면 1", new ScreenRectangle(IctSkCommon.Display.Screen.Count() - 1, 0, 0, 288, 96));
            ScreenInfos.Add(screen);

            for (int i = 9000; i < 9010; i++)
            {
                ServerInfo svr = new ServerInfo($"포트 서비스 : {i}", ip, i);
                //svr.ServerScreenInfos.Add(new ServerInfo.ServerScreenInfo(screen) { IsActivate = true });
                svr.IsActivate = true;

                ServerInfos.Add(svr);
            }
        }

        void TestScreen()
        {
            for (int i = 0; i < 1; i++)
            {
                
            }
        }

        public static string GetCarTextString(string cartext)
        {
            string ret = "";

            try
            {
                ret = Encoding.Default.GetString(Convert.FromBase64String(cartext));
            }
            catch (Exception ex1)
            {
                try { ret = cartext; }
                catch (Exception ex2) { }
            }

            return ret;
        }


        #region [ Ping Thread ]

        bool IsContinuePingProc = false;
        public void StartPingProc()
        {
            IsContinuePingProc = true;
            Task.Run(() => PingProc());
        }

        public void StopPingProc()
        {
            IsContinuePingProc = false;
        }

        public async Task PingProc()
        {
            while (IsContinuePingProc)
            {
                try
                {
                    foreach (UploadStatusInfo sinfo in UploadStatusInfos)
                    {
                        sinfo.UpdatePingStatus();

                    }
                }
                catch (Exception ex)
                {
                    LogFile.WriteLog($"PingProc exception ==> {ex.Message}");
                }
                finally
                {
                    await Task.Delay(TimeSpan.FromMinutes(1));
                }

            }
        }

        #endregion
    }


}
