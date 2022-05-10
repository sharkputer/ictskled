using IctSKLEDCommon.Model;
using IctSKLEDCommon.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Telerik.Windows.Controls;
using Telerik.Windows.Diagrams.Core;

namespace IctSKLEDCommon.Window
{
    /// <summary>
    /// ModEventSignWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ModEventSignWin : RadRibbonWindow
    {
        static ModEventSignWin()
        {
            RadRibbonWindow.IsWindowsThemeEnabled = false;
        }

        public ModEventSignWinViewModel VM = null;
        public ModEventSignWin(string titlename, EventSignInfo eventsign)
        {
            InitializeComponent();

            VM = new ModEventSignWinViewModel(titlename, this, AddDiagramUndoRedoService, eventsign);
            this.DataContext = VM;

            Telerik.Windows.Controls.TextSearch.AutoCompleteTimeout = TimeSpan.FromSeconds(5);
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }


        private void PropertyDefinition_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            DiagramPane.RefreshThumbnail();
        }

        void AddDiagramUndoRedoService(Action undo, Action redo, string name = "")
        {
            if (RootDiagram.IsVisible)
            {
                UndoRedoService service = RootDiagram.ServiceLocator.GetService<IUndoRedoService>() as UndoRedoService;
                UndoableDelegateCommand undoableCommand = new UndoableDelegateCommand(name,
                    (o) => { redo(); },
                    (o) => { undo(); });
                service.ExecuteCommand(undoableCommand);
            }


        }
    }
}
