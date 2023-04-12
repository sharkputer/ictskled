using IctSkCommon;
using IctSkCommon.Client;
using IctSkCommon.LED;
using IctSKLEDCommon;
using IctSKLEDCommon.Model;
using IctSKLEDCommon.Model.Device;
using IctSKLEDCommon.Window;
using IctSKLEDController.Window;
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
                LoginWin win = new LoginWin(null, PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port));
                win.Owner = OwnerWin;
                win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                win.ShowDialog();

                if (win.DialogResult == true)
                {
                    IsLogin = true;

                    GlobalVariable.Instance().CurrentUserInfo = win.vm.CurrentUserInfo;
                    GlobalVariable.Instance().RefreshList(OwnerWin);
                }
            }
        }

        RelayCommand _ReconnectAllLEDCmd;
        public RelayCommand ReconnectAllLEDCmd
        {
            get { return _ReconnectAllLEDCmd ?? (_ReconnectAllLEDCmd = new RelayCommand(OnReconnectAllLED)); }
        }

        void OnReconnectAllLED()
        {
            foreach (DeviceInfo dinfo in DeviceInfos)
            {
                dinfo.StartCheckOnce();
            }
        }

        RelayCommand _RefreshListCmd;
        public RelayCommand RefreshListCmd
        {
            get { return _RefreshListCmd ?? (_RefreshListCmd = new RelayCommand(OnRefreshList)); }
        }

        void OnRefreshList()
        {
            GlobalVariable.Instance().RefreshList(OwnerWin);
        }

        RelayCommand _ModListCmd;
        public RelayCommand ModListCmd
        {
            get { return _ModListCmd ?? (_ModListCmd = new RelayCommand(OnModList)); }
        }

        void OnModList()
        {
            //foreach (DeviceInfo dinfo in DeviceInfos)
            //{
            //    dinfo.StopCheck();
            //}

            ModListWin win = new ModListWin();
            win.Owner = OwnerWin;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            //foreach (DeviceInfo dinfo in DeviceInfos)
            //{
            //    dinfo.StartCheck();
            //}
        }

        RelayCommand _SetSingleDeviceCmd;
        public RelayCommand SetSingleDeviceCmd
        {
            get { return _SetSingleDeviceCmd ?? (_SetSingleDeviceCmd = new RelayCommand(OnSetSingleDevice)); }
        }

        void OnSetSingleDevice()
        {
            //foreach (DeviceInfo dinfo in DeviceInfos)
            //{
            //    dinfo.StopCheck();
            //}

            SetSingleDeviceWin win = new SetSingleDeviceWin();
            win.Owner = OwnerWin;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            //foreach (DeviceInfo dinfo in DeviceInfos)
            //{
            //    dinfo.StartCheck();
            //}
        }

        RelayCommand _SetDeviceCmd;
        public RelayCommand SetDeviceCmd
        {
            get { return _SetDeviceCmd ?? (_SetDeviceCmd = new RelayCommand(OnSetDevice)); }
        }

        void OnSetDevice()
        {
            //foreach (DeviceInfo dinfo in DeviceInfos)
            //{
            //    dinfo.StopCheck();
            //}

            SetDeviceWin win = new SetDeviceWin();
            win.Owner = OwnerWin;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            //foreach (DeviceInfo dinfo in DeviceInfos)
            //{
            //    dinfo.StartCheck();
            //}
        }

        RelayCommand _SetScheduleCmd;
        public RelayCommand SetScheduleCmd
        {
            get { return _SetScheduleCmd ?? (_SetScheduleCmd = new RelayCommand(OnSetSchedule)); }
        }

        void OnSetSchedule()
        {
            ScheduleSignWin win = new ScheduleSignWin();
            win.Owner = OwnerWin;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.ShowDialog();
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
            UserInfo uinfo = new UserInfo();
            uinfo.ID = "admin";
            uinfo.PWD = "********";
            uinfo.Name = "디버깅용 관리자";

            GlobalVariable.Instance().CurrentUserInfo = uinfo;

            IsLogin = true;


#endif

        }

    }
}
