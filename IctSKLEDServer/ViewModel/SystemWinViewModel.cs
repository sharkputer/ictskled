using IctSkCommon;
using IctSKLEDServer.Model;
using IctSKLEDServer.Window;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDServer.ViewModel
{
    public class SystemWinViewModel : Notifier
    {

        #region [ Prop ]

        SystemInfo SysInfo = null;

        RadWindow OwnerWin = null;

        private ObservableCollection<string> _IPs = new ObservableCollection<string>();
        public ObservableCollection<string> IPs
        {
            get { return _IPs; }
            set { _IPs = value; OnPropertyChanged("IPs"); }
        }

        string _MainServer_SelectedIP = "";
        public string MainServer_SelectedIP
        {
            get { return _MainServer_SelectedIP; }
            set { _MainServer_SelectedIP = value; OnPropertyChanged("MainServer_SelectedIP"); }
        }

        int _MainServer_Port = 0;
        public int MainServer_Port
        {
            get { return _MainServer_Port; }
            set { _MainServer_Port = value; OnPropertyChanged("MainServer_Port"); }
        }

        bool _RelayServer_IsActivate = false;
        public bool RelayServer_IsActivate
        {
            get { return _RelayServer_IsActivate; }
            set { _RelayServer_IsActivate = value; OnPropertyChanged("RelayServer_IsActivate"); }
        }

        bool _RelayServer_IsEqualMainServer = false;
        public bool RelayServer_IsEqualMainServer
        {
            get { return _RelayServer_IsEqualMainServer; }
            set { _RelayServer_IsEqualMainServer = value; OnPropertyChanged("RelayServer_IsEqualMainServer"); }
        }

        string _RelayServer_SelectedIP = "";
        public string RelayServer_SelectedIP
        {
            get { return _RelayServer_SelectedIP; }
            set { _RelayServer_SelectedIP = value; OnPropertyChanged("RelayServer_SelectedIP"); }
        }

        int _RelayServer_Port = 0;
        public int RelayServer_Port
        {
            get { return _RelayServer_Port; }
            set { _RelayServer_Port = value; OnPropertyChanged("RelayServer_Port"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<SystemWin> _ModCmd;
        public RelayCommand<SystemWin> ModCmd
        {
            get { return _ModCmd ?? (_ModCmd = new RelayCommand<SystemWin>(OnMod)); }
        }

        void OnMod(SystemWin win)
        {

            if (MainServer_SelectedIP == "" ||
                MainServer_SelectedIP == "127.0.0.1")
            {
                string header = "경고";
                string content = "메인 서버 IP를 선택하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if (!IctSkCommon.Sys.Network.IsTcpPortAvailable(MainServer_SelectedIP, MainServer_Port))
            {
                string header = "경고";
                string content = "메인 서버에 입력하신 IP 및 Port가 이미 사용 중 입니다.\n변경하여 다시 시도해주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if (RelayServer_IsActivate &&
                (!RelayServer_IsEqualMainServer)) 
            {
                if (RelayServer_SelectedIP == "" ||
                    RelayServer_SelectedIP == "127.0.0.1")
                {
                    string header = "경고";
                    string content = "릴레이 서버 IP를 선택하여 주시기 바랍니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                    return;
                }

                if (!IctSkCommon.Sys.Network.IsTcpPortAvailable(RelayServer_SelectedIP, RelayServer_Port))
                {
                    string header = "경고";
                    string content = "릴레이 서버에 입력하신 IP 및 Port가 이미 사용 중 입니다.\n변경하여 다시 시도해주시기 바랍니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                    return;
                }

                if ((MainServer_SelectedIP == RelayServer_SelectedIP) &&
                    (MainServer_Port == RelayServer_Port)) 
                {
                    string header = "경고";
                    string content = "메인 서버와 릴레이 서버의 IP 및 Port 정보가 동일합니다.\nIP 혹은 Port의 정보를 다르게 하시거나,\n메인 서버와 동일한 IP, Port를 체크해주시기 바랍니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                    return;
                }
            }


            {
                string header = "확인";
                string content = "서버 정보를 저장하겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";


                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    win.DialogResult = true;
                    win.Close();
                }
            }

        }

        RelayCommand<SystemWin> _CloseCmd;
        public RelayCommand<SystemWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<SystemWin>(OnClose)); }
        }

        void OnClose(SystemWin win)
        {
            win.Close();
        }

        #endregion

        #region [ Func ]

        void InitUI()
        {
            foreach (string IP in IctSkCommon.Sys.Network.GetIPList())
            {
                IPs.Add(IP);
            }

            MainServer_SelectedIP = SysInfo.MainServer.IP;
            MainServer_Port = SysInfo.MainServer.Port;
            SysInfo.MainServer.IsActivate = false;

            RelayServer_IsActivate = SysInfo.RelayServer.IsActivate;
            RelayServer_IsEqualMainServer = SysInfo.RelayServer.IsEqualMainServer;
            RelayServer_SelectedIP = SysInfo.RelayServer.IP;
            RelayServer_Port = SysInfo.RelayServer.Port;
            SysInfo.RelayServer.IsActivate = false;

        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public SystemWinViewModel(RadWindow owner, SystemInfo sysinfo)
        {
            OwnerWin = owner;
            SysInfo = sysinfo;

            Init();
        }

    }
}
