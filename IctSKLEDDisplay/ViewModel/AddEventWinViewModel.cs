using IctSkCommon;
using IctSKLEDDisplay.EditShapeModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;

namespace IctSKLEDDisplay.ViewModel
{
    public class AddEventWinViewModel : Notifier
    {
        #region [ Prop ]

        RadRibbonWindow OwnerWin = null;

        ObservableGraphSourceBase<NodeViewModelBase, LinkViewModelBase<NodeViewModelBase>> _EditShapeInfos = new ObservableGraphSourceBase<NodeViewModelBase, LinkViewModelBase<NodeViewModelBase>>();
        public ObservableGraphSourceBase<NodeViewModelBase, LinkViewModelBase<NodeViewModelBase>> EditShapeInfos
        {
            get { return _EditShapeInfos; }
            set { _EditShapeInfos = value; OnPropertyChanged("EditShapeInfos"); }
        }

        //Color _GridBackgroundColor = Colors.Black;
        //public Color GridBackgroundColor
        //{
        //    get { return _GridBackgroundColor; }
        //    set { _GridBackgroundColor = value; OnPropertyChanged("GridBackgroundColor"); }
        //}

        #endregion

        #region [ Evt ]

        RelayCommand _NewPage;
        public RelayCommand NewPage
        {
            get { return _NewPage ?? (_NewPage = new RelayCommand(OnNewPage)); }
        }

        void OnNewPage()
        {
            EditShapeInfos.Clear();
        }

        #endregion

        public AddEventWinViewModel(RadRibbonWindow owner)
        {
            OwnerWin = owner;

            for (int i = 100; i < 200; i += 10)
            {
                EditShapeInfos.AddNode(new ESFigure($"P ({i}),({i})", i, i));
            }
        }
    }
}
