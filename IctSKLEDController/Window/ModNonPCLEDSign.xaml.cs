using IctSkCommon.Display;
using IctSKLEDController.ViewModel;
using System;
using System.Collections.Generic;
using System.IO;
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
using static IctSKLEDController.ViewModel.SetDeviceWinViewModel;

namespace IctSKLEDController.Window
{
    /// <summary>
    /// ModNonPCLEDSign.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ModNonPCLEDSign : RadWindow
    {
        public ModNonPCLEDSignViewModel vm = null;

        public ModNonPCLEDSign(NonPCLEDSign sign)
        {
            InitializeComponent();

            vm = new ModNonPCLEDSignViewModel(this, sign);
            this.DataContext = vm;
        }


        private void RTB_Sign_Loaded(object sender, RoutedEventArgs e)
        {
            // RTB_Sign.CaretFactory = new RadRichTextBoxCaretFactory();
            vm.InitRichTextBox();
            vm.LoadSign();
            //RTB_Sign.Document.PageWidth = 1000;
            //XamlFormatProvider xml = new XamlFormatProvider();
            //using (FileStream op = new FileStream(@"C:\Users\shark\Downloads\Ttest.txt", FileMode.OpenOrCreate))
            //{
            //    RTB_Sign.Document = xml.Import(op);

            //}
            //vm.LoadSign();
        }

    }
}
