using IctSKLEDDisplay.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDDisplay
{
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

        #endregion

        public GlobalVariable()
        {

        }

        public void Init()
        {
            TestServer();
            TestScreen();
        }

        public void Deinit()
        {
            foreach (ServerInfo serverinfo in ServerInfos)
            {
                serverinfo.IsActivate = false;
            }

            Environment.Exit(0);
        }

        void TestServer()
        {
            string ip = "192.168.219.40";

            for (int i = 8000; i < 8010; i++)
            {
                ServerInfo svr = new ServerInfo($"포트 서비스 : {i}", ip, i);
                svr.IsActivate = true;

                ServerInfos.Add(svr);
            }
        }

        void TestScreen()
        {
            for (int i = 0; i < 10; i++)
            {
                ScreenInfo screen = new ScreenInfo($"화면 {i}", new ScreenRectangle(IctSkCommon.Display.Screen.Count() - 1, 100 + i, 100 + i, 100 + i, 100 + i));
                ScreenInfos.Add(screen);
            }
        }
    }


}
