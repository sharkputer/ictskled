using IctSkCommon;
using IctSkCommon.Dialog;
using IctSkCommon.LED;
using IctSkCommon.Utils;
using IctSKLEDController.Window;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls;
using static IctSKLEDController.ViewModel.SetDeviceWinViewModel;

namespace IctSKLEDController.ViewModel
{
    public class ModPCLEDSignViewModel : Notifier
    {

        #region [ Prop ]

        ModPCLEDSign OwnerWin = null;

        public PCLED.SignInfo Sign = null;

        BitmapImage _ThumbNail = null;
        public BitmapImage ThumbNail
        {
            get { return _ThumbNail; }
            set { _ThumbNail = value; OnPropertyChanged("ThumbNail"); }
        }

        #region [ PropertyGrid ]

        ModPCLEDSignViewModel _VM = null;
        public ModPCLEDSignViewModel VM
        {
            get { return _VM; }
            set { _VM = this; OnPropertyChanged("VM"); }
        }

        string _FileName = "";
        public string FileName
        {
            get { return _FileName; }
            set { _FileName = value; OnPropertyChanged("FileName"); }
        }

        string _FileForm = "";
        public string FileForm
        {
            get { return _FileForm; }
            set { _FileForm = value; OnPropertyChanged("FileForm"); }
        }

        string _FileTail = "";
        public string FileTail
        {
            get { return _FileTail; }
            set { _FileTail = value; OnPropertyChanged("FileTail"); }
        }

        int _SelectedIndexImageType = 0;
        public int SelectedIndexImageType
        {
            get { return _SelectedIndexImageType; }
            set
            {
                _SelectedIndexImageType = value;
                Sign.Itype = (PCLED.ImageType)value;
                RefreshPropertyGrid();
                OnPropertyChanged("SelectedIndexImageType");
            }
        }

        double _ViewHoldingTimeSec = 0;
        public double ViewHoldingTimeSec
        {
            get { return _ViewHoldingTimeSec; }
            set
            {
                _ViewHoldingTimeSec = value;
                Sign.ViewHoldingTimeSec = value;
                OnPropertyChanged("ViewHoldingTimeSec");
            }
        }

        int _SlideSpeed = 0;
        public int SlideSpeed
        {
            get { return _SlideSpeed; }
            set
            {
                _SlideSpeed = value;
                Sign.ViewSlideSpeed = PCLED.CollectConverter.Value2SlideTime(value);
                OnPropertyChanged("SlideSpeed");
            }
        }

        int _SelectedIndexVideoSpeed = 0;
        public int SelectedIndexVideoSpeed
        {
            get { return _SelectedIndexVideoSpeed; }
            set
            {
                _SelectedIndexVideoSpeed = value;
                Sign.VideoSpeed = (PCLED.VideoSpeedRatio)value;
                OnPropertyChanged("SelectedIndexVideoSpeed");
            }
        }

        #endregion


        #endregion

        #region [ Evt ]

        RelayCommand _ChangeSignCmd = null;
        public RelayCommand ChangeSignCmd
        {
            get { return _ChangeSignCmd ?? (_ChangeSignCmd = new RelayCommand(OnChangeSign)); }
        }

        void OnChangeSign()
        {
            string Path = SimpleFileDialog.ToPath(new List<SimpleFileDialog.FileFilterList> { SimpleFileDialog.FileFilterList.SharkImageSet, SimpleFileDialog.FileFilterList.SharkVideoSet });

            if (File.ReadAllBytes(Path).Length > GlobalVariable.Instance().MaxPCSignSizeBytes)
            {
                {
                    string header = "경고";
                    string content = $"문구 파일의 최대 크기는 50MB 입니다.";
                    string okbuttoncontent = "닫기";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                    return;
                }
            }

            if (Path != "")
            {
                Sign = new PCLED.SignInfo(Path);

                InitUI();
            }
        }

        RelayCommand<ModPCLEDSign> _ModCmd = null;
        public RelayCommand<ModPCLEDSign> ModCmd
        {
            get { return _ModCmd ?? (_ModCmd = new RelayCommand<ModPCLEDSign>(OnMod)); }
        }

        void OnMod(ModPCLEDSign win)
        {
            if (FileName == "")
            {
                string header = "경고";
                string content = "문구 명을 입력하여 주시기 바랍니다.";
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

        RelayCommand<ModPCLEDSign> _CloseCmd = null;
        public RelayCommand<ModPCLEDSign> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<ModPCLEDSign>(OnClose)); }
        }

        void OnClose(ModPCLEDSign win)
        {
            win.Close();
        }

        #endregion

        #region [ Func ]

        void InitUI()
        {
            ThumbNail = ImageUtils.Byte2ControlsImage(Sign.ThumbNail);
            FileForm = Sign.IsImage ? "이미지" : "영상";
            FileTail = Sign.SignFile.Extension;
            SelectedIndexImageType = (int)Sign.Itype;
            ViewHoldingTimeSec = Sign.ViewHoldingTimeSec;
            SlideSpeed = PCLED.CollectConverter.SlideTime2Value(Sign.ViewSlideSpeed);
            SelectedIndexVideoSpeed = (int)Sign.VideoSpeed;

            RefreshPropertyGrid();
        }

        void RefreshPropertyGrid()
        {
            OwnerWin.PG_ImageFormat.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageStop_HoldingTime.Visibility = Visibility.Collapsed;
            OwnerWin.PG_ImageSlide_Speed.Visibility = Visibility.Collapsed;
            OwnerWin.PG_VideoSpeed.Visibility = Visibility.Collapsed;

            if (Sign.IsImage)
            {
                OwnerWin.PG_ImageFormat.Visibility = Visibility.Visible;

                switch (Sign.Itype)
                {
                    case PCLED.ImageType.Stop:
                        {
                            OwnerWin.PG_ImageStop_HoldingTime.Visibility = Visibility.Visible;
                            break;
                        }
                    case PCLED.ImageType.Slide:
                        {
                            OwnerWin.PG_ImageSlide_Speed.Visibility = Visibility.Visible;
                            break;
                        }
                }
            }
            else
            {
                OwnerWin.PG_VideoSpeed.Visibility = Visibility.Visible;
            }
        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public ModPCLEDSignViewModel(ModPCLEDSign owner, PCLEDSign sign)
        {
            OwnerWin = owner;

            FileName = sign.Name == "문구 없음" ? "" : sign.Name;
            Sign = new PCLED.SignInfo(sign.Sign.SignFile.FullName, sign.Sign.SerializeJson());

            Init();
            VM = this;
        }

    }
}
