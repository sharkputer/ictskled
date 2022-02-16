using IctSkCommon;
using IctSKLEDController.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDController.ViewModel
{
    public class MainWindowViewModel : Notifier
    {
        #region [ Prop ]

        ObservableCollection<TreeItemInfo> _TreeItems = new ObservableCollection<TreeItemInfo>();
        public ObservableCollection<TreeItemInfo> TreeItems
        {
            get { return _TreeItems; }
            set { _TreeItems = value; OnPropertyChanged("TreeItems"); }
        }

        #endregion

        public MainWindowViewModel()
        {
            TreeItems = GlobalVariable.Instance().Groups;
        }
    }
}
