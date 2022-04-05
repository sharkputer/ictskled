using IctSKLEDController.Page;
using IctSKLEDController.ViewModel;
using IctSKLEDController.Window;
using Telerik.Windows.Controls;

namespace IctSKLEDController
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : RadWindow
    {
        MainWindowViewModel vm = null;

        public MainWindow()
        {
            InitPalette();

            InitializeComponent();

            vm = new MainWindowViewModel();
            this.DataContext = vm;

            TestGrid.Children.Add(new GroupPage());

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
    }
}
