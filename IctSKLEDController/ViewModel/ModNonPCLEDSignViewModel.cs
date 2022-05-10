using IctSkCommon;
using IctSkCommon.LED;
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
    public class ModNonPCLEDSignViewModel : Notifier
    {

        #region [ Prop ]

        RadWindow OwnerWin = null;

        NonPCLEDSign Sign = null;

        string _Text = "";
        public string Text
        {
            get { return _Text; }
            set { _Text = value; OnPropertyChanged("Text"); }
        }

        string _TextColor = "";
        public string TextColor
        {
            get { return _TextColor; }
            set { _TextColor = value; OnPropertyChanged("TextColor"); }
        }

        int _SelectedIndexStayTime = 0;
        public int SelectedIndexStayTime
        {
            get { return _SelectedIndexStayTime; }
            set { _SelectedIndexStayTime = value; OnPropertyChanged("SelectedIndexStayTime"); }
        }

        int _SelectedIndexEffect = 0;
        public int SelectedIndexEffect
        {
            get { return _SelectedIndexEffect; }
            set { _SelectedIndexEffect = value; OnPropertyChanged("SelectedIndexEffect"); }
        }

        int _SelectedIndexEffectSpeed = 0;
        public int SelectedIndexEffectSpeed
        {
            get { return _SelectedIndexEffectSpeed; }
            set { _SelectedIndexEffectSpeed = value; OnPropertyChanged("SelectedIndexEffectSpeed"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<ModNonPCLEDSign> _ModCmd = null;
        public RelayCommand<ModNonPCLEDSign> ModCmd
        {
            get { return _ModCmd ?? (_ModCmd = new RelayCommand<ModNonPCLEDSign>(OnMod)); }
        }

        void OnMod(ModNonPCLEDSign win)
        {
            if (Text == "")
            {
                string header = "경고";
                string content = "문구를 입력하여주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                return;
            }

            if (Text.Length != TextColor.Length)
            {
                string header = "경고";
                string content = "문구와 문구 색상의 글자 수를 맞춰주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                return;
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

        RelayCommand<ModNonPCLEDSign> _CloseCmd = null;
        public RelayCommand<ModNonPCLEDSign> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<ModNonPCLEDSign>(OnClose)); }
        }

        void OnClose(ModNonPCLEDSign win)
        {
            win.Close();
        }

        #endregion

        #region [ Func ]

        void InitUI()
        {
            Text = Sign.Text == "문구 없음" ? "" : Sign.Text;

            string TxtClr = "";
            foreach (NonPCLED.LEDCommon.TextColor textclr in Sign.TextColors)
            {
                TxtClr += NonPCLED.LEDCommon.Converter.TextColor2String(textclr);
            }

            TextColor = TxtClr;
            SelectedIndexStayTime = (int)Sign.STime;
            SelectedIndexEffect = (int)Sign.Eff;
            SelectedIndexEffectSpeed = (int)Sign.EffSpeed;
        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public ModNonPCLEDSignViewModel(RadWindow owner, NonPCLEDSign sign)
        {
            OwnerWin = owner;
            Sign = sign;

            Init();
        }

    }
}
