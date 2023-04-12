using IctSkCommon;
using IctSkCommon.Client;
using IctSkCommon.LED;
using IctSkCommon.Utils;
using IctSKLEDCommon;
using IctSKLEDCommon.Model;
using IctSKLEDCommon.Model.Device;
using IctSKLEDController.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls;

namespace IctSKLEDController
{
    public static class PathInfo
    {
        public static class Root
        {
            public static void ConfirmFolder()
            {
                ConfirmAndCreateFolder(Folder);
                ConfirmAndCreateFolder(Temp.Folder);
                ConfirmAndCreateFolder(Temp.PCSign.Folder);
                ConfirmAndCreateFolder(Temp.NonPCSign.Folder);
            }

            public static readonly string Folder = @"Datas";

            public static class Temp
            {
                public static readonly string Folder = $@"{Root.Folder}\Temp";

                public static class PCSign
                {
                    public static readonly string Folder = $@"{Temp.Folder}\PCSign";
                }

                public static class NonPCSign
                {
                    public static readonly string Folder = $@"{Temp.Folder}\NonPCSign";
                }

                public static class EventSign
                {
                    public static readonly string Folder = $@"{Temp.Folder}\EventSign";
                }
            }
        }

        public static void ClearFolder(string Path)
        {
            ConfirmAndDeleteFolder(Path);
            ConfirmAndCreateFolder(Path);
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

    public enum AddMod
    {
        Add,
        Mod,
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

        public readonly int MaxPCSignSizeBytes = 52428800; // 50MB

        ObservableCollection<GroupInfo> _GroupInfos;
        public ObservableCollection<GroupInfo> GroupInfos
        {
            get { return (this._GroupInfos) ?? (this._GroupInfos = new ObservableCollection<GroupInfo>()); }
        }

        ObservableCollection<SiteInfo> _SiteInfos;
        public ObservableCollection<SiteInfo> SiteInfos
        {
            get { return (this._SiteInfos) ?? (this._SiteInfos = new ObservableCollection<SiteInfo>()); }
        }

        ObservableCollection<DeviceInfo> _DeviceInfos;
        public ObservableCollection<DeviceInfo> DeviceInfos
        {
            get { return (this._DeviceInfos) ?? (this._DeviceInfos = new ObservableCollection<DeviceInfo>()); }
        }

        SystemInfo _SysInfo;
        public SystemInfo SysInfo
        {
            get { return (this._SysInfo) ?? (this._SysInfo = new SystemInfo()); }
        }

        UserInfo _CurrentUserInfo;
        public UserInfo CurrentUserInfo
        {
            get { return (this._CurrentUserInfo) ?? (this._CurrentUserInfo = new UserInfo()); }
            set { _CurrentUserInfo = value; }
        }

        #endregion

        #region [ Func ]

        public void RefreshList(RadWindow owner)
        {
            try
            {
                string url = PCLED.RequestInfo.ToLEDServer.ContorlURL(SysInfo.LEDServer_IP, SysInfo.LEDServer_Port);

                ObservableCollection<GroupInfo> ResGroupInfos = new ObservableCollection<GroupInfo>();
                ObservableCollection<SiteInfo> ResIlligalParkingSiteInfos = new ObservableCollection<SiteInfo>();
                ObservableCollection<SiteInfo> ResSmartplatformSiteInfos = new ObservableCollection<SiteInfo>();
                ObservableCollection<DeviceInfo> ResIlligalParkingmDeviceInfos = new ObservableCollection<DeviceInfo>();
                ObservableCollection<DeviceInfo> ResSmartplatformDeviceInfos = new ObservableCollection<DeviceInfo>();

                // 그룹 정보
                {
                    JObject ReqJson = new JObject();
                    ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.GetGroup}";
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (!Res.IsSuccess)
                    {
                        throw new Exception($"Error GetGroup : {Res.Ex.Message}");
                    }



                    JObject ResJson = JObject.Parse(Res.Response);

                    if (ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.ResultCode].ToString() !=
                        $"{(int)PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success}")
                    {
                        throw new Exception($"Error GetGroup : {Res.Ex.Message}");
                    }

                    foreach (JObject data in ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray])
                    {
                        GroupInfo ginfo = JsonConvert.DeserializeObject<GroupInfo>(data.ToString());
                        ResGroupInfos.Add(ginfo);
                    }
                }

                // 주정차 사이트 정보
                {
                    JObject ReqJson = new JObject();
                    ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.GetIlligalParkingSite}";
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (!Res.IsSuccess)
                    {
                        throw new Exception($"Error GetIlligalParkingSite : {Res.Ex.Message}");
                    }

                    JObject ResJson = JObject.Parse(Res.Response);

                    if (ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.ResultCode].ToString() !=
                        $"{(int)PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success}")
                    {
                        throw new Exception($"Error GetIlligalParkingSite : {Res.Ex.Message}");
                    }

                    foreach (JObject data in ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray])
                    {
                        SiteInfo sinfo = JsonConvert.DeserializeObject<SiteInfo>(data.ToString());
                        ResIlligalParkingSiteInfos.Add(sinfo);
                    }
                }

                // 횡단보도 사이트 정보
                {
                    JObject ReqJson = new JObject();
                    ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.GetSmartPlatformSite}";
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (!Res.IsSuccess)
                    {
                        throw new Exception($"Error GetSmartPlatformSite : {Res.Ex.Message}");
                    }

                    JObject ResJson = JObject.Parse(Res.Response);

                    if (ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.ResultCode].ToString() !=
                        $"{(int)PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success}")
                    {
                        throw new Exception($"Error GetSmartPlatformSite : {Res.Ex.Message}");
                    }

                    foreach (JObject data in ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray])
                    {
                        SiteInfo sinfo = JsonConvert.DeserializeObject<SiteInfo>(data.ToString());
                        ResSmartplatformSiteInfos.Add(sinfo);
                    }
                }

                // 주정차 장비 정보
                {
                    JObject ReqJson = new JObject();
                    ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.GetIlligalParkingDevice}";
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (!Res.IsSuccess)
                    {
                        throw new Exception($"Error GetIlligalParkingDevice : {Res.Ex.Message}");
                    }

                    JObject ResJson = JObject.Parse(Res.Response);

                    if (ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.ResultCode].ToString() !=
                        $"{(int)PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success}")
                    {
                        throw new Exception($"Error GetIlligalParkingDevice : {Res.Ex.Message}");
                    }

                    foreach (JObject data in ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray])
                    {
                        DeviceInfo dinfo = JsonConvert.DeserializeObject<DeviceInfo>(data.ToString());

                        dinfo.Group = ResGroupInfos.FirstOrDefault(x => x.ID == dinfo.GroupID);
                        dinfo.Site = ResIlligalParkingSiteInfos.FirstOrDefault(x => x.ID == dinfo.SiteID);

                        ResIlligalParkingmDeviceInfos.Add(dinfo);
                    }
                }

                // 횡단보도 장비 정보
                {
                    JObject ReqJson = new JObject();
                    ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.GetSmartPlatformDevice}";
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (!Res.IsSuccess)
                    {
                        throw new Exception($"Error GetSmartPlatformDevice : {Res.Ex.Message}");
                    }

                    JObject ResJson = JObject.Parse(Res.Response);

                    if (ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.ResultCode].ToString() !=
                        $"{(int)PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success}")
                    {
                        throw new Exception($"Error GetSmartPlatformDevice : {Res.Ex.Message}");
                    }

                    foreach (JObject data in ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray])
                    {
                        DeviceInfo dinfo = JsonConvert.DeserializeObject<DeviceInfo>(data.ToString());

                        dinfo.Group = ResGroupInfos.FirstOrDefault(x => x.ID == dinfo.GroupID);
                        dinfo.Site = ResSmartplatformSiteInfos.FirstOrDefault(x => x.ID == dinfo.SiteID);

                        ResSmartplatformDeviceInfos.Add(dinfo);
                    }
                }

                GroupInfos.Clear();
                foreach (GroupInfo ginfo in ResGroupInfos)
                {
                    GroupInfos.Add(ginfo);
                }

                SiteInfos.Clear();
                foreach (SiteInfo sinfo in ResIlligalParkingSiteInfos)
                {
                   SiteInfos.Add(sinfo);
                }

                foreach (SiteInfo sinfo in ResSmartplatformSiteInfos)
                {
                    SiteInfos.Add(sinfo);
                }






                foreach (DeviceInfo dinfo in DeviceInfos)
                {
                    dinfo.Deinit();
                }

                DeviceInfos.Clear();
                foreach (DeviceInfo dinfo in ResIlligalParkingmDeviceInfos)
                {
                    dinfo.Init();
                    DeviceInfos.Add(dinfo);
                }

                foreach (DeviceInfo dinfo in ResSmartplatformDeviceInfos)
                {
                    dinfo.Init();
                    DeviceInfos.Add(dinfo);
                }

            }
            catch (Exception ex)
            {
                {
                    string header = "경고";
                    string content = $"아래와 같은 이유로 리스트를 불러오는데 실패하였습니다.\n\n{ex.Message}";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(owner, header, content, okbuttoncontent);

                    LogFile.WriteLog($"RefreshList Error\n(Message)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");

                    return;
                }
            }

            {
                string header = "확인";
                string content = $"리스트를 새로고침 하였습니다.";
                string okbuttoncontent = "닫기";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(owner, header, content, okbuttoncontent);

                return;
            }
        }

        #endregion

        public void Init()
        {
            PathInfo.Root.ConfirmFolder();
        }

        public void Deinit()
        {

        }

        public GlobalVariable()
        {

        }
    }
}
