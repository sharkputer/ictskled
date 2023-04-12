using IctSKLEDDisplay.Model;
using IctSkCommon;
using IctSKLEDDisplay.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace IctSKLEDDisplay.Window
{
    /// <summary>
    /// ModScreenWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ModScreenWin : RadWindow
    {
        public ModScreenWinViewModel vm = null;

        public ModScreenWin(ScreenInfo selectedscreen)
        {
            InitializeComponent();

            vm = new ModScreenWinViewModel(this, selectedscreen);
            this.DataContext = vm;
        }

         private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

    }
}
