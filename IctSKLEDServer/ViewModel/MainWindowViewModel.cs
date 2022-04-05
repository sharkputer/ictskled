using IctSkCommon;
using IctSKLEDDisplay.Window;
using IctSKLEDServer.Model;
using IctSKLEDServer.Window;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDServer.ViewModel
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

        SystemInfo _SysInfo = null;
        public SystemInfo SysInfo
        {
            get { return _SysInfo; }
            set { _SysInfo = value; OnPropertyChanged("SysInfo"); }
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
                {
                    string header = "경고";
                    string content = "서버 프로그램 로그인은 관리자 계정만 로그인 됩니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                }

                Dictionary<string, string> AdminAccount = new Dictionary<string, string>();
                AdminAccount.Add("admin", GlobalVariable.Instance().AdminPwd);

                LoginWin win = new LoginWin(AdminAccount);
                //LoginWin win = new LoginWin(); // 양천 급한용
                win.Owner = OwnerWin;
                win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                win.ShowDialog();

                if (win.DialogResult == true)
                    IsLogin = true;
            }
        }

        RelayCommand _SystemCmd;
        public RelayCommand SystemCmd
        {
            get { return _SystemCmd ?? (_SystemCmd = new RelayCommand(OnSystem)); }
        }

        void OnSystem()
        {
            {
                string header = "확인";
                string content = "시스템 정보를 수정하는 동안 동작 중인 서버는 비활성화 처리됩니다.\n수정하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";


                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    return;
                }
            }

            bool IsActivate_MainServer = SysInfo.MainServer.IsActivate;
            bool IsActivate_RelayServer = SysInfo.RelayServer.IsActivate;

            Window.SystemWin win = new Window.SystemWin(SysInfo);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            if (win.DialogResult == true)
            {
                ModSystem(win);
            }
            else
            {
                SysInfo.RelayServer.IsActivate = IsActivate_RelayServer;
            }

            SysInfo.MainServer.IsActivate = IsActivate_MainServer;

            SysInfo.Save();
        }

        RelayCommand _SystemRestartCmd;
        public RelayCommand SystemRestartCmd
        {
            get { return _SystemRestartCmd ?? (_SystemRestartCmd = new RelayCommand(OnSystemRestart)); }
        }

        void OnSystemRestart()
        {
            SysInfo.IsActivate = false;
            SysInfo.IsActivate = true;
        }

        RelayCommand _AccountCmd;
        public RelayCommand AccountCmd
        {
            get { return _AccountCmd ?? (_AccountCmd = new RelayCommand(OnAccount)); }
        }

        void OnAccount()
        {
            UserManageWin win = new UserManageWin();
            win.Owner = OwnerWin;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.ShowDialog();
        }

        #endregion

        #region [ Func ]

        void ModSystem(Window.SystemWin win)
        {
            SysInfo.MainServer.IP = win.vm.MainServer_SelectedIP;
            SysInfo.MainServer.Port = win.vm.MainServer_Port;

            SysInfo.RelayServer.IsEqualMainServer = win.vm.RelayServer_IsEqualMainServer;
            SysInfo.RelayServer.IP = win.vm.RelayServer_SelectedIP;
            SysInfo.RelayServer.Port = win.vm.RelayServer_Port;
            SysInfo.RelayServer.IsActivate = win.vm.RelayServer_IsActivate;
        }

        #endregion

        public MainWindowViewModel(RadWindow owner)
        {
            OwnerWin = owner;
            SysInfo = GlobalVariable.Instance().SysInfo;
        }

    }
}
