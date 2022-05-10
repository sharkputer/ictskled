using IctSkCommon;
using IctSKLEDCommon.Model.Device;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls;

namespace IctSKLEDController.ViewModel
{
    public class MultiSendResultWinViewModel : Notifier
    {

        #region [ Class ]

        public class SendResult :Notifier
        {

            #region [ Prop ]

            DeviceInfo _Dinfo = null;
            public DeviceInfo Dinfo
            {
                get { return _Dinfo; }
                set { _Dinfo = value; OnPropertyChanged("Dinfo"); }
            }

            public Action DoSend = null;

            bool? _IsSuccess = null;
            public bool? IsSuccess
            {
                get { return _IsSuccess; }
                set { _IsSuccess = value; OnPropertyChanged("IsSuccessStr"); }
            }

            public string IsSuccessStr
            {
                get
                {
                    if (IsSuccess == true)
                        return "성공";
                    else if (IsSuccess == false)
                        return "실패";
                    else
                        return "대기 중";
                }
            }

            string _Msg = "응답 없음";
            public string Msg
            {
                get { return _Msg; }
                set { _Msg = value; OnPropertyChanged("Msg"); }
            }

            Exception _Ex = null;
            public Exception Ex
            {
                get { return _Ex; }
                set { _Ex = value; OnPropertyChanged("ExMsg"); }
            }

            public string ExMsg
            {
                get { return Ex?.Message; }
            }

            #endregion

            #region [ Func ]

            #region [ Send Thread ]

            DateTime ThreadLastStart = DateTime.Now;

            public void StartSend()
            {
                Task t = Task.Run(() => DoFunc());
            }

            async void DoFunc()
            {
                DoSend();
                await Task.Delay(TimeSpan.FromMilliseconds(100));
            }

            #endregion

            #endregion

            public SendResult()
            {

            }

        }

        #endregion

        #region [ Prop ]

        RadWindow OwnerWin = null;

        ObservableCollection<SendResult> _SendResultInfos = new ObservableCollection<SendResult>();
        public ObservableCollection<SendResult> SendResultInfos
        {
            get { return _SendResultInfos; }
            set { _SendResultInfos = value; OnPropertyChanged("SendResultInfos"); }
        }

        #endregion

        #region [ Evt ]

        #endregion

        #region [ Func ]

        void InitUI()
        {
            foreach (SendResult sendinfo in SendResultInfos)
            {
                sendinfo.StartSend();
            }
        }

        #endregion

        void Init()
        {
            InitUI();
        }

        public MultiSendResultWinViewModel(RadWindow owner, ObservableCollection<SendResult> sendinfos)
        {
            OwnerWin = owner;
            SendResultInfos = sendinfos;

            Init();
        }

    }
}
