using HttpMultipartParser;
using IctSkCommon;
using IctSkCommon.LED;
using IctSkCommon.Utils;
using IctSkCommon.Utils.ThreadSafe;
using IctSKLEDCommon;
using IctSKLEDCommon.Model;
using IctSKLEDCommon.Model.Device;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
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

            #region [ Account ]

            static string ReqControl_CheckAccount(UserInfo uinfo)
            {
                ObservableCollection<UserInfo_Server> UserInfos = GlobalVariable.Instance().UserInfos;

                UserInfo_Server MatchUserInfo = UserInfos.FirstOrDefault(x => x.ID == uinfo.ID);
                bool IsLogin = false;

                if (MatchUserInfo != null)
                    if (MatchUserInfo.PWD == uinfo.PWD)
                        IsLogin = true;
                    else
                        IsLogin = false;
                else
                    IsLogin = false;

                PCLED.ResponseInfo.FromLEDServer.ResControl.Code code = IsLogin ? PCLED.ResponseInfo.FromLEDServer.ResControl.Code.LoginSuccess : PCLED.ResponseInfo.FromLEDServer.ResControl.Code.LoginFail;
                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(code);

                if (IsLogin)
                    Json[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.UserInfo] = JsonConvert.SerializeObject(MatchUserInfo);

                return Json.ToString();
            }

            #endregion

            #region [ Get ]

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
                    //ginfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    //ginfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);

                    GroupArray.Add(JObject.Parse(JsonConvert.SerializeObject(ginfo)));
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                Json[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = GroupArray;

                return Json.ToString();
            }

            static string ReqControl_GetIlligalParkingDevice()
            {
                if (!QueryStr.IlligalParking_DB.IsUse)
                {
                    JArray DeviceArray_Empty = new JArray();
                    JObject Json_Empty = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                    Json_Empty[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = DeviceArray_Empty;

                    return Json_Empty.ToString();
                }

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
                    dinfo.GroupID = GroupDictionary.ContainsKey($"I_{dinfo.ID}") ? GroupDictionary[$"I_{dinfo.ID}"].ToString() : "0";
                    dinfo.Name = sqldata.Data[QueryStr.CommonColumnName.Device_Name][i];
                    dinfo.IP = sqldata.Data[QueryStr.CommonColumnName.Device_IP][i];
                    dinfo.Port = int.Parse(sqldata.Data[QueryStr.CommonColumnName.Device_Port][i]);
                    //dinfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    //dinfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);

                    DeviceArray.Add(JObject.Parse(JsonConvert.SerializeObject(dinfo)));
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                Json[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = DeviceArray;

                return Json.ToString();
            }

            static string ReqControl_GetIlligalParkingSite()
            {
                if (!QueryStr.IlligalParking_DB.IsUse)
                {
                    JArray DeviceArray_Empty = new JArray();
                    JObject Json_Empty = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                    Json_Empty[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = DeviceArray_Empty;

                    return Json_Empty.ToString();
                }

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
                    //sinfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    //sinfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);
                    sinfo.DType = IctSKLEDCommon.Model.DBType.IlligalParking;

                    SiteArray.Add(JObject.Parse(JsonConvert.SerializeObject(sinfo)));
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                Json[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = SiteArray;

                return Json.ToString();
            }

            static string ReqControl_GetSmartPlatformDevice()
            {
                if (!QueryStr.Smartplatform_DB.IsUse)
                {
                    JArray DeviceArray_Empty = new JArray();
                    JObject Json_Empty = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                    Json_Empty[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = DeviceArray_Empty;

                    return Json_Empty.ToString();
                }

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
                    dinfo.GroupID = GroupDictionary.ContainsKey($"S_{dinfo.ID}") ? GroupDictionary[$"S_{dinfo.ID}"].ToString() : "0";
                    dinfo.Name = sqldata.Data[QueryStr.CommonColumnName.Device_Name][i];
                    dinfo.IP = sqldata.Data[QueryStr.CommonColumnName.Device_IP][i];
                    dinfo.Port = int.Parse(sqldata.Data[QueryStr.CommonColumnName.Device_Port][i]);
                    //dinfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    //dinfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);

                    DeviceArray.Add(JObject.Parse(JsonConvert.SerializeObject(dinfo)));
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                Json[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = DeviceArray;

                return Json.ToString();
            }

            static string ReqControl_GetSmartPlatformSite()
            {
                if (!QueryStr.Smartplatform_DB.IsUse)
                {
                    JArray DeviceArray_Empty = new JArray();
                    JObject Json_Empty = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                    Json_Empty[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = DeviceArray_Empty;

                    return Json_Empty.ToString();
                }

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
                    //sinfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    //sinfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);
                    sinfo.DType = IctSKLEDCommon.Model.DBType.SmartPlatform;

                    SiteArray.Add(JObject.Parse(JsonConvert.SerializeObject(sinfo)));
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                Json[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray] = SiteArray;

                return Json.ToString();
            }

            static string ReqControl_GetPCSign()
            {
                JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.Sign.PC.PCSignInfoJson));

                foreach (var val in Json)
                {
                    JObject signinfo = val.Value as JObject;
                    string filepath = $@"{PathInfo.Root.Sign.PC.Folder}\{val.Key}";
                    signinfo[PCLED.RequestInfo.ToLEDServer.JsonKey.SignFileBase64] = File.ReadAllText(filepath);
                }

                return Json.ToString();
            }

            static string ReqControl_GetNonPCSign()
            {
                return File.ReadAllText(PathInfo.Root.Sign.NonPC.NonPCSignInfoJson);
            }

            static string ReqControl_GetEventSign()
            {
                JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.Sign.Event.EventSignInfoJson));

                foreach (var val in Json)
                {
                    JObject eventsigninfo = val.Value as JObject;

                    string alljsonpath = $@"{PathInfo.Root.Sign.Event.Folder}\{val.Key}_{PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignAllJson}";
                    eventsigninfo[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignAllJson] = JObject.Parse(File.ReadAllText(alljsonpath));

                    string eventjsonpath = $@"{PathInfo.Root.Sign.Event.Folder}\{val.Key}_{PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignEventJson}";
                    eventsigninfo[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignEventJson] = JObject.Parse(File.ReadAllText(eventjsonpath));

                    string backgroundimagebase64 = $@"{PathInfo.Root.Sign.Event.Folder}\{val.Key}_{PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignBackgroundImageBase64}";
                    eventsigninfo[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignBackgroundImageBase64] = File.ReadAllText(backgroundimagebase64);
                }

                return Json.ToString();
            }

            #endregion

            #region [ Add ]

            static string ReqControl_AddGroup(GroupInfo ginfo, UserInfo uinfo)
            {
                bool IsSuccess = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.AddGroup(ginfo, uinfo));

                if (!IsSuccess)
                {
                    throw new Exception("DB Exception");
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Json.ToString();
            }

            static string ReqControl_AddIlligalParkingDevice(DeviceInfo dinfo)
            {
                if (!QueryStr.IlligalParking_DB.IsUse)
                {
                    JObject Json_IsUse = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.NotUseDB);
                    return Json_IsUse.ToString();
                }

                bool IsSuccess1 = GlobalVariable.Instance().DBInfo_IlligalParking.ExcuteNonQuery(QueryStr.IlligalParking_DB.AddDevice(dinfo));

                DatabaseInfo.SqlData sqldata = GlobalVariable.Instance().DBInfo_IlligalParking.ExcuteQuery(QueryStr.IlligalParking_DB.GetDeviceID(dinfo));

                if (sqldata.Data == null)
                {
                    throw new Exception("DB Exception");
                }

                dinfo.ID = sqldata.Data[QueryStr.CommonColumnName.Device_ID][0];

                bool IsSuccess2 = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.AddDeviceGroupIlligalParking(dinfo));

                if (!IsSuccess1 ||
                    !IsSuccess2)
                {
                    throw new Exception("DB Exception");
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Json.ToString();
            }

            static string ReqControl_AddSmartPlatformDevice(DeviceInfo dinfo)
            {
                if (!QueryStr.Smartplatform_DB.IsUse)
                {
                    JObject Json_IsUse = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.NotUseDB);
                    return Json_IsUse.ToString();
                }

                bool IsSuccess1 = GlobalVariable.Instance().DBInfo_Smartplatform.ExcuteNonQuery(QueryStr.Smartplatform_DB.AddDevice(dinfo));

                DatabaseInfo.SqlData sqldata = GlobalVariable.Instance().DBInfo_Smartplatform.ExcuteQuery(QueryStr.Smartplatform_DB.GetDeviceID(dinfo));

                if (sqldata.Data == null)
                {
                    throw new Exception("DB Exception");
                }

                dinfo.ID = sqldata.Data[QueryStr.CommonColumnName.Device_ID][0];

                bool IsSuccess2 = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.AddDeviceGroupSmartPlatform(dinfo));

                if (!IsSuccess1 ||
                    !IsSuccess2)
                {
                    throw new Exception("DB Exception");
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Json.ToString();
            }

            #endregion

            #region [ Del ]

            static string ReqControl_DelGroup(GroupInfo ginfo)
            {
                bool IsSuccess1 = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.DelGroup(ginfo));
                bool IsSuccess2 = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.DelDeviceGroup(ginfo));

                if (!IsSuccess1 ||
                    !IsSuccess2) 
                {
                    throw new Exception("DB Exception");
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Json.ToString();
            }

            static string ReqControl_DelIlligalParkingDevice(DeviceInfo dinfo)
            {
                if (!QueryStr.IlligalParking_DB.IsUse)
                {
                    JObject Json_IsUse = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.NotUseDB);
                    return Json_IsUse.ToString();
                }

                bool IsSuccess1 = GlobalVariable.Instance().DBInfo_IlligalParking.ExcuteNonQuery(QueryStr.IlligalParking_DB.DelDevice(dinfo));
                bool IsSuccess2 = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.DelDeviceGroupIlligalParking(dinfo));

                if (!IsSuccess1 ||
                    !IsSuccess2)
                {
                    throw new Exception("DB Exception");
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Json.ToString();
            }

            static string ReqControl_DelSmartPlatformDevice(DeviceInfo dinfo)
            {
                if (!QueryStr.Smartplatform_DB.IsUse)
                {
                    JObject Json_IsUse = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.NotUseDB);
                    return Json_IsUse.ToString();
                }

                bool IsSuccess1 = GlobalVariable.Instance().DBInfo_Smartplatform.ExcuteNonQuery(QueryStr.Smartplatform_DB.DelDevice(dinfo));
                bool IsSuccess2 = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.DelDeviceGroupSmartPlatform(dinfo));

                if (!IsSuccess1 ||
                    !IsSuccess2)
                {
                    throw new Exception("DB Exception");
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Json.ToString();
            }

            #endregion

            #region [ Mod ]

            static string ReqControl_ModGroup(GroupInfo ginfo, UserInfo uinfo)
            {
                bool IsSuccess = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.ModGroup(ginfo, uinfo));

                if (!IsSuccess)
                {
                    throw new Exception("DB Exception");
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Json.ToString();
            }

            static string ReqControl_ModIlligalParkingDevice(DeviceInfo dinfo)
            {
                if (!QueryStr.IlligalParking_DB.IsUse)
                {
                    JObject Json_IsUse = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.NotUseDB);
                    return Json_IsUse.ToString();
                }

                bool IsSuccess1 = GlobalVariable.Instance().DBInfo_IlligalParking.ExcuteNonQuery(QueryStr.IlligalParking_DB.ModDevice(dinfo));
                bool IsSuccess2 = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.ModDeviceGroupIlligalParking(dinfo));

                if (!IsSuccess1 ||
                    !IsSuccess2)
                {
                    throw new Exception("DB Exception");
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Json.ToString();
            }

            static string ReqControl_ModSmartPlatformDevice(DeviceInfo dinfo)
            {
                if (!QueryStr.Smartplatform_DB.IsUse)
                {
                    JObject Json_IsUse = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.NotUseDB);
                    return Json_IsUse.ToString();
                }

                bool IsSuccess1 = GlobalVariable.Instance().DBInfo_Smartplatform.ExcuteNonQuery(QueryStr.Smartplatform_DB.ModDevice(dinfo));
                bool IsSuccess2 = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.ModDeviceGroupSmartPlatform(dinfo));

                if (!IsSuccess1 ||
                    !IsSuccess2)
                {
                    throw new Exception("DB Exception");
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Json.ToString();
            }

            static string ReqControl_ModPCSign(JObject JsonReq)
            {
                JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.Sign.PC.PCSignInfoJson));

                foreach (var val in JsonReq) 
                {
                    if (val.Key != PCLED.RequestInfo.ToLEDServer.JsonKey.Code)
                    {
                        JObject JsonSign = new JObject();

                        foreach (var signinfo in (val.Value as JObject))
                        {
                            if (signinfo.Key == PCLED.RequestInfo.ToLEDServer.JsonKey.SignFileBase64)
                            {
                                string filepath = $@"{PathInfo.Root.Sign.PC.Folder}\{val.Key}";
                                File.WriteAllText(filepath, signinfo.Value.ToString());
                            }
                            else
                            {
                                JsonSign[signinfo.Key] = signinfo.Value;
                            }
                        }

                        Json[val.Key] = JsonSign;
                    }
                }

                File.WriteAllText(PathInfo.Root.Sign.PC.PCSignInfoJson, Json.ToString());

                JObject Res = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Res.ToString();
            }

            static string ReqControl_ModNonPCSign(JObject JsonReq)
            {
                JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.Sign.NonPC.NonPCSignInfoJson));

                foreach (var val in JsonReq)
                {
                    if (val.Key != PCLED.RequestInfo.ToLEDServer.JsonKey.Code)
                    {
                        Json[val.Key] = val.Value;
                    }                    
                }

                File.WriteAllText(PathInfo.Root.Sign.NonPC.NonPCSignInfoJson, Json.ToString());

                JObject Res = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Res.ToString();
            }

            static string ReqControl_ModEventSign(JObject JsonReq)
            {
                JObject Json = JObject.Parse(File.ReadAllText(PathInfo.Root.Sign.Event.EventSignInfoJson));

                foreach (var val in JsonReq)
                {
                    if (val.Key != PCLED.RequestInfo.ToLEDServer.JsonKey.Code)
                    {
                        JObject JsonEventSign = new JObject();

                        foreach (var eventsigninfo in (val.Value as JObject))
                        {
                            if (eventsigninfo.Key == PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignAllJson)
                            {
                                string filepath = $@"{PathInfo.Root.Sign.Event.Folder}\{val.Key}_{eventsigninfo.Key}";
                                File.WriteAllText(filepath, (eventsigninfo.Value as JObject).ToString());
                            }
                            else if (eventsigninfo.Key == PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignEventJson)
                            {
                                string filepath = $@"{PathInfo.Root.Sign.Event.Folder}\{val.Key}_{eventsigninfo.Key}";
                                File.WriteAllText(filepath, eventsigninfo.Value.ToString());
                            }
                            else if (eventsigninfo.Key == PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignBackgroundImageBase64)
                            {
                                string filepath = $@"{PathInfo.Root.Sign.Event.Folder}\{val.Key}_{eventsigninfo.Key}";
                                File.WriteAllText(filepath, eventsigninfo.Value.ToString());
                            }
                            else
                            {
                                JsonEventSign[eventsigninfo.Key] = eventsigninfo.Value;
                            }
                        }

                        Json[val.Key] = JsonEventSign;
                    }
                }

                File.WriteAllText(PathInfo.Root.Sign.Event.EventSignInfoJson, Json.ToString());

                JObject Res = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Res.ToString();
            }

            #endregion

            #region [ Send ]

            static string ReqControl_SendNonPCLEDSign(JObject JsonReq)
            {
                bool IsSuccess = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.SendNonPCLEDSign(JsonReq));

                if (!IsSuccess)
                {
                    throw new Exception("DB Exception");
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Json.ToString();
            }

            static string ReqControl_SendNonPCLEDSignClear (JObject JsonReq)
            {
                bool IsSuccess = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(QueryStr.LED_DB.SendNonPCLEDSignClear(JsonReq));

                if (!IsSuccess)
                {
                    throw new Exception("DB Exception");
                }

                JObject Json = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success);
                return Json.ToString();
            }

            #endregion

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

                    switch (PCLED.RequestInfo.ToLEDServer.GetCode(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.Code].ToString()))
                    {
                        case PCLED.RequestInfo.ToLEDServer.Code.GetIlligalParkingDevice:
                            {
                            Response = ReqControl_GetIlligalParkingDevice();
                            break;
                        }
                        case PCLED.RequestInfo.ToLEDServer.Code.GetIlligalParkingSite:
                            {
                            Response = ReqControl_GetIlligalParkingSite();
                            break;
                        }
                        case PCLED.RequestInfo.ToLEDServer.Code.GetSmartPlatformDevice:
                            {
                            Response = ReqControl_GetSmartPlatformDevice();
                            break;
                        }
                        case PCLED.RequestInfo.ToLEDServer.Code.GetSmartPlatformSite:
                            {
                            Response = ReqControl_GetSmartPlatformSite();
                            break;
                        }
                        case PCLED.RequestInfo.ToLEDServer.Code.GetGroup:
                            {
                            Response = ReqControl_GetGroup();
                            break;
                        }
                        case PCLED.RequestInfo.ToLEDServer.Code.GetPCSign:
                            {
                                Response = ReqControl_GetPCSign();
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.GetNonPCSign:
                            {
                                Response = ReqControl_GetNonPCSign();
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.GetEventSign:
                            {
                                Response = ReqControl_GetEventSign();
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.AddGroup:
                            {
                                GroupInfo ginfo = JsonConvert.DeserializeObject<GroupInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.GroupInfo].ToString());
                                UserInfo uinfo = JsonConvert.DeserializeObject<UserInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.UserInfo].ToString());

                                Response = ReqControl_AddGroup(ginfo, uinfo);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.AddIlligalParkingDevice:
                            {
                                DeviceInfo dinfo = JsonConvert.DeserializeObject<DeviceInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.DeviceInfo].ToString());

                                Response = ReqControl_AddIlligalParkingDevice(dinfo);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.AddSmartPlatformDevice:
                            {
                                DeviceInfo dinfo = JsonConvert.DeserializeObject<DeviceInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.DeviceInfo].ToString());

                                Response = ReqControl_AddSmartPlatformDevice(dinfo);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.DelGroup:
                            {
                                GroupInfo ginfo = JsonConvert.DeserializeObject<GroupInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.GroupInfo].ToString());

                                Response = ReqControl_DelGroup(ginfo);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.DelIlligalParkingDevice:
                            {
                                DeviceInfo dinfo = JsonConvert.DeserializeObject<DeviceInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.DeviceInfo].ToString());

                                Response = ReqControl_DelIlligalParkingDevice(dinfo);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.DelSmartPlatformDevice:
                            {
                                DeviceInfo dinfo = JsonConvert.DeserializeObject<DeviceInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.DeviceInfo].ToString());

                                Response = ReqControl_DelSmartPlatformDevice(dinfo);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.ModGroup:
                            {
                                GroupInfo ginfo = JsonConvert.DeserializeObject<GroupInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.GroupInfo].ToString());
                                UserInfo uinfo = JsonConvert.DeserializeObject<UserInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.UserInfo].ToString());

                                Response = ReqControl_ModGroup(ginfo, uinfo);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.ModIlligalParkingDevice:
                            {
                                DeviceInfo dinfo = JsonConvert.DeserializeObject<DeviceInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.DeviceInfo].ToString());

                                Response = ReqControl_ModIlligalParkingDevice(dinfo);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.ModSmartPlatformDevice:
                            {
                                DeviceInfo dinfo = JsonConvert.DeserializeObject<DeviceInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.DeviceInfo].ToString());

                                Response = ReqControl_ModSmartPlatformDevice(dinfo);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.ModPCSign:
                            {
                                Response = ReqControl_ModPCSign(JReq);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.ModNonPCSign:
                            {
                                Response = ReqControl_ModNonPCSign(JReq);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.ModEventSign:
                            {
                                Response = ReqControl_ModEventSign(JReq);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.CheckAccount:
                            {
                                UserInfo uinfo = JsonConvert.DeserializeObject<UserInfo>(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.UserInfo].ToString());

                                Response = ReqControl_CheckAccount(uinfo);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.AddReserveSign:
                            {
                                ReserveSignInfo reserveinfo = new ReserveSignInfo();
                                reserveinfo.Deserialization(JReq[PCLED.RequestInfo.ToLEDServer.JsonKey.ReserveSignInfo] as JObject);



                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.SendNonPCLEDSign:
                            {
                                Response = ReqControl_SendNonPCLEDSign(JReq);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.SendNonPCLEDSignClear:
                            {
                                Response = ReqControl_SendNonPCLEDSignClear(JReq);
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.NonMatch:
                            {
                            Response = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.NonMatchCode).ToString();
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Response = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.RequestError, ex).ToString();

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

            async Task ReqControl_Form(HttpContext ctx)
            {
                string Request = ctx.Request.DataAsString;
                string Response = "ReqControl_Form";
                try
                {
                    var parser = MultipartFormDataParser.Parse(ctx.Request.Data);
                    PCLED.RequestInfo.ToLEDServer.Code code = (PCLED.RequestInfo.ToLEDServer.Code)(int.Parse(parser.GetParameterValue(PCLED.RequestInfo.ToLEDServer.JsonKey.Code)));

                    switch (code)
                    {
                        case PCLED.RequestInfo.ToLEDServer.Code.GetPCSign:
                            {
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.GetNonPCSign:
                            {
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.ModPCSign:
                            {
                                break;
                            }
                        case PCLED.RequestInfo.ToLEDServer.Code.ModNonPCSign:
                            {
                                break;
                            }
                    }

                }
                catch (Exception ex)
                {
                    Response = PCLED.ResponseInfo.FromLEDServer.ResControl.GetResult(PCLED.ResponseInfo.FromLEDServer.ResControl.Code.RequestError, ex).ToString();

                    LogFile.WriteLog($"ReqControl_Form\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}\n(Request)\n{Request}");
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
                WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/ReqControl.Form(.*)$"), ReqControl_Form);

                if (RelayServer.IsEqualMainServer)
                {
                    WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/ReqRelay(.*)$"), RelayServerInfo.ReqRelay);
                    WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/ReqGeomex(.*)$"), RelayServerInfo.ReqGeomex);
                }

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

            #region [ Schedule ]

            private DispatcherTimer ScheduleT = new DispatcherTimer();
            private ObservableCollection<ScheduleInfo> Schedules = new ObservableCollection<ScheduleInfo>();

            public void StartSchedule()
            {
                ScheduleT.Interval = TimeSpan.FromSeconds(30);
                ScheduleT.Tick += ScheduleT_Tick;
                ScheduleT.Start();
                ScheduleT.Start();
            }

            public void StopSchedule()
            {
                ScheduleT.Stop();
                ScheduleT.Tick -= ScheduleT_Tick;
            }

            private void ScheduleT_Tick(object sender, EventArgs e)
            { 
                try
                {

                }
                catch(Exception ex)
                {
                    LogFile.WriteLog("ScheduleT_Tick Error", ex);
                }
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

            public static async Task ReqGeomex(HttpContext ctx)
            {
                string Request = ctx.Request.DataAsString;
                string Response = "ResGeomex";
                try
                {
                    Task t = Task.Run(() => IctSKLEDCommon.Proxy.Geomex.SendAllLED(GetPCLEDIPs(),GetNonPCLEDIPs(), JObject.Parse(Request)));
                }
                catch (Exception ex)
                {
                    LogFile.WriteLog($"ReqGeomex\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}\n(Request)\n{Request}");
                    return;
                }
                finally
                {
                    ctx.Response.StatusCode = 200;
                    ctx.Response.StatusDescription = "OK";
                    await ctx.Response.Send(Response);
                }
            }

            public static List<DeviceInfo> GetPCLEDIPs()
            {
                List<DeviceInfo> ret = new List<DeviceInfo>();

                DatabaseInfo.SqlData sqldata = GlobalVariable.Instance().DBInfo_Smartplatform.ExcuteQuery(QueryStr.Smartplatform_DB.GetPCLEDDevice);

                if (sqldata.Data == null)
                {
                    throw new Exception("DB Exception");
                }

                for (int i = 0; i < sqldata.RowCount; i++)
                {
                    DeviceInfo dinfo = new DeviceInfo();
                    dinfo.ID = sqldata.Data[QueryStr.CommonColumnName.Device_ID][i];
                    dinfo.SiteID = sqldata.Data[QueryStr.CommonColumnName.Site_ID][i];
                    dinfo.Name = sqldata.Data[QueryStr.CommonColumnName.Device_Name][i];
                    dinfo.IP = sqldata.Data[QueryStr.CommonColumnName.Device_IP][i];
                    dinfo.Port = int.Parse(sqldata.Data[QueryStr.CommonColumnName.Device_Port][i]);
                    //dinfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    //dinfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);

                    ret.Add(dinfo);
                }

                return ret;
            }

            public static List<DeviceInfo> GetNonPCLEDIPs()
            {
                List<DeviceInfo> ret = new List<DeviceInfo>();

                DatabaseInfo.SqlData sqldata = GlobalVariable.Instance().DBInfo_Smartplatform.ExcuteQuery(QueryStr.Smartplatform_DB.GetNonPCLEDDevice);

                if (sqldata.Data == null)
                {
                    throw new Exception("DB Exception");
                }

                for (int i = 0; i < sqldata.RowCount; i++)
                {
                    DeviceInfo dinfo = new DeviceInfo();
                    dinfo.ID = sqldata.Data[QueryStr.CommonColumnName.Device_ID][i];
                    dinfo.SiteID = sqldata.Data[QueryStr.CommonColumnName.Site_ID][i];
                    dinfo.Name = sqldata.Data[QueryStr.CommonColumnName.Device_Name][i];
                    dinfo.IP = sqldata.Data[QueryStr.CommonColumnName.Device_IP][i];
                    dinfo.Port = int.Parse(sqldata.Data[QueryStr.CommonColumnName.Device_Port][i]);
                    //dinfo.RegDate = sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Reg_Date][i]);
                    //dinfo.ModDate = sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i] == "" ? new DateTime(2001, 1, 1, 1, 1, 1) : DateTime.Parse(sqldata.Data[QueryStr.CommonColumnName.Mod_Date][i]);

                    ret.Add(dinfo);
                }

                return ret;
            }

            #endregion

            void CreateServer()
            {
                if (!IsEqualMainServer)
                {
                    WebSvr = new Server(IP, Port, false, HomeIndex);
                    WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/ReqRelay(.*)$"), ReqRelay);
                    WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/ReqGeomex(.*)$"), ReqGeomex);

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
                string url = "NonParseURL";

                try
                {
                    url = Json["url"].ToString();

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

                    LogFile.WriteLog($"DoRelay Success\nUrl : {url}\nRequest : {Json.ToString()}\nResponse : {responsestr}", url.Replace(":", "").Replace("/", ""));
                }
                catch (Exception ex)
                {
                    LogFile.WriteLog($"DoRelay Fail\nUrl : {(Json.ContainsKey("url") ? Json["url"].ToString() : "Null")}\nError : {ex.Message}", url.Replace(":", "").Replace("/", ""));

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

        #region [ Reserve ]

        Thread CheckReserveThread = null;
        bool IsCheckReserveThreadContinue = false;
        ConcurrentList<DirectoryInfo> ReserveDirs = new ConcurrentList<DirectoryInfo>();

        void InitReserveSystem()
        {
            DirectoryInfo ReserveDir = new DirectoryInfo(PathInfo.Root.Sign.Reserve.Folder);
            DateTime Now = DateTime.Now;

            foreach (DirectoryInfo di in ReserveDir.GetDirectories())
            {
                DateTime dt = DateTime.ParseExact(di.Name, "yyyyMMddHHmmss", null);

                if (DateTime.Compare(Now, dt) <= 0)
                {
                    ReserveDirs.Add(di);
                }
            }
        }

        void StartReserveSystem()
        {
            IsCheckReserveThreadContinue = true;

            if (CheckReserveThread == null)
            {
                CheckReserveThread = new Thread(DoReserveSystem);
                CheckReserveThread.IsBackground = true;
            }

            CheckReserveThread.Start();
        }

        void StopReserveSystem()
        {
            IsCheckReserveThreadContinue = false;

            if (CheckReserveThread.IsAlive)
            {
                try { CheckReserveThread.Abort(); }
                catch { }
            }
        }

        void DoReserveSystem()
        {
            while (IsCheckReserveThreadContinue)
            {
                try
                {
                    //DateTime Now = DateTime.Now;
                    //DateTime NowThreshold = Now.AddMinutes(-1);

                    //for (int i = 0; i < ReserveDirs.Count; i++)
                    //{
                    //    DirectoryInfo di = ReserveDirs[i];

                    //    DateTime DirDate = DateTime.ParseExact(di.Name, "yyyyMMddHHmmss", null);

                    //    if ((DateTime.Compare(NowThreshold, DirDate) <= 0) &&
                    //        (DateTime.Compare(Now, DirDate) <= 0))
                    //    {
                    //        Task t = Task.Run(() => SendReserveSign(di));
                    //        ReserveDirs.Remove(di);
                    //        break;
                    //    }
                    //}
                }
                catch(Exception ex)
                {
                    LogFile.WriteLog($"DoReserveSystem\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");
                }
                finally
                {
                    Thread.Sleep(TimeSpan.FromSeconds(10));
                }
            }
        }

        //void SendReserveSign(DirectoryInfo di)
        //{
        //    string LogFilePath = PathInfo.Root.Sign.Reserve.LogFolder(di.Name);

        //    try
        //    {
        //        ReserveSignInfo reserveinfo = new ReserveSignInfo();
        //        reserveinfo.Deserialization(JObject.Parse(PathInfo.Root.Sign.Reserve.ReserveInfoJson(di.Name)));

        //        if (reserveinfo.SignType == ReserveSignInfo.SignTypeInfo.NonPCLED)
        //        {
        //            foreach (DeviceInfo dinfo in reserveinfo.DeviceInfos)
        //            {
        //                MultiSendResultWinViewModel.SendResult SendInfo = new MultiSendResultWinViewModel.SendResult();
        //                SendInfo.Dinfo = dinfo;

        //                SendInfo.DoSend = new Action(() =>
        //                {
        //                    for (int i = 0; i < SendSignsOrder.Count; i++)
        //                    {
        //                        TcpCommon client = NonPCLED.LEDCommon.Send(
        //                            maker,
        //                            NonPCLED.LEDCommon.Command.SendSign,
        //                            dinfo.IP,
        //                            dinfo.Port,
        //                            (NonPCLED.LEDCommon.Room)i,
        //                            (SendSignsOrder[i] as NonPCLEDSign).Text,
        //                            (SendSignsOrder[i] as NonPCLEDSign).TextColors,
        //                            (SendSignsOrder[i] as NonPCLEDSign).STime,
        //                            (SendSignsOrder[i] as NonPCLEDSign).Eff,
        //                            (SendSignsOrder[i] as NonPCLEDSign).EffSpeed);

        //                        SendInfo.IsSuccess = client.IsSuccess;
        //                        if (client.IsSuccess)
        //                        {
        //                            SendInfo.Msg = client.ResponseText;
        //                        }
        //                        else
        //                        {
        //                            SendInfo.Msg = "응답 값을 받아오지 못하였습니다.";
        //                            SendInfo.Ex = client.Ex;
        //                        }
        //                        client.Disconnect();
        //                    }

        //                });

        //                SendInfos.Add(SendInfo);

        //            }
        //        }
        //        else if (reserveinfo.SignType == ReserveSignInfo.SignTypeInfo.PCLED) 
        //        {

        //        }
        //    }
        //    catch(Exception ex)
        //    {
        //        LogFile.WriteLog($"SendReserveSign\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}", "SendLog", LogFilePath);
        //        return;
        //    }
        //}

        #endregion

        #endregion

        public SystemInfo()
        {

        }
    }
}
