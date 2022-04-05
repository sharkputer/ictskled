using IctSkCommon;
using IctSKLEDController.Model;
using IctSKLEDController.Window;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace IctSKLEDController.ViewModel
{
    public class FloorSelectWinViewModel : Notifier
    {
        #region [ Prop ]

        ObservableCollection<TreeItemInfo> _TreeItems = new ObservableCollection<TreeItemInfo>();
        public ObservableCollection<TreeItemInfo> TreeItems
        {
            get { return _TreeItems; }
            set { _TreeItems = value; OnPropertyChanged("TreeItems"); }
        }

        TreeItemInfo _SelectedItem = new TreeItemInfo();
        public TreeItemInfo SelectedItem
        {
            get { return _SelectedItem; }
            set { _SelectedItem = value; OnPropertyChanged("SelectedItem"); }
        }

        RadWindow OwnerWin = null;

        TreeItemType Type = TreeItemType.None;

        #endregion

        #region [ Evt ]

        RelayCommand<FloorSelectWin> _SelCmd;
        public RelayCommand<FloorSelectWin> SelCmd
        {
            get { return _SelCmd ?? (_SelCmd = new RelayCommand<FloorSelectWin>(OnSel)); }
        }

        void OnSel(FloorSelectWin win)
        {
            if (SelectedItem.Type != Type)
            {
                string header = "경고";
                string content = "선택한 위치가 올바르지 않습니다.\n다시 선택해 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                return;
            }

            {
                string header = "확인";
                string content = "해당 위치를 선택하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent))
                {
                    win.DialogResult = true;
                    win.Close();
                }
            }
        }

        #endregion

        public FloorSelectWinViewModel(RadWindow owner, TreeItemType type)
        {
            TreeItems = GlobalVariable.Instance().Groups;
            OwnerWin = owner;
            Type = type;
        }
    }
}
