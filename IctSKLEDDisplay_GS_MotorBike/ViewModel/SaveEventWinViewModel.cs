using IctSkCommon;
using IctSKLEDDisplay.Model.EventInfo;
using IctSKLEDDisplay.Window;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Windows.Controls;

namespace IctSKLEDDisplay.ViewModel
{
    public class SaveEventWinViewModel : Notifier
    {
        #region [ Prop ]

        RadWindow OwnerWin = null;

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        ObservableCollection<string> _EventTypes = null;
        public ObservableCollection<string> EventTypes
        {
            get
            {
                if (_EventTypes == null)
                {
                    _EventTypes = new ObservableCollection<string>();

                    foreach (Data.RequestInfo.EventCodeType EventCode in Enum.GetValues(typeof(Data.RequestInfo.EventCodeType)))
                    {
                        string Name = Data.RequestInfo.GetEventCodeToName(EventCode);

                        if (Name != null)
                            _EventTypes.Add(Name);
                    }
                }

                return _EventTypes;
            }
        }

        string _SelectedEventType = "";
        public string SelectedEventType
        {
            get { return _SelectedEventType; }
            set { _SelectedEventType = value; OnPropertyChanged("SelectedEventType"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<SaveEventWin> _AddCmd;
        public RelayCommand<SaveEventWin> AddCmd
        {
            get { return _AddCmd ?? (_AddCmd = new RelayCommand<SaveEventWin>(OnAdd)); }
        }

        void OnAdd(SaveEventWin win)
        {
            if (Name == "")
            {
                string header = "경고";
                string content = "이름을 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            if (SelectedEventType == "")
            {
                string header = "경고";
                string content = "이벤트 타입을 선택하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);

                return;
            }

            {
                string header = "확인";
                string content = "해당 정보로 이벤트 표출 정보를 추가하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";


                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                {
                    win.DialogResult = true;
                    win.Close();
                }
            }
        }

        RelayCommand<SaveEventWin> _CloseCmd;
        public RelayCommand<SaveEventWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<SaveEventWin>(OnClose)); }
        }

        void OnClose(SaveEventWin win)
        {
            win.Close();
        }

        #endregion

        public SaveEventWinViewModel(RadWindow owner)
        {
            OwnerWin = owner;
        }
    }
}
