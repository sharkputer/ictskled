using IctSKLEDDisplay.Model;
using IctSKLEDDisplay.Model.ScreenConfig;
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

            //Init();


        }

        //DispatcherTimer dt = new DispatcherTimer();

        //public void Init()
        //{
        //    dt.Interval = TimeSpan.FromSeconds(5);
        //    dt.Tick += Dt_Tick;
        //    dt.Start();
        //}

        //private void Dt_Tick(object sender, EventArgs e)
        //{
        //    dt.Stop();

        //    SavePNGFile(((BaseViewConfig)Test.Items[0]).View.Source as BitmapImage, "Test.png", PngInterlaceOption.Default);

        //    dt.Start();
        //}

        //public void SavePNGFile(BitmapSource bitmapSource, string filePath, PngInterlaceOption pngInterlaceOption)
        //{
        //    PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();

        //    pngBitmapEncoder.Interlace = pngInterlaceOption;

        //    pngBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapSource));

        //    using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        //    {
        //        pngBitmapEncoder.Save(fileStream);
        //    }
        //}
    }
}
