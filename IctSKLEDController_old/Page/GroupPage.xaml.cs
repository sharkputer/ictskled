using IctSKLEDController.Model;
using IctSKLEDController.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.TreeView;
using Telerik.Windows.DragDrop;

namespace IctSKLEDController.Page
{
    /// <summary>
    /// GroupPage.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class GroupPage : UserControl
    {
        public GroupPageViewModel vm = null;

        public GroupPage()
        {
            InitializeComponent();

            vm = new GroupPageViewModel(this);
            DataContext = vm;

        }

    }
}
