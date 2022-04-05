using IctSkCommon;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDController.Model
{
    public class TreeItemInfo : Notifier
    {
        #region [ Prop ]

        TreeItemType _Type = TreeItemType.None;
        public TreeItemType Type
        {
            get { return _Type; }
            set { _Type = value; OnPropertyChanged("Type"); }
        }

        string _Name;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        ObservableCollection<TreeItemInfo> _SubItems = new ObservableCollection<TreeItemInfo>();
        public ObservableCollection<TreeItemInfo> SubItems
        {
            get { return _SubItems; }
            set { _SubItems = value; OnPropertyChanged("SubItems"); }
        }

        #endregion

        public TreeItemInfo()
        {

        }
    }

    public enum TreeItemType
    {
        None = 0,
        Device,
        Site,
        Group,
        User
    }
}
