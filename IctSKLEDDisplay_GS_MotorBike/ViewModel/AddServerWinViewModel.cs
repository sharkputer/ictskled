using IctSkCommon;
using IctSKLEDDisplay.Window;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDDisplay.ViewModel
{
    public class AddServerWinViewModel : Notifier
    {
        #region [ Prop ]

        RadWindow OwnerWin = null;

        string _Name = "MainServer";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        private ObservableCollection<string> _IPs = new ObservableCollection<string>();
        public ObservableCollection<string> IPs
        {
            get { return _IPs; }
            set { _IPs = value; OnPropertyChanged("IPs"); }
        }

        string _SelectedIP;
        public string SelectedIP
        {
            get { return _SelectedIP; }
            set { _SelectedIP = value; OnPropertyChanged("SelectedIP"); }
        }

        int _Port = 4574;
        public int Port
        {
            get { return _Port; }
            set { _Port = value; OnPropertyChanged("Port"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<AddServerWin> _AddCmd;
        public RelayCommand<AddServerWin> AddCmd
        {
            get { return _AddCmd ?? (_AddCmd = new RelayCommand<AddServerWin>(OnAdd)); }
        }

        void OnAdd(AddServerWin win)
        {
            if (Name == "")
            {
                string header = "경고";
                string content = "이름을 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if (!GlobalVariable.Instance().CheckDuplicatedServer(Name))
            {
                string header = "경고";
                string content = "해당 이름으로 생성된 서버가 이미 존재합니다.\n변경하여 다시 시도해주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if (SelectedIP == "")
            {
                string header = "경고";
                string content = "IP를 선택하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if (!(Port >= 0 && Port <= 65535))
            {
                string header = "경고";
                string content = "Port를 0 ~ 65535 값으로 올바르게 입력하시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if (!IctSkCommon.Sys.Network.IsTcpPortAvailable(SelectedIP, Port))
            {
                string header = "경고";
                string content = "이미 사용중인 IP 및 Port 입니다.\n변경하여 다시 시도해주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            {
                string header = "확인";
                string content = "해당 IP 및 Port로 추가하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";


                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style)) 
                {
                    win.DialogResult = true;
                    win.Close();
                }
            }
            
        }

        RelayCommand<AddServerWin> _CloseCmd;
        public RelayCommand<AddServerWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<AddServerWin>(OnClose)); }
        }

        void OnClose(AddServerWin win)
        {
            win.Close();
        }

        #endregion

        public AddServerWinViewModel(RadWindow owner)
        {
            OwnerWin = owner;

            foreach (string IP in IctSkCommon.Sys.Network.GetIPList())
            {
                IPs.Add(IP);
                SelectedIP = IP;
            }
        }
    }


}
