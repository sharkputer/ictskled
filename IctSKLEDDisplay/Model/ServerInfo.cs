using IctSkCommon;
using IctSkCommon.Utils;
using IctSKLEDDisplay.Model.EventInfo;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WatsonWebserver;

namespace IctSKLEDDisplay.Model
{
    public class ServerInfo : Notifier
    {
        #region [ Prop ]

        Server WebSvr = null;

        public string IP = "";
        public int Port = 0;

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        [JsonIgnore]
        public string DefaultURL
        {
            get { return $"http://{IP}:{Port}"; }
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
                    CreateServer();
                }
                else
                {
                    DestroyServer();
                }

                OnPropertyChanged("IsActivate");
            }
        }

        string _Msg = "준비중";
        public string Msg
        {
            get { return _Msg; }
            set { _Msg = value; OnPropertyChanged("Msg"); }
        }

        ObservableCollection<ServerScreenInfo> _ServerScreenInfos = new ObservableCollection<ServerScreenInfo>();
        public ObservableCollection<ServerScreenInfo> ServerScreenInfos
        {
            get
            {
                ObservableCollection<ServerScreenInfo> Temp = new ObservableCollection<ServerScreenInfo>();

                foreach (ScreenInfo screen in GlobalVariable.Instance().ScreenInfos)
                {
                    ServerScreenInfo ssinfo = new ServerScreenInfo();
                    ssinfo.Screen = screen;
                    ssinfo.IsActivate = _ServerScreenInfos.FirstOrDefault(x => x.Screen == screen)?.IsActivate ?? false;
                    Temp.Add(ssinfo);
                }

                _ServerScreenInfos = Temp;

                return _ServerScreenInfos;
            }
            set { _ServerScreenInfos = value; OnPropertyChanged("ServerScreenInfos"); }
        }

        public class ServerScreenInfo : Notifier
        {
            #region [ Prop ]

            ScreenInfo _Screen = null;
            [JsonIgnore]
            public ScreenInfo Screen
            {
                get { return _Screen; }
                set { _Screen = value; OnPropertyChanged("Screen"); }
            }

            public string ScreenName
            {
                get { return Screen.Name; }
                set { Screen = GlobalVariable.Instance().ScreenInfos.First(x => x.Name == value); }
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

                    }
                    else
                    {

                    }

                    OnPropertyChanged("IsActivate");
                }
            }

            #endregion

            //public ServerScreenInfo(ScreenInfo Screen)
            //{
            //    this.Screen = Screen;
            //}
        }

        ObservableCollection<EventState> _EventStates = new ObservableCollection<EventState>();
        public ObservableCollection<EventState> EventStates
        {
            get { return _EventStates; }
            set { _EventStates = value; OnPropertyChanged("EventStates"); }
        }

        public class EventState : Notifier
        {
            EventInfo.Data.RequestInfo.EventCodeType _EventCode = EventInfo.Data.RequestInfo.EventCodeType.None;
            public EventInfo.Data.RequestInfo.EventCodeType EventCode
            {
                get { return _EventCode; }
                set { _EventCode = value; OnPropertyChanged("EventCode"); }
            }

            bool _IsActivate = false;
            public bool IsActivate
            {
                get { return _IsActivate; }
                set { _IsActivate = value; OnPropertyChanged("IsActivate"); }
            }
        }

        #endregion

        #region [ Evt ]

        

        #endregion

        #region [ Web ]

        #region [ Req ] 

        static async Task HomeIndex(HttpContext ctx)
        {
            LogFile.WriteLog($"Request to {ctx.Request.Url} Default", $"Request");
            ctx.Response.StatusCode = 200;
            ctx.Response.StatusDescription = "OK";

            string Name = System.Diagnostics.Process.GetCurrentProcess().ProcessName;
            await ctx.Response.Send($"{Name} is running !!!!");
        }

        async Task ReqLED(HttpContext ctx)
        {
            string Request = ctx.Request.DataAsString;
            string Response = "";
            try
            {
                EventInfo.Data data = new EventInfo.Data(Request, EventStates.ToList());
                Response = data.Response.ToString();

                if (data.ReqConfirm == EventInfo.Data.RequestConfirmType.Success)
                {
                    foreach (ServerScreenInfo SSInfo in ServerScreenInfos)
                    {
                        if (SSInfo.IsActivate &&
                            SSInfo.Screen.IsActivate)
                            SSInfo.Screen.EventDataQueue.Enqueue(data);
                    }
                }
            }
            catch (Exception ex)
            {
                LogFile.WriteLog($"ReqLED\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}\n(Request)\n{Request}", $"WebServer({IP}:{Port})");
                return;
            }
            finally
            {
                ctx.Response.StatusCode = 200;
                ctx.Response.StatusDescription = "OK";
                await ctx.Response.Send(Response);
            }
        }

        #endregion

        void CreateServer()
        {
            WebSvr = new Server(IP, Port, false, HomeIndex);
            WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/(.*)$"), ReqLED);

            WebSvr.Start();

            Msg = "서버 동작을 시작하였습니다.";
        }

        void DestroyServer()
        {
            if (WebSvr != null)
            {
                WebSvr.Stop();
                WebSvr.Dispose();
                WebSvr = null;
            }

            Msg = "서버 동작을 정지하였습니다.";
        }

        #endregion

        #region [ Func ]

        public void CreateDatas()
        {
            PathInfo.ConfirmAndCreateFolder(PathInfo.Root.Server.Folder(Name));
            PathInfo.ConfirmAndCreateFile(PathInfo.Root.Server.ServerInfoJson(Name));

            SaveInfoJson();
        }

        public void SaveAll()
        {
            SaveInfoJson();
        }

        void SaveInfoJson()
        {
            string Json = JsonConvert.SerializeObject(this, Formatting.Indented);
            PathInfo.WriteNewFile(PathInfo.Root.Server.ServerInfoJson(Name), Json);
        }

        public void RemoveAll()
        {
            Deinit();

            PathInfo.ConfirmAndDeleteFolder(PathInfo.Root.Server.Folder(Name));
        }

        #endregion

        void Init()
        {
            foreach (Data.RequestInfo.EventCodeType EventCode in Enum.GetValues(typeof(Data.RequestInfo.EventCodeType)))
            {
                string Name = Data.RequestInfo.GetEventCodeToName(EventCode);

                if (Name != null)
                    EventStates.Add(new EventState() { EventCode = EventCode, IsActivate = true });
            }
        }

        void Deinit()
        {
            IsActivate = false;
        }

        public ServerInfo(string name, string ip, int port)
        {
            Name = name;
            IP = ip;
            Port = port;

            Init();
        }

        
    }
}
