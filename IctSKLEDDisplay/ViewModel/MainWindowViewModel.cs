using IctSkCommon;
using IctSKLEDDisplay.Window;
using System.Collections.ObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls;
using IctSKLEDDisplay.Model;

namespace IctSKLEDDisplay.ViewModel
{
    public class MainWindowViewModel : Notifier
    {
        #region [ Prop ] 

        RadWindow OwnerWin = null;

        int _TabSelectedIndex = 0;
        public int TabSelectedIndex
        {
            get { return _TabSelectedIndex; }
            set { _TabSelectedIndex = value; OnPropertyChanged("TabSelectedIndex"); }
        }

        ObservableCollection<ServerInfo> _ServerInfos = new ObservableCollection<ServerInfo>();
        public ObservableCollection<ServerInfo> ServerInfos
        {
            get { return _ServerInfos; }
            set { _ServerInfos = value; OnPropertyChanged("ServerInfos"); }
        }

        ServerInfo _SelectedServerInfo = null;
        public ServerInfo SelectedServerInfo
        {
            get { return _SelectedServerInfo; }
            set { _SelectedServerInfo = value; OnPropertyChanged("SelectedServerInfo"); }
        }

        ObservableCollection<ScreenInfo> _ScreenInfos = new ObservableCollection<ScreenInfo>();
        public ObservableCollection<ScreenInfo> ScreenInfos
        {
            get { return _ScreenInfos; }
            set { _ScreenInfos = value; OnPropertyChanged("ScreenInfos"); }
        }

        ScreenInfo _SelectedScreenInfo = null;
        public ScreenInfo SelectedScreenInfo
        {
            get { return _SelectedScreenInfo; }
            set { _SelectedScreenInfo = value; OnPropertyChanged("SelectedScreenInfo"); }
        }

        bool _IsLogin = false;
        public bool IsLogin
        {
            get { return _IsLogin; }
            set { _IsLogin = value; OnPropertyChanged("IsLogin"); }
        }

        #endregion

        #region [ Evt ]

        RelayCommand _LoginoutCmd;
        public RelayCommand LoginoutCmd
        {
            get { return _LoginoutCmd ?? (_LoginoutCmd = new RelayCommand(OnLoginout)); }
        }

        void OnLoginout()
        {
            if (IsLogin)
            {
                IsLogin = false;
            }
            else
            {
                LoginWin win = new LoginWin();
                win.Owner = OwnerWin;
                win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                win.ShowDialog();

                if (win.DialogResult == true)
                    IsLogin = true;
            }
        }

        RelayCommand _AddCmd;
        public RelayCommand AddCmd
        {
            get { return _AddCmd ?? (_AddCmd = new RelayCommand(OnAdd)); }
        }

        void OnAdd()
        {
            switch(TabSelectedIndex)
            {
                case 0:
                    {
                        AddServerWin win = new AddServerWin();
                        win.Owner = OwnerWin;
                        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        win.ShowDialog();

                        if (win.DialogResult == true)
                        {
                            ServerInfo svr = new ServerInfo(win.vm.Name, win.vm.SelectedIP, win.vm.Port);
                            svr.IsActivate = true;
                            ServerInfos.Add(svr);

                        }
                        break;
                    }
                case 1:
                    {
                        AddScreenWin win = new AddScreenWin();
                        win.Owner = OwnerWin;
                        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        win.ShowDialog();

                        if (win.DialogResult == true)
                        {
                            ScreenInfo screen = new ScreenInfo(win.vm.Name, new ScreenRectangle(win.vm.SelectedMonitorInfoIndex, win.vm.PointX, win.vm.PointY, win.vm.SizeWidth, win.vm.SizeHeight));
                            screen.IsActivate = true;
                            ScreenInfos.Add(screen);
                        }

                        break;
                    }
            }
            
        }

        RelayCommand _DelCmd;
        public RelayCommand DelCmd
        {
            get { return _DelCmd ?? (_DelCmd = new RelayCommand(OnDel)); }
        }

        void OnDel()
        {
            switch(TabSelectedIndex)
            {
                case 0:
                    {
                        if (SelectedServerInfo == null)
                        {
                            string header = "경고";
                            string content = "삭제하려는 서버를 선택해주시기 바랍니다.";
                            string okbuttoncontent = "확인";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                            return;
                        }

                        {
                            string header = "경고";
                            string content = $"해당 서버 데이터가 전부 삭제됩니다.\n정말로 삭제하시겠습니까?\n\n선택된 서버 명 : {SelectedServerInfo.Name}";
                            string okbuttoncontent = "확인";
                            string cancelbuttoncontent = "취소";

                            if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent))
                            {
                                return;
                            }
                        }

                        ServerInfos.Remove(SelectedServerInfo);
                        SelectedServerInfo.Deinit();
                        break;
                    }
                case 1:
                    {
                        if (SelectedScreenInfo == null)
                        {
                            string header = "경고";
                            string content = "삭제하려는 화면을 선택해주시기 바랍니다.";
                            string okbuttoncontent = "확인";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                            return;
                        }

                        {
                            string header = "경고";
                            string content = $"해당 화면과 데이터가 전부 삭제됩니다.\n정말로 삭제하시겠습니까?\n\n선택된 화면 명 : {SelectedScreenInfo.Name}";
                            string okbuttoncontent = "확인";
                            string cancelbuttoncontent = "취소";

                            if (!IctSkCommon.Dialog.RadSimpleDialog.ConfirmOKCancel(OwnerWin, header, content, okbuttoncontent, cancelbuttoncontent))
                            {
                                return;
                            }
                        }

                        SelectedScreenInfo.Screen.Close();
                        ScreenInfos.Remove(SelectedScreenInfo);
                        SelectedScreenInfo.Deinit();
                        break;
                    }
            }
            
        }

        RelayCommand _InfoCmd;
        public RelayCommand InfoCmd
        {
            get { return _InfoCmd ?? (_InfoCmd = new RelayCommand(OnInfo)); }
        }

        void OnInfo()
        {
            AddEventWin win = new AddEventWin();
            win.ShowDialog();
        }

        #endregion

        public MainWindowViewModel(RadWindow owner)
        {
            OwnerWin = owner;

            ServerInfos = GlobalVariable.Instance().ServerInfos;
            ScreenInfos = GlobalVariable.Instance().ScreenInfos;

#if DEBUG
            IsLogin = true;
#endif
        }
    }
}
