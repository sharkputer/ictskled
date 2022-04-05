using IctSkCommon;
using IctSkCommon.Utils;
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

namespace IctSKLEDServer
{
    public static class ResponseInfo
    {
        public static class ResControl
        {
            public enum Code
            {
                Success = 0,
                RequestError = 1,
                NonMatchCode = 2,
            }

            public static JObject GetResult(Code code)
            {
                JObject Json = new JObject();
                Json["result_code"] = (int)code;
                Json["result_desc"] = code.ToString();

                return Json;
            }

            public static JObject GetResult(Code code, Exception ex)
            {
                JObject Json = new JObject();
                Json["result_code"] = code.ToString();
                Json["result_desc"] = ex.Message;

                return Json;
            }
        }

    }

    public static class RequestInfo
    {
        public static class ReqControl
        {

            public enum Code
            {
                NonMatch = 0,
                GetIlligalParkingDevice = 1000,
                GetIlligalParkingSite = 1001,
                GetSmartPlatformDevice = 2000,
                GetSmartPlatformSite = 2001,
            }

            public static Code GetCode(string code)
            {
                Code ret = Code.NonMatch;

                try
                {
                    switch (int.Parse(code))
                    {
                        case (int)Code.GetIlligalParkingDevice:
                            {
                                ret = Code.GetIlligalParkingDevice;
                                break;
                            }
                        case (int)Code.GetIlligalParkingSite:
                            {
                                ret = Code.GetIlligalParkingSite;
                                break;
                            }
                        case (int)Code.GetSmartPlatformDevice:
                            {
                                ret = Code.GetSmartPlatformDevice;
                                break;
                            }
                        case (int)Code.GetSmartPlatformSite:
                            {
                                ret = Code.GetSmartPlatformSite;
                                break;
                            }
                    }
                }
                catch
                {
                    ret = Code.NonMatch;
                }

                return ret;
            }

        }
    }

    public static class PathInfo
    {
        public static class Root
        {
            public static readonly string Folder = @"Datas";

            public static void ConfirmRootDatas()
            {
                ConfirmAndCreateFolder(Folder);

            }

            public static class System
            {
                public static readonly string SystemInfoJson = $@"{Folder}\SystemInfo.json";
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
            public static readonly string Reg_Date = "REG_DATE_TIME";
            public static readonly string Mod_Date = "MOD_DATE_TIME";
        }

        public static class LED_DB
        {
            public static readonly string GetAdminAccount = "SELECT * FROM tb_user_info WHERE USER_ID = 'admin';";
            public static readonly string GetAccounts = "SELECT * FROM tb_user_info;";

            public static string RegAccount(UserInfo uinfo) { return $"INSERT INTO tb_user_info VALUES('{uinfo.ID}', '{uinfo.Name}', '{GlobalVariable.Instance().AESEnc.Enc(uinfo.PWD)}', '{uinfo.RegDateTime.ToString("yyyy/MM/dd HH:mm:ss")}', '{uinfo.ModDateTime.ToString("yyyy/MM/dd HH:mm:ss")}');"; }
            public static string ModAccount(UserInfo uinfo) { return $"UPDATE tb_user_info SET USER_ID = '{uinfo.ID}', USER_NAME = '{uinfo.Name}', USER_PWD = '{GlobalVariable.Instance().AESEnc.Enc(uinfo.PWD)}', REG_DATE_TIME = '{uinfo.RegDateTime.ToString("yyyy/MM/dd HH:mm:ss")}', MOD_DATE_TIME = '{uinfo.ModDateTime.ToString("yyyy/MM/dd HH:mm:ss")}' WHERE USER_ID = '{uinfo.ID}';"; }
            public static string DelAccount(UserInfo uinfo) { return $"DELETE FROM tb_user_info WHERE USER_ID = '{uinfo.ID}';"; }
        }

        public static class IlligalParking_DB
        {
            public static string LEDTypeCD
            {
                get
                {
                    string codes = AppConfiguration.GetAppConfig("IlligalParking_DB_LED_TYPE_CD") ?? "5";
                    string[] codearray = codes.Split(',');
                    string ret = "";

                    foreach (string code in codearray)
                    {
                        ret += string.Format("{0:D2}, ", int.Parse(code));
                    }

                    return ret.Substring(0, ret.Length - 2);
                }
            }


            public static readonly string GetDevice = "SELECT " +
                $"EQUIP_NO AS {CommonColumnName.Device_ID}, " +
                $"SITE_NO AS {CommonColumnName.Site_ID}, " +
                $"EQUIP_NAME AS {CommonColumnName.Device_Name}, " +
                $"IP AS {CommonColumnName.Device_IP}, " +
                $"PORT AS {CommonColumnName.Device_Port}, " +
                $"REG_DATE AS {CommonColumnName.Reg_Date}, " +
                $"MOD_DATE AS {CommonColumnName.Mod_Date}  " +
                $"FROM tb_equip_info WHERE EQUIP_SE_CD IN ({LEDTypeCD});";

            public static readonly string GetSite = "SELECT " +
                $"tb_site_info.SITE_NO AS {CommonColumnName.Site_ID}, " +
                $"SITE_NAME AS {CommonColumnName.Site_Name}, " +
                $"ADDR AS {CommonColumnName.Site_Addr}, " +
                $"OLD_ADDR AS {CommonColumnName.Site_Addr_Old}, " +
                $"tb_site_info.REG_DATE AS {CommonColumnName.Reg_Date}, " +
                $"tb_site_info.MOD_DATE AS {CommonColumnName.Mod_Date} " +
                "FROM tb_site_info " +
                "LEFT JOIN tb_equip_info " +
                "ON tb_site_info.SITE_NO = tb_equip_info.SITE_NO " +
                $"WHERE tb_equip_info.EQUIP_SE_CD IN ({LEDTypeCD});";
        }

        public static class Smartplatform_DB
        {
            public static string LEDTypeCD
            {
                get
                {
                    string codes = AppConfiguration.GetAppConfig("Smartplatform_DB_LED_TYPE_CD") ?? "6";
                    string[] codearray = codes.Split(',');
                    string ret = "";

                    foreach (string code in codearray)
                    {
                        ret += string.Format("{0:D3}, ", int.Parse(code));
                    }

                    return ret.Substring(0, ret.Length - 2);
                }
            }

            public static string SiteIDCD
            {
                get
                {
                    string codes = AppConfiguration.GetAppConfig("Smartplatform_DB_SITE_ID") ?? "S";
                    string[] codearray = codes.Split(',');
                    string ret = "";

                    foreach (string code in codearray)
                    {
                        ret += $"^{code}|";
                    }

                    return ret.Substring(0, ret.Length - 1);
                }
            }

            public static readonly string GetDevice = "SELECT " +
                $"DEVICE_ID AS {CommonColumnName.Device_ID}, " +
                $"SITE_ID AS {CommonColumnName.Site_ID}, " +
                $"DEVICE_NAME AS {CommonColumnName.Device_Name}, " +
                $"DEVICE_IP AS {CommonColumnName.Device_IP}, " +
                $"DEVICE_PORT AS {CommonColumnName.Device_Port}, " +
                $"REG_DATE_TIME AS {CommonColumnName.Reg_Date}, " +
                $"MOD_DATE_TIME AS {CommonColumnName.Mod_Date} " +
                "FROM tb_device_info " +
                $"WHERE DEVICE_TYPE_CD IN ({LEDTypeCD})" +
                $"AND SITE_ID REGEXP '{SiteIDCD}';";

            public static readonly string GetSite = "SELECT " +
                $"tb_site_info.SITE_ID AS {CommonColumnName.Site_ID}, " +
                $"SITE_NAME AS {CommonColumnName.Site_Name}, " +
                $"SITE_ADDR_NEW AS {CommonColumnName.Site_Addr}, " +
                $"SITE_ADDR_OLD AS {CommonColumnName.Site_Addr_Old}, " +
                $"tb_site_info.REG_DATE_TIME AS {CommonColumnName.Reg_Date}, " +
                $"tb_site_info.MOD_DATE_TIME  AS {CommonColumnName.Mod_Date} " +
                "FROM tb_site_info " +
                "LEFT JOIN tb_device_info " +
                "ON tb_device_info.SITE_ID = tb_site_info.SITE_ID " +
                $"WHERE tb_device_info.DEVICE_TYPE_CD IN ({LEDTypeCD}) " +
                $"AND tb_site_info.SITE_ID REGEXP '{SiteIDCD}';";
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

        ObservableCollection<UserInfo> _UserInfos;
        public ObservableCollection<UserInfo> UserInfos
        {
            get { return (this._UserInfos) ?? (this._UserInfos = new ObservableCollection<UserInfo>()); }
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

                    IctSkCommon.Dialog.RadSimpleDialog.Alert((RadWindow)null, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                    Environment.Exit(0);
                    return;
                }
            }

            for (int i = 0; i < sqldata.RowCount; i++)
            {
                UserInfo uinfo = new UserInfo();

                uinfo.ID = sqldata.Data["USER_ID"][i];
                uinfo.PWD = AESEnc.Dec(sqldata.Data["USER_PWD"][i]);
                uinfo.Name = sqldata.Data["USER_NAME"][i];
                uinfo.RegDateTime = DateTime.Parse(sqldata.Data["REG_DATE_TIME"][i]);
                uinfo.ModDateTime = DateTime.Parse(sqldata.Data["MOD_DATE_TIME"][i]);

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
