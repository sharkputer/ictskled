using IctSkCommon;
using IctSkCommon.Client;
using IctSKLEDCommon;
using IctSKLEDCommon.Model;
using IctSKLEDCommon.Model.Device;
using IctSKLEDCommon.Window;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDController.ViewModel
{
    public class MainWindowViewModel : Notifier
    {

        #region [ Prop ]

        RadWindow OwnerWin = null;

        bool _IsLogin = false;
        public bool IsLogin
        {
            get { return _IsLogin; }
            set { _IsLogin = value; OnPropertyChanged("IsLogin"); }
        }

        ObservableCollection<DeviceInfo> _DeviceInfos = new ObservableCollection<DeviceInfo>();
        public ObservableCollection<DeviceInfo> DeviceInfos
        {
            get { return _DeviceInfos; }
            set { _DeviceInfos = value; OnPropertyChanged("DeviceInfos"); }
        }

        DeviceInfo _SelectedDeviceInfo = null;
        public DeviceInfo SelectedDeviceInfo
        {
            get { return _SelectedDeviceInfo; }
            set { _SelectedDeviceInfo = value; OnPropertyChanged("SelectedDeviceInfo"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand _LoginoutCmd;
        public RelayCommand LoginoutCmd
        {
            get { return _LoginoutCmd ?? (_LoginoutCmd = new RelayCommand(OnLoginout)); }
        }

        void OnLoginout()
        {
            if (IsLogin)
            {
                IsLogin = false;
            }
            else
            {
                LoginWin win = new LoginWin();
                win.Owner = OwnerWin;
                win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                win.ShowDialog();

                if (win.DialogResult == true)
                    IsLogin = true;
            }
        }

        RelayCommand _RefreshListCmd;
        public RelayCommand RefreshListCmd
        {
            get { return _RefreshListCmd ?? (_RefreshListCmd = new RelayCommand(OnRefreshList)); }
        }

        void OnRefreshList()
        {
            try
            {
                string url = RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);

                ObservableCollection<GroupInfo> ResGroupInfos = new ObservableCollection<GroupInfo>();
                ObservableCollection<SiteInfo> ResIlligalParkingSiteInfos = new ObservableCollection<SiteInfo>();
                ObservableCollection<SiteInfo> ResSmartplatformSiteInfos = new ObservableCollection<SiteInfo>();
                ObservableCollection<DeviceInfo> ResIlligalParkingmDeviceInfos = new ObservableCollection<DeviceInfo>();
                ObservableCollection<DeviceInfo> ResSmartplatformDeviceInfos = new ObservableCollection<DeviceInfo>();

                // 그룹 정보
                {
                    JObject ReqJson = new JObject();
                    ReqJson[RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)RequestInfo.ToLEDServer.Code.GetGroup}";
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (Res.State != WebClientRequest.ResponseData.DataState.Success)
                    {
                        throw new Exception($"Error GetGroup : {Res.Ex.Message}");
                    }

                    JObject ResJson = JObject.Parse(Res.Response);
                    foreach (JObject data in ResJson[ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray])
                    {
                        GroupInfo ginfo = JsonConvert.DeserializeObject<GroupInfo>(data.ToString());
                        ResGroupInfos.Add(ginfo);
                    }
                }

                // 주정차 사이트 정보
                {
                    JObject ReqJson = new JObject();
                    ReqJson[RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)RequestInfo.ToLEDServer.Code.GetIlligalParkingSite}";
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (Res.State != WebClientRequest.ResponseData.DataState.Success)
                    {
                        throw new Exception($"Error GetIlligalParkingSite : {Res.Ex.Message}");
                    }

                    JObject ResJson = JObject.Parse(Res.Response);
                    foreach (JObject data in ResJson[ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray])
                    {
                        SiteInfo sinfo = JsonConvert.DeserializeObject<SiteInfo>(data.ToString());
                        ResIlligalParkingSiteInfos.Add(sinfo);
                    }
                }

                // 횡단보도 사이트 정보
                {
                    JObject ReqJson = new JObject();
                    ReqJson[RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)RequestInfo.ToLEDServer.Code.GetSmartPlatformSite}";
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (Res.State != WebClientRequest.ResponseData.DataState.Success)
                    {
                        throw new Exception($"Error GetSmartPlatformSite : {Res.Ex.Message}");
                    }

                    JObject ResJson = JObject.Parse(Res.Response);
                    foreach (JObject data in ResJson[ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray])
                    {
                        SiteInfo sinfo = JsonConvert.DeserializeObject<SiteInfo>(data.ToString());
                        ResSmartplatformSiteInfos.Add(sinfo);
                    }
                }

                // 주정차 장비 정보
                {
                    JObject ReqJson = new JObject();
                    ReqJson[RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)RequestInfo.ToLEDServer.Code.GetIlligalParkingDevice}";
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (Res.State != WebClientRequest.ResponseData.DataState.Success)
                    {
                        throw new Exception($"Error GetIlligalParkingDevice : {Res.Ex.Message}");
                    }

                    JObject ResJson = JObject.Parse(Res.Response);
                    foreach (JObject data in ResJson[ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray])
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
                    ReqJson[RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)RequestInfo.ToLEDServer.Code.GetSmartPlatformDevice}";
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (Res.State != WebClientRequest.ResponseData.DataState.Success)
                    {
                        throw new Exception($"Error GetSmartPlatformDevice : {Res.Ex.Message}");
                    }

                    JObject ResJson = JObject.Parse(Res.Response);
                    foreach (JObject data in ResJson[ResponseInfo.FromLEDServer.ResControl.JsonKey.DataArray])
                    {
                        DeviceInfo dinfo = JsonConvert.DeserializeObject<DeviceInfo>(data.ToString());

                        dinfo.Group = ResGroupInfos.FirstOrDefault(x => x.ID == dinfo.GroupID);
                        dinfo.Site = ResSmartplatformSiteInfos.FirstOrDefault(x => x.ID == dinfo.SiteID);

                        ResSmartplatformDeviceInfos.Add(dinfo);
                    }
                }

                GlobalVariable.Instance().GroupInfos.Clear();
                foreach (GroupInfo ginfo in ResGroupInfos)
                {
                    GlobalVariable.Instance().GroupInfos.Add(ginfo);
                }

                GlobalVariable.Instance().SiteInfos.Clear();
                foreach (SiteInfo sinfo in ResIlligalParkingSiteInfos)
                {
                    GlobalVariable.Instance().SiteInfos.Add(sinfo);
                }

                foreach (SiteInfo sinfo in ResSmartplatformSiteInfos)
                {
                    GlobalVariable.Instance().SiteInfos.Add(sinfo);
                }






                foreach (DeviceInfo dinfo in GlobalVariable.Instance().DeviceInfos)
                {
                    dinfo.Deinit();
                }

                GlobalVariable.Instance().DeviceInfos.Clear();
                foreach (DeviceInfo dinfo in ResIlligalParkingmDeviceInfos)
                {
                    dinfo.Init();
                    GlobalVariable.Instance().DeviceInfos.Add(dinfo);
                }

                foreach (DeviceInfo dinfo in ResSmartplatformDeviceInfos)
                {
                    dinfo.Init();
                    GlobalVariable.Instance().DeviceInfos.Add(dinfo);
                }

            }
            catch(Exception ex)
            {
                {
                    string header = "경고";
                    string content = $"아래와 같은 이유로 리스트를 불러오는데 실패하였습니다.\n\n{ex.Message}";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                    return;
                }
            }

            {
                string header = "확인";
                string content = $"리스트를 새로고침 하였습니다.";
                string okbuttoncontent = "닫기";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }
        }

        RelayCommand _ModListCmd;
        public RelayCommand ModListCmd
        {
            get { return _ModListCmd ?? (_ModListCmd = new RelayCommand(OnModList)); }
        }

        void OnModList()
        {

        }

        #endregion

        #region [ Func ]

        void InitUI()
        {

        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public MainWindowViewModel(RadWindow owner)
        {
            OwnerWin = owner;

            DeviceInfos = GlobalVariable.Instance().DeviceInfos;

#if DEBUG
            IsLogin = true;
#endif

        }

    }
}
