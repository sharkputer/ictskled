using IctSKLEDDisplay.ViewModel;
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

namespace IctSKLEDDisplay
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : RadWindow
    {
        public MainWindowViewModel vm = null;

        public MainWindow()
        {
            InitPalette();

            InitializeComponent();

            vm = new MainWindowViewModel(this);
            this.DataContext = vm;
        }

        void InitPalette()
        {
            StyleManager.ApplicationTheme = new FluentTheme();

            FluentPalette.LoadPreset(FluentPalette.ColorVariation.Dark);

            //GreenPalette.LoadPreset(GreenPalette.ColorVariation.Light);

            //VisualStudio2013Palette.LoadPreset(VisualStudio2013Palette.ColorVariation.Dark);

            //CrystalPalette.Palette.WindowButtonsAlignment = ButtonsAlignment.Right;

            //ColorEdit.Pattern.TelerikThemes.Crystal.ColorValues colorval =
            //    ColorEdit.Pattern.TelerikThemes.Crystal.ChangeHue((Color)ColorConverter.ConvertFromString("#ffff29"));

            //CrystalPalette.Palette.AccentHighColor = colorval.AccentHighColor;
            //CrystalPalette.Palette.AccentLowColor = colorval.AccentLowColor;
            //CrystalPalette.Palette.AccentMouseOverHighColor = colorval.AccentMouseOverHighColor;
            //CrystalPalette.Palette.AccentMouseOverLowColor = colorval.AccentMouseOverLowColor;
            //CrystalPalette.Palette.AccentPressedColor = colorval.AccentPressedColor;
            //CrystalPalette.Palette.AccentFocusedColor = colorval.AccentFocusedColor;
            //CrystalPalette.Palette.AccentSelectedColor = colorval.AccentSelectedColor;
            //CrystalPalette.Palette.AccentBasicHighColor = colorval.AccentBasicHighColor;
            //CrystalPalette.Palette.AccentBasicLowColor = colorval.AccentBasicLowColor;
        }

        private void Win_Closed(object sender, WindowClosedEventArgs e)
        {
            GlobalVariable.Instance().Deinit();
        }
    }
}
