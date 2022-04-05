using IctSkCommon;
using IctSKLEDServer.Window;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDServer.ViewModel
{
    public class AddUserWinViewModel : Notifier
    {

        #region [ Prop ]

        AddUserWin OwnerWin = null;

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
        }

        public string PWD_Check
        {
            get { return OwnerWin.RPB_PWD_Check.Password; }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<AddUserWin> _AddCmd;
        public RelayCommand<AddUserWin> AddCmd
        {
            get { return _AddCmd ?? (_AddCmd = new RelayCommand<AddUserWin>(OnAdd)); }
        }

        void OnAdd(AddUserWin win)
        {
            if (ID == "")
            {
                string header = "경고";
                string content = "ID를 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if (!GlobalVariable.Instance().CheckDuplicatedUser(ID))
            {
                string header = "경고";
                string content = "이미 해당 ID 계정이 존재합니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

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
                string content = "해당 정보로 추가하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";


                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    win.DialogResult = true;
                    win.Close();
                }
            }

        }

        RelayCommand<AddUserWin> _CloseCmd;
        public RelayCommand<AddUserWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<AddUserWin>(OnClose)); }
        }

        void OnClose(AddUserWin win)
        {
            win.Close();
        }

        #endregion

        #region [ Func ]

        #endregion

        public AddUserWinViewModel(AddUserWin owner)
        {
            OwnerWin = owner;
        }

    }
}
