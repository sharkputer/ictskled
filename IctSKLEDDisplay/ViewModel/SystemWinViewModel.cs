using IctSkCommon;
using IctSkCommon.Utils;
using IctSKLEDDisplay.Model;
using IctSKLEDDisplay.Window;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDDisplay.ViewModel
{
    public class SystemWinViewModel : Notifier
    {
        #region [ Prop ]

        RadWindow OwnerWin = null;

        SystemInfo SysInfo = null;

        bool _PCRestart_IsActivate = false;
        public bool PCRestart_IsActivate
        {
            get { return _PCRestart_IsActivate; }
            set { _PCRestart_IsActivate = value; OnPropertyChanged("PCRestart_IsActivate"); }
        }

        TimeSpan _PCRestart_RunTime = new TimeSpan(23, 59, 0);
        public TimeSpan PCRestart_RunTime
        {
            get { return _PCRestart_RunTime; }
            set { _PCRestart_RunTime = value; OnPropertyChanged("PCRestart_RunTime"); }
        }

        bool _PCRestart_ProgramAutoStart = false;
        public bool PCRestart_ProgramAutoStart
        {
            get { return _PCRestart_ProgramAutoStart; }
            set { _PCRestart_ProgramAutoStart = value; OnPropertyChanged("PCRestart_ProgramAutoStart"); }
        }

        public string AccountPassword
        {
            get { return (OwnerWin as SystemWin).PW_Box.Password; }
            set { (OwnerWin as SystemWin).PW_Box.Password = value; }
        }

        public string AccountPasswordConfirm
        {
            get { return (OwnerWin as SystemWin).PW_Box2.Password; }
            set { (OwnerWin as SystemWin).PW_Box2.Password = value; }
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

            if (AccountPassword != AccountPasswordConfirm)
            {
                string header = "경고";
                string content = "비밀번호와 비밀번호 확인이 일치하지 않습니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                return;
            }

            if (!CheckPasswordFormat(AccountPassword))
            {
                string header = "경고";
                string content = "비밀번호는 9자 이상, 대문자 1개 이상, 특수문자 1개 이상,\n숫자 1개 이상 조합으로 설정해주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                return;
            }

            {

                string header = "확인";
                string content = "시스템 설정 정보를 저장하시겠습니까?";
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
            PCRestart_IsActivate = SysInfo.PCRestart_IsActivate;
            PCRestart_RunTime = SysInfo.PCRestart_RunTime;
            PCRestart_ProgramAutoStart = SysInfo.PCRestart_ProgramAutoStart;

            AccountPassword = GlobalVariable.Instance().AccountPassword;
            AccountPasswordConfirm = GlobalVariable.Instance().AccountPassword;
        }

        bool CheckPasswordFormat(string pwd)
        {
            if (pwd != null && pwd.Length < 9) return false;

            Regex regexPass = new Regex(@"^(?=.*?[a-z])(?=.*?[A-Z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{9,}$", RegexOptions.IgnorePatternWhitespace);
            return regexPass.IsMatch(pwd);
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
