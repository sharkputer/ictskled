using IctSkCommon;
using IctSKLEDController.Model;
using IctSKLEDController.Window;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDController.ViewModel
{
    public class GroupWinViewModel : Notifier
    {
        #region [ Prop ]

        RadWindow OwnerWin = null;

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        string _AddrOld;
        public string AddrOld
        {
            get { return _AddrOld; }
            set { _AddrOld = value; OnPropertyChanged("AddrOld"); }
        }

        string _AddrNew;
        public string AddrNew
        {
            get { return _AddrNew; }
            set { _AddrNew = value; OnPropertyChanged("AddrNew"); }
        }

        string _Desc;
        public string Desc
        {
            get { return _Desc; }
            set { _Desc = value; OnPropertyChanged("Desc"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<GroupWin> _OKCmd;
        public RelayCommand<GroupWin> OKCmd
        {
            get { return _OKCmd ?? (_OKCmd = new RelayCommand<GroupWin>(OnOK)); }
        }

        void OnOK(GroupWin Win)
        {
            if (Name == "" ||
                Name == " ")
            {
                string header = "경고";
                string content = "* 표시가 된 부분은 반드시 입력해주세요.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
            }
            else
            {
                string header = "경고";
                string content = "그룹을 추가하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent)) 
                {
                    Win.DialogResult = true;
                    Win.Close();
                }
            }
        }


        #endregion

        public GroupWinViewModel(RadWindow owner)
        {
            OwnerWin = owner;
        }
    }
}
