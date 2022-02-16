using IctSKLEDDisplay.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using Telerik.Windows.Diagrams.Core;

namespace IctSKLEDDisplay.Window
{
    /// <summary>
    /// AddEventWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class AddEventWin : RadRibbonWindow
    {
        static AddEventWin()
        {
            RadRibbonWindow.IsWindowsThemeEnabled = false;
        }

        public AddEventWinViewModel vm = null;
        public AddEventWin()
        {
            InitializeComponent();

            vm = new AddEventWinViewModel(this);
            this.DataContext = vm;
        }


        private void RadRibbonButton_Click(object sender, RoutedEventArgs e)
        {

        }

        

        private void RadRibbonButton_Click_1(object sender, RoutedEventArgs e)
        {
            using (var stream = File.Open(@"xDiagram.png", FileMode.Create))
            {
                diagram.ExportToImage(stream, null, new Rect(10, 10, 150, 150), new Size(200, 600), backgroundBrush: new SolidColorBrush(Colors.Black));
            }
        }
    }

   
}
