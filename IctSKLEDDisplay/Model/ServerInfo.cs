using IctSkCommon;
using IctSkCommon.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WatsonWebserver;

namespace IctSKLEDDisplay.Model
{
    public class ServerInfo : Notifier
    {
        #region [ Prop ]

        Server WebSvr = null;

        string IP = "";
        int Port = 0;

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        string _DefaultURL = "";
        public string DefaultURL
        {
            get { return _DefaultURL; }
            set { _DefaultURL = value; OnPropertyChanged("DefaultURL"); }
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

        #endregion

        void CreateServer()
        {
            WebSvr = new Server(IP, Port, false, HomeIndex);

            WebSvr.Start();

            DefaultURL = $"http://{IP}:{Port}";
            Msg = "서버 동작을 시작하였습니다.";
        }

        void DestroyServer()
        {
            if (WebSvr != null)
            {
                WebSvr.Stop();
                WebSvr.Dispose();
            }

            Msg = "서버 동작을 정지하였습니다.";
        }

        #endregion

        public void Init()
        {

        }

        public void Deinit()
        {
            IsActivate = false;
        }

        public ServerInfo(string name, string ip, int port)
        {
            Name = name;
            IP = ip;
            Port = port;
        }

        
    }
}
