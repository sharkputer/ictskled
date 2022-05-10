using IctSKLEDCommon.Model;
using IctSKLEDServer.Model;
using IctSKLEDServer.ViewModel;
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
using System.Windows.Shapes;
using Telerik.Windows.Controls;

namespace IctSKLEDServer.Window
{
    /// <summary>
    /// ModUserWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ModUserWin : RadWindow
    {
        public ModUserWinViewModel vm = null;

        public ModUserWin(UserInfo_Server uinfo)
        {
            InitializeComponent();

            vm = new ModUserWinViewModel(this, uinfo);
            this.DataContext = vm;
        }
    }
}
