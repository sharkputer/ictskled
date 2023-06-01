using IctSkCommon;
using IctSkCommon.Client;
using IctSkCommon.LED;
using IctSKLEDCommon;
using IctSKLEDCommon.Model;
using IctSKLEDCommon.Model.Device;
using IctSKLEDController.Window;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls;

namespace IctSKLEDController.ViewModel
{
    public class ModListWinViewModel : Notifier
    {

        #region [ Prop ]

        RadWindow OwnerWin = null;

        int _TabSelectedIndex = 0;
        public int TabSelectedIndex
        {
            get { return _TabSelectedIndex; }
            set
            {
                _TabSelectedIndex = value;
                OnPropertyChanged("TabSelectedIndex");
                OnPropertyChanged("AddToolTip");
                OnPropertyChanged("DelToolTip");
                OnPropertyChanged("ModToolTip");
            }
        }

        #region [ ToolTip ]

        public string AddToolTip
        {
            get
            {
                string ToolTip = "";

                switch (TabSelectedIndex)
                {
                    case 0:
                        {
                            ToolTip = "그룹 추가";
                            break;
                        }
                    case 1:
                        {
                            ToolTip = "장비 추가";
                            break;
                        }
                }

                return ToolTip;
            }
        }

        public string DelToolTip
        {
            get
            {
                string ToolTip = "";

                switch (TabSelectedIndex)
                {
                    case 0:
                        {
                            ToolTip = "그룹 삭제";
                            break;
                        }
                    case 1:
                        {
                            ToolTip = "장비 삭제";
                            break;
                        }
                }

                return ToolTip;
            }
        }

        public string ModToolTip
        {
            get
            {
                string ToolTip = "";

                switch (TabSelectedIndex)
                {
                    case 0:
                        {
                            ToolTip = "그룹 수정";
                            break;
                        }
                    case 1:
                        {
                            ToolTip = "장비 수정";
                            break;
                        }
                }

                return ToolTip;
            }
        }

        #endregion

        ObservableCollection<GroupInfo> _GroupInfos = null;
        public ObservableCollection<GroupInfo> GroupInfos
        {
            get
            {
                if (_GroupInfos == null)
                {
                    _GroupInfos = GlobalVariable.Instance().GroupInfos;
                }

                return _GroupInfos;
            }
        }

        GroupInfo _SelectedGroupInfo = null;
        public GroupInfo SelectedGroupInfo
        {
            get { return _SelectedGroupInfo; }
            set { _SelectedGroupInfo = value; OnPropertyChanged("SelectedGroupInfo"); }
        }

        ObservableCollection<DeviceInfo> _DeviceInfos = null;
        public ObservableCollection<DeviceInfo> DeviceInfos
        {
            get
            {
                if (_DeviceInfos == null)
                {
                    _DeviceInfos = GlobalVariable.Instance().DeviceInfos;
                }

                return _DeviceInfos;
            }
        }

        DeviceInfo _SelectedDeviceInfo = null;
        public DeviceInfo SelectedDeviceInfo
        {
            get { return _SelectedDeviceInfo; }
            set { _SelectedDeviceInfo = value; OnPropertyChanged("SelectedDeviceInfo"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand _AddCmd;
        public RelayCommand AddCmd
        {
            get { return _AddCmd ?? (_AddCmd = new RelayCommand(OnAdd)); }
        }

        void OnAdd()
        {
            switch(TabSelectedIndex)
            {
                case 0:
                    {
                        AddModGroupWin win = new AddModGroupWin();
                        win.Owner = OwnerWin;
                        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        win.ShowDialog();

                        if (win.DialogResult == true)
                        {
                            GroupInfo ginfo = new GroupInfo();
                            ginfo.Name = win.vm.Name;

                            //DateTime now = DateTime.Now;
                            //ginfo.RegDate = now;
                            //ginfo.ModDate = now;

                            AddGroup(ginfo);
                        }

                        break;
                    }
                case 1:
                    {
                        AddModDeviceWin win = new AddModDeviceWin();
                        win.Owner = OwnerWin;
                        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        win.ShowDialog();

                        if (win.DialogResult == true)
                        {
                            DeviceInfo dinfo = new DeviceInfo();
                            dinfo.Group = win.vm.SelectedGroupInfo;
                            dinfo.Site = win.vm.SelectedSiteInfo;
                            dinfo.Name = win.vm.Name;
                            dinfo.IP = $"{win.vm.IP_A}.{win.vm.IP_B}.{win.vm.IP_C}.{win.vm.IP_D}";
                            dinfo.Port = win.vm.Port;

                            //DateTime now = DateTime.Now;
                            //dinfo.RegDate = now;
                            //dinfo.ModDate = now;


                            AddDevice(dinfo);
                        }

                        break;
                    }
            }
        }

        RelayCommand _DelCmd;
        public RelayCommand DelCmd
        {
            get { return _DelCmd ?? (_DelCmd = new RelayCommand(OnDel)); }
        }

        void OnDel()
        {
            switch (TabSelectedIndex)
            {
                case 0:
                    {
                        if (SelectedGroupInfo == null)
                        {
                            string header = "경고";
                            string content = "삭제하려는 그룹을 선택해주시기 바랍니다.";
                            string okbuttoncontent = "확인";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                            return;
                        }

                        {
                            string header = "확인";
                            string content = $"아래의 그룹을 삭제하시겠습니까?\n\n그룹 명 : {SelectedGroupInfo.Name}";
                            string okbuttoncontent = "확인";
                            string cancelbuttoncontent = "취소";


                            if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent))
                            {
                                return;
                            }
                        }

                        DelGroup(SelectedGroupInfo);

                        break;
                    }
                case 1:
                    {
                        if (SelectedDeviceInfo == null)
                        {
                            string header = "경고";
                            string content = "삭제하려는 장비를 선택해주시기 바랍니다.";
                            string okbuttoncontent = "확인";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                            return;
                        }

                        {
                            string header = "확인";
                            string content = $"아래의 장비을 삭제하시겠습니까?\n\n 장비 명 : {SelectedDeviceInfo.Name}\nIP : {SelectedDeviceInfo.IP}\nPort : {SelectedDeviceInfo.Port}";
                            string okbuttoncontent = "확인";
                            string cancelbuttoncontent = "취소";


                            if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent))
                            {
                                return;
                            }
                        }

                        DelDevice(SelectedDeviceInfo);

                        break;
                    }
            }
        }

        RelayCommand _ModCmd;
        public RelayCommand ModCmd
        {
            get { return _ModCmd ?? (_ModCmd = new RelayCommand(OnMod)); }
        }

        void OnMod()
        {
            switch (TabSelectedIndex)
            {
                case 0:
                    {
                        if (SelectedGroupInfo == null)
                        {
                            string header = "경고";
                            string content = "수정하려는 그룹을 선택해주시기 바랍니다.";
                            string okbuttoncontent = "확인";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                            return;
                        }

                        AddModGroupWin win = new AddModGroupWin(SelectedGroupInfo);
                        win.Owner = OwnerWin;
                        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        win.ShowDialog();

                        if (win.DialogResult == true)
                        {
                            GroupInfo ginfo = new GroupInfo();
                            ginfo.ID = win.vm.GInfo.ID;
                            ginfo.Name = win.vm.Name;

                            //DateTime now = DateTime.Now;
                            //ginfo.ModDate = now;

                            ModGroup(ginfo);
                        }

                        break;
                    }
                case 1:
                    {
                        if (SelectedDeviceInfo == null)
                        {
                            string header = "경고";
                            string content = "수정하려는 장비을 선택해주시기 바랍니다.";
                            string okbuttoncontent = "확인";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                            return;
                        }

                        AddModDeviceWin win = new AddModDeviceWin(SelectedDeviceInfo);
                        win.Owner = OwnerWin;
                        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        win.ShowDialog();

                        if (win.DialogResult == true)
                        {
                            DeviceInfo dinfo = new DeviceInfo();
                            dinfo.Group = win.vm.SelectedGroupInfo;
                            dinfo.Site = win.vm.SelectedSiteInfo;
                            dinfo.ID = win.vm.DInfo.ID;
                            dinfo.Name = win.vm.Name;
                            dinfo.IP = $"{win.vm.IP_A}.{win.vm.IP_B}.{win.vm.IP_C}.{win.vm.IP_D}";
                            dinfo.Port = win.vm.Port;

                            //DateTime now = DateTime.Now;
                            //dinfo.ModDate = now;


                            ModDevice(dinfo);
                        }

                        break;
                    }
            }
        }

        #endregion

        #region [ Func ]

        void AddGroup(GroupInfo ginfo)
        {
            string URL = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);

            JObject ReqJson = new JObject();
            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.AddGroup}";
            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.GroupInfo] = JsonConvert.SerializeObject(ginfo);
            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.UserInfo] = JsonConvert.SerializeObject(GlobalVariable.Instance().CurrentUserInfo);

            WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(URL, ReqJson);

            if (!Res.IsSuccess)
            {
                {
                    string header = "경고";
                    string content = "서버와 연결을 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }

            JObject ResJson = JObject.Parse(Res.Response);

            PCLED.ResponseInfo.FromLEDServer.ResControl.Code code = (PCLED.ResponseInfo.FromLEDServer.ResControl.Code)int.Parse(ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.ResultCode].ToString());

            if (code == PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success)
            {
                {
                    string header = "확인";
                    string content = "해당 그룹 추가를 성공하였습니다.\n리스트가 갱신됩니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                }

                GlobalVariable.Instance().RefreshList(OwnerWin);
            }
            else
            {
                {
                    string header = "경고";
                    string content = "해당 그룹 추가를 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }
        }

        void AddDevice(DeviceInfo dinfo)
        {
            string URL = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);

            JObject ReqJson = new JObject();
            
            switch(dinfo.DType)
            {
                case DBType.SmartPlatform:
                    {
                        ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.AddSmartPlatformDevice}";
                        break;
                    }
                case DBType.IlligalParking:
                    {
                        ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.AddIlligalParkingDevice}";
                        break;
                    }
            }

            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.DeviceInfo] = JsonConvert.SerializeObject(dinfo);

            WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(URL, ReqJson);

            if (!Res.IsSuccess)
            {
                {
                    string header = "경고";
                    string content = "서버와 연결을 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }

            JObject ResJson = JObject.Parse(Res.Response);

            PCLED.ResponseInfo.FromLEDServer.ResControl.Code code = (PCLED.ResponseInfo.FromLEDServer.ResControl.Code)int.Parse(ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.ResultCode].ToString());

            if (code == PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success)
            {
                {
                    string header = "확인";
                    string content = "해당 장비 추가를 성공하였습니다.\n리스트가 갱신됩니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                }

                GlobalVariable.Instance().RefreshList(OwnerWin);
            }
            else
            {
                {
                    string header = "경고";
                    string content = "해당 장비 추가를 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }
        }

        void DelGroup(GroupInfo ginfo)
        {
            string URL = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);

            JObject ReqJson = new JObject();
            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.DelGroup}";
            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.GroupInfo] = JsonConvert.SerializeObject(ginfo);

            WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(URL, ReqJson);

            if (!Res.IsSuccess)
            {
                {
                    string header = "경고";
                    string content = "서버와 연결을 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }

            JObject ResJson = JObject.Parse(Res.Response);

            PCLED.ResponseInfo.FromLEDServer.ResControl.Code code = (PCLED.ResponseInfo.FromLEDServer.ResControl.Code)int.Parse(ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.ResultCode].ToString());

            if (!Res.IsSuccess)
            {
                {
                    string header = "확인";
                    string content = "해당 그룹 삭제를 성공하였습니다.\n리스트가 갱신됩니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                }

                GlobalVariable.Instance().RefreshList(OwnerWin);
            }
            else
            {
                {
                    string header = "경고";
                    string content = "해당 그룹 삭제를 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }
        }

        void DelDevice(DeviceInfo dinfo)
        {
            string URL = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);

            JObject ReqJson = new JObject();

            switch (dinfo.DType)
            {
                case DBType.SmartPlatform:
                    {
                        ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.DelSmartPlatformDevice}";
                        break;
                    }
                case DBType.IlligalParking:
                    {
                        ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.DelIlligalParkingDevice}";
                        break;
                    }
            }

            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.DeviceInfo] = JsonConvert.SerializeObject(dinfo);

            WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(URL, ReqJson);

            if (!Res.IsSuccess)
            {
                {
                    string header = "경고";
                    string content = "서버와 연결을 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }

            JObject ResJson = JObject.Parse(Res.Response);

            PCLED.ResponseInfo.FromLEDServer.ResControl.Code code = (PCLED.ResponseInfo.FromLEDServer.ResControl.Code)int.Parse(ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.ResultCode].ToString());

            if (!Res.IsSuccess)
            {
                {
                    string header = "확인";
                    string content = "해당 장비 삭제를 성공하였습니다.\n리스트가 갱신됩니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                }

                GlobalVariable.Instance().RefreshList(OwnerWin);
            }
            else
            {
                {
                    string header = "경고";
                    string content = "해당 장비 삭제를 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }
        }

        void ModGroup(GroupInfo ginfo)
        {
            string URL = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);

            JObject ReqJson = new JObject();
            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.ModGroup}";
            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.GroupInfo] = JsonConvert.SerializeObject(ginfo);
            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.UserInfo] = JsonConvert.SerializeObject(GlobalVariable.Instance().CurrentUserInfo);

            WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(URL, ReqJson);

            if (!Res.IsSuccess)
            {
                {
                    string header = "경고";
                    string content = "서버와 연결을 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }

            JObject ResJson = JObject.Parse(Res.Response);

            PCLED.ResponseInfo.FromLEDServer.ResControl.Code code = (PCLED.ResponseInfo.FromLEDServer.ResControl.Code)int.Parse(ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.ResultCode].ToString());

            if (code == PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success)
            {
                {
                    string header = "확인";
                    string content = "해당 그룹 수정를 성공하였습니다.\n리스트가 갱신됩니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                }

                GlobalVariable.Instance().RefreshList(OwnerWin);
            }
            else
            {
                {
                    string header = "경고";
                    string content = "해당 그룹 수정를 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }
        }

        void ModDevice(DeviceInfo dinfo)
        {
            string URL = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);

            JObject ReqJson = new JObject();

            switch (dinfo.DType)
            {
                case DBType.SmartPlatform:
                    {
                        ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.ModSmartPlatformDevice}";
                        break;
                    }
                case DBType.IlligalParking:
                    {
                        ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.ModIlligalParkingDevice}";
                        break;
                    }
            }

            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.DeviceInfo] = JsonConvert.SerializeObject(dinfo);

            WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(URL, ReqJson);

            if (!Res.IsSuccess)
            {
                {
                    string header = "경고";
                    string content = "서버와 연결을 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }

            JObject ResJson = JObject.Parse(Res.Response);

            PCLED.ResponseInfo.FromLEDServer.ResControl.Code code = (PCLED.ResponseInfo.FromLEDServer.ResControl.Code)int.Parse(ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.ResultCode].ToString());

            if (code == PCLED.ResponseInfo.FromLEDServer.ResControl.Code.Success)
            {
                {
                    string header = "확인";
                    string content = "해당 장비 수정을 성공하였습니다.\n리스트가 갱신됩니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                }

                GlobalVariable.Instance().RefreshList(OwnerWin);
            }
            else
            {
                {
                    string header = "경고";
                    string content = "해당 장비 수정을 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    return;
                }
            }
        }

        #endregion

        public ModListWinViewModel(RadWindow owner)
        {
            OwnerWin = owner;
        }

    }
}
