using IctSkCommon;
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
using Telerik.Windows.Controls;

namespace IctSKLEDController.Window
{
    public class ReverseDateTimeWindViewModel : Notifier
    {

        #region [ Prop ]

        RadWindow OwnerWin = null;

        DateTime? _ReverseDate = DateTime.Now;
        public DateTime? ReverseDate
        {
            get { return _ReverseDate; }
            set { _ReverseDate = value; OnPropertyChanged("ReverseDate"); }
        }

        TimeSpan _ReverseTime = new TimeSpan();
        public TimeSpan ReverseTime
        {
            get { return _ReverseTime; }
            set { _ReverseTime = value; OnPropertyChanged("ReverseTime"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<ReverseDateTimeWin> _SendCmd = null;
        public RelayCommand<ReverseDateTimeWin> SendCmd
        {
            get { return _SendCmd ?? (_SendCmd = new RelayCommand<ReverseDateTimeWin>(OnSend)); }
        }

        void OnSend(ReverseDateTimeWin win)
        {
            win.DialogResult = true;
            win.Close();
        }

        #endregion

        public ReverseDateTimeWindViewModel(RadWindow owner)
        {
            OwnerWin = owner;
        }

    }


    /// <summary>
    /// ReverseDateTimeWin.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class ReverseDateTimeWin : RadWindow
    {
        public ReverseDateTimeWindViewModel VM = null;

        public ReverseDateTimeWin()
        {
            InitializeComponent();

            VM = new ReverseDateTimeWindViewModel(this);
            this.DataContext = VM;
        }
    }
}
