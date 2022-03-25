using IctSKLEDDisplay.EditShapeModel;
using IctSKLEDDisplay.ViewModel;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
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
using System.Windows.Threading;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Diagrams;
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
        public AddEventWin(EventScreenCopy EScreenCopy)
        {
            InitializeComponent();

            vm = new AddEventWinViewModel(this, AddDiagramUndoRedoService, EScreenCopy);
            this.DataContext = vm;

            //vm.FitDiagramTimer();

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
