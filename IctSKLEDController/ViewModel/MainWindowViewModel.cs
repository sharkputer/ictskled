using IctSkCommon;
using IctSkCommon.Client;
using IctSKLEDController.Model.Device;
using IctSKLEDDisplay.Window;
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
            string url = "http://192.168.219.40:8000/ReqControl";
            JObject json = new JObject();
            json["code"] = "2001";
            WebClientRequest.ResponseData response = WebClientRequest.RequestPost(url, json);


        }

        #endregion

        public MainWindowViewModel(RadWindow owner)
        {
            OwnerWin = owner;


#if DEBUG
            IsLogin = true;
#endif

        }

    }
}
