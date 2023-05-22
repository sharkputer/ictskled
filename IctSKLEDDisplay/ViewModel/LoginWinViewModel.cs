using IctSkCommon;
using IctSkCommon.Utils;
using IctSKLEDDisplay.Window;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDDisplay.ViewModel
{
    public class LoginWinViewModel : Notifier
    {
        #region [ Prop ]

        RadWindow OwnerWin = null;

        Dictionary<string, string> Accounts = null;

        string _ID = "";
        public string ID
        {
            get { return _ID; }
            set { _ID = value; OnPropertyChanged("ID"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<LoginWin> _LoginCmd;
        public RelayCommand<LoginWin> LoginCmd
        {
            get { return _LoginCmd ?? (_LoginCmd = new RelayCommand<LoginWin>(OnLogin)); }
        }

        void OnLogin(LoginWin win)
        {
            string Pwd = win.PWBox.Password;

            if (Accounts != null)
            {
                if (Accounts.ContainsKey(ID))
                {
                    string CorrectPwd = Accounts[ID];

                    if (Pwd == CorrectPwd)
                    {
                        LogFile.WriteLog($"ID : {ID}, PW : {GlobalVariable.Instance().AESEnc.Enc(Pwd)} 로그인 성공");

                        win.DialogResult = true;
                        win.Close();
                        return;
                    }
                }
            }
            else if ((GlobalVariable.Instance().AccountId != null) &&
                (GlobalVariable.Instance().AccountPassword != null))
            {
                if ((ID == GlobalVariable.Instance().AccountId) &&
                    (Pwd == GlobalVariable.Instance().AccountPassword))
                {
                    LogFile.WriteLog($"ID : {ID}, PW : {GlobalVariable.Instance().AESEnc.Enc(Pwd)} 로그인 성공");

                    win.DialogResult = true;
                    win.Close();
                    return;
                }
            }
            else if (ID == "admin" &&
                Pwd == "********")
            {
                LogFile.WriteLog($"ID : {ID}, PW : {GlobalVariable.Instance().AESEnc.Enc(Pwd)} 로그인 성공");

                win.DialogResult = true;
                win.Close();
                return;
            }
            

            {
                LogFile.WriteLog($"ID : {ID}, PW : {GlobalVariable.Instance().AESEnc.Enc(Pwd)} 잘못된 로그인 시도");

                string header = "경고";
                string content = "로그인 정보가 올바르지 않습니다.\n다시 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
            }
        }

        RelayCommand<LoginWin> _CloseCmd;
        public RelayCommand<LoginWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<LoginWin>(OnClose)); }
        }

        void OnClose(LoginWin win)
        {
            win.Close();
        }

        #endregion

        public LoginWinViewModel(RadWindow owner, Dictionary<string, string> accounts = null)
        {
            OwnerWin = owner;
            Accounts = accounts;
        }
    }
}
