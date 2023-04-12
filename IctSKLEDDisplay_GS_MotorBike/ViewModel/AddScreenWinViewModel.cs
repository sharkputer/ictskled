using IctSkCommon;
using IctSKLEDDisplay.Window;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDDisplay.ViewModel
{
    public class AddScreenWinViewModel : Notifier
    {

        #region [ Prop ]

        RadWindow OwnerWin = null;

        string _Name = "MainScreen";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        ObservableCollection<string> _MonitorInfos = null;
        public ObservableCollection<string> MonitorInfos
        {
            get
            {
                if (_MonitorInfos == null)
                {
                    _MonitorInfos = new ObservableCollection<string>();

                    for (int i = 0; i < IctSkCommon.Display.Screen.Count(); i++)
                    {
                        Rectangle rect = IctSkCommon.Display.Screen.Size(i);

                        MonitorInfos.Add($"{i + 1}번째 ({rect.Width} X {rect.Height})");
                    }
                }

                return _MonitorInfos;
            }
        }

        int _SelectedMonitorInfoIndex = 0;
        public int SelectedMonitorInfoIndex
        {
            get { return _SelectedMonitorInfoIndex; }
            set { _SelectedMonitorInfoIndex = value; OnPropertyChanged("SelectedMonitorInfoIndex"); }
        }

        int _PointX = 0;
        public int PointX
        {
            get { return _PointX; }
            set { _PointX = value; OnPropertyChanged("PointX"); }
        }

        int _PointY = 0;
        public int PointY
        {
            get { return _PointY; }
            set { _PointY = value; OnPropertyChanged("PointY"); }
        }

        int _SizeWidth = 288;
        public int SizeWidth
        {
            get { return _SizeWidth; }
            set { _SizeWidth = value; OnPropertyChanged("SizeWidth"); }
        }

        int _SizeHeight = 96;
        public int SizeHeight
        {
            get { return _SizeHeight; }
            set { _SizeHeight = value; OnPropertyChanged("SizeHeight"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<AddScreenWin> _AddCmd;
        public RelayCommand<AddScreenWin> AddCmd
        {
            get { return _AddCmd ?? (_AddCmd = new RelayCommand<AddScreenWin>(OnAdd)); }
        }

        void OnAdd(AddScreenWin win)
        {
            if (Name == "")
            {
                string header = "경고";
                string content = "이름을 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if (PointX == -1 ||
                PointY == -1 ||
                SizeWidth == -1 ||
                SizeHeight == -1)
            {
                string header = "경고";
                string content = "위치와 크기 값을 모두 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            {
                string header = "확인";
                string content = "해당 정보로 화면을 추가하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";


                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    win.DialogResult = true;
                    win.Close();
                }
            }
        }

        RelayCommand<AddScreenWin> _CloseCmd;
        public RelayCommand<AddScreenWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<AddScreenWin>(OnClose)); }
        }

        void OnClose(AddScreenWin win)
        {
            win.Close();
        }

        #endregion

        public AddScreenWinViewModel(RadWindow owner)
        {
            OwnerWin = owner;

            
        }

    }
}
