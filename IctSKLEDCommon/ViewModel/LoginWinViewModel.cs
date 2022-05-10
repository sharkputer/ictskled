using IctSkCommon;
using IctSkCommon.Client;
using IctSkCommon.LED;
using IctSKLEDCommon.Model;
using IctSKLEDCommon.Window;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDCommon.ViewModel
{
    public class LoginWinViewModel : Notifier
    {
        #region [ Prop ]

        RadWindow OwnerWin = null;

        Dictionary<string, string> Accounts = null;
        string AccountURL = null;
        public UserInfo CurrentUserInfo = null;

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
                        win.DialogResult = true;
                        win.Close();
                        return;
                    }
                }
            }
            if (AccountURL != null)
            {
                JObject ReqJson = new JObject();
                ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = $"{(int)PCLED.RequestInfo.ToLEDServer.Code.CheckAccount}";

                UserInfo uinfo = new UserInfo();
                uinfo.ID = ID;
                uinfo.PWD = Pwd;
                ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.UserInfo] = JsonConvert.SerializeObject(uinfo);

                WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(AccountURL, ReqJson);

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

                if (code == PCLED.ResponseInfo.FromLEDServer.ResControl.Code.LoginSuccess)
                {
                    CurrentUserInfo = JsonConvert.DeserializeObject<UserInfo>(ResJson[PCLED.ResponseInfo.FromLEDServer.ResControl.JsonKey.UserInfo].ToString());

                    win.DialogResult = true;
                    win.Close();
                    return;
                }
                else
                {
                    {
                        string header = "경고";
                        string content = "로그인 정보가 올바르지 않습니다.\n다시 입력하여 주시기 바랍니다.";
                        string okbuttoncontent = "확인";

                        IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                    }
                }

                return;
            }
            else if (ID == "admin" &&
                Pwd == "********")
            {
                win.DialogResult = true;
                win.Close();
                return;
            }
            

            {
                string header = "경고";
                string content = "로그인 정보가 올바르지 않습니다.\n다시 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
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

        public LoginWinViewModel(RadWindow owner, Dictionary<string, string> accounts = null, string accounturl = null)
        {
            OwnerWin = owner;
            Accounts = accounts;
            AccountURL = accounturl;
        }
    }
}
