using IctSkCommon;
using IctSkCommon.Utils;
using IctSKLEDCommon;
using IctSKLEDCommon.Model;
using IctSKLEDCommon.Model.Device;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WatsonWebserver;

namespace IctSKLEDServer.Model
{
    public class SystemInfo : Notifier
    {
        #region [ Class ]

        public class MainServerInfo : Notifier
        {

            #region [ Prop ]

            Server WebSvr = null;

            SystemInfo SysInfo = null;

            RelayServerInfo RelayServer = null;

            public string IP = "127.0.0.1";
            public int Port = 8000;

            bool _IsActivate = false;
            public bool IsActivate
            {
                get { return _IsActivate; }
                set
                {
                    _IsActivate = value;

                    if (SysInfo.IsActivate)
                    {
                        if (_IsActivate)
                        {
                            RestartServer();
                        }
                        else
                        {
                            DestroyServer();
                        }
                    }
                    else
                        DestroyServer();
                    
                }
            }



            #endregion

            #region [ Web ]

            #region [ Req ]

            static string ReqControl_GetGroup()
            {
                DatabaseInfo.SqlData sqldata = GlobalVariable.Instance().DBInfo_LED.ExcuteQuery(QueryStr.LED_DB.GetGroup);

                if (sqldata.Data == null)
                {
                    throw new Exception("DB Exception");
                }

                JArray GroupArray = new JArray();

                for (int i = 0; i < sqldata.RowCount; i++)
                {
                    GroupInfo ginfo = new GroupInfo();
                    ginfo.ID = sqldata.Data[QueryStr.CommonColumnName.Group_ID][i];
                    ginfo.Name = sqldata.Data[QueryStr.CommonColumnName.Group_Name][i];
                    ginfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    ginfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);

                    GroupArray.Add(JObject.Parse(JsonConvert.SerializeObject(ginfo)));
                }

                JObject Json = ResponseInfo.FromLEDServer.ResControl.GetResult(ResponseInfo.FromLEDServer.ResControl.Code.Success);
                Json[ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = GroupArray;

                return Json.ToString();
            }

            static  string ReqControl_GetIlligalParkingDevice()
            {
                DatabaseInfo.SqlData groupdata = GlobalVariable.Instance().DBInfo_LED.ExcuteQuery(QueryStr.LED_DB.GetIlligalParkingGroupIDs);

                if (groupdata.Data == null)
                {
                    throw new Exception("DB Group Exception");
                }

                Dictionary<string, int> GroupDictionary = new Dictionary<string, int>();

                for (int i = 0; i < groupdata.RowCount; i++)
                {
                    GroupDictionary[groupdata.Data[QueryStr.CommonColumnName.Device_ID][i]] = int.Parse(groupdata.Data[QueryStr.CommonColumnName.Group_ID][i]);
                }

                DatabaseInfo.SqlData sqldata = GlobalVariable.Instance().DBInfo_IlligalParking.ExcuteQuery(QueryStr.IlligalParking_DB.GetDevice);

                if (sqldata.Data == null)
                {
                    throw new Exception("DB LED Exception");
                }

                JArray DeviceArray = new JArray();

                for (int i = 0; i < sqldata.RowCount; i++)
                {
                    DeviceInfo dinfo = new DeviceInfo();
                    dinfo.ID = sqldata.Data[QueryStr.CommonColumnName.Device_ID][i];
                    dinfo.SiteID = sqldata.Data[QueryStr.CommonColumnName.Site_ID][i];
                    dinfo.GroupID = GroupDictionary.ContainsKey($"I_{dinfo.ID}") ? GroupDictionary[$"I_{dinfo.ID}"].ToString() : "";
                    dinfo.Name = sqldata.Data[QueryStr.CommonColumnName.Device_Name][i];
                    dinfo.IP = sqldata.Data[QueryStr.CommonColumnName.Device_IP][i];
                    dinfo.Port = int.Parse(sqldata.Data[QueryStr.CommonColumnName.Device_Port][i]);
                    dinfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    dinfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);
                    dinfo.DType = IctSKLEDCommon.Model.DBType.IlligalParking;

                    DeviceArray.Add(JObject.Parse(JsonConvert.SerializeObject(dinfo)));
                }

                JObject Json = ResponseInfo.FromLEDServer.ResControl.GetResult(ResponseInfo.FromLEDServer.ResControl.Code.Success);
                Json[ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = DeviceArray;

                return Json.ToString();
            }

            static string ReqControl_GetIlligalParkingSite()
            {
                DatabaseInfo.SqlData sqldata = GlobalVariable.Instance().DBInfo_IlligalParking.ExcuteQuery(QueryStr.IlligalParking_DB.GetSite);

                if (sqldata.Data == null)
                {
                    throw new Exception("DB Exception");
                }

                JArray SiteArray = new JArray();

                for (int i = 0; i < sqldata.RowCount; i++)
                {
                    SiteInfo sinfo = new SiteInfo();
                    sinfo.ID = sqldata.Data[QueryStr.CommonColumnName.Site_ID][i];
                    sinfo.Name = sqldata.Data[QueryStr.CommonColumnName.Site_Name][i];
                    sinfo.Addr = sqldata.Data[QueryStr.CommonColumnName.Site_Addr][i];
                    sinfo.AddrOld = sqldata.Data[QueryStr.CommonColumnName.Site_Addr_Old][i];
                    sinfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    sinfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);
                    sinfo.DType = IctSKLEDCommon.Model.DBType.IlligalParking;

                    SiteArray.Add(JObject.Parse(JsonConvert.SerializeObject(sinfo)));
                }

                JObject Json = ResponseInfo.FromLEDServer.ResControl.GetResult(ResponseInfo.FromLEDServer.ResControl.Code.Success);
                Json[ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = SiteArray;

                return Json.ToString();
            }

            static string ReqControl_GetSmartPlatformDevice()
            {
                DatabaseInfo.SqlData groupdata = GlobalVariable.Instance().DBInfo_LED.ExcuteQuery(QueryStr.LED_DB.GetSmartPlatformGroupIDs);

                if (groupdata.Data == null)
                {
                    throw new Exception("DB Group Exception");
                }

                Dictionary<string, int> GroupDictionary = new Dictionary<string, int>();

                for (int i = 0; i < groupdata.RowCount; i++)
                {
                    GroupDictionary[groupdata.Data[QueryStr.CommonColumnName.Device_ID][i]] = int.Parse(groupdata.Data[QueryStr.CommonColumnName.Group_ID][i]);
                }

                DatabaseInfo.SqlData sqldata = GlobalVariable.Instance().DBInfo_Smartplatform.ExcuteQuery(QueryStr.Smartplatform_DB.GetDevice);

                if (sqldata.Data == null)
                {
                    throw new Exception("DB Exception");
                }

                JArray DeviceArray = new JArray();

                for (int i = 0; i < sqldata.RowCount; i++)
                {
                    DeviceInfo dinfo = new DeviceInfo();
                    dinfo.ID = sqldata.Data[QueryStr.CommonColumnName.Device_ID][i];
                    dinfo.SiteID = sqldata.Data[QueryStr.CommonColumnName.Site_ID][i];
                    dinfo.GroupID = GroupDictionary.ContainsKey($"S_{dinfo.ID}") ? GroupDictionary[$"S_{dinfo.ID}"].ToString() : "";
                    dinfo.Name = sqldata.Data[QueryStr.CommonColumnName.Device_Name][i];
                    dinfo.IP = sqldata.Data[QueryStr.CommonColumnName.Device_IP][i];
                    dinfo.Port = int.Parse(sqldata.Data[QueryStr.CommonColumnName.Device_Port][i]);
                    dinfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    dinfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);
                    dinfo.DType = IctSKLEDCommon.Model.DBType.SmartPlatform;

                    DeviceArray.Add(JObject.Parse(JsonConvert.SerializeObject(dinfo)));
                }

                JObject Json = ResponseInfo.FromLEDServer.ResControl.GetResult(ResponseInfo.FromLEDServer.ResControl.Code.Success);
                Json[ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = DeviceArray;

                return Json.ToString();
            }

            static string ReqControl_GetSmartPlatformSite()
            {
                DatabaseInfo.SqlData sqldata = GlobalVariable.Instance().DBInfo_Smartplatform.ExcuteQuery(QueryStr.Smartplatform_DB.GetSite);

                if (sqldata.Data == null)
                {
                    throw new Exception("DB Exception");
                }

                JArray SiteArray = new JArray();

                for (int i = 0; i < sqldata.RowCount; i++)
                {
                    SiteInfo sinfo = new SiteInfo();
                    sinfo.ID = sqldata.Data[QueryStr.CommonColumnName.Site_ID][i];
                    sinfo.Name = sqldata.Data[QueryStr.CommonColumnName.Site_Name][i];
                    sinfo.Addr = sqldata.Data[QueryStr.CommonColumnName.Site_Addr][i];
                    sinfo.AddrOld = sqldata.Data[QueryStr.CommonColumnName.Site_Addr_Old][i];
                    sinfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    sinfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);
                    sinfo.DType = IctSKLEDCommon.Model.DBType.SmartPlatform;

                    SiteArray.Add(JObject.Parse(JsonConvert.SerializeObject(sinfo)));
                }

                JObject Json = ResponseInfo.FromLEDServer.ResControl.GetResult(ResponseInfo.FromLEDServer.ResControl.Code.Success);
                Json[ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = SiteArray;

                return Json.ToString();
            }

            static async Task HomeIndex(HttpContext ctx)
            {
                LogFile.WriteLog($"Request to {ctx.Request.Url} Default", $"Request");
                ctx.Response.StatusCode = 200;
                ctx.Response.StatusDescription = "OK";

                string Name = System.Diagnostics.Process.GetCurrentProcess().ProcessName;
                await ctx.Response.Send($"(Default URL) {Name} is running !!!!");
            }

            async Task ReqControl(HttpContext ctx)
            {
                string Request = ctx.Request.DataAsString;
                string Response = "ReqControl";
                try
                {
                    JObject JReq = JObject.Parse(Request);

                    switch (RequestInfo.ToLEDServer.GetCode(JReq[RequestInfo.ToLEDServer.JsonKey.Code].ToString()))
                    {
                        case RequestInfo.ToLEDServer.Code.GetIlligalParkingDevice:
                            {
                            Response = ReqControl_GetIlligalParkingDevice();
                            break;
                        }
                        case RequestInfo.ToLEDServer.Code.GetIlligalParkingSite:
                            {
                            Response = ReqControl_GetIlligalParkingSite();
                            break;
                        }
                        case RequestInfo.ToLEDServer.Code.GetSmartPlatformDevice:
                            {
                            Response = ReqControl_GetSmartPlatformDevice();
                            break;
                        }
                        case RequestInfo.ToLEDServer.Code.GetSmartPlatformSite:
                            {
                            Response = ReqControl_GetSmartPlatformSite();
                            break;
                        }
                        case RequestInfo.ToLEDServer.Code.GetGroup:
                            {
                            Response = ReqControl_GetGroup();
                            break;
                        }
                        case RequestInfo.ToLEDServer.Code.NonMatch:
                            {
                            Response = ResponseInfo.FromLEDServer.ResControl.GetResult(ResponseInfo.FromLEDServer.ResControl.Code.NonMatchCode).ToString();
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Response = ResponseInfo.FromLEDServer.ResControl.GetResult(ResponseInfo.FromLEDServer.ResControl.Code.RequestError, ex).ToString();

                    LogFile.WriteLog($"ReqControl\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}\n(Request)\n{Request}");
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
                WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/ReqControl(.*)$"), ReqControl);

                if (RelayServer.IsEqualMainServer) 
                    WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/ReqRelay(.*)$"), RelayServerInfo.ReqRelay);

                WebSvr.Start();
            }

            void DestroyServer()
            {
                if (WebSvr != null)
                {
                    WebSvr.Stop();
                    WebSvr.Dispose();
                    WebSvr = null;
                }
            }

            void RestartServer()
            {
                DestroyServer();
                CreateServer();
            }

            #endregion

            #region [ Func ]

            public JObject Serialize()
            {
                JObject Json = new JObject();

                Json["IP"] = IP.ToString();
                Json["Port"] = Port.ToString();
                Json["IsActivate"] = IsActivate.ToString();

                return Json;
            }

            public void Deserialize(JObject Json)
            {
                IP = Json["IP"].ToString();
                Port = int.Parse(Json["Port"].ToString());
                IsActivate = bool.Parse(Json["IsActivate"].ToString());
            }

            #endregion

            public MainServerInfo(SystemInfo sysinfo, RelayServerInfo relayserver)
            {
                SysInfo = sysinfo;
                RelayServer = relayserver;
            }

        }

        public class RelayServerInfo : Notifier
        {

            #region [ Prop ]

            Server WebSvr = null;

            SystemInfo SysInfo = null;

            bool _IsActivate = false;
            public bool IsActivate
            {
                get { return _IsActivate; }
                set
                {
                    _IsActivate = value;

                    if (SysInfo.IsActivate)
                    {
                        if (_IsActivate)
                        {
                            RestartServer();
                        }
                        else
                        {
                            DestroyServer();
                        }
                    }
                    else
                        DestroyServer();
                }
            }

            public bool IsEqualMainServer = false;

            public string IP = "127.0.0.1";
            public int Port = 8500;

            #endregion

            #region [ Web ]

            #region [ Req ]

            static async Task HomeIndex(HttpContext ctx)
            {
                LogFile.WriteLog($"Request to {ctx.Request.Url} Default", $"Request");
                ctx.Response.StatusCode = 200;
                ctx.Response.StatusDescription = "OK";

                string Name = System.Diagnostics.Process.GetCurrentProcess().ProcessName;
                await ctx.Response.Send($"(Default URL) {Name} is running !!!!");
            }

            public static async Task ReqRelay(HttpContext ctx)
            {
                string Request = ctx.Request.DataAsString;
                string Response = "ReqRelay";
                try
                {
                    Task t = Task.Run(() => DoRelay(JObject.Parse(Request)));
                }
                catch (Exception ex)
                {
                    LogFile.WriteLog($"ReqRelay\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}\n(Request)\n{Request}");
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
                if (!IsEqualMainServer)
                {
                    WebSvr = new Server(IP, Port, false, HomeIndex);
                    WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/ReqRelay(.*)$"), ReqRelay);

                    WebSvr.Start();
                }
            }

            void DestroyServer()
            {
                if (WebSvr != null)
                {
                    WebSvr.Stop();
                    WebSvr.Dispose();
                    WebSvr = null;
                }
            }

            void RestartServer()
            {
                DestroyServer();
                CreateServer();
            }

            #endregion

            #region [ Func ]

            public static void DoRelay(JObject Json)
            {
                try
                {
                    string url = Json["url"].ToString();

                    string data = Json["data"].ToString();
                    data = data.Replace("'", "\"");

                    string responsestr = "";

                    WebRequest request = WebRequest.Create(url);
                    request.Timeout = 3000;
                    request.Method = "POST";
                    request.ContentType = "application/json";

                    using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
                    {
                        writer.Write(data);
                        writer.Flush();
                    }

                    using (WebResponse response = request.GetResponse())
                    using (Stream dataStream = response.GetResponseStream())
                    using (StreamReader reader = new StreamReader(dataStream))
                    {
                        responsestr = reader.ReadToEnd();


                    }

                    LogFile.WriteLog($"DoRelay Success\nUrl : {url}\nResponse : {responsestr}");
                }
                catch (Exception ex)
                {
                    LogFile.WriteLog($"DoRelay Fail\nUrl : {(Json.ContainsKey("url") ? Json["url"].ToString() : "Null")}\nError : {ex.Message}");

                    return;
                }

            }

            public JObject Serialize()
            {
                JObject Json = new JObject();

                Json["IP"] = IP.ToString();
                Json["Port"] = Port.ToString();
                Json["IsEqualMainServer"] = IsEqualMainServer.ToString();
                Json["IsActivate"] = IsActivate.ToString();

                return Json;
            }

            public void Deserialize(JObject Json)
            {
                IP = Json["IP"].ToString();
                Port = int.Parse(Json["Port"].ToString());
                IsEqualMainServer = bool.Parse(Json["IsEqualMainServer"].ToString());
                IsActivate = bool.Parse(Json["IsActivate"].ToString());
            }

            #endregion

            public RelayServerInfo(SystemInfo sysinfo)
            {
                SysInfo = sysinfo;
            }

        }

        #endregion

        #region [ Prop ]

        public MainServerInfo MainServer = null;
        public RelayServerInfo RelayServer = null;

        bool _IsActivate = false;
        public bool IsActivate
        {
            get { return _IsActivate; }
            set
            {
                _IsActivate = value;

                if(_IsActivate)
                {
                    RelayServer.IsActivate = true;
                    MainServer.IsActivate = true;
                }
                else
                {
                    RelayServer.IsActivate = false;
                    MainServer.IsActivate = false;
                }

                OnPropertyChanged("IsActivate");
                Save();
            }
        }

        #endregion

        #region [ Func ]

        public void Load()
        {           
            RelayServer = new RelayServerInfo(this);
            MainServer = new MainServerInfo(this, RelayServer);

            if (File.Exists(PathInfo.Root.System.SystemInfoJson))
            {
                JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.System.SystemInfoJson));
               
                RelayServer.Deserialize(Json["RelayServer"] as JObject);
                MainServer.Deserialize(Json["MainServer"] as JObject);

                IsActivate = bool.Parse(Json["IsActivate"].ToString());
            }
            else
            {
                RelayServer.Port = GetNullPortInRange(RelayServer.IP, 8501, 9000);
                MainServer.Port = GetNullPortInRange(MainServer.IP, 8000, 8500);

                Save();
            }
        }

        public void Save()
        {
            JObject Json = new JObject();

            JObject MainServerJson = MainServer.Serialize();
            JObject RelayServerJson = RelayServer.Serialize();

            Json["MainServer"] = MainServerJson;
            Json["RelayServer"] = RelayServerJson;
            Json["IsActivate"] = IsActivate;

            File.WriteAllText(PathInfo.Root.System.SystemInfoJson, Json.ToString());
        }

        int GetNullPortInRange(string IP, int StartPort, int EndPort)
        {
            int Port = -1;

            for (int i = StartPort; i <= EndPort; i++)
            {
                if (IctSkCommon.Sys.Network.IsTcpPortAvailable(IP, i))
                {
                    Port = i;
                    break;
                }
            }

            return Port;
        }


        #endregion

        public SystemInfo()
        {

        }
    }
}
