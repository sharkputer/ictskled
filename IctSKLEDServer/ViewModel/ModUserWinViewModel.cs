using IctSkCommon;
using IctSKLEDServer.Model;
using IctSKLEDServer.Window;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace IctSKLEDServer.ViewModel
{
    public class ModUserWinViewModel : Notifier
    {
        #region [ Prop ]

        ModUserWin OwnerWin = null;

        UserInfo UInfo = null;

        string _ID = "";
        public string ID
        {
            get { return _ID; }
            set { _ID = value; OnPropertyChanged("ID"); }
        }

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        public string PWD
        {
            get { return OwnerWin.RPB_PWD.Password; }
            set { OwnerWin.RPB_PWD.Password = value; }
        }

        public string PWD_Check
        {
            get { return OwnerWin.RPB_PWD_Check.Password; }
            set { OwnerWin.RPB_PWD_Check.Password = value; }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<ModUserWin> _ModCmd;
        public RelayCommand<ModUserWin> ModCmd
        {
            get { return _ModCmd ?? (_ModCmd = new RelayCommand<ModUserWin>(OnMod)); }
        }

        void OnMod(ModUserWin win)
        {
            if (Name == "")
            {
                string header = "경고";
                string content = "이름(별칭)을 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if (PWD == "")
            {
                string header = "경고";
                string content = "비밀번호를 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if (PWD != PWD_Check)
            {
                string header = "경고";
                string content = "비밀번호와 비밀번호 확인을 일치하게 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            {
                string header = "확인";
                string content = "해당 정보로 수정하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";


                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    win.DialogResult = true;
                    win.Close();
                }
            }

        }

        RelayCommand<ModUserWin> _CloseCmd;
        public RelayCommand<ModUserWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<ModUserWin>(OnClose)); }
        }

        void OnClose(ModUserWin win)
        {
            win.Close();
        }

        #endregion

        #region [ Func ]

        void InitUI()
        {
            ID = UInfo.ID;
            Name = UInfo.Name;
            PWD = UInfo.PWD;
            PWD_Check = UInfo.PWD;
        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public ModUserWinViewModel(ModUserWin owner, UserInfo userinfo)
        {
            OwnerWin = owner;
            UInfo = userinfo;

            Init();
        }
    }
}
