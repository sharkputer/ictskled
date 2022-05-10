using IctSkCommon;
using IctSKLEDCommon.Model;
using IctSKLEDCommon.Model.Device;
using IctSKLEDController.Window;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls;

namespace IctSKLEDController.ViewModel
{
    public class AddModDeviceWinViewModel : Notifier
    {

        #region [ Prop ]

        RadWindow OwnerWin = null;

        AddMod WinState = AddMod.Add;

        public DeviceInfo DInfo = null;

        public string HeaderText
        {
            get
            {
                string text = "";

                switch (WinState)
                {
                    case AddMod.Add:
                        {
                            text = "장비 추가하기";
                            break;
                        }

                    case AddMod.Mod:
                        {
                            text = "장비 수정하기";
                            break;
                        }
                }

                return text;
            }
        }

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        ObservableCollection<GroupInfo> _GroupInfos = null;
        public ObservableCollection<GroupInfo> GroupInfos
        {
            get
            {
                if (_GroupInfos == null)
                {
                    _GroupInfos = GlobalVariable.Instance().GroupInfos;
                }

                return _GroupInfos;
            }
        }

        GroupInfo _SelectedGroupInfo = null;
        public GroupInfo SelectedGroupInfo
        {
            get { return _SelectedGroupInfo; }
            set { _SelectedGroupInfo = value; OnPropertyChanged("SelectedGroupInfo"); }
        }

        ObservableCollection<SiteInfo> _SiteInfos = null;
        public ObservableCollection<SiteInfo> SiteInfos
        {
            get
            {
                if (_SiteInfos == null)
                {
                    _SiteInfos = GlobalVariable.Instance().SiteInfos;
                }

                return _SiteInfos;
            }
        }

        SiteInfo _SelectedSiteInfo = null;
        public SiteInfo SelectedSiteInfo
        {
            get { return _SelectedSiteInfo; }
            set
            {
                _SelectedSiteInfo = value;
                OnPropertyChanged("SelectedSiteInfo");
            }
        }

        //public DBType DType = DBType.None;

        int _IP_A = 0;
        public int IP_A
        {
            get { return _IP_A; }
            set { _IP_A = value; OnPropertyChanged("IP_A"); }
        }

        int _IP_B = 0;
        public int IP_B
        {
            get { return _IP_B; }
            set { _IP_B = value; OnPropertyChanged("IP_B"); }
        }

        int _IP_C = 0;
        public int IP_C
        {
            get { return _IP_C; }
            set { _IP_C = value; OnPropertyChanged("IP_C"); }
        }

        int _IP_D = 0;
        public int IP_D
        {
            get { return _IP_D; }
            set { _IP_D = value; OnPropertyChanged("IP_D"); }
        }

        int _Port = 0;
        public int Port
        {
            get { return _Port; }
            set { _Port = value; OnPropertyChanged("Port"); }
        }

        public string ActionCmdText
        {
            get
            {
                string text = "";

                switch (WinState)
                {
                    case AddMod.Add:
                        {
                            text = "추가";
                            break;
                        }

                    case AddMod.Mod:
                        {
                            text = "수정";
                            break;
                        }
                }

                return text;
            }
        }

        #endregion

        #region [ Evt ]

        RelayCommand<AddModDeviceWin> _ActionCmd;
        public RelayCommand<AddModDeviceWin> ActionCmd
        {
            get { return _ActionCmd ?? (_ActionCmd = new RelayCommand<AddModDeviceWin>(OnActionCmd)); }
        }

        void OnActionCmd(AddModDeviceWin win)
        {
            if (Name == "")
            {
                string header = "경고";
                string content = "장비 이름을 입력하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                return;
            }

            if (SelectedGroupInfo == null)
            {
                string header = "경고";
                string content = "장비 그룹을 선택하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                return;
            }

            if (SelectedSiteInfo == null)
            {
                string header = "경고";
                string content = "장비 사이트를 선택하여 주시기 바랍니다.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                return;
            }

            switch (WinState)
            {
                case AddMod.Add:
                    {
                        {
                            string header = "확인";
                            string content = "해당 정보로 추가하시겠습니까?";
                            string okbuttoncontent = "확인";
                            string cancelbuttoncontent = "취소";


                            if (IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent))
                            {
                                win.DialogResult = true;
                                win.Close();
                            }
                        }

                        break;
                    }

                case AddMod.Mod:
                    {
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

                        break;
                    }
            }
        }

        RelayCommand<AddModDeviceWin> _CloseCmd;
        public RelayCommand<AddModDeviceWin> CloseCmd
        {
            get { return _CloseCmd ?? (_CloseCmd = new RelayCommand<AddModDeviceWin>(OnCloseCmd)); }
        }

        void OnCloseCmd(AddModDeviceWin win)
        {
            win.Close();
        }

        #endregion

        #region [ Func ]

        void InitUI()
        {
            if (DInfo != null)
            {
                Name = DInfo.Name;
                SelectedGroupInfo = DInfo.Group;
                SelectedSiteInfo = DInfo.Site;

                string[] IPArray = DInfo.IP.Split('.');

                IP_A = int.Parse(IPArray[0]);
                IP_B = int.Parse(IPArray[1]);
                IP_C = int.Parse(IPArray[2]);
                IP_D = int.Parse(IPArray[3]);

                Port = DInfo.Port;
            }
        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public AddModDeviceWinViewModel(RadWindow owner, DeviceInfo dinfo)
        {
            OwnerWin = owner;

            DInfo = dinfo;
            WinState = dinfo == null ? AddMod.Add : AddMod.Mod;

            Init();
        }

    }
}
