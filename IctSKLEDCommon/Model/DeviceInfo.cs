using IctSkCommon;
using IctSkCommon.Client;
using IctSkCommon.LED;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
                set
                {
                    _Group = value;
                    GroupID = _Group.ID;
                    OnPropertyChanged("Group");
                }
            }

            SiteInfo _Site = null;
            [JsonIgnore]
            public SiteInfo Site
            {
                get { return _Site; }
                set
                {
                    _Site = value;
                    SiteID = _Site.ID;
                    OnPropertyChanged("Site");
                }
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

            [JsonIgnore]
            public DBType DType
            {
                get { return Site.DType; }
            }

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

            List<string> _SignsName = new List<string>();
            [JsonIgnore]
            public List<string> SignsName
            {
                get { return _SignsName; }
                set { _SignsName = value; OnPropertyChanged("SignsName"); }
            }

            [JsonIgnore]
            public string SignsNameStr
            {
                get
                {
                    string Names = "";

                    try
                    {
                        foreach (string name in SignsName)
                        {
                            Names += $"{name} -> ";
                        }

                        Names = Names.Substring(0, Names.Length - 4);
                    }
                    catch
                    {
                        Names = "";
                    }

                    

                    return Names;
                }
                set { }
            }

            #endregion

            #region [ Func ]

            #region [ PingState Thread ]

            DateTime ThreadPingStateLastStart = DateTime.Now;

            public void StartCheckPing()
            {
                
                Task t = Task.Run(() => CheckPing());

            }

            public void StopCheckPing()
            {
                ThreadPingStateLastStart = DateTime.Now;
            }

            public void RestartCheckPing()
            {
                StopCheckPing();
                StartCheckPing();
            }

            async void CheckPing()
            {
                DateTime CurrentThreadStartTime = DateTime.Now;
                await Task.Delay(TimeSpan.FromSeconds(5));

                while (DateTime.Compare(ThreadPingStateLastStart, CurrentThreadStartTime) <= 0)
                {
                    //try
                    //{
                    //    TcpClient client = new TcpClient();
                    //    IAsyncResult result = client.BeginConnect(IP, Port, null, null);

                    //    //Console.WriteLine($"{IP}:{Port} Testting Start");

                    //    bool IsSuccess = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(5),);

                    //    if (IsSuccess)
                    //        PingSt = PingState.Success;
                    //    else
                    //        PingSt = PingState.Fail;

                    //}
                    //catch(Exception ex)
                    //{
                    //    PingSt = PingState.Fail;
                    //}

                    if (ConnectTest(IP, Port, TimeSpan.FromSeconds(5)))
                    {
                        PingSt = PingState.Success;
                    }
                    else
                    {
                        PingSt = PingState.Fail;
                    }

                    

                    await Task.Delay(TimeSpan.FromSeconds(5));
                    //Thread.Sleep(TimeSpan.FromSeconds(2));
                }
            }

            static bool ConnectTest(string ip, int port, TimeSpan Wait)
            {
                bool result = false;

                Socket socket = null;

                try
                {
                    socket = new Socket(
                        AddressFamily.InterNetwork,
                        SocketType.Stream,
                        ProtocolType.Tcp
                        );

                    socket.SetSocketOption(
                        SocketOptionLevel.Socket,
                        SocketOptionName.DontLinger,
                        false
                        );

                    IAsyncResult ret = socket.BeginConnect(ip, port, null, null);
                    result = ret.AsyncWaitHandle.WaitOne(Wait, true);
                }
                catch { }
                finally
                {
                    if (socket != null)
                    {
                        socket.Close();
                    }
                }

                return result;
            }

            #endregion

            #region [ ProgramState Thread ]

            DateTime ThreadProgramStateLastStart = DateTime.Now;

            public void StartCheckProgram()
            {

                Task t = Task.Run(() => CheckProgram());

            }

            public void StopCheckProgram()
            {
                ThreadProgramStateLastStart = DateTime.Now;
            }

            public void RestartCheckProgram()
            {
                StopCheckProgram();
                StartCheckProgram();
            }

            async void CheckProgram()
            {
                DateTime CurrentThreadStartTime = DateTime.Now;
                await Task.Delay(TimeSpan.FromMinutes(1));

                while (DateTime.Compare(ThreadProgramStateLastStart, CurrentThreadStartTime) <= 0)
                {
                    try
                    {
                        JObject ReqJson = new JObject();
                        ReqJson[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDDisplay.Code.CheckProgram}";
                        WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(PCLED.RequestInfo.ToLEDDisplay.ControlURL(IP, Port), ReqJson);

                        if (!Res.IsSuccess)
                        {
                            ProgramSt = ProgramState.Fail;
                        }
                        else
                        {
                            JObject ResJson = JObject.Parse(Res.Response);

                            if (ResJson[PCLED.ResponseInfo.FromLEDDisplay.JsonKey.ResultCode].ToString() ==
                                $"{(int)PCLED.ResponseInfo.FromLEDDisplay.Code.Success}")
                            {
                                ProgramSt = ProgramState.Success;
                            }
                            else
                            {
                                ProgramSt = ProgramState.Fail;
                            }
                        }

                        

                    }
                    catch (Exception ex)
                    {
                        ProgramSt = ProgramState.Fail;
                    }

                    await Task.Delay(TimeSpan.FromMinutes(1));
                    //Thread.Sleep(TimeSpan.FromSeconds(2));
                }
            }

            #endregion

            public void StartCheck()
            {
                RestartCheckPing();
                RestartCheckProgram();
            }

            public void StopCheck()
            {
                StopCheckPing();
                StopCheckProgram();
            }

            void InitUI()
            {
                StartCheck();
            }

            #endregion

            public void Init()
            {
                InitUI();
            }

            public void Deinit()
            {
                StopCheckPing();
                StopCheckProgram();
            }

            public DeviceInfo()
            {
                // 다른 프로젝트 공용이기 때문에 이곳은 비워놓는다.
            }

        }
    }
}
