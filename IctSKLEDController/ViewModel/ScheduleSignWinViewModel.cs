using IctSkCommon;
using IctSkCommon.LED;
using IctSKLEDCommon.Model;
using IctSKLEDController.Window;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDController.ViewModel
{
    public class ScheduleSignWinViewModel : Notifier
    {
        #region [ Class ]

        public class PCSigns : PCLED.SignInfo
        {
            #region [ Binding Prop ]

            public string Index { get; set; }
            public string Name { get; set; }

            #endregion

            #region [ Binding Command ]

            private RelayCommand _DetailSignCmd = null;
            public RelayCommand DetailSignCmd
            {
                get { return _DetailSignCmd ?? (_DetailSignCmd = new RelayCommand(OnDetailSign)); }
            }

            private void OnDetailSign()
            {

            }

            #endregion

            public PCSigns(string filepath, JObject info = null) : base(filepath, info)
            {

            }
        }

        public class NonPCSigns : NonPCLED.LEDCommon.SignInfo
        {
            #region [ Binding Prop ]

            public string Index { get; set; }
            public string Name { get; set; }

            #endregion

            #region [ Binding Command ]

            private RelayCommand _DetailSignCmd = null;
            public RelayCommand DetailSignCmd
            {
                get { return _DetailSignCmd ?? (_DetailSignCmd = new RelayCommand(OnDetailSign)); }
            }

            private void OnDetailSign()
            {

            }

            #endregion

            public NonPCSigns()
            {

            }
        }

        #endregion

        #region [ Binding Prop ]

        private ObservableCollection<ScheduleInfo> _ScheduleInfos = new ObservableCollection<ScheduleInfo>();
        public ObservableCollection<ScheduleInfo> ScheduleInfos
        {
            get { return _ScheduleInfos; }
        }

        public ScheduleInfo SelectedScheduleInfo { get; set; }

        #endregion

        #region [ Binding Command ]

        private RelayCommand _AddScheduleCmd;
        public RelayCommand AddScheduleCmd
        {
            get { return _AddScheduleCmd ?? (_AddScheduleCmd = new RelayCommand(OnAddSchedule)); }
        }

        void OnAddSchedule()
        {
            ScheduleSignAddWin win = new ScheduleSignAddWin();
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();
        }

        private RelayCommand _DelScheduleCmd;
        public RelayCommand DelScheduleCmd
        {
            get { return _DelScheduleCmd ?? (_DelScheduleCmd = new RelayCommand(OnDelSchedule)); }
        }

        void OnDelSchedule()
        {

        }

        #endregion

        #region [ Private Prop ]

        private ScheduleSignWin OwnerWin = null;

        #endregion


        public ScheduleSignWinViewModel(ScheduleSignWin owner)
        {
            OwnerWin = owner;
        }
    }
}
