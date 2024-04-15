using IctSkCommon;
using IctSkCommon.Utils;
using IctSKLEDCommon.Model;
using IctSKLEDCommon.Model.Device;
using IctSKLEDServer.Model;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;
using static IctSkCommon.LED.PCLED;

namespace IctSKLEDServer
{
    public static class PathInfo
    {
        public static class Root
        {
            public static readonly string Folder = @"Datas";

            public static void ConfirmRootDatas()
            {
                ConfirmAndCreateFolder(Folder);
                ConfirmAndCreateFolder(Sign.Folder);
                ConfirmAndCreateFolder(Sign.PC.Folder);
                ConfirmAndCreateFolder(Sign.NonPC.Folder);
                ConfirmAndCreateFolder(Sign.Event.Folder);
                ConfirmAndCreateFolder(Sign.Reserve.Folder);

                if (!File.Exists(Sign.PC.PCSignInfoJson)) 
                    File.WriteAllText(Sign.PC.PCSignInfoJson, "{}");

                if (!File.Exists(Sign.NonPC.NonPCSignInfoJson))
                    File.WriteAllText(Sign.NonPC.NonPCSignInfoJson, "{}");

                if (!File.Exists(Sign.Event.EventSignInfoJson))
                    File.WriteAllText(Sign.Event.EventSignInfoJson, "{}");
            }

            public static class System
            {
                public static readonly string SystemInfoJson = $@"{Folder}\SystemInfo.json";
            }

            public static class Sign
            {
                public static readonly string Folder = $@"{Root.Folder}\Signs";

                public static class PC
                {
                    public static readonly string Folder = $@"{Sign.Folder}\PC";
                    public static readonly string PCSignInfoJson = $@"{PC.Folder}\PCSignInfo.json";
                }

                public static class NonPC
                {
                    public static readonly string Folder = $@"{Sign.Folder}\NonPC";
                    public static readonly string NonPCSignInfoJson = $@"{NonPC.Folder}\NonPCSignInfo.json";

                }

                public static class Event
                {
                    public static readonly string Folder = $@"{Sign.Folder}\Event";
                    public static readonly string EventSignInfoJson = $@"{Event.Folder}\EventSignInfo.json";
                }

                public static class Reserve
                {
                    public static readonly string Folder = $@"{Sign.Folder}\Reserve";
                    public static string LogFolder(string dirname) { return $@"{Folder}\{dirname}\Log"; }
                    public static string ReserveInfoJson(string dirname) { return $@"{Folder}\{dirname}\ReserveInfo.json"; }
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
            catch (Exception ex)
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

    public static class QueryStr
    {
        public static class CommonColumnName
        {
            public static readonly string Device_ID = "DEVICE_ID";
            public static readonly string Device_Name = "DEVICE_NAME";
            public static readonly string Device_IP = "DEVICE_IP";
            public static readonly string Device_Port = "DEVICE_PORT";
            public static readonly string Site_ID = "SITE_ID";
            public static readonly string Site_Name = "SITE_NAME";
            public static readonly string Site_Addr = "SITE_ADDR";
            public static readonly string Site_Addr_Old = "SITE_ADDR_OLD";
            public static readonly string Group_ID = "GROUP_ID";
            public static readonly string Group_Name = "GROUP_NAME";
            //public static readonly string Reg_ID = "REG_USER_ID";
            //public static readonly string Reg_Date = "REG_DATE_TIME";
            //public static readonly string Mod_ID = "MOD_USER_ID";
            //public static readonly string Mod_Date = "MOD_DATE_TIME";
        }

        public static class LED_DB
        {
            public static readonly string GetAdminAccount = "SELECT * FROM tb_user_info WHERE USER_ID = 'admin';";
            public static readonly string GetAccounts = "SELECT * FROM tb_user_info;";

            //public static string RegAccount(UserInfo uinfo) { return $"INSERT INTO tb_user_info VALUES('{uinfo.ID}', '{uinfo.Name}', '{GlobalVariable.Instance().AESEnc.Enc(uinfo.PWD)}', '{uinfo.RegDateTime.ToString("yyyy/MM/dd HH:mm:ss")}', '{uinfo.ModDateTime.ToString("yyyy/MM/dd HH:mm:ss")}');"; }
            public static string RegAccount(UserInfo uinfo) { return $"INSERT INTO tb_user_info VALUES('{uinfo.ID}', '{uinfo.Name}', '{GlobalVariable.Instance().AESEnc.Enc(uinfo.PWD)}';"; }
            //public static string ModAccount(UserInfo uinfo) { return $"UPDATE tb_user_info SET USER_ID = '{uinfo.ID}', USER_NAME = '{uinfo.Name}', USER_PWD = '{GlobalVariable.Instance().AESEnc.Enc(uinfo.PWD)}', REG_DATE_TIME = '{uinfo.RegDateTime.ToString("yyyy/MM/dd HH:mm:ss")}', MOD_DATE_TIME = '{uinfo.ModDateTime.ToString("yyyy/MM/dd HH:mm:ss")}' WHERE USER_ID = '{uinfo.ID}';"; }
            public static string ModAccount(UserInfo uinfo) { return $"UPDATE tb_user_info SET USER_ID = '{uinfo.ID}', USER_NAME = '{uinfo.Name}', USER_PWD = '{GlobalVariable.Instance().AESEnc.Enc(uinfo.PWD)}' WHERE USER_ID = '{uinfo.ID}';"; }
            public static string DelAccount(UserInfo uinfo) { return $"DELETE FROM tb_user_info WHERE USER_ID = '{uinfo.ID}';"; }

            //public static readonly string GetGroup = "SELECT " +
            //    $"GROUP_ID AS {CommonColumnName.Group_ID}, " +
            //    $"GROUP_NAME AS {CommonColumnName.Group_Name}, " +
            //    $"REG_USER_ID AS {CommonColumnName.Reg_ID}, " +
            //    $"REG_DATE_TIME AS {CommonColumnName.Reg_Date}, " +
            //    $"MOD_USER_ID AS {CommonColumnName.Mod_ID}, " +
            //    $"MOD_DATE_TIME AS {CommonColumnName.Mod_Date} " +
            //    $"FROM tb_group_info;";

            public static readonly string GetGroup = "SELECT " +
            $"GROUP_ID AS {CommonColumnName.Group_ID}, " +
            $"GROUP_NAME AS {CommonColumnName.Group_Name} " +
            $"FROM tb_group_info;";

            public static readonly string GetIlligalParkingGroupIDs = "SELECT " +
                $"GROUP_ID AS {CommonColumnName.Group_ID}, " +
                $"DEVICE_ID AS {CommonColumnName.Device_ID}" +
                $" FROM tb_device_group_info WHERE DEVICE_ID LIKE 'I%';";

            public static readonly string GetSmartPlatformGroupIDs = "SELECT " +
                $"GROUP_ID AS {CommonColumnName.Group_ID}, " +
                $"DEVICE_ID AS {CommonColumnName.Device_ID}" +
                $" FROM tb_device_group_info WHERE DEVICE_ID LIKE 'S%';";

            //public static string AddGroup(GroupInfo ginfo, UserInfo uinfo)
            //{
            //    return "INSERT INTO tb_group_info (GROUP_NAME, REG_USER_ID, REG_DATE_TIME, MOD_USER_ID, MOD_DATE_TIME) " +
            //        "VALUES (" +
            //        $"'{ginfo.Name}', " +
            //        $"'{uinfo.Name}', " +
            //        $"'{ginfo.RegDate.ToString("yyyy/MM/dd HH:mm:ss")}', " +
            //        $"'{uinfo.Name}', " +
            //        $"'{ginfo.ModDate.ToString("yyyy/MM/dd HH:mm:ss")}'" +
            //        ");";
            //}

            public static string AddGroup(GroupInfo ginfo, UserInfo uinfo)
            {
                return "INSERT INTO tb_group_info (GROUP_NAME) " +
                    "VALUES (" +
                    $"'{ginfo.Name}' " +
                    ");";
            }

            public static string DelGroup(GroupInfo ginfo)
            {
                return $"DELETE FROM tb_group_info WHERE GROUP_ID = '{ginfo.ID}';";
            }

            public static string DelDeviceGroup(GroupInfo ginfo)
            {
                return $"DELETE FROM tb_device_group_info WHERE GROUP_ID = '{ginfo.ID}';";
            }

            //public static string ModGroup(GroupInfo ginfo, UserInfo uinfo)
            //{
            //    return $"UPDATE tb_group_info SET " +
            //        $"GROUP_NAME = '{ginfo.Name}', " +
            //        $"MOD_USER_ID = '{uinfo.ID}', " +
            //        $"MOD_DATE_TIME = '{ginfo.ModDate.ToString("yyyy/MM/dd HH:mm:ss")}' " +
            //        $"WHERE GROUP_ID = '{ginfo.ID}';";
            //}

            public static string ModGroup(GroupInfo ginfo, UserInfo uinfo)
            {
                return $"UPDATE tb_group_info SET " +
                    $"GROUP_NAME = '{ginfo.Name}' " +
                    $"WHERE GROUP_ID = '{ginfo.ID}';";
            }

            public static string AddDeviceGroupSmartPlatform(DeviceInfo dinfo)
            {
                return $"INSERT INTO tb_device_group_info (GROUP_ID, DEVICE_ID) VALUES (" +
                    $"'{dinfo.GroupID}', " +
                    $"'S_{dinfo.ID}'" +
                    $");";
            }

            public static string AddDeviceGroupIlligalParking(DeviceInfo dinfo)
            {
                return $"INSERT INTO tb_device_group_info (GROUP_ID, DEVICE_ID) VALUES (" +
                    $"'{dinfo.GroupID}', " +
                    $"'I_{dinfo.ID}'" +
                    $");";
            }

            public static string DelDeviceGroupSmartPlatform(DeviceInfo dinfo)
            {
                return $"DELETE FROM tb_device_group_info WHERE DEVICE_ID = 'S_{dinfo.ID}';";
            }

            public static string DelDeviceGroupIlligalParking(DeviceInfo dinfo)
            {
                return $"DELETE FROM tb_device_group_info WHERE DEVICE_ID = 'I_{dinfo.ID}';";
            }

            public static string ModDeviceGroupSmartPlatform(DeviceInfo dinfo)
            {
                return $"INSERT INTO tb_device_group_info " +
                    $"(GROUP_ID, DEVICE_ID) " +
                    $"VALUES ('{dinfo.GroupID}', 'S_{dinfo.ID}') " +
                    $"ON DUPLICATE KEY UPDATE GROUP_ID = '{dinfo.GroupID}';";
            }

            public static string ModDeviceGroupIlligalParking(DeviceInfo dinfo)
            {
                return $"INSERT INTO tb_device_group_info " +
                    $"(GROUP_ID, DEVICE_ID) " +
                    $"VALUES ('{dinfo.GroupID}', 'I_{dinfo.ID}') " +
                    $"ON DUPLICATE KEY UPDATE GROUP_ID = '{dinfo.GroupID}';";
            }

            public static string SendNonPCLEDSign(JObject Jreq)
            {
                JArray SmartPlatform = JArray.Parse(Jreq[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SmartPlatForm].ToString());
                JArray IlligalParking = JArray.Parse(Jreq[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_IlligalParking].ToString());

                string query = "";

                query += "INSERT INTO tb_nonpcled_sign_info (DEVICE_ID, ROOM, TEXT, TEXTCOLOR, STAYTIME, EFFECT, EFFECTSPEED) ";

                foreach (JObject json in SmartPlatform)
                {
                    query += $"SELECT 'S_{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_DeviceID].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignRoom].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignText].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignTextColor].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignStayTime].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignEffect].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignEffectSpeed].ToString()}' UNION ALL ";
                }

                foreach (JObject json in IlligalParking)
                {
                    query += $"SELECT 'I_{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_DeviceID].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignRoom].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignText].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignTextColor].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignStayTime].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignEffect].ToString()}', " +
                        $"'{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignEffectSpeed].ToString()}' UNION ALL ";
                }

                query = query.Substring(0, query.Length - 10);

                query += "ON DUPLICATE KEY UPDATE " +
                    "TEXT = VALUES(TEXT), " +
                    "TEXTCOLOR = VALUES(TEXTCOLOR), " +
                    "STAYTIME = VALUES(STAYTIME), " +
                    "EFFECT = VALUES(EFFECT), " +
                    "EFFECTSPEED = VALUES(EFFECTSPEED); ";

                return query;
            }

            public static string SendNonPCLEDSignClear(JObject Jreq)
            {
                JArray SmartPlatform = JArray.Parse(Jreq[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SmartPlatForm].ToString());
                JArray IlligalParking = JArray.Parse(Jreq[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_IlligalParking].ToString());

                string query = "";

                query += "DELETE FROM tb_nonpcled_sign_info WHERE DEVICE_ID IN (";

                foreach (JObject json in SmartPlatform)
                {
                    query += $"'S_{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_DeviceID].ToString()}', ";
                }

                foreach (JObject json in IlligalParking)
                {
                    query += $"'I_{json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_DeviceID].ToString()}', ";
                }

                query = query.Substring(0, query.Length - 2);
                query += ");";

                return query;
            }
        }

        public static class IlligalParking_DB
        {
            static bool? _IsUse = null;
            public static bool IsUse
            {
                get
                {
                    if (_IsUse == null)
                    {
                        _IsUse = bool.Parse(AppConfiguration.GetAppConfig("IlligalParking_DB_IsUse") ?? "False");
                    }

                    return (bool)_IsUse;
                }
            }

            static string _LEDTypeCD_Default = null;
            public static string LEDTypeCD_Default
            {
                get
                {
                    if (_LEDTypeCD_Default == null)
                    {
                        try
                        {
                            _LEDTypeCD_Default = AppConfiguration.GetAppConfig("IlligalParking_DB_LEDTYPECD_Default") ?? "02";
                            //_LEDTypeCD_Default = string.Format("{0:D2}", int.Parse(code));
                        }
                        catch { _LEDTypeCD_Default = "None"; }
                        
                    }

                    return _LEDTypeCD_Default;
                }
            }


            public static string LEDTypeCD
            {
                get
                {
                    string[] cds = LEDTypeCD_Default.Split(',');
                    string ret = "";

                    foreach (string cd in cds)
                    {
                        ret += $"\"{cd}\", ";
                    }

                    ret = ret.Substring(0, ret.Length - 2);

                    //return $"\"{(LEDTypeCD_Default == "" ? "" : LEDTypeCD_Default)}\"";
                    return ret;

                }
            }

            //static string _SiteIDCD = null;
            //public static string SiteIDCD
            //{
            //    get
            //    {
            //        if (_SiteIDCD == null)
            //        {
            //            string codes = AppConfiguration.GetAppConfig("IlligalParking_DB_SITE_ID") ?? "01";
            //            string[] codearray = codes.Split(',');
            //            string ret = "";

            //            foreach (string code in codearray)
            //            {
            //                ret += $"^{code}|";
            //            }

            //            _SiteIDCD = ret.Substring(0, ret.Length - 1);
            //        }

            //        return _SiteIDCD;
            //    }
            //}


            //public static readonly string GetDevice = "SELECT DISTINCT " +
            //    $"EQUIP_NO AS {CommonColumnName.Device_ID}, " +
            //    $"SITE_NO AS {CommonColumnName.Site_ID}, " +
            //    $"EQUIP_NAME AS {CommonColumnName.Device_Name}, " +
            //    $"IP AS {CommonColumnName.Device_IP}, " +
            //    $"PORT AS {CommonColumnName.Device_Port}, " +
            //    $"REG_DATE AS {CommonColumnName.Reg_Date}, " +
            //    $"MOD_DATE AS {CommonColumnName.Mod_Date}  " +
            //    $"FROM tb_equip_info WHERE EQUIP_SE_CD IN ({LEDTypeCD});";

            public static readonly string GetDevice = "SELECT DISTINCT " +
               $"EQUIP_NO AS {CommonColumnName.Device_ID}, " +
               $"SITE_NO AS {CommonColumnName.Site_ID}, " +
               $"IP AS {CommonColumnName.Device_Name}, " +
               $"IP AS {CommonColumnName.Device_IP}, " +
               $"PORT AS {CommonColumnName.Device_Port} " +
               $"FROM tb_equip_info WHERE EQUIP_SE_CD IN ({LEDTypeCD});";

            //public static readonly string GetSite = "SELECT DISTINCT " +
            //    $"tb_site_info.SITE_NO AS {CommonColumnName.Site_ID}, " +
            //    $"SITE_NAME AS {CommonColumnName.Site_Name}, " +
            //    $"ADDR AS {CommonColumnName.Site_Addr}, " +
            //    $"OLD_ADDR AS {CommonColumnName.Site_Addr_Old}, " +
            //    $"tb_site_info.REG_DATE AS {CommonColumnName.Reg_Date}, " +
            //    $"tb_site_info.MOD_DATE AS {CommonColumnName.Mod_Date} " +
            //    "FROM tb_site_info " +
            //    $"WHERE SITE_SE_CD REGEXP '{SiteIDCD}';";

            public static readonly string GetSite = "SELECT DISTINCT " +
                $"tb_site_info.SITE_NO AS {CommonColumnName.Site_ID}, " +
                $"SITE_NAME AS {CommonColumnName.Site_Name}, " +
                $"ADDR AS {CommonColumnName.Site_Addr}, " +
                $"OLD_ADDR AS {CommonColumnName.Site_Addr_Old} " +
                "FROM tb_site_info;";

            //"FROM tb_site_info " +
            //"LEFT JOIN tb_equip_info " +
            //"ON tb_site_info.SITE_NO = tb_equip_info.SITE_NO " +
            //$"WHERE tb_equip_info.EQUIP_SE_CD IN ({LEDTypeCD});";

            //public static string AddDevice(DeviceInfo dinfo)
            //{
            //    string DevType = LEDTypeCD_Default;

            //    return $"INSERT INTO tb_equip_info (SITE_NO, EQUIP_SE_CD, EQUIP_NAME, IP, PORT, REG_ID, REG_DATE, MOD_ID, MOD_DATE) VALUES (" +
            //        $"'{dinfo.SiteID}', " +
            //        $"'{DevType}', " +
            //        $"'{dinfo.Name}', " +
            //        $"'{dinfo.IP}', " +
            //        $"'{dinfo.Port}', " +
            //        $"'admin', " +
            //        $"'{dinfo.RegDate.ToString("yyyy/MM/dd HH:mm:ss")}', " +
            //        $"'admin', " +
            //        $"'{dinfo.ModDate.ToString("yyyy/MM/dd HH:mm:ss")}'" +
            //        $"); ";
            //}

            public static string AddDevice(DeviceInfo dinfo)
            {
                string DevType = LEDTypeCD_Default;

                return $"INSERT INTO tb_equip_info (SITE_NO, EQUIP_SE_CD, MAKER, IP, PORT) VALUES (" +
                    $"'{dinfo.SiteID}', " +
                    $"'{DevType}', " +
                    $"'10', " +
                    $"'{dinfo.IP}', " +
                    $"'{dinfo.Port}' " +
                    $"); ";
            }

            public static string DelDevice(DeviceInfo dinfo)
            {
                return $"DELETE FROM tb_equip_info WHERE EQUIP_NO = '{dinfo.ID}';";
            }

            //public static string ModDevice(DeviceInfo dinfo)
            //{
            //    string DevType = LEDTypeCD_Default;

            //    return $"UPDATE tb_equip_info SET " +
            //        $"SITE_NO = '{dinfo.SiteID}', " +
            //        $"EQUIP_SE_CD = '{DevType}', " +
            //        $"EQUIP_NAME = '{dinfo.Name}', " +
            //        $"IP = '{dinfo.IP}', " +
            //        $"PORT = '{dinfo.Port}', " +
            //        $"MOD_ID = 'admin', " +
            //        $"MOD_DATE = '{dinfo.ModDate.ToString("yyyy/MM/dd HH:mm:ss")}' " +
            //        $"WHERE EQUIP_NO = '{dinfo.ID}';";
            //}

            public static string ModDevice(DeviceInfo dinfo)
            {
                string DevType = LEDTypeCD_Default;

                return $"UPDATE tb_equip_info SET " +
                    $"SITE_NO = '{dinfo.SiteID}', " +
                    $"EQUIP_SE_CD = '{DevType}', " +
                    $"IP = '{dinfo.IP}', " +
                    $"PORT = '{dinfo.Port}' " +
                    $"WHERE EQUIP_NO = '{dinfo.ID}';";
            }

            //public static string GetDeviceID(DeviceInfo dinfo)
            //{
            //    string DevType = LEDTypeCD_Default;

            //    return $"SELECT " +
            //        $"EQUIP_NO AS {CommonColumnName.Device_ID} " +
            //        $"FROM tb_equip_info WHERE " +
            //        $"SITE_NO ='{dinfo.SiteID}' " +
            //        $"AND EQUIP_SE_CD = '{DevType}' " +
            //        $"AND EQUIP_NAME = '{dinfo.Name}' " +
            //        $"AND IP = '{dinfo.IP}' " +
            //        $"AND PORT = '{dinfo.Port}' " +
            //        $"AND REG_DATE = '{dinfo.ModDate.ToString("yyyy/MM/dd HH:mm:ss")}';";
            //}

            public static string GetDeviceID(DeviceInfo dinfo)
            {
                string DevType = LEDTypeCD_Default;

                return $"SELECT " +
                    $"EQUIP_NO AS {CommonColumnName.Device_ID} " +
                    $"FROM tb_equip_info WHERE " +
                    $"SITE_NO ='{dinfo.SiteID}' " +
                    $"AND EQUIP_SE_CD = '{DevType}' " +
                    $"AND IP = '{dinfo.IP}' " +
                    $"AND PORT = '{dinfo.Port}';";
            }
        }

        public static class Smartplatform_DB
        {
            static bool? _IsUse = null;
            public static bool IsUse
            {
                get
                {
                    if (_IsUse == null)
                    {
                        _IsUse = bool.Parse(AppConfiguration.GetAppConfig("Smartplatform_DB_IsUse") ?? "False");
                    }

                    return (bool)_IsUse;
                }
            }

            static string _LEDTypeCD_Default = null;
            public static string LEDTypeCD_Default
            {
                get
                {
                    if (_LEDTypeCD_Default == null)
                    {
                        try
                        {
                            string code = AppConfiguration.GetAppConfig("Smartplatform_DB_LEDTYPECD_Default") ?? "6";
                            _LEDTypeCD_Default = string.Format("{0:D3}", int.Parse(code));
                        }
                        catch { _LEDTypeCD_Default = "None"; }
                        
                    }

                    return _LEDTypeCD_Default;
                }
            }

            static string _LEDTypeCD_DFS = null;
            public static string LEDTypeCD_DFS
            {
                get
                {
                    if (_LEDTypeCD_DFS == null)
                    {
                        try
                        {
                            string code = AppConfiguration.GetAppConfig("Smartplatform_DB_LEDTYPECD_DFS") ?? "20";
                            _LEDTypeCD_DFS = string.Format("{0:D3}", int.Parse(code));
                        }
                        catch { _LEDTypeCD_DFS = "None"; }
                        
                    }

                    return _LEDTypeCD_DFS;
                }
            }

            static string _LEDTypeCD_PeopleCnt = null;
            public static string LEDTypeCD_PeopleCnt
            {
                get
                {
                    if (_LEDTypeCD_PeopleCnt == null)
                    {
                        try
                        {
                            string code = AppConfiguration.GetAppConfig("Smartplatform_DB_LEDTYPECD_PeopleCnt") ?? "25";
                            _LEDTypeCD_PeopleCnt = string.Format("{0:D3}", int.Parse(code));
                        }
                        catch { _LEDTypeCD_PeopleCnt = "None"; }
                        
                    }

                    return _LEDTypeCD_PeopleCnt;
                }
            }

            public static string LEDTypeCD
            {
                get { return $"{(LEDTypeCD_Default == "" ? "" : $"\"{LEDTypeCD_Default}\", ")}" +
                        $"{(LEDTypeCD_DFS == "" ? "" : $"\"{LEDTypeCD_DFS}\", ")}" +
                        $"{(LEDTypeCD_PeopleCnt == "" ? "" : $"\"{LEDTypeCD_PeopleCnt}\"")}"; }
            }

            static string _SiteIDCD = null;
            public static string SiteIDCD
            {
                get
                {
                    if (_SiteIDCD == null)
                    {
                        string codes = AppConfiguration.GetAppConfig("Smartplatform_DB_SITE_ID") ?? "S";
                        string[] codearray = codes.Split(',');
                        string ret = "";

                        foreach (string code in codearray)
                        {
                            ret += $"^{code}|";
                        }

                        _SiteIDCD = ret.Substring(0, ret.Length - 1);
                    }

                    return _SiteIDCD;
                }
            }

            //public static readonly string GetDevice = "SELECT DISTINCT " +
            //    $"DEVICE_ID AS {CommonColumnName.Device_ID}, " +
            //    $"SITE_ID AS {CommonColumnName.Site_ID}, " +
            //    $"DEVICE_NAME AS {CommonColumnName.Device_Name}, " +
            //    $"DEVICE_IP AS {CommonColumnName.Device_IP}, " +
            //    $"DEVICE_PORT AS {CommonColumnName.Device_Port}, " +
            //    $"REG_DATE_TIME AS {CommonColumnName.Reg_Date}, " +
            //    $"MOD_DATE_TIME AS {CommonColumnName.Mod_Date} " +
            //    "FROM tb_device_info " +
            //    $"WHERE DEVICE_TYPE_CD IN ({LEDTypeCD})" +
            //    $"AND SITE_ID REGEXP '{SiteIDCD}';";


            public static readonly string GetDevice = "SELECT DISTINCT " +
            $"DEVICE_ID AS {CommonColumnName.Device_ID}, " +
            $"SITE_ID AS {CommonColumnName.Site_ID}, " +
            $"DEVICE_NAME AS {CommonColumnName.Device_Name}, " +
            $"DEVICE_IP AS {CommonColumnName.Device_IP}, " +
            $"DEVICE_PORT AS {CommonColumnName.Device_Port} " +
            "FROM tb_device_info " +
            $"WHERE DEVICE_TYPE_CD IN ({LEDTypeCD})" +
            $"AND SITE_ID REGEXP '{SiteIDCD}';";

            public static readonly string GetPCLEDDevice = "SELECT DISTINCT " +
            $"DEVICE_ID AS {CommonColumnName.Device_ID}, " +
            $"SITE_ID AS {CommonColumnName.Site_ID}, " +
            $"DEVICE_NAME AS {CommonColumnName.Device_Name}, " +
            $"DEVICE_IP AS {CommonColumnName.Device_IP}, " +
            $"DEVICE_PORT AS {CommonColumnName.Device_Port} " +
            "FROM tb_device_info " +
            $"WHERE DEVICE_TYPE_CD IN (006)" +
            $"AND SITE_ID REGEXP '{SiteIDCD}';";

            public static readonly string GetNonPCLEDDevice = "SELECT DISTINCT " +
            $"DEVICE_ID AS {CommonColumnName.Device_ID}, " +
            $"SITE_ID AS {CommonColumnName.Site_ID}, " +
            $"DEVICE_NAME AS {CommonColumnName.Device_Name}, " +
            $"DEVICE_IP AS {CommonColumnName.Device_IP}, " +
            $"DEVICE_PORT AS {CommonColumnName.Device_Port} " +
            "FROM tb_device_info " +
            $"WHERE DEVICE_TYPE_CD IN (030, 031)" +
            $"AND SITE_ID REGEXP '{SiteIDCD}';";

            //public static readonly string GetSite = "SELECT DISTINCT " +
            //    $"tb_site_info.SITE_ID AS {CommonColumnName.Site_ID}, " +
            //    $"SITE_NAME AS {CommonColumnName.Site_Name}, " +
            //    $"SITE_ADDR_NEW AS {CommonColumnName.Site_Addr}, " +
            //    $"SITE_ADDR_OLD AS {CommonColumnName.Site_Addr_Old}, " +
            //    $"tb_site_info.REG_DATE_TIME AS {CommonColumnName.Reg_Date}, " +
            //    $"tb_site_info.MOD_DATE_TIME  AS {CommonColumnName.Mod_Date} " +
            //    "FROM tb_site_info " +
            //    $"WHERE tb_site_info.SITE_ID REGEXP '{SiteIDCD}';";

            public static readonly string GetSite = "SELECT DISTINCT " +
            $"tb_site_info.SITE_ID AS {CommonColumnName.Site_ID}, " +
            $"SITE_NAME AS {CommonColumnName.Site_Name}, " +
            $"SITE_ADDR_NEW AS {CommonColumnName.Site_Addr}, " +
            $"SITE_ADDR_OLD AS {CommonColumnName.Site_Addr_Old} " +
            "FROM tb_site_info " +
            $"WHERE tb_site_info.SITE_ID REGEXP '{SiteIDCD}';";
            //"FROM tb_site_info " +
            //"LEFT JOIN tb_device_info " +
            //"ON tb_device_info.SITE_ID = tb_site_info.SITE_ID " +
            // $"WHERE tb_device_info.DEVICE_TYPE_CD IN ({LEDTypeCD}) " +
            //$"AND tb_site_info.SITE_ID REGEXP '{SiteIDCD}';";


            //public static string AddDevice(DeviceInfo dinfo)
            //{
            //    string DevType = LEDTypeCD_Default;

            //    switch (dinfo.SiteID[0].ToString())
            //    {
            //        case "S":
            //            {
            //                DevType = LEDTypeCD_Default;
            //                break;
            //            }
            //        case "D":
            //            {
            //                DevType = LEDTypeCD_DFS;
            //                break;
            //            }
            //        case "P":
            //            {
            //                DevType = LEDTypeCD_PeopleCnt;
            //                break;
            //            }
            //    }

            //    return $"INSERT INTO tb_device_info " +
            //        $"(SITE_ID, DEVICE_TYPE_CD, DEVICE_IP, DEVICE_PORT, DEVICE_NAME, COMPANY_CD, MODEL_NAME, REG_USER_ID, REG_DATE_TIME, MOD_USER_ID, MOD_DATE_TIME) " +
            //        $"VALUES (" +
            //        $"'{dinfo.SiteID}', " +
            //        $"'{DevType}', " +
            //        $"'{dinfo.IP}', " +
            //        $"'{dinfo.Port}', " +
            //        $"'{dinfo.Name}', " +
            //        $"'001', " +
            //        $"'LED', " +
            //        $"'admin', " +
            //        $"'{dinfo.RegDate.ToString("yyyy/MM/dd HH:mm:ss")}', " +
            //        $"'admin', " +
            //        $"'{dinfo.ModDate.ToString("yyyy/MM/dd HH:mm:ss")}'" +
            //        $");";
            //}

            public static string AddDevice(DeviceInfo dinfo)
            {
                string DevType = LEDTypeCD_Default;

                switch (dinfo.SiteID[0].ToString())
                {
                    case "S":
                        {
                            DevType = LEDTypeCD_Default;
                            break;
                        }
                    case "D":
                        {
                            DevType = LEDTypeCD_DFS;
                            break;
                        }
                    case "P":
                        {
                            DevType = LEDTypeCD_PeopleCnt;
                            break;
                        }
                }

                return $"INSERT INTO tb_device_info " +
                    $"(SITE_ID, DEVICE_TYPE_CD, DEVICE_IP, DEVICE_PORT, DEVICE_NAME, COMPANY_CD, MODEL_NAME) " +
                    $"VALUES (" +
                    $"'{dinfo.SiteID}', " +
                    $"'{DevType}', " +
                    $"'{dinfo.IP}', " +
                    $"'{dinfo.Port}', " +
                    $"'{dinfo.Name}', " +
                    $"'001', " +
                    $"'LED' " +
                    $");";
            }

            public static string DelDevice(DeviceInfo dinfo)
            {
                return $"DELETE FROM tb_device_info WHERE DEVICE_ID = '{dinfo.ID}';";
            }

            //public static string ModDevice(DeviceInfo dinfo)
            //{
            //    string DevType = LEDTypeCD_Default;

            //    switch (dinfo.SiteID[0].ToString())
            //    {
            //        case "S":
            //            {
            //                DevType = LEDTypeCD_Default;
            //                break;
            //            }
            //        case "D":
            //            {
            //                DevType = LEDTypeCD_DFS;
            //                break;
            //            }
            //        case "P":
            //            {
            //                DevType = LEDTypeCD_PeopleCnt;
            //                break;
            //            }
            //    }

            //    return $"UPDATE tb_device_info SET " +
            //        $"SITE_ID = '{dinfo.SiteID}', " +
            //        $"DEVICE_TYPE_CD = '{DevType}', " +
            //        $"DEVICE_IP = '{dinfo.IP}', " +
            //        $"DEVICE_PORT = '{dinfo.Port}', " +
            //        $"DEVICE_NAME = '{dinfo.Name}', " +
            //        $"COMPANY_CD = '001', " +
            //        $"MODEL_NAME = 'LED', " +
            //        $"MOD_USER_ID = 'amdin', " +
            //        $"MOD_DATE_TIME = '{dinfo.ModDate.ToString("yyyy/MM/dd HH:mm:ss")}' " +
            //        $"WHERE DEVICE_ID = '{dinfo.ID}';";
            //}

            public static string ModDevice(DeviceInfo dinfo)
            {
                string DevType = LEDTypeCD_Default;

                switch (dinfo.SiteID[0].ToString())
                {
                    case "S":
                        {
                            DevType = LEDTypeCD_Default;
                            break;
                        }
                    case "D":
                        {
                            DevType = LEDTypeCD_DFS;
                            break;
                        }
                    case "P":
                        {
                            DevType = LEDTypeCD_PeopleCnt;
                            break;
                        }
                }

                return $"UPDATE tb_device_info SET " +
                    $"SITE_ID = '{dinfo.SiteID}', " +
                    $"DEVICE_TYPE_CD = '{DevType}', " +
                    $"DEVICE_IP = '{dinfo.IP}', " +
                    $"DEVICE_PORT = '{dinfo.Port}', " +
                    $"DEVICE_NAME = '{dinfo.Name}', " +
                    $"COMPANY_CD = '001', " +
                    $"MODEL_NAME = 'LED' " +
                    $"WHERE DEVICE_ID = '{dinfo.ID}';";
            }

            //public static string GetDeviceID(DeviceInfo dinfo)
            //{
            //    string DevType = LEDTypeCD_Default;

            //    switch (dinfo.SiteID[0].ToString())
            //    {
            //        case "S":
            //            {
            //                DevType = LEDTypeCD_Default;
            //                break;
            //            }
            //        case "D":
            //            {
            //                DevType = LEDTypeCD_DFS;
            //                break;
            //            }
            //        case "P":
            //            {
            //                DevType = LEDTypeCD_PeopleCnt;
            //                break;
            //            }
            //    }

            //    return $"SELECT " +
            //        $"DEVICE_ID AS {CommonColumnName.Device_ID} " +
            //        $"FROM tb_device_info WHERE " +
            //        $"SITE_ID ='{dinfo.SiteID}' " +
            //        $"AND DEVICE_TYPE_CD = '{DevType}' " +
            //        $"AND DEVICE_NAME = '{dinfo.Name}' " +
            //        $"AND DEVICE_IP = '{dinfo.IP}' " +
            //        $"AND DEVICE_PORT = '{dinfo.Port}' " +
            //        $"AND REG_DATE_TIME = '{dinfo.ModDate.ToString("yyyy/MM/dd HH:mm:ss")}';";
            //}

            public static string GetDeviceID(DeviceInfo dinfo)
            {
                string DevType = LEDTypeCD_Default;

                switch (dinfo.SiteID[0].ToString())
                {
                    case "S":
                        {
                            DevType = LEDTypeCD_Default;
                            break;
                        }
                    case "D":
                        {
                            DevType = LEDTypeCD_DFS;
                            break;
                        }
                    case "P":
                        {
                            DevType = LEDTypeCD_PeopleCnt;
                            break;
                        }
                }

                return $"SELECT " +
                    $"DEVICE_ID AS {CommonColumnName.Device_ID} " +
                    $"FROM tb_device_info WHERE " +
                    $"SITE_ID ='{dinfo.SiteID}' " +
                    $"AND DEVICE_TYPE_CD = '{DevType}' " +
                    $"AND DEVICE_NAME = '{dinfo.Name}' " +
                    $"AND DEVICE_IP = '{dinfo.IP}' " +
                    $"AND DEVICE_PORT = '{dinfo.Port}';";
            }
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

        DatabaseInfo _DBInfo_LED;
        public DatabaseInfo DBInfo_LED
        {
            get { return (this._DBInfo_LED) ?? (this._DBInfo_LED = new DatabaseInfo()); }
        }

        DatabaseInfo _DBInfo_IlligalParking;
        public DatabaseInfo DBInfo_IlligalParking
        {
            get { return (this._DBInfo_IlligalParking) ?? (this._DBInfo_IlligalParking = new DatabaseInfo()); }
        }

        DatabaseInfo _DBInfo_Smartplatform;
        public DatabaseInfo DBInfo_Smartplatform
        {
            get { return (this._DBInfo_Smartplatform) ?? (this._DBInfo_Smartplatform = new DatabaseInfo()); }
        }

        AESEncrypt _AESEnc;
        public AESEncrypt AESEnc
        {
            get { return (this._AESEnc) ?? (this._AESEnc = new AESEncrypt()); }
        }

        public string AdminPwd
        {
            get
            {
                //string Pwd = null;

                //DatabaseInfo.SqlData sqldata = DBInfo.ExcuteQuery(QueryStr.GetAdminAccount);

                //Pwd = AESEnc.Dec(sqldata.Data?["USER_PWD"][0]);

                //return Pwd;

                return UserInfos.FirstOrDefault(x => x.ID == "admin").PWD;
            }
        }

        SystemInfo _SysInfo;
        public SystemInfo SysInfo
        {
            get { return (this._SysInfo) ?? (this._SysInfo = new SystemInfo()); }
        }

        ObservableCollection<UserInfo_Server> _UserInfos;
        public ObservableCollection<UserInfo_Server> UserInfos
        {
            get { return (this._UserInfos) ?? (this._UserInfos = new ObservableCollection<UserInfo_Server>()); }
        }

        #endregion

        #region [ Func ]

        public bool CheckDuplicatedUser(string ID)
        {
            bool UseOK = false;

            UseOK = UserInfos.FirstOrDefault(x => x.ID == ID) == null ? true : false;

            return UseOK;
        }

        void ConfirmFolderExist()
        {
            PathInfo.Root.ConfirmRootDatas();

        }

        public void LoadDatas()
        {
            LoadAccounts(); // 양천 급한용으로 막음
            LoadSystem();
        }

        public void LoadAccounts()
        {
            DatabaseInfo.SqlData sqldata = DBInfo_LED.ExcuteQuery(QueryStr.LED_DB.GetAccounts);

            if (sqldata.Data == null)
            {
                {
                    string header = "경고";
                    string content = "데이터베이스에서 계정 정보를 불러올 수 없습니다.\n데이터베이스 정보를 확인해 주시기 바랍니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert((RadWindow)null, header, content, okbuttoncontent);
                    Environment.Exit(0);
                    return;
                }
            }

            for (int i = 0; i < sqldata.RowCount; i++)
            {
                UserInfo_Server uinfo = new UserInfo_Server();

                uinfo.ID = sqldata.Data["USER_ID"][i];
                uinfo.PWD = AESEnc.Dec(sqldata.Data["USER_PWD"][i]);
                uinfo.Name = sqldata.Data["USER_NAME"][i];
                //uinfo.RegDateTime = DateTime.Parse(sqldata.Data["REG_DATE_TIME"][i]);
                //uinfo.ModDateTime = DateTime.Parse(sqldata.Data["MOD_DATE_TIME"][i]);

                UserInfos.Add(uinfo);
            }
        }

        public void LoadSystem()
        {
            SysInfo.Load();
        }

        #endregion

        public void Init()
        {
            ConfirmFolderExist();

            DBInfo_LED.LoadDBInfo("LED_DB");
            DBInfo_IlligalParking.LoadDBInfo("IlligalParking_DB");
            DBInfo_Smartplatform.LoadDBInfo("Smartplatform_DB");

            LoadDatas();
        }

        public void Deinit()
        {

        }

        public GlobalVariable()
        {

        }
    }
}
