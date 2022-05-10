using IctSkCommon;
using IctSKLEDCommon.Model;
using IctSKLEDController.Window;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls;

namespace IctSKLEDController.ViewModel
{
    public class AddModGroupWinViewModel : Notifier
    {

        #region [ Prop ]

        RadWindow OwnerWin = null;

        AddMod WinState = AddMod.Add;

        public GroupInfo GInfo = null;

        public string HeaderText
        {
            get
            {
                string text = "";

                switch(WinState)
                {
                    case AddMod.Add:
                        {
                            text = "그룹 추가하기";
                            break;
                        }

                    case AddMod.Mod:
                        {
                            text = "그룹 수정하기";
                            break;
                        }
                }

                return text;
            }
        }

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        public string ActionCmdText
        {
            get
            {
                string text = "";

                switch (WinState)
                {
                    case AddMod.Add:
                        {
                            text = "추가";
                            break;
                        }

                    case AddMod.Mod:
                        {
                            text = "수정";
                            break;
                        }
                }

                return text;
            }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<AddModGroupWin> _ActionCmd;
        public RelayCommand<AddModGroupWin> ActionCmd
        {
            get { return _ActionCmd ?? (_ActionCmd = new RelayCommand<AddModGroupWin>(OnActionCmd)); }
        }

        void OnActionCmd(AddModGroupWin win)
        {
            if (Name == "")
            {
                string header = "경고";
                string content = "그룹 이름을 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                return;
            }

            switch(WinState)
            {
                case AddMod.Add:
                    {
                        {
                            string header = "확인";
                            string content = "해당 정보로 추가하시겠습니까?";
                            string okbuttoncontent = "확인";
                            string cancelbuttoncontent = "취소";


                            if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent))
                            {
                                win.DialogResult = true;
                                win.Close();
                            }
                        }

                        break;
                    }

                case AddMod.Mod:
                    {
                        {
                            string header = "확인";
                            string content = "해당 정보로 수정하시겠습니까?";
                            string okbuttoncontent = "확인";
                            string cancelbuttoncontent = "취소";


                            if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent))
                            {
                                win.DialogResult = true;
                                win.Close();
                            }
                        }

                        break;
                    }
            }
        }

        RelayCommand<AddModGroupWin> _CloseCmd;
        public RelayCommand<AddModGroupWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<AddModGroupWin>(OnCloseCmd)); }
        }

        void OnCloseCmd(AddModGroupWin win)
        {
            win.Close();
        }

        #endregion

        #region [ Func ]

        void InitUI()
        {
            if (GInfo != null)
            {
                Name = GInfo.Name;
            }
        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public AddModGroupWinViewModel(RadWindow owner, GroupInfo ginfo = null)
        {
            OwnerWin = owner;

            GInfo = ginfo;
            WinState = ginfo == null ? AddMod.Add : AddMod.Mod;

            Init();
        }

    }
}
