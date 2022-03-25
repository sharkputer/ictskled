using IctSkCommon;
using IctSKLEDDisplay.Model;
using IctSKLEDDisplay.Window;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;
using static IctSKLEDDisplay.Model.ServerInfo;

namespace IctSKLEDDisplay.ViewModel
{
    public class ModServerWinViewModel : Notifier
    {
        #region [ Prop ]

        ServerInfo SelectedServer = null;

        RadWindow OwnerWin = null;

        string _Name = "";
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

        int _Port = 0;
        public int Port
        {
            get { return _Port; }
            set { _Port = value; OnPropertyChanged("Port"); }
        }

        bool _IsActivate = false;
        public bool IsActivate
        {
            get { return _IsActivate; }
            set
            {
                _IsActivate = value;
                OnPropertyChanged("IsActivate");
            }
        }

        ObservableCollection<EventState> _CopyEventStates = new ObservableCollection<EventState>();
        public ObservableCollection<EventState> CopyEventStates
        {
            get { return _CopyEventStates; }
            set { _CopyEventStates = value; OnPropertyChanged("CopyEventStates"); }
        }

        ObservableCollection<ServerScreenInfo> _CopyServerScreenInfos = new ObservableCollection<ServerScreenInfo>();
        public ObservableCollection<ServerScreenInfo> CopyServerScreenInfos
        {
            get { return _CopyServerScreenInfos; }
            set { _CopyServerScreenInfos = value; OnPropertyChanged("CopyServerScreenInfos"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<ModServerWin> _ModCmd;
        public RelayCommand<ModServerWin> ModCmd
        {
            get { return _ModCmd ?? (_ModCmd = new RelayCommand<ModServerWin>(OnMod)); }
        }

        void OnMod(ModServerWin win)
        {
            if (Name == "")
            {
                string header = "경고";
                string content = "이름을 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if ((SelectedServer.Name != Name) &&
                (!GlobalVariable.Instance().CheckDuplicatedServer(Name)))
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

            if (((SelectedServer.IP != SelectedIP) ||
                (SelectedServer.Port != Port)) &&
                (!IctSkCommon.Sys.Network.IsTcpPortAvailable(SelectedIP, Port)))
            {
                string header = "경고";
                string content = "이미 사용중인 IP 및 Port 입니다.\n변경하여 다시 시도해주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            {
                string header = "확인";
                string content = "안정적인 정보 변경을 위해 해당 서버를 종료 후 변경합니다.\n 서버 정보를 저장하겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";


                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    win.DialogResult = true;
                    win.Close();
                }
            }

        }

        RelayCommand<ModServerWin> _CloseCmd;
        public RelayCommand<ModServerWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<ModServerWin>(OnClose)); }
        }

        void OnClose(ModServerWin win)
        {
            win.Close();
        }

        #endregion

        #region [ Func ]

        void InitUI()
        {
            Name = SelectedServer.Name;

            foreach (string IP in IctSkCommon.Sys.Network.GetIPList())
            {
                IPs.Add(IP);
            }

            SelectedIP = SelectedServer.IP;
            Port = SelectedServer.Port;
            IsActivate = SelectedServer.IsActivate;

            foreach (EventState EState in SelectedServer.EventStates)
            {
                EventState EStateClone = new EventState();
                EStateClone.EventCode = EState.EventCode;
                EStateClone.IsActivate = EState.IsActivate;

                CopyEventStates.Add(EStateClone);
            }

            foreach (ServerScreenInfo SSInfo in SelectedServer.ServerScreenInfos)
            {
                ServerScreenInfo SSInfoClone = new ServerScreenInfo();
                SSInfoClone.Screen = SSInfo.Screen;
                SSInfoClone.IsActivate = SSInfo.IsActivate;

                CopyServerScreenInfos.Add(SSInfoClone);
            }


        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public ModServerWinViewModel(RadWindow owner, ServerInfo selectedserver)
        {
            OwnerWin = owner;
            SelectedServer = selectedserver;

            Init();
        }
    }
}
