using IctSkCommon;
using IctSkCommon.Client;
using IctSkCommon.Dialog;
using IctSkCommon.LED;
using IctSKLEDCommon.Model.Device;
using IctSKLEDController.Window;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Controls;

namespace IctSKLEDController.ViewModel
{
    public class ScheduleSignAddWinViewModel : Notifier
    {
        #region [ Class ]

        public class LEDSign : Notifier
        {
            #region [ Prop ]

            public RadWindow OwnerWin = null;
            public ScheduleSignAddWinViewModel VM = null;

            public int Index = 0;

            public string IndexStr
            {
                get { return $"문구 {Index}번"; }
            }

            string _Name = "";
            public string Name
            {
                get { return _Name; }
                set { _Name = value; OnPropertyChanged("Name"); }
            }

            bool _IsContain = false;
            public bool IsContain
            {
                get { return _IsContain; }
                set
                {
                    if (value)
                    {
                        if (Name == "문구 없음")
                        {
                            {
                                string header = "경고";
                                string content = $"문구가 저장되어 있지 않습니다.\n문구를 추가 후 전송 문구로 선택하여 주십시오.";
                                string okbuttoncontent = "확인";

                                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                                return;
                            }
                        }

                        int MaxCount = 5;
                        switch (VM.SelectedIndexProtocol)
                        {
                            case 0:
                            case 1:
                                {
                                    MaxCount = 10;
                                    break;
                                }
                            case 2:
                            case 3:
                            case 4:
                            case 5:
                                {
                                    MaxCount = 1;
                                    break;
                                }
                        }

                        if (VM.SendSignsOrder.Count < MaxCount)
                        {
                            _IsContain = value;
                            VM.SendSignsOrder.Add(this);
                        }
                        else
                        {
                            {
                                string header = "경고";
                                string content = $"해당 프로토콜의 최대 문구 수 보다 많습니다.\n\n최대 문구 수 : {MaxCount}";
                                string okbuttoncontent = "확인";

                                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                                return;
                            }
                        }
                    }
                    else
                    {
                        _IsContain = value;
                        VM.SendSignsOrder.Remove(this);
                    }

                    VM.OnPropertyChanged("SendSignsOrder");

                }
            }

            #endregion

            #region [ Evt ]

            //RelayCommand _ModLEDSignCmd = null;
            //public RelayCommand ModLEDSignCmd
            //{
            //    get { return _ModLEDSignCmd ?? (_ModLEDSignCmd = new RelayCommand(OnModLEDSign)); }
            //}

            //void OnModLEDSign()
            //{
            //    if (GetType() == typeof(PCLEDSign))
            //    {
            //        PCLEDSign sign = (PCLEDSign)this;
            //        PCLEDSign signtemp = new PCLEDSign(OwnerWin, VM);

            //        if (sign.Sign == null)
            //        {
            //            string Path = SimpleFileDialog.ToPath(new List<SimpleFileDialog.FileFilterList> { SimpleFileDialog.FileFilterList.SharkImageSet, SimpleFileDialog.FileFilterList.SharkVideoSet });

            //            if (Path != "")
            //            {
            //                if (File.ReadAllBytes(Path).Length > GlobalVariable.Instance().MaxPCSignSizeBytes)
            //                {
            //                    {
            //                        string header = "경고";
            //                        string content = $"문구 파일의 최대 크기는 50MB 입니다.";
            //                        string okbuttoncontent = "닫기";

            //                        IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

            //                        return;
            //                    }
            //                }

            //                signtemp.Sign = new PCLED.SignInfo(Path);
            //            }
            //            else
            //                return;
            //        }
            //        else
            //        {
            //            signtemp = sign;
            //        }

            //        ModPCLEDSign win = new ModPCLEDSign(signtemp);
            //        win.Owner = OwnerWin;
            //        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            //        win.ShowDialog();

            //        if (win.DialogResult == true)
            //        {
            //            ((PCLEDSign)this).ModSign(win);
            //        }
            //    }
            //    else if (GetType() == typeof(NonPCLEDSign))
            //    {
            //        try
            //        {
            //            ModNonPCLEDSign win = new ModNonPCLEDSign((NonPCLEDSign)this);
            //            win.Owner = OwnerWin;
            //            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            //            win.ShowDialog();

            //            if (win.DialogResult == true)
            //            {
            //                ((NonPCLEDSign)this).ModSign(win);
            //            }
            //        }
            //        catch (Exception ex)
            //        {

            //        }

            //    }
            //}

            #endregion

            public LEDSign(RadWindow owner, ScheduleSignAddWinViewModel vm)
            {
                OwnerWin = owner;
                VM = vm;
            }
        }

        public class PCLEDSign : LEDSign
        {

            #region [ Prop ]

            public PCLED.SignInfo Sign = null;

            #endregion

            #region [ Evt ]

            #endregion

            #region [ Func ]

            public void ModSign(ModPCLEDSign win)
            {

                    PCLEDSign Copy = new PCLEDSign(OwnerWin, VM);

                    Copy.Name = win.vm.FileName;
                    Copy.Sign = win.vm.Sign;

                    JObject ReqJson = new JObject();
                    ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = ((int)PCLED.RequestInfo.ToLEDServer.Code.ModPCSign).ToString();
                    ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.SignIndex(Index)] = JObject.Parse(Copy.Serialization().ToString());

                    string url = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (Res.IsSuccess)
                    {
                        {
                            string header = "확인";
                            string content = $"문구가 서버에 저장되었습니다.";
                            string okbuttoncontent = "닫기";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                        }
                    }
                    else
                    {
                        {
                            string header = "경고";
                            string content = $"서버에 문구 저장을 실패하였습니다.";
                            string okbuttoncontent = "닫기";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                            return;
                        }
                    }
                


                Name = win.vm.FileName;
                Sign = win.vm.Sign;

            }

            public JObject Serialization()
            {
                JObject info = new JObject();

                info[PCLED.RequestInfo.ToLEDServer.JsonKey.SignName] = Name;
                info[PCLED.RequestInfo.ToLEDServer.JsonKey.SignFileExtension] = Sign.SignFile.Extension;
                info[PCLED.RequestInfo.ToLEDServer.JsonKey.SignFileBase64] = Convert.ToBase64String(File.ReadAllBytes(Sign.SignFile.FullName));
                info[PCLED.RequestInfo.ToLEDServer.JsonKey.SignSerialize] = JObject.Parse(Sign.SerializeJson().ToString());

                return info;
            }


            #endregion

            public PCLEDSign(RadWindow owner, ScheduleSignAddWinViewModel vm) : base(owner, vm)
            {
                Name = "문구 없음";
            }

        }

        public class NonPCLEDSign : LEDSign
        {

            #region [ Prop ]

            public string Text
            {
                get { return Name; }
                set
                {
                    Name = value;
                    OnPropertyChanged("Name");
                    OnPropertyChanged("Text");
                }
            }
            public List<NonPCLED.LEDCommon.TextColor> TextColors = new List<NonPCLED.LEDCommon.TextColor>();
            public NonPCLED.LEDCommon.StayTime STime = NonPCLED.LEDCommon.StayTime.Sec_5;
            public NonPCLED.LEDCommon.Effect Eff = NonPCLED.LEDCommon.Effect.Stop;
            public NonPCLED.LEDCommon.EffectSpeed EffSpeed = NonPCLED.LEDCommon.EffectSpeed.Speed_3;

            #endregion

            #region [ Evt ]

            #endregion

            #region [ Func ]

            public void ModSign(ModNonPCLEDSign win)
            {

                    NonPCLEDSign Copy = new NonPCLEDSign(OwnerWin, VM);

                    Copy.Text = win.vm.Text;

                    Copy.TextColors.Clear();
                    foreach (char txtclr in win.vm.TextColor)
                    {
                        Copy.TextColors.Add(NonPCLED.LEDCommon.Converter.String2TextColor(txtclr.ToString()));
                    }

                    Copy.STime = (NonPCLED.LEDCommon.StayTime)win.vm.SelectedIndexStayTime;
                    Copy.Eff = (NonPCLED.LEDCommon.Effect)win.vm.SelectedIndexEffect;
                    Copy.EffSpeed = (NonPCLED.LEDCommon.EffectSpeed)win.vm.SelectedIndexEffectSpeed;

                    JObject ReqJson = new JObject();
                    ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = ((int)PCLED.RequestInfo.ToLEDServer.Code.ModNonPCSign).ToString();
                    ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.SignIndex(Index)] = JObject.Parse(Copy.Serialization().ToString());

                    string url = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (Res.IsSuccess)
                    {
                        {
                            string header = "확인";
                            string content = $"문구가 서버에 저장되었습니다.";
                            string okbuttoncontent = "닫기";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                        }
                    }
                    else
                    {
                        {
                            string header = "경고";
                            string content = $"서버에 문구 저장을 실패하였습니다.";
                            string okbuttoncontent = "닫기";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                            return;
                        }
                    }
                

                Text = win.vm.Text;

                TextColors.Clear();
                foreach (char txtclr in win.vm.TextColor)
                {
                    TextColors.Add(NonPCLED.LEDCommon.Converter.String2TextColor(txtclr.ToString()));
                }

                STime = (NonPCLED.LEDCommon.StayTime)win.vm.SelectedIndexStayTime;
                Eff = (NonPCLED.LEDCommon.Effect)win.vm.SelectedIndexEffect;
                EffSpeed = (NonPCLED.LEDCommon.EffectSpeed)win.vm.SelectedIndexEffectSpeed;
            }

            public JObject Serialization()
            {
                JObject info = new JObject();

                info["Text"] = Text;

                string textcolors = "";
                foreach (NonPCLED.LEDCommon.TextColor txtcolors in TextColors)
                {
                    textcolors += NonPCLED.LEDCommon.Converter.TextColor2String(txtcolors);
                }

                info["TextColors"] = textcolors;
                info["STime"] = STime.ToString();
                info["Eff"] = Eff.ToString();
                info["EffSpeed"] = EffSpeed.ToString();

                return info;
            }

            public void Deserialization(JObject info)
            {
                Text = info["Text"].ToString();

                string colortxt = info["TextColors"].ToString();
                TextColors = new List<NonPCLED.LEDCommon.TextColor>();
                foreach (char txtcolor in colortxt)
                {
                    TextColors.Add(NonPCLED.LEDCommon.Converter.String2TextColor(txtcolor.ToString()));
                }

                STime = (NonPCLED.LEDCommon.StayTime)Enum.Parse(typeof(NonPCLED.LEDCommon.StayTime), info["STime"].ToString());
                Eff = (NonPCLED.LEDCommon.Effect)Enum.Parse(typeof(NonPCLED.LEDCommon.Effect), info["Eff"].ToString());
                EffSpeed = (NonPCLED.LEDCommon.EffectSpeed)Enum.Parse(typeof(NonPCLED.LEDCommon.EffectSpeed), info["EffSpeed"].ToString());
            }

            #endregion

            public NonPCLEDSign(RadWindow owner, ScheduleSignAddWinViewModel vm) : base(owner, vm)
            {
                Name = "문구 없음";
            }

        }

        #endregion

        #region [ Binding Prop ]

        public int SelectedIndexScheduleInterval { get; set; } = 0;

        public DateTime SelectedReservationDateTimeSchedule { get; set; } = DateTime.Now;

        public DateTime SelectedStartDateTimeSchedule { get; set; } = DateTime.Now;
        public DateTime SelectedEndDateTimeSchedule { get; set; } = DateTime.Now;

        public bool IsCheckedMon { get; set; } = false;
        public bool IsCheckedTue { get; set; } = false;
        public bool isCheckedWed { get; set; } = false;
        public bool IsCheckedThu { get; set; } = false;
        public bool IsCheckedFri { get; set; } = false;
        public bool IsCheckedSat { get; set; } = false;
        public bool IsCheckedSun { get; set; } = false;

        public TimeSpan SelectedReservationTimeSchedule { get; set; } = new TimeSpan(12, 0, 0);

        public ObservableCollection<DeviceInfo> DeviceInfos { get; set; } = new ObservableCollection<DeviceInfo>();
        public ObservableCollection<DeviceInfo> SelectedDeviceInfos { get; set; } = new ObservableCollection<DeviceInfo>();

        public int SelectedIndexProtocol { get; set; } = 0;

        List<LEDSign> _SendSignsOrder = new List<LEDSign>();
        public List<LEDSign> SendSignsOrder
        {
            get { return _SendSignsOrder; }
            set { _SendSignsOrder = value; OnPropertyChanged("SendSignsOrder"); }
        }

        #endregion

        #region [ Binding Command ]

        private RelayCommand _SendScheduleSignCmd = null;
        public RelayCommand SendScheduleSignCmd
        {
            get { return _SendScheduleSignCmd ?? (_SendScheduleSignCmd = new RelayCommand(OnSendScheduleSign)); }
        }

        private void OnSendScheduleSign()
        {

        }

        #endregion

        #region [ Private Prop ]

        private ScheduleSignAddWin OwnerWin = null;

        #endregion

        public ScheduleSignAddWinViewModel(ScheduleSignAddWin owner)
        {
            OwnerWin = owner;
        }
    }
}
