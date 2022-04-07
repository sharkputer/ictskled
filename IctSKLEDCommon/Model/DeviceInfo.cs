using IctSkCommon;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IctSKLEDCommon.Model
{
    namespace Device
    {
        public enum PingState
        {
            None,
            Success,
            Fail,
        }

        public enum ProgramState
        {
            None,
            Success,
            Fail
        }

        public class DeviceInfo : Notifier
        {

            #region [ Prop ]

            GroupInfo _Group = null;
            [JsonIgnore]
            public GroupInfo Group
            {
                get { return _Group; }
                set { _Group = value; OnPropertyChanged("Group"); }
            }

            SiteInfo _Site = null;
            [JsonIgnore]
            public SiteInfo Site
            {
                get { return _Site; }
                set { _Site = value; OnPropertyChanged("Site"); }
            }

            string _ID = "";
            public string ID
            {
                get { return _ID; }
                set { _ID = value; OnPropertyChanged("ID"); }
            }

            public string SiteID = "";
            public string GroupID = "";

            string _Name = "";
            public string Name
            {
                get { return _Name; }
                set { _Name = value; OnPropertyChanged("Name"); }
            }

            string _IP = "";
            public string IP
            {
                get { return _IP; }
                set { _IP = value; OnPropertyChanged("IP"); }
            }

            int _Port = 0;
            public int Port
            {
                get { return _Port; }
                set { _Port = value; OnPropertyChanged("Port"); }
            }

            DateTime _RegDate = DateTime.Now;
            public DateTime RegDate
            {
                get { return _RegDate; }
                set { _RegDate = value; OnPropertyChanged("RegDate"); }
            }

            DateTime _ModDate = DateTime.Now;
            public DateTime ModDate
            {
                get { return _ModDate; }
                set { _ModDate = value; OnPropertyChanged("ModDate"); }
            }

            public DBType DType = DBType.None;

            PingState _PingSt = PingState.None;
            [JsonIgnore]
            public PingState PingSt
            {
                get { return _PingSt; }
                set { _PingSt = value; OnPropertyChanged("PingSt"); }
            }

            ProgramState _ProgramSt = ProgramState.None;
            [JsonIgnore]
            public ProgramState ProgramSt
            {
                get { return _ProgramSt; }
                set { _ProgramSt = value; OnPropertyChanged("ProgramSt"); }
            }

            #endregion

            #region [ Func ]

            #region [ PingState Thread ]

            DateTime ThreadPingStateLastStart = DateTime.Now;

            void StartCheckPing()
            {
                
                Task t = Task.Run(() => CheckPing());

            }

            void StopCheckPing()
            {
                ThreadPingStateLastStart = DateTime.Now;
            }

            void RestartCheckPing()
            {
                StopCheckPing();
                StartCheckPing();
            }

            async void CheckPing()
            {
                DateTime CurrentThreadStartTime = DateTime.Now;

                while (DateTime.Compare(ThreadPingStateLastStart, CurrentThreadStartTime) <= 0)
                {
                    try
                    {
                        TcpClient client = new TcpClient();
                        IAsyncResult result = client.BeginConnect(IP, Port, null, null);

                        //Console.WriteLine($"{IP}:{Port} Testting Start");

                        bool IsSuccess = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(2));

                        if (IsSuccess)
                            PingSt = PingState.Success;
                        else
                            PingSt = PingState.Fail;
                        
                    }
                    catch(Exception ex)
                    {
                        PingSt = PingState.Fail;
                    }

                    await Task.Delay(TimeSpan.FromSeconds(2));
                    //Thread.Sleep(TimeSpan.FromSeconds(2));
                }
            }

            #endregion

            #region [ ProgramState Thread ]



            #endregion

            void InitUI()
            {
                RestartCheckPing();
            }

            #endregion

            public void Init()
            {
                InitUI();
            }

            public void Deinit()
            {
                StopCheckPing();
            }

            public DeviceInfo()
            {
                // 다른 프로젝트 공용이기 때문에 이곳은 비워놓는다.
            }

        }
    }
}
