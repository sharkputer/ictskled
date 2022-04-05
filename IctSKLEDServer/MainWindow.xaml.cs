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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Telerik.Windows.Controls;

namespace IctSKLEDServer
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : RadWindow
    {
        public MainWindowViewModel vm = null;

        public MainWindow()
        {

            InitializeComponent();

            vm = new MainWindowViewModel(this);
            this.DataContext = vm;
        }

        

        private void Win_Closed(object sender, WindowClosedEventArgs e)
        {
            GlobalVariable.Instance().Deinit();
        }
    }
}
