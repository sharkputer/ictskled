using IctSKLEDCommon.Model.Device;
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
using System.Windows.Shapes;
using Telerik.Windows.Controls;

namespace IctSKLEDController.Window
{
    /// <summary>
    /// AddModDeviceWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class AddModDeviceWin : RadWindow
    {
        public AddModDeviceWinViewModel vm = null;

        public AddModDeviceWin(DeviceInfo dinfo = null)
        {
            InitializeComponent();

            vm = new AddModDeviceWinViewModel(this, dinfo);
            this.DataContext = vm;
        }
    }
}
