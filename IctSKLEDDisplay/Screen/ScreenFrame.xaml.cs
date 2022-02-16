using IctSKLEDDisplay.Model;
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
using System.Windows.Threading;

namespace IctSKLEDDisplay.Screen
{
    /// <summary>
    /// ScreenFrame.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ScreenFrame : System.Windows.Window
    {
        ScreenInfo vm = null;

        public ScreenFrame(ScreenInfo screeninfo)
        {
            InitializeComponent();

            vm = screeninfo;
            this.DataContext = vm;
          
        }

        #region [ Test ]

        void Test()
        {
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {

        }

        DispatcherTimer timer = new DispatcherTimer();

        #endregion


    }
}
