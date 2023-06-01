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
    public class UserManageWinViewModel : Notifier
    {

        #region [ Prop ]

        RadWindow OwnerWin = null;

        UserInfo_Server _SelectedUserInfo = new UserInfo_Server();
        public UserInfo_Server SelectedUserInfo
        {
            get { return _SelectedUserInfo; }
            set { _SelectedUserInfo = value; OnPropertyChanged("SelectedUserInfo"); }
        }

        ObservableCollection<UserInfo_Server> _UserInfos = new ObservableCollection<UserInfo_Server>();
        public ObservableCollection<UserInfo_Server> UserInfos
        {
            get { return _UserInfos; }
            set { _UserInfos = value; OnPropertyChanged("UserInfos"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand _AddCmd;
        public RelayCommand AddCmd
        {
            get { return _AddCmd ?? (_AddCmd = new RelayCommand(OnAdd)); }
        }

        void OnAdd()
        {
            AddUserWin win = new AddUserWin();
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            if (win.DialogResult == true)
            {
                UserInfo_Server uinfo = new UserInfo_Server();
                uinfo.ID = win.vm.ID;
                uinfo.Name = win.vm.Name;
                uinfo.PWD = win.vm.PWD;

                if (!uinfo.RegInfo())
                {
                    string header = "경고";
                    string content = "등록을 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                    return;
                }

                UserInfos.Add(uinfo);

                {
                    string header = "확인";
                    string content = "등록을 성공하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                }
            }
        }

        RelayCommand _DelCmd;
        public RelayCommand DelCmd
        {
            get { return _DelCmd ?? (_DelCmd = new RelayCommand(OnDel)); }
        }

        void OnDel()
        {
            if (SelectedUserInfo == null)
            {
                string header = "경고";
                string content = "삭제하려는 계정을 선택해주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                return;
            }

            if (SelectedUserInfo.ID == "admin")
            {
                string header = "경고";
                string content = "관리자 계정은 삭제하실 수 없습니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                return;
            }

            {
                string header = "경고";
                string content = $"해당 계정 데이터가 전부 삭제됩니다.\n정말로 삭제하시겠습니까?\n\n선택된 계정 ID : {SelectedUserInfo.Name}";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent))
                {
                    return;
                }
            }

            if (!SelectedUserInfo.DelInfo())
            {
                string header = "경고";
                string content = "삭제를 실패하였습니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                return;
            }

            UserInfos.Remove(SelectedUserInfo);

            {
                string header = "확인";
                string content = "삭제을 성공하였습니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
            }
            
        }

        RelayCommand _ModCmd;
        public RelayCommand ModCmd
        {
            get { return _ModCmd ?? (_ModCmd = new RelayCommand(OnMod)); }
        }

        void OnMod()
        {
            if (SelectedUserInfo == null)
            {
                string header = "경고";
                string content = "수정하려는 계정을 선택해주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                return;
            }

            ModUserWin win = new ModUserWin(SelectedUserInfo);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            if (win.DialogResult == true)
            {
                ModUser(win);
            }
        }

        RelayCommand<UserManageWin> _CloseCmd;
        public RelayCommand<UserManageWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<UserManageWin>(OnClose)); }
        }

        void OnClose(UserManageWin win)
        {
            win.Close();
        }

        #endregion

        #region [ Func ]

        void InitUI()
        {
            UserInfos = GlobalVariable.Instance().UserInfos;
        }

        void ModUser(ModUserWin win)
        {
            UserInfo_Server UpdateInfo = new UserInfo_Server();
            UpdateInfo.ID = win.vm.ID;
            UpdateInfo.Name = win.vm.Name;
            UpdateInfo.PWD = win.vm.PWD;
            //UpdateInfo.RegDateTime = SelectedUserInfo.RegDateTime;

            if (!UpdateInfo.ModInfo())
            {
                string header = "경고";
                string content = "수정을 실패하였습니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                return;
            }

            SelectedUserInfo.ID = win.vm.ID;
            SelectedUserInfo.Name = win.vm.Name;
            SelectedUserInfo.PWD = win.vm.PWD;
            //SelectedUserInfo.ModDateTime = UpdateInfo.ModDateTime;

            {
                string header = "확인";
                string content = "수정을 성공하였습니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
            }

        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public UserManageWinViewModel(RadWindow owner)
        {
            OwnerWin = owner;

            Init();
        }

    }
}
