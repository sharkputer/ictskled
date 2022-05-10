using IctSkCommon;
using IctSKLEDController.Window;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls;
using static IctSKLEDController.ViewModel.SetDeviceWinViewModel;

namespace IctSKLEDController.ViewModel
{
    public class ModEventSignPropertyWinViewModel : Notifier
    {

        #region [ Prop ]

        RadWindow OwnerWin = null;
        LEDEventSign EventSign = null;

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<ModEventSignPropertyWin> _SaveCmd = null;
        public RelayCommand<ModEventSignPropertyWin> SaveCmd
        {
            get { return _SaveCmd ?? (_SaveCmd = new RelayCommand<ModEventSignPropertyWin>(OnSave)); }
        }

        void OnSave(ModEventSignPropertyWin win)
        {
            if (Name == "")
            {
                string header = "경고";
                string content = "이벤트 문구 이름을 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
            }

            {
                string header = "확인";
                string content = "해당 정보로 수정하시겠습니까?";
                string okbuttoncontent = "확인";
                string cancelbuttoncontent = "취소";


                if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent))
                {
                    win.DialogResult = true;
                    win.Close();
                }
            }
        }

        #endregion

        #region [ Func ]

        void InitUI()
        {
            Name = EventSign.Name == "문구 없음" ? "" : EventSign.Name;
        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public ModEventSignPropertyWinViewModel(RadWindow owner, LEDEventSign eventsign)
        {
            OwnerWin = owner;
            EventSign = eventsign;

            Init();
        }

    }
}
