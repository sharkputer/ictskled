using IctSkCommon;
using IctSKLEDController.Model;
using IctSKLEDController.Window;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace IctSKLEDController.ViewModel
{
    public class GroupPageViewModel : Notifier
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
            set
            {
                _SelectedItem = value;
                OnPropertyChanged("SelectedItem");

                if (value != null &&
                    value.Type == TreeItemType.Group)
                {
                    ChangeSelect(value);
                }
            }
        }

        void ChangeSelect(TreeItemInfo item)
        {
            GroupInfo groupinfo = (GroupInfo)item;

            Name = groupinfo.Name;
            AddrOld = groupinfo.AddrOld;
            AddrNew = groupinfo.AddrNew;
            Desc = groupinfo.Desc;
            RegDateTime = groupinfo.RegDateTime;
            ModDateTime = groupinfo.ModDateTime;

            string floor = "";
            foreach (string flr in groupinfo.FloorInfo) { floor += $"{flr}/"; }
            Floor = floor.Substring(0, floor.Length - 1);
        }

        UserControl OwnerPage = null;

        string _Floor = "";
        public string Floor
        {
            get { return _Floor; }
            set { _Floor = value; OnPropertyChanged("Floor"); }
        }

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

        DateTime _RegDateTime = new DateTime(1900, 1, 1, 1, 1, 1);
        public DateTime RegDateTime
        {
            get { return _RegDateTime; }
            set { _RegDateTime = value; OnPropertyChanged("RegDateTime"); }
        }

        DateTime _ModDateTime = new DateTime(1900, 1, 1, 1, 1, 1);
        public DateTime ModDateTime
        {
            get { return _ModDateTime; }
            set { _ModDateTime = value; OnPropertyChanged("ModDateTime"); }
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
            if (!(SelectedItem is GroupInfo) &&
                !(SelectedItem is UserInfo))
            {
                string header = "경고";
                string content = "상위 그룹이 선택되지 않았습니다.\n추가하실 그룹의 상위 그룹을 선택해 주십시오.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(RadWindow.GetParentRadWindow(OwnerPage), header, content, okbuttoncontent);
                return;
            }

            GroupWin win = new GroupWin();
            win.Owner = RadWindow.GetParentRadWindow(OwnerPage);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            if (win.DialogResult == true)
            {
                ResultHttp result = GlobalVariable.Instance().SendSvr();

                if (result.SendOK)
                {
                    int group_id = 0;
                    int parent_id = 0;
                    /// Get Parent ID

                    if (SelectedItem is GroupInfo)
                    {
                        parent_id = ((GroupInfo)SelectedItem).GroupID;
                    }
                    else if (SelectedItem is UserInfo)
                    {
                        parent_id = ((UserInfo)SelectedItem).UserId;
                    }

                    GroupInfo group = new GroupInfo();
                    group.GroupID = group_id;
                    group.ParentGroupID = parent_id;
                    group.Name = win.vm.Name;
                    group.AddrOld = win.vm.AddrOld;
                    group.AddrNew = win.vm.AddrNew;
                    group.Desc = win.vm.Desc;

                    string header = "성공";
                    string content = "추가되었습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(RadWindow.GetParentRadWindow(OwnerPage), header, content, okbuttoncontent);
                }
                else
                {
                    string header = "실패";
                    string content = "아래의 사유로 실패하였습니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(RadWindow.GetParentRadWindow(OwnerPage), header, content, okbuttoncontent);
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
            if (!(SelectedItem is GroupInfo))
            {
                string header = "경고";
                string content = "그룹이 선택되지 않았습니다.\n삭제하실 그룹의 상위 그룹을 선택해 주십시오.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(RadWindow.GetParentRadWindow(OwnerPage), header, content, okbuttoncontent);
                return;
            }

            {
                string header = "경고";
                string content = "그룹을 삭제할 경우 해당 그룹 안의 사이트 및 장비도 삭제됩니다.\n정말로 삭제하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";

                if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(RadWindow.GetParentRadWindow(OwnerPage), header, content, okbuttoncontent, cancelbuttoncontent))
                {
                    return;
                }
            }
            
            ResultHttp result = GlobalVariable.Instance().SendSvr();

            if (result.SendOK)
            {


                string header = "성공";
                string content = "삭제되었습니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(RadWindow.GetParentRadWindow(OwnerPage), header, content, okbuttoncontent);
            }
            else
            {
                string header = "실패";
                string content = "아래의 사유로 실패하였습니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(RadWindow.GetParentRadWindow(OwnerPage), header, content, okbuttoncontent);
            }
        }

        RelayCommand _SaveCmd;
        public RelayCommand SaveCmd
        {
            get { return _SaveCmd ?? (_SaveCmd = new RelayCommand(OnSave)); }
        }

        void OnSave()
        {

        }

        RelayCommand _ChangeFloorCmd;
        public RelayCommand ChangeFloorCmd
        {
            get { return _ChangeFloorCmd ?? (_ChangeFloorCmd = new RelayCommand(OnChangeFloor)); }
        }

        void OnChangeFloor()
        {
            FloorSelectWin win = new FloorSelectWin(TreeItemType.Group);
            win.Owner = RadWindow.GetParentRadWindow(OwnerPage);
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            if (win.DialogResult == true)
            {
                // 변경 시
                //ResultHttp result = GlobalVariable.Instance().SendSvr();

                //if (result.SendOK)
                //{
                //    win.vm.SelectedItem.SubItems.Add(SelectedItem);
                //    (SelectedItem as GroupInfo).ParentGruop.SubItems.Remove(SelectedItem);


                //    string header = "성공";
                //    string content = "추가되었습니다.";
                //    string okbuttoncontent = "확인";

                //    IctSkCommon.Dialog.RadSimpleDialog.Alert(RadWindow.GetParentRadWindow(OwnerPage), header, content, okbuttoncontent);                    
                //}
                //else
                //{
                //    string header = "실패";
                //    string content = "아래의 사유로 실패하였습니다.";
                //    string okbuttoncontent = "확인";

                //    IctSkCommon.Dialog.RadSimpleDialog.Alert(RadWindow.GetParentRadWindow(OwnerPage), header, content, okbuttoncontent);
                //}
            }
        }

        #endregion

        public GroupPageViewModel(UserControl owner)
        {
            TreeItems = GlobalVariable.Instance().Groups;
            OwnerPage = owner;
        }
    }
}
