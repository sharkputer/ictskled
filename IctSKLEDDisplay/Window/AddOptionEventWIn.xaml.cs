using IctSkCommon;
using IctSKLEDDisplay.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace IctSKLEDDisplay.Window
{
    public class AddOptionEventWinViewModel : Notifier
    {
        #region [ Prop ]

        RadWindow OwnerWin = null;
        ObservableCollection<OptionView> OptionList = new ObservableCollection<OptionView>();

        private int _Index = 1;
        public int Index
        {
            get { return _Index; }
            set { _Index = value; OnPropertyChanged("Index"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand _AddCmd = null;
        public RelayCommand AddCmd
        {
            get { return _AddCmd ?? (_AddCmd = new RelayCommand(OnAddCmd)); }
        }

        void OnAddCmd()
        {
            var optionview = OptionList.FirstOrDefault((e) => e.Index == Index);

            if (optionview == null)
            {
                // 중복 없음
                {
                    string header = "확인";
                    string content = $"해당 옵션 번호로 이벤트 화면을 추가하시겠습니까?";
                    string okbuttoncontent = "확인";
                    string cancelbuttoncontent = "취소";

                    if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style))
                    {
                        return;
                    }

                    OwnerWin.DialogResult = true;
                    OwnerWin.Close();
                }
            }
            else
            {
                // 중복 있음
                {
                    string header = "경고";
                    string content = "이미 존재하는 옵션 번호 입니다.\n다른 번호를 입력하여 주시기 바랍니다.";
                    string okbuttoncontent = "확인";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent, Application.Current.Resources["RadWindowStyleKR"] as Style);
                    return;
                }
            }
        }

        #endregion

        public AddOptionEventWinViewModel(RadWindow owner, ObservableCollection<OptionView> OptionList)
        {
            OwnerWin = owner;
            this.OptionList = OptionList;
        }
    }

    /// <summary>
    /// AddOptionEventWIn.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class AddOptionEventWin : RadWindow
    {
        public AddOptionEventWinViewModel VM = null;

        public AddOptionEventWin(ObservableCollection<OptionView> OptionList)
        {
            InitializeComponent();

            VM = new AddOptionEventWinViewModel(this, OptionList);
            this.DataContext = VM;
        }
    }
}
