using IctSkCommon;
using IctSkCommon.Client;
using IctSkCommon.Dialog;
using IctSkCommon.LED;
using IctSKLEDCommon.Model;
using IctSKLEDCommon.Model.Device;
using IctSKLEDCommon.ViewModel;
using IctSKLEDCommon.Window;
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
using static IctSkCommon.LED.PCLED;

namespace IctSKLEDController.ViewModel
{

    public class SetDeviceWinViewModel : Notifier
    {

        #region [ Class ]

        #region [ Sign ]

        public class LEDSign : Notifier
        {
            #region [ Prop ]

            public RadWindow OwnerWin = null;
            public SetDeviceWinViewModel VM = null;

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

            RelayCommand _ModLEDSignCmd = null;
            public RelayCommand ModLEDSignCmd
            {
                get { return _ModLEDSignCmd ?? (_ModLEDSignCmd = new RelayCommand(OnModLEDSign)); }
            }

            void OnModLEDSign()
            {
                if (GetType() == typeof(PCLEDSign))
                {
                    PCLEDSign sign = (PCLEDSign)this;
                    PCLEDSign signtemp = new PCLEDSign(OwnerWin, VM);

                    if (sign.Sign ==  null)
                    {
                        string Path = SimpleFileDialog.ToPath(new List<SimpleFileDialog.FileFilterList> { SimpleFileDialog.FileFilterList.SharkImageSet, SimpleFileDialog.FileFilterList.SharkVideoSet });

                        if (Path != "")
                        {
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

                            signtemp.Sign = new PCLED.SignInfo(Path);
                        }
                        else
                            return;
                    }
                    else
                    {
                        signtemp = sign;
                    }

                    ModPCLEDSign win = new ModPCLEDSign(signtemp);
                    win.Owner = OwnerWin;
                    win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                    win.ShowDialog();

                    if (win.DialogResult == true)
                    {
                        ((PCLEDSign)this).ModSign(win);
                    }
                }
                else if (GetType() == typeof(NonPCLEDSign)) 
                {
                    try
                    {
                        ModNonPCLEDSign win = new ModNonPCLEDSign((NonPCLEDSign)this);
                        win.Owner = OwnerWin;
                        win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                        win.ShowDialog();

                        if (win.DialogResult == true)
                        {
                            ((NonPCLEDSign)this).ModSign(win);
                        }
                    }
                    catch(Exception ex)
                    {

                    }
                    
                }
            }

            #endregion

            public LEDSign(RadWindow owner, SetDeviceWinViewModel vm)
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
                if (!VM.IsSingleDevice)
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

            //public void Deserialization(JObject info)
            //{
            //    Name = info[PCLED.RequestInfo.ToLEDServer.JsonKey.SignName].ToString();


            //    string[] files = Directory.GetFiles(PathInfo.Root.Temp.PCSign.Folder);
            //    string filepath = files.FirstOrDefault(x => x.Contains($@"{PathInfo.Root.Temp.PCSign.Folder}\{Index}."));
            //    Sign = new PCLED.SignInfo(filepath, JObject.Parse(info[PCLED.RequestInfo.ToLEDServer.JsonKey.SignSerialize].ToString()));
            //}

            //public JObject Serialization()
            //{
            //    JObject info = FileCfg.SerializeJson();
            //    info[PCLED.RequestInfo.ToLEDServer.JsonKey.SignFileTail] = FileCfg.FileTail;
            //    info[PCLED.RequestInfo.ToLEDServer.JsonKey.SignByteArrayBase64] = Convert.ToBase64String(FileCfg.FileBytes);
            //    info[PCLED.RequestInfo.ToLEDServer.JsonKey.SignName] = Name;

            //    return info;
            //}

            //public void Deserialization(JObject info)
            //{

            //}

            #endregion

            public PCLEDSign(RadWindow owner, SetDeviceWinViewModel vm) : base(owner, vm)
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
                if (!VM.IsSingleDevice)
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
                foreach(NonPCLED.LEDCommon.TextColor txtcolors in TextColors)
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

            public NonPCLEDSign(RadWindow owner, SetDeviceWinViewModel vm) : base(owner, vm)
            {
                Name = "문구 없음";
            }

        }

        #endregion

        #region [ Event Sign ]

        public class LEDEventSign : Notifier
        {
            #region [ Prop ]

            RadWindow OwnerWin = null;
            public SetDeviceWinViewModel VM = null;

            public EventSignInfo EventSign = null;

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

            bool _IsSelected = false;
            public bool IsSelected
            {
                get { return _IsSelected; }
                set { _IsSelected = value; OnPropertyChanged("IsSelected"); }
            }

            #endregion

            #region [ Evt ]

            RelayCommand _ModLEDEventSignCmd = null;
            public RelayCommand ModLEDEventSignCmd
            {
                get { return _ModLEDEventSignCmd ?? (_ModLEDEventSignCmd = new RelayCommand(OnModLEDEventSign)); }
            }

            void OnModLEDEventSign()
            {
                ModEventSignWin win = new ModEventSignWin(Name, EventSign);
                win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
                win.ShowDialog();

                if (win.DialogResult == true)
                {
                    ModEventSignPropertyWin win_prop = new ModEventSignPropertyWin(this);
                    win_prop.Owner = OwnerWin;
                    win_prop.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
                    win_prop.ShowDialog();

                    if (win_prop.DialogResult == true)
                    {
                        Name = win_prop.VM.Name;
                        ModEventSign();
                    }

                    
                }
            }

            #endregion

            #region [ Func ]

            void ModEventSign()
            {
                if (!VM.IsSingleDevice)
                {
                    JObject ReqJson = new JObject();
                    ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = ((int)PCLED.RequestInfo.ToLEDServer.Code.ModEventSign).ToString();

                    JObject EventSignInfo = new JObject();
                    EventSignInfo[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignName] = Name;
                    EventSignInfo[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignAllJson] = EventSign.AllJsonTemp;
                    EventSignInfo[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignEventJson] = EventSign.EventJsonTemp;
                    EventSignInfo[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignBackgroundImageBase64] = Convert.ToBase64String(EventSign.BackgroundImageTemp);

                    ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignIndex(Index)] = EventSignInfo;

                    string url = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);
                    WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                    if (Res.IsSuccess)
                    {
                        {
                            string header = "확인";
                            string content = $"문구가 서버에 저장되었습니다.";
                            string okbuttoncontent = "닫기";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                            EventSign.SaveTemp();
                        }
                    }
                    else
                    {
                        {
                            string header = "경고";
                            string content = $"서버에 문구 저장을 실패하였습니다.";
                            string okbuttoncontent = "닫기";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                            EventSign.ClearValues();

                            return;
                        }
                    }
                }
                else
                {
                    EventSign.SaveTemp();
                }
                
            }

            #endregion

            public LEDEventSign(RadWindow owner, SetDeviceWinViewModel vm, EventSignInfo eventsign)
            {
                OwnerWin = owner;
                VM = vm;
                EventSign = eventsign;
                Name = "문구 없음";
            }
        }

        #endregion

        #region [ Event Tile ]

        public class EventTile : Notifier
        {
            #region [ Prop ]

            int _Position = 0;
            public int Position
            {
                get { return _Position; }
                set { _Position = value; OnPropertyChanged("Position"); }
            }

            string _ViewName = "";
            public string ViewName
            {
                get { return _ViewName; }
                set { _ViewName = value; OnPropertyChanged("ViewName"); }
            }

            string _TypeName = "";
            public string TypeName
            {
                get { return _TypeName; }
                set { _TypeName = value; OnPropertyChanged("TypeName"); }
            }

            bool _IsActivate = false;
            public bool IsActivate
            {
                get { return _IsActivate; }
                set { _IsActivate = value; OnPropertyChanged("IsActivate"); }
            }

            #endregion

            #region [ Func ]

            void InitUI()
            {

            }

            #endregion

            void Init()
            {
                InitUI();
            }

            public EventTile()
            {
                Init();
            }
        }

        #endregion

        #endregion

        #region [ Prop ]

        RadWindow OwnerWin = null;

        ObservableCollection<DeviceInfo> _DeviceInfos = new ObservableCollection<DeviceInfo>();
        public ObservableCollection<DeviceInfo> DeviceInfos
        {
            get { return _DeviceInfos; }
            set { _DeviceInfos = value; OnPropertyChanged("DeviceInfos"); }
        }

        ObservableCollection<DeviceInfo> _SelectedDeviceInfos = new ObservableCollection<DeviceInfo>();
        public ObservableCollection<DeviceInfo> SelectedDeviceInfos
        {
            get
            {
                if (IsSingleDevice)
                {
                    return new ObservableCollection<DeviceInfo>() { new DeviceInfo() { IP = $"{IP_A}.{IP_B}.{IP_C}.{IP_D}", Port = Port } };
                }
                else
                    return _SelectedDeviceInfos;
            }
        }

        #region [ 일반 문구 ]

        bool _IsPCSign = true;
        public bool IsPCSign
        {
            get { return _IsPCSign; }
            set { _IsPCSign = value; OnPropertyChanged("IsPCSign"); }
        }

        bool _IsNonPCSign = false;
        public bool IsNonPCSign
        {
            get { return _IsNonPCSign; }
            set { _IsNonPCSign = value; OnPropertyChanged("IsNonPCSign"); }
        }

        int _SelectedIndexProtocol = 0;
        public int SelectedIndexProtocol
        {
            get { return _SelectedIndexProtocol; }
            set
            {
                switch (value)
                {
                    case 0:
                    case 1:
                        {
                            IsPCSign = true;
                            IsNonPCSign = false;
                            break;
                        }
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                        {
                            IsPCSign = false;
                            IsNonPCSign = true;
                            break;
                        }
                }

                LEDSigns.ToList().ForEach(x => x.IsContain = false);
                _SelectedIndexProtocol = value;
                SendSignsOrder.Clear();
                OnPropertyChanged("SendSignsOrder");
                OnPropertyChanged("SelectedIndexProtocol");
                OnPropertyChanged("LEDSigns");
            }
        }

        ObservableCollection<PCLEDSign> LEDSigns_PC = new ObservableCollection<PCLEDSign>();
        ObservableCollection<NonPCLEDSign> LEDSigns_NonPC = new ObservableCollection<NonPCLEDSign>();
        public ObservableCollection<LEDSign> LEDSigns
        {
            get
            {
                ObservableCollection<LEDSign> Ret = new ObservableCollection<LEDSign>();

                switch(SelectedIndexProtocol)
                {
                    case 0:
                    case 1:
                    case 6:
                        {
                            Ret = new ObservableCollection<LEDSign>(LEDSigns_PC.Cast<LEDSign>());
                            break;
                        }
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 7:
                        {
                            Ret = new ObservableCollection<LEDSign>(LEDSigns_NonPC.Cast<LEDSign>());
                            break;
                        }
                }

                return Ret;
            }
        }

        List<LEDSign> _SendSignsOrder = new List<LEDSign>();
        public List<LEDSign> SendSignsOrder
        {
            get { return _SendSignsOrder; }
            set { _SendSignsOrder = value; OnPropertyChanged("SendSignsOrder"); }
        }

        int _SendSignIndex = 1;
        public int SendSignIndex
        {
            get { return _SendSignIndex; }
            set { _SendSignIndex = value; OnPropertyChanged("SendSignIndex"); }
        }

        #endregion

        //#region [ 예약 문구 ]

        //int _SelectedIndexScheduleProtocol = 0;
        //public int SelectedIndexScheduleProtocol
        //{
        //    get { return _SelectedIndexScheduleProtocol; }
        //    set
        //    {
        //        LEDSigns.ToList().ForEach(x => x.IsContain = false);
        //        _SelectedIndexScheduleProtocol = value;
        //        SendReserveSignsOrder.Clear();
        //        OnPropertyChanged("SendReserveSignsOrder");
        //        OnPropertyChanged("SelectedIndexScheduleProtocol");
        //        OnPropertyChanged("LEDSigns");
        //    }
        //}

        //List<LEDSign> _SendReserveSignsOrder = new List<LEDSign>();
        //public List<LEDSign> SendReserveSignsOrder
        //{
        //    get { return _SendReserveSignsOrder; }
        //    set { _SendReserveSignsOrder = value; OnPropertyChanged("SendReserveSignsOrder"); }
        //}

        //#endregion

        #region [ 이벤트 문구 ]

        int _SelectedIndexEventProtocol = 0;
        public int SelectedIndexEventProtocol
        {
            get { return _SelectedIndexEventProtocol; }
            set { _SelectedIndexEventProtocol = value; OnPropertyChanged("SelectedIndexEventProtocol"); }
        }

        ObservableCollection<LEDEventSign> _LEDEventSigns = new ObservableCollection<LEDEventSign>();
        public ObservableCollection<LEDEventSign> LEDEventSigns
        {
            get { return _LEDEventSigns; }
            set { _LEDEventSigns = value; OnPropertyChanged("LEDEventSigns"); }
        }

        #endregion

        #region [ PC 전광판 설정 ]

        #region [ 밝기 ]

        int _Brightness = 100;
        public int Brightness
        {
            get { return _Brightness; }
            set { _Brightness = value; OnPropertyChanged("Brightness"); }
        }

        bool _IsActivateBrightnessSchedule = false;
        public bool IsActivateBrightnessSchedule
        {
            get { return _IsActivateBrightnessSchedule; }
            set { _IsActivateBrightnessSchedule = value; OnPropertyChanged("IsActivateBrightnessSchedule"); }
        }

        TimeSpan _BrightnessScheduleStartTime = new TimeSpan(21, 0, 0);
        public TimeSpan BrightnessScheduleStartTime
        {
            get { return _BrightnessScheduleStartTime; }
            set { _BrightnessScheduleStartTime = value; OnPropertyChanged("BrightnessScheduleStartTime"); }
        }

        TimeSpan _BrightnessScheduleEndTime = new TimeSpan(7, 0, 0);
        public TimeSpan BrightnessScheduleEndTime
        {
            get { return _BrightnessScheduleEndTime; }
            set { _BrightnessScheduleEndTime = value; OnPropertyChanged("BrightnessScheduleEndTime"); }
        }

        int _BrightnessScheduleValue = 10;
        public int BrightnessScheduleValue
        {
            get { return _BrightnessScheduleValue; }
            set { _BrightnessScheduleValue = value; OnPropertyChanged("BrightnessScheduleValue"); }
        }

        #endregion

        #region [ 이벤트 ]

        #region [ 일반 ]

        ObservableCollection<EventTile> _EventTiles = new ObservableCollection<EventTile>();
        public ObservableCollection<EventTile> EventTiles
        {
            get { return _EventTiles; }
            set { _EventTiles = value; OnPropertyChanged("EventTiles"); }
        }

        EventTile _SelectedEventTile = null;
        public EventTile SelectedEventTile
        {
            get { return _SelectedEventTile; }
            set { _SelectedEventTile = value; OnPropertyChanged("SelectedEventTile"); }
        }

        #endregion

        #region [ 정지선 위반 단속 ]

        double _StopLine_EventViewHoldingTimeSec = 5;
        public double StopLine_EventViewHoldingTimeSec
        {
            get { return _StopLine_EventViewHoldingTimeSec; }
            set { _StopLine_EventViewHoldingTimeSec = value; OnPropertyChanged("StopLine_EventViewHoldingTimeSec"); }
        }

        double _StopLine_SignalDataCheckTimeSec = 300;
        public double StopLine_SignalDataCheckTimeSec
        {
            get { return _StopLine_SignalDataCheckTimeSec; }
            set { _StopLine_SignalDataCheckTimeSec = value; OnPropertyChanged("StopLine_SignalDataCheckTimeSec"); }
        }

        bool _StopLine_IsActivateStopSignPicture = false;
        public bool StopLine_IsActivateStopSignPicture
        {
            get { return _StopLine_IsActivateStopSignPicture; }
            set { _StopLine_IsActivateStopSignPicture = value; OnPropertyChanged("StopLine_IsActivateStopSignPicture"); }
        }

        #endregion

        #region [ DFS ]

        double _DFS_EventViewHoldingTimeSec = 7;
        public double DFS_EventViewHoldingTimeSec
        {
            get { return _DFS_EventViewHoldingTimeSec; }
            set { _DFS_EventViewHoldingTimeSec = value; OnPropertyChanged("DFS_EventViewHoldingTimeSec"); }
        }

        double _DFS_RadarWaitTimeSec = 7;
        public double DFS_RadarWaitTimeSec
        {
            get { return _DFS_RadarWaitTimeSec; }
            set { _DFS_RadarWaitTimeSec = value; OnPropertyChanged("DFS_RadarWaitTimeSec"); }
        }

        int _DFS_EventViewMinimum = 10;
        public int DFS_EventViewMinimum
        {
            get { return _DFS_EventViewMinimum; }
            set { _DFS_EventViewMinimum = value; OnPropertyChanged("DFS_EventViewMinimum"); }
        }

        int _DFS_EventWarningViewMinimum = 30;
        public int DFS_EventWarningViewMinimum
        {
            get { return _DFS_EventWarningViewMinimum; }
            set { _DFS_EventWarningViewMinimum = value; OnPropertyChanged("DFS_EventWarningViewMinimum"); }
        }

        #endregion

        #region [ 불법주정차 ]

        double _IlligalParking_EventViewHoldingTimeSec = 10;
        public double IlligalParking_EventViewHoldingTimeSec
        {
            get { return _IlligalParking_EventViewHoldingTimeSec; }
            set { _IlligalParking_EventViewHoldingTimeSec = value; OnPropertyChanged("IlligalParking_EventViewHoldingTimeSec"); }
        }

        #endregion

        #endregion

        #endregion

        #region [ 문자열 전광판 설정 ]

        #region [ 다빛 전광판 ]

        int _Dabit_RoomSize = 1;
        public int Dabit_RoomSize
        {
            get { return _Dabit_RoomSize; }
            set { _Dabit_RoomSize = value; OnPropertyChanged("Dabit_RoomSize"); }
        }

        #endregion

        #endregion

        #region [ 단일 전광판 설정용 ]

        bool IsSingleDevice = false;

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

        #endregion

        #endregion

        #region [ Evt ]

        #region [ 일반 문구 ]

        RelayCommand _SendSignCmd = null;
        public RelayCommand SendSignCmd
        {
            get { return _SendSignCmd ?? (_SendSignCmd = new RelayCommand(OnSendSign)); }
        }

        void OnSendSign()
        {
            if (SelectedDeviceInfos.Count == 0)
            {
                string header = "경고";
                string content = "문구를 전송하려는 장비를 선택해 주십시오.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                return;
            }

            if (SendSignsOrder.Count == 0)
            {
                string header = "경고";
                string content = "전송하려는 문구를 1개 이상 선택해 주십시오.";
                string okbuttoncontent = "확인";

                IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                return;
            }

            switch (SelectedIndexProtocol)
            {
                case 0:
                    {
                        SendPCSignReq(PCLED.RequestInfo.ToLEDDisplay.Code.ModBasicPicture);
                        break;
                    }
                case 1:
                    {
                        SendPCSignReq(PCLED.RequestInfo.ToLEDDisplay.Code.ModStopSignalPicture);
                        break;
                    }
                case 2:
                    {
                        SendNonPCSign(NonPCLED.LEDMaker.Adtronic);
                        break;
                    }
                case 3:
                    {
                        SendNonPCSign(NonPCLED.LEDMaker.Dabit);
                        break;
                    }
                case 4:
                    {
                        SendNonPCSign(NonPCLED.LEDMaker.Dreamtech);
                        break;
                    }
                case 5:
                    {
                        SendNonPCSign(NonPCLED.LEDMaker.CFSystem);
                        break;
                    }
                case 6:
                case 7:
                    {
                        SendReverseSign();
                        break;
                    }
            }
        }

        RelayCommand _SendNonPCSignClear = null;
        public RelayCommand SendNonPCSignClear
        {
            get { return _SendNonPCSignClear ?? (_SendNonPCSignClear = new RelayCommand(OnNonPCSignClear)); }
        }

        void OnNonPCSignClear()
        {
            NonPCLED.LEDMaker maker = NonPCLED.LEDMaker.Adtronic;

            switch (SelectedIndexProtocol)
            {
                case 2:
                    {
                        maker = NonPCLED.LEDMaker.Adtronic;
                        break;
                    }
                case 3:
                    {
                        maker = NonPCLED.LEDMaker.Dabit;
                        break;
                    }
                case 4:
                    {
                        //maker = NonPCLED.LEDMaker.Dreamtech;
                        {
                            string header = "경고";
                            string content = "해당 전광판은 지원하지 않는 기능입니다.";
                            string okbuttoncontent = "확인";

                            IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                            return;
                        }
                        break;
                    }
                case 5:
                    {
                        maker = NonPCLED.LEDMaker.CFSystem;
                        break;
                    }
            }

            ObservableCollection<MultiSendResultWinViewModel.SendResult> SendInfos = new ObservableCollection<MultiSendResultWinViewModel.SendResult>();

            foreach (DeviceInfo dinfo in SelectedDeviceInfos)
            {
                MultiSendResultWinViewModel.SendResult SendInfo = new MultiSendResultWinViewModel.SendResult();
                SendInfo.Dinfo = dinfo;

                SendInfo.DoSend = new Action(async () =>
                {
                    TcpCommon clientClear = NonPCLED.LEDCommon.ClearText(
                            maker,
                            dinfo.IP,
                            dinfo.Port);

                    SendInfo.IsSuccess = clientClear.IsSuccess;
                    if (clientClear.IsSuccess)
                    {
                        SendInfo.Msg = clientClear.ResponseText;
                    }
                    else
                    {
                        SendInfo.Msg = "응답 값을 받아오지 못하였습니다.";
                        SendInfo.Ex = clientClear.Ex;
                    }

                });

                SendInfos.Add(SendInfo);

            }

            MultiSendResultWin win = new MultiSendResultWin(SendInfos);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            ////////////////////////////////////////////////
            /// 20220603 DB에 문구 저장 기능 추가

            JObject Json = new JObject();
            Json[RequestInfo.ToLEDServer.JsonKey.Code] = ((int)RequestInfo.ToLEDServer.Code.SendNonPCLEDSignClear).ToString();

            JArray SmartPlatformDevice = new JArray();
            JArray IlligalParkingDevice = new JArray();

            foreach (var SendInfo in SendInfos)
            {
                if (SendInfo.IsSuccess == true)
                {
                    JObject SendNonPCLEDInfo = new JObject();
                    SendNonPCLEDInfo[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_DeviceID] = SendInfo.Dinfo.ID;

                    if (SendInfo.Dinfo.DType == DBType.IlligalParking)
                        IlligalParkingDevice.Add(SendNonPCLEDInfo);
                    else if (SendInfo.Dinfo.DType == DBType.SmartPlatform)
                        SmartPlatformDevice.Add(SendNonPCLEDInfo);
                }
            }

            Json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SmartPlatForm] = SmartPlatformDevice.ToString();
            Json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_IlligalParking] = IlligalParkingDevice.ToString();

            string url = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);
            WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, Json);

            if (Res.IsSuccess)
            {
                {
                    string header = "확인";
                    string content = $"전송 결과를 서버에 성공적으로 저장하였습니다.";
                    string okbuttoncontent = "닫기";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                }
            }
            else
            {
                {
                    string header = "경고";
                    string content = $"전송 결과를 서버에 저장하지 못하였습니다.";
                    string okbuttoncontent = "닫기";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                    return;
                }
            }
        }

        #endregion

        #region [ 예약 문구 ]

        #endregion

        #region [ 이벤트 문구 ]

        RelayCommand _SendEventSignCmd = null;
        public RelayCommand SendEventSignCmd
        {
            get { return _SendEventSignCmd ?? (_SendEventSignCmd = new RelayCommand(OnSendEventSign)); }
        }

        void OnSendEventSign()
        {
            SendEventSign();
        }

        #endregion

        #region [ PC 전광판 설정 ]

        #region [ 밝기 ]

        RelayCommand _SendPCBrightnessCmd = null;
        public RelayCommand SendPCBrightnessCmd
        {
            get { return _SendPCBrightnessCmd ?? (_SendPCBrightnessCmd = new RelayCommand(OnSendPCBrightness)); }
        }

        void OnSendPCBrightness()
        {
            SendPCLED_Brightness();
        }

        #endregion

        #region [ 이벤트 ]

        #region [ 일반 ]

        RelayCommand _SendPCEventCmd = null;
        public RelayCommand SendPCEventCmd
        {
            get { return _SendPCEventCmd ?? (_SendPCEventCmd = new RelayCommand(OnSendPCEvent)); }
        }

        void OnSendPCEvent()
        {
            SendPCLED_Event();
        }

        #endregion

        #region [ 정지선 위반 단속 ]

        RelayCommand _SendPCEventStopLineCmd = null;
        public RelayCommand SendPCEventStopLineCmd
        {
            get { return _SendPCEventStopLineCmd ?? (_SendPCEventStopLineCmd = new RelayCommand(OnSendPCEventStopLine)); }
        }

        void OnSendPCEventStopLine()
        {
            SendPCLED_EventStopLine();
        }

        #endregion

        #region [ DFS ]

        RelayCommand _SendPCEventDFSCmd = null;
        public RelayCommand SendPCEventDFSCmd
        {
            get { return _SendPCEventDFSCmd ?? (_SendPCEventDFSCmd = new RelayCommand(OnSendPCEventDFS)); }
        }

        void OnSendPCEventDFS()
        {
            SendPCLED_EventDFS();
        }

        #endregion

        #region [ 불법주정차 ]

        RelayCommand _SendPCEventIlligalParkingCmd = null;
        public RelayCommand SendPCEventIlligalParkingCmd
        {
            get { return _SendPCEventIlligalParkingCmd ?? (_SendPCEventIlligalParkingCmd = new RelayCommand(OnSendPCEventIlligalParking)); }
        }

        void OnSendPCEventIlligalParking()
        {
            SendPCLED_EventIlligalParking();
        }

        #endregion

        #endregion

        #endregion

        #region [ 문자열 전광판 설정 ]

        #region [ 다빛 전광판 ]

        RelayCommand _SendDabit_RoomSizeCmd = null;
        public RelayCommand SendDabit_RoomSizeCmd
        {
            get { return _SendDabit_RoomSizeCmd ?? (_SendDabit_RoomSizeCmd = new RelayCommand(OnSendDabit_RoomSize)); }
        }

        void OnSendDabit_RoomSize()
        {
            ObservableCollection<MultiSendResultWinViewModel.SendResult> SendInfos = new ObservableCollection<MultiSendResultWinViewModel.SendResult>();

            foreach (DeviceInfo dinfo in SelectedDeviceInfos)
            {
                MultiSendResultWinViewModel.SendResult SendInfo = new MultiSendResultWinViewModel.SendResult();
                SendInfo.Dinfo = dinfo;

                SendInfo.DoSend = new Action(async () =>
                {
                    TcpCommon client = Dabit.SetRoomSize(dinfo.IP, dinfo.Port, Dabit_RoomSize);

                    SendInfo.IsSuccess = client.IsSuccess;
                    if (client.IsSuccess)
                    {
                        SendInfo.Msg = client.ResponseText;
                    }
                    else
                    {
                        SendInfo.Msg = "응답 값을 받아오지 못하였습니다.";
                        SendInfo.Ex = client.Ex;
                    }                  
                });

                SendInfos.Add(SendInfo);

            }

            MultiSendResultWin win = new MultiSendResultWin(SendInfos);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();
        }

        #endregion

        #endregion

        #endregion

        #region [ Func ]

        #region [ Init ]

        void InitUI()
        {
            if (!IsSingleDevice) 
                DeviceInfos = GlobalVariable.Instance().DeviceInfos;

            InitPCLEDSign();
            InitNonPCLEDSign();
            InitEventSign();
            InitEventTile();

        }

        void InitPCLEDSign()
        {
            LEDSigns_PC.Clear();
            for (int i = 1; i <= 10; i++)
            {
                LEDSigns_PC.Add(new PCLEDSign(OwnerWin, this) { Index = i });
            }

            if (IsSingleDevice)
                return;

            try
            {
                JObject ReqJson = new JObject();
                ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = ((int)PCLED.RequestInfo.ToLEDServer.Code.GetPCSign).ToString();

                string url = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);
                WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                if (!Res.IsSuccess)
                    throw new Exception("Req Failed");

                JObject JsonSignInfos = JObject.Parse(Res.Response);

                string PCLEDSignFolder = $"{PathInfo.Root.Temp.PCSign.Folder}";
                PathInfo.ClearFolder(PCLEDSignFolder);                

                for (int i = 1; i <= 10; i++)
                {
                    string signindex = $"{PCLED.RequestInfo.ToLEDServer.JsonKey.SignIndex(i)}";

                    if (JsonSignInfos.ContainsKey(signindex))
                    {
                        JObject JsonSign = JsonSignInfos[signindex] as JObject;
                        PCLEDSign Sign = LEDSigns_PC[i - 1];

                        string name = JsonSign[PCLED.RequestInfo.ToLEDServer.JsonKey.SignName].ToString();
                        string filebase64 = JsonSign[PCLED.RequestInfo.ToLEDServer.JsonKey.SignFileBase64].ToString();
                        string extension = JsonSign[PCLED.RequestInfo.ToLEDServer.JsonKey.SignFileExtension].ToString();
                        JObject serialize = JsonSign[PCLED.RequestInfo.ToLEDServer.JsonKey.SignSerialize] as JObject;

                        Sign.Name = name;

                        string filepath = $@"{PCLEDSignFolder}\{signindex}{extension}";
                        File.WriteAllBytes(filepath, Convert.FromBase64String(filebase64));

                        Sign.Sign = new PCLED.SignInfo(filepath, serialize);
                    }
                }
            }
            catch(Exception ex)
            {
                {
                    string header = "경고";
                    string content = $"PC 전광판 문구 불러오기를 실패하였습니다.";
                    string okbuttoncontent = "닫기";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(null as RadWindow, header, content, okbuttoncontent);

                    return;
                }
            }
        }

        void InitNonPCLEDSign()
        {
            LEDSigns_NonPC.Clear();
            for (int i = 1; i <= 10; i++)
            {
                LEDSigns_NonPC.Add(new NonPCLEDSign(OwnerWin, this) { Index = i });
            }

            if (IsSingleDevice)
                return;

            try
            {
                JObject ReqJson = new JObject();
                ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = ((int)PCLED.RequestInfo.ToLEDServer.Code.GetNonPCSign).ToString();

                string url = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);
                WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                if (!Res.IsSuccess)
                    throw new Exception("Req Failed");

                JObject JsonSignInfos = JObject.Parse(Res.Response);

                string NonPCLEDSignFolder = $"{PathInfo.Root.Temp.NonPCSign.Folder}";
                PathInfo.ClearFolder(NonPCLEDSignFolder);

                for (int i = 1; i <= 10; i++)
                {
                    string signindex = $"{PCLED.RequestInfo.ToLEDServer.JsonKey.SignIndex(i)}";

                    if (JsonSignInfos.ContainsKey(signindex))
                    {
                        JObject JsonSign = JsonSignInfos[signindex] as JObject;
                        NonPCLEDSign Sign = LEDSigns_NonPC[i - 1];

                        Sign.Deserialization(JsonSign);
                    }
                }
            }
            catch (Exception ex)
            {
                {
                    string header = "경고";
                    string content = $"NonPC 전광판 문구 불러오기를 실패하였습니다.";
                    string okbuttoncontent = "닫기";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(null as RadWindow, header, content, okbuttoncontent);

                    return;
                }
            }
        }

        void InitEventSign()
        {
            string EventSignFolder = $"{PathInfo.Root.Temp.EventSign.Folder}";

            LEDEventSigns.Clear();
            for (int i = 1; i <= 10; i++)
            {
                string eventsignindex = $"{PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignIndex(i)}";
                string alljsonpath = $@"{EventSignFolder}\{eventsignindex}_{PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignAllJson}";
                string eventjsonpath = $@"{EventSignFolder}\{eventsignindex}_{PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignEventJson}";
                string backgroundimagepath = $@"{EventSignFolder}\{eventsignindex}_{PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignBackgroundImageBase64}";

                LEDEventSigns.Add(new LEDEventSign(OwnerWin, this, new EventSignInfo(alljsonpath, eventjsonpath, backgroundimagepath)) { Index = i });
            }

            if (IsSingleDevice)
                return;

            try
            {
                JObject ReqJson = new JObject();
                ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.Code] = ((int)PCLED.RequestInfo.ToLEDServer.Code.GetEventSign).ToString();

                string url = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);
                WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

                if (!Res.IsSuccess)
                    throw new Exception("Req Failed");

                JObject JsonEventSignInfos = JObject.Parse(Res.Response);

                
                PathInfo.ClearFolder(EventSignFolder);

                for (int i = 1; i <= 10; i++)
                {
                    string eventsignindex = $"{PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignIndex(i)}";

                    if (JsonEventSignInfos.ContainsKey(eventsignindex))
                    {
                        JObject JsonEventSign = JsonEventSignInfos[eventsignindex] as JObject;
                        //LEDEventSign EventSign = LEDEventSigns[i - 1];

                        string name = JsonEventSign[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignName].ToString();
                        JObject alljson = JsonEventSign[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignAllJson] as JObject;
                        JObject eventjson = JsonEventSign[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignEventJson] as JObject;
                        string backgroundimagebase64 = JsonEventSign[PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignBackgroundImageBase64].ToString();

                        string alljsonpath = $@"{EventSignFolder}\{eventsignindex}_{PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignAllJson}";
                        string eventjsonpath = $@"{EventSignFolder}\{eventsignindex}_{PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignEventJson}";
                        string backgroundimagebase64path = $@"{EventSignFolder}\{eventsignindex}_{PCLED.RequestInfo.ToLEDServer.JsonKey.EventSignBackgroundImageBase64}";

                        File.WriteAllText(alljsonpath, alljson.ToString());
                        File.WriteAllText(eventjsonpath, eventjson.ToString());
                        File.WriteAllBytes(backgroundimagebase64path, Convert.FromBase64String(backgroundimagebase64));

                        LEDEventSigns[i - 1] = new LEDEventSign(OwnerWin, this, new EventSignInfo(alljsonpath, eventjsonpath, backgroundimagebase64path)) { Index = i };
                        LEDEventSigns[i - 1].Name = name;
                    }
                }
            }
            catch (Exception ex)
            {
                {
                    string header = "경고";
                    string content = $"전광판 이벤트 문구 불러오기를 실패하였습니다.";
                    string okbuttoncontent = "닫기";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(null as RadWindow, header, content, okbuttoncontent);

                    return;
                }
            }
        }

        void InitEventTile()
        {
            {
                EventTile et = new EventTile();
                et.ViewName = "정지선 위반 단속";
                et.TypeName = PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_StopLine;
                et.IsActivate = true;
                et.Position = 0;

                EventTiles.Add(et);
            }

            {
                EventTile et = new EventTile();
                et.ViewName = "DFS";
                et.TypeName = PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_DFS;
                et.IsActivate = true;
                et.Position = 1;

                EventTiles.Add(et);
            }

            {
                EventTile et = new EventTile();
                et.ViewName = "불법주정차";
                et.TypeName = PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_IlligalParking;
                et.IsActivate = true;
                et.Position = 2;

                EventTiles.Add(et);
            }

            {
                EventTile et = new EventTile();
                et.ViewName = "운전자 검지";
                et.TypeName = PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_DetectCar;
                et.IsActivate = true;
                et.Position = 3;

                EventTiles.Add(et);
            }

            {
                EventTile et = new EventTile();
                et.ViewName = "무단횡단 검지";
                et.TypeName = PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_DetectJayWalk;
                et.IsActivate = true;
                et.Position = 4;

                EventTiles.Add(et);
            }

            {
                EventTile et = new EventTile();
                et.ViewName = "이륜차 검지";
                et.TypeName = PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_DetectMotorBike;
                et.IsActivate = true;
                et.Position = 5;

                EventTiles.Add(et);
            }

            {
                EventTile et = new EventTile();
                et.ViewName = "보행자 검지";
                et.TypeName = PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventType_DetectPerson;
                et.IsActivate = true;
                et.Position = 6;

                EventTiles.Add(et);
            }

        }

        #endregion

        void SendPCSignReq(PCLED.RequestInfo.ToLEDDisplay.Code code)
        {
            ObservableCollection<MultiSendResultWinViewModel.SendResult> SendInfos = new ObservableCollection<MultiSendResultWinViewModel.SendResult>();

            List<PCLED.SignInfo> Signs = new List<PCLED.SignInfo>();
            foreach (var SendSign in SendSignsOrder)
            {
                Signs.Add((SendSign as PCLEDSign).Sign);
            }

            foreach (DeviceInfo dinfo in SelectedDeviceInfos)
            {
                MultiSendResultWinViewModel.SendResult SendInfo = new MultiSendResultWinViewModel.SendResult();
                SendInfo.Dinfo = dinfo;

                SendInfo.DoSend = new Action(() =>
                {
                    string url = PCLED.RequestInfo.ToLEDDisplay.ControlURL(dinfo.IP, dinfo.Port);

                    WebClientRequest.ResponseData Res = IctSkCommon.LED.IctSKLEDDisplay.SendBasicPicture(url, Signs);

                    SendInfo.IsSuccess = Res.IsSuccess;
                    if (Res.IsSuccess)
                    {
                        SendInfo.Msg = Res.Response;
                    }
                    else
                    {
                        SendInfo.Msg = "응답 값을 받아오지 못하였습니다.";
                        SendInfo.Ex = Res.Ex;
                    }

                    //await Task.Delay(TimeSpan.FromSeconds(1));
                });
                SendInfos.Add(SendInfo);
            }

            MultiSendResultWin win = new MultiSendResultWin(SendInfos);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();
        }

        void SendNonPCSign(NonPCLED.LEDMaker maker)
        {
            ObservableCollection<MultiSendResultWinViewModel.SendResult> SendInfos = new ObservableCollection<MultiSendResultWinViewModel.SendResult>();

            foreach (DeviceInfo dinfo in SelectedDeviceInfos)
            {
                MultiSendResultWinViewModel.SendResult SendInfo = new MultiSendResultWinViewModel.SendResult();
                SendInfo.Dinfo = dinfo;

                SendInfo.DoSend = new Action(async () =>
                {
                    TcpCommon client = NonPCLED.LEDCommon.Send(
                            maker,
                            NonPCLED.LEDCommon.Command.SendSign,
                            dinfo.IP,
                            dinfo.Port,
                            (NonPCLED.LEDCommon.Room)(SendSignIndex - 1),
                            (SendSignsOrder[0] as NonPCLEDSign).Text,
                            (SendSignsOrder[0] as NonPCLEDSign).TextColors,
                            (SendSignsOrder[0] as NonPCLEDSign).STime,
                            (SendSignsOrder[0] as NonPCLEDSign).Eff,
                            (SendSignsOrder[0] as NonPCLEDSign).EffSpeed);

                    SendInfo.IsSuccess = client.IsSuccess;
                    if (client.IsSuccess)
                    {
                        SendInfo.Msg = client.ResponseText;
                    }
                    else
                    {
                        SendInfo.Msg = "응답 값을 받아오지 못하였습니다.";
                        SendInfo.Ex = client.Ex;
                    }

                });

                SendInfos.Add(SendInfo);

            }

            MultiSendResultWin win = new MultiSendResultWin(SendInfos);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            if (IsSingleDevice)
                return;

            ////////////////////////////////////////////////
            /// 20220603 DB에 문구 저장 기능 추가

            JObject Json = new JObject();
            Json[RequestInfo.ToLEDServer.JsonKey.Code] = ((int)RequestInfo.ToLEDServer.Code.SendNonPCLEDSign).ToString();

            JArray SmartPlatformDevice = new JArray();
            JArray IlligalParkingDevice = new JArray();

            foreach (var SendInfo in SendInfos)
            {
                if (SendInfo.IsSuccess == true)
                {
                    JObject SendNonPCLEDInfo = new JObject();
                    SendNonPCLEDInfo[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_DeviceID] = SendInfo.Dinfo.ID;
                    SendNonPCLEDInfo[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignRoom] = (SendSignIndex - 1).ToString();
                    SendNonPCLEDInfo[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignText] = (SendSignsOrder[0] as NonPCLEDSign).Text;

                    string textcolors = "";
                    foreach (NonPCLED.LEDCommon.TextColor txtcolors in (SendSignsOrder[0] as NonPCLEDSign).TextColors)
                    {
                        textcolors += NonPCLED.LEDCommon.Converter.TextColor2String(txtcolors);
                    }
                    SendNonPCLEDInfo[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignTextColor] = textcolors;
                    SendNonPCLEDInfo[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignStayTime] = ((int)(SendSignsOrder[0] as NonPCLEDSign).STime).ToString();
                    SendNonPCLEDInfo[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignEffect] = ((int)(SendSignsOrder[0] as NonPCLEDSign).Eff).ToString();
                    SendNonPCLEDInfo[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SignEffectSpeed] = ((int)(SendSignsOrder[0] as NonPCLEDSign).EffSpeed).ToString();

                    if (SendInfo.Dinfo.DType == DBType.IlligalParking)
                        IlligalParkingDevice.Add(SendNonPCLEDInfo);
                    else if (SendInfo.Dinfo.DType == DBType.SmartPlatform)
                        SmartPlatformDevice.Add(SendNonPCLEDInfo);
                }
            }

            Json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_SmartPlatForm] = SmartPlatformDevice.ToString();
            Json[RequestInfo.ToLEDServer.JsonKey.SendNonPCLEDSign_IlligalParking] = IlligalParkingDevice.ToString();

            string url = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);
            WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, Json);

            if (Res.IsSuccess)
            {
                {
                    string header = "확인";
                    string content = $"전송 결과를 서버에 성공적으로 저장하였습니다.";
                    string okbuttoncontent = "닫기";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                }
            }
            else
            {
                {
                    string header = "경고";
                    string content = $"전송 결과를 서버에 저장하지 못하였습니다.";
                    string okbuttoncontent = "닫기";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                    return;
                }
            }
        }

        void SendEventSign()
        {
            LEDEventSign eventsign = null;

            foreach (LEDEventSign esign in LEDEventSigns)
            {
                if (esign.IsSelected)
                {
                    eventsign = esign;
                    break;
                }
            }

            if(eventsign == null)
            {
                {
                    string header = "경고";
                    string content = $"보내려는 이벤트 문구를 선택하여 주시기 바랍니다.";
                    string okbuttoncontent = "닫기";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);

                    return;
                }
            }

            ObservableCollection<MultiSendResultWinViewModel.SendResult> SendInfos = new ObservableCollection<MultiSendResultWinViewModel.SendResult>();

            JObject Json = new JObject();

            Json[RequestInfo.ToLEDDisplay.JsonKey.EventSignAllJson] = eventsign.EventSign.AllJson;
            Json[RequestInfo.ToLEDDisplay.JsonKey.EventSignEventJson] = eventsign.EventSign.EventJson;
            Json[RequestInfo.ToLEDDisplay.JsonKey.EventSignBackgroundImageBase64] = Convert.ToBase64String(eventsign.EventSign.BackgroundImage);

            switch (SelectedIndexEventProtocol)
            {
                case 0: // 정지선 위반
                    {
                        Json[RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModStopLineEventSign).ToString();
                        break;
                    }
                case 1: // DFS 일반
                    {
                        Json[RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModDFSEventSign).ToString();
                        break;
                    }
                case 2: // DFS 위반
                    {
                        Json[RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModDFSWarningEventSign).ToString();
                        break;
                    }
                case 3: // 불법주정차
                    {
                        Json[RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModIlligalParkingEventSign).ToString();
                        break;
                    }
            }

            foreach (DeviceInfo dinfo in SelectedDeviceInfos)
            {
                MultiSendResultWinViewModel.SendResult SendInfo = new MultiSendResultWinViewModel.SendResult();
                SendInfo.Dinfo = dinfo;

                SendInfo.DoSend = new Action(() =>
                {
                    string url = PCLED.RequestInfo.ToLEDDisplay.ControlURL(dinfo.IP, dinfo.Port);

                    WebClientRequest.ResponseData Res = IctSkCommon.LED.IctSKLEDDisplay.SendEventSign(url, Json);

                    SendInfo.IsSuccess = Res.IsSuccess;
                    if (Res.IsSuccess)
                    {
                        SendInfo.Msg = Res.Response;
                    }
                    else
                    {
                        SendInfo.Msg = "응답 값을 받아오지 못하였습니다.";
                        SendInfo.Ex = Res.Ex;
                    }

                    //await Task.Delay(TimeSpan.FromSeconds(1));
                });
                SendInfos.Add(SendInfo);
            }

            MultiSendResultWin win = new MultiSendResultWin(SendInfos);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();
        }

        void SendPCLED_Brightness()
        {
            ObservableCollection<MultiSendResultWinViewModel.SendResult> SendInfos = new ObservableCollection<MultiSendResultWinViewModel.SendResult>();

            JObject Json = new JObject();

            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModBrightness).ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Brightness] = Brightness.ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.BrightnessIsActivateSchedule] = IsActivateBrightnessSchedule.ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.BrightnessScheduleStartTime] = BrightnessScheduleStartTime.ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.BrightnessScheduleEndTime] = BrightnessScheduleEndTime.ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.BrightnessScheduleValue] = BrightnessScheduleValue.ToString();

            foreach (DeviceInfo dinfo in SelectedDeviceInfos)
            {
                MultiSendResultWinViewModel.SendResult SendInfo = new MultiSendResultWinViewModel.SendResult();
                SendInfo.Dinfo = dinfo;

                SendInfo.DoSend = new Action(() =>
                {
                    string url = PCLED.RequestInfo.ToLEDDisplay.ControlURL(dinfo.IP, dinfo.Port);

                    WebClientRequest.ResponseData Res = IctSkCommon.LED.IctSKLEDDisplay.Send(url, Json);

                    SendInfo.IsSuccess = Res.IsSuccess;
                    if (Res.IsSuccess)
                    {
                        SendInfo.Msg = Res.Response;
                    }
                    else
                    {
                        SendInfo.Msg = "응답 값을 받아오지 못하였습니다.";
                        SendInfo.Ex = Res.Ex;
                    }
                });
                SendInfos.Add(SendInfo);
            }

            MultiSendResultWin win = new MultiSendResultWin(SendInfos);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();
        }

        void SendPCLED_Event()
        {
            ObservableCollection<MultiSendResultWinViewModel.SendResult> SendInfos = new ObservableCollection<MultiSendResultWinViewModel.SendResult>();

            JObject Json = new JObject();

            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModEvent).ToString();

            JArray JsonArray = new JArray();
            foreach (EventTile et in EventTiles)
            {
                JObject JsonEventTile = new JObject();
                JsonEventTile[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventTypeName] = et.TypeName;
                JsonEventTile[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventPosition] = et.Position.ToString();
                JsonEventTile[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventIsActivate] = et.IsActivate.ToString();

                JsonArray.Add(JsonEventTile);
            }

            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.EventArray] = JsonArray;

            foreach (DeviceInfo dinfo in SelectedDeviceInfos)
            {
                MultiSendResultWinViewModel.SendResult SendInfo = new MultiSendResultWinViewModel.SendResult();
                SendInfo.Dinfo = dinfo;

                SendInfo.DoSend = new Action(() =>
                {
                    string url = PCLED.RequestInfo.ToLEDDisplay.ControlURL(dinfo.IP, dinfo.Port);

                    WebClientRequest.ResponseData Res = IctSkCommon.LED.IctSKLEDDisplay.Send(url, Json);

                    SendInfo.IsSuccess = Res.IsSuccess;
                    if (Res.IsSuccess)
                    {
                        SendInfo.Msg = Res.Response;
                    }
                    else
                    {
                        SendInfo.Msg = "응답 값을 받아오지 못하였습니다.";
                        SendInfo.Ex = Res.Ex;
                    }
                });
                SendInfos.Add(SendInfo);
            }

            MultiSendResultWin win = new MultiSendResultWin(SendInfos);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();
        }

        void SendPCLED_EventStopLine()
        {
            ObservableCollection<MultiSendResultWinViewModel.SendResult> SendInfos = new ObservableCollection<MultiSendResultWinViewModel.SendResult>();

            JObject Json = new JObject();

            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModEventStopLine).ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.StopLine_HoldingTimeSec] = StopLine_EventViewHoldingTimeSec.ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.StopLine_SignalDataCheckTimeSec] = StopLine_SignalDataCheckTimeSec.ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.StopLine_IsActivateStopSignalPicture] = StopLine_IsActivateStopSignPicture.ToString();

            foreach (DeviceInfo dinfo in SelectedDeviceInfos)
            {
                MultiSendResultWinViewModel.SendResult SendInfo = new MultiSendResultWinViewModel.SendResult();
                SendInfo.Dinfo = dinfo;

                SendInfo.DoSend = new Action(() =>
                {
                    string url = PCLED.RequestInfo.ToLEDDisplay.ControlURL(dinfo.IP, dinfo.Port);

                    WebClientRequest.ResponseData Res = IctSkCommon.LED.IctSKLEDDisplay.Send(url, Json);

                    SendInfo.IsSuccess = Res.IsSuccess;
                    if (Res.IsSuccess)
                    {
                        SendInfo.Msg = Res.Response;
                    }
                    else
                    {
                        SendInfo.Msg = "응답 값을 받아오지 못하였습니다.";
                        SendInfo.Ex = Res.Ex;
                    }
                });
                SendInfos.Add(SendInfo);
            }

            MultiSendResultWin win = new MultiSendResultWin(SendInfos);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();
        }

        void SendPCLED_EventDFS()
        {
            ObservableCollection<MultiSendResultWinViewModel.SendResult> SendInfos = new ObservableCollection<MultiSendResultWinViewModel.SendResult>();

            JObject Json = new JObject();

            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModEventDFS).ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DFS_HoldingTimeSec] = DFS_EventViewHoldingTimeSec.ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DFS_RadarWaitTimeSec] = DFS_RadarWaitTimeSec.ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DFS_EventMinSpeed] = DFS_EventViewMinimum.ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.DFS_WarningEventMinSpeed] = DFS_EventWarningViewMinimum.ToString();

            foreach (DeviceInfo dinfo in SelectedDeviceInfos)
            {
                MultiSendResultWinViewModel.SendResult SendInfo = new MultiSendResultWinViewModel.SendResult();
                SendInfo.Dinfo = dinfo;

                SendInfo.DoSend = new Action(() =>
                {
                    string url = PCLED.RequestInfo.ToLEDDisplay.ControlURL(dinfo.IP, dinfo.Port);

                    WebClientRequest.ResponseData Res = IctSkCommon.LED.IctSKLEDDisplay.Send(url, Json);

                    SendInfo.IsSuccess = Res.IsSuccess;
                    if (Res.IsSuccess)
                    {
                        SendInfo.Msg = Res.Response;
                    }
                    else
                    {
                        SendInfo.Msg = "응답 값을 받아오지 못하였습니다.";
                        SendInfo.Ex = Res.Ex;
                    }
                });
                SendInfos.Add(SendInfo);
            }

            MultiSendResultWin win = new MultiSendResultWin(SendInfos);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();
        }

        void SendPCLED_EventIlligalParking()
        {
            ObservableCollection<MultiSendResultWinViewModel.SendResult> SendInfos = new ObservableCollection<MultiSendResultWinViewModel.SendResult>();

            JObject Json = new JObject();

            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDDisplay.Code.ModEventIlligalParking).ToString();
            Json[PCLED.RequestInfo.ToLEDDisplay.JsonKey.IlligalParking_HoldingTimeSec] = IlligalParking_EventViewHoldingTimeSec.ToString();

            foreach (DeviceInfo dinfo in SelectedDeviceInfos)
            {
                MultiSendResultWinViewModel.SendResult SendInfo = new MultiSendResultWinViewModel.SendResult();
                SendInfo.Dinfo = dinfo;

                SendInfo.DoSend = new Action(() =>
                {
                    string url = PCLED.RequestInfo.ToLEDDisplay.ControlURL(dinfo.IP, dinfo.Port);

                    WebClientRequest.ResponseData Res = IctSkCommon.LED.IctSKLEDDisplay.Send(url, Json);

                    SendInfo.IsSuccess = Res.IsSuccess;
                    if (Res.IsSuccess)
                    {
                        SendInfo.Msg = Res.Response;
                    }
                    else
                    {
                        SendInfo.Msg = "응답 값을 받아오지 못하였습니다.";
                        SendInfo.Ex = Res.Ex;
                    }
                });
                SendInfos.Add(SendInfo);
            }

            MultiSendResultWin win = new MultiSendResultWin(SendInfos);
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();
        }

        void SendReverseSign()
        {
            ReverseDateTimeWin win = new ReverseDateTimeWin();
            win.Owner = OwnerWin;
            win.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            win.ShowDialog();

            if (win.DialogResult != true)
            {
                return;
            }

            ReserveSignInfo ReserveSign = new ReserveSignInfo();
            ReserveSign.ReserveDateTime = new DateTime(win.VM.ReverseDate.Value.Year, win.VM.ReverseDate.Value.Month, win.VM.ReverseDate.Value.Day, win.VM.ReverseTime.Hours, win.VM.ReverseTime.Minutes, 0);

            if (SendSignsOrder[0].GetType() == typeof(PCLEDSign))
            {
                ReserveSign.SignType = ReserveSignInfo.SignTypeInfo.PCLED;

                foreach (var SendSign in SendSignsOrder)
                {
                    ReserveSign.Signs.Add((SendSign as PCLEDSign).Serialization());
                }
            }
            else if(SendSignsOrder[0].GetType() == typeof(NonPCLEDSign))
            {
                ReserveSign.SignType = ReserveSignInfo.SignTypeInfo.NonPCLED;

                foreach (var SendSign in SendSignsOrder)
                {
                    ReserveSign.Signs.Add((SendSign as NonPCLEDSign).Serialization());
                }
            }

            ReserveSign.DeviceInfos = SelectedDeviceInfos;

            JObject ReqJson = new JObject();
            ReqJson[PCLED.RequestInfo.ToLEDDisplay.JsonKey.Code] = ((int)RequestInfo.ToLEDServer.Code.AddReserveSign).ToString();
            ReqJson[PCLED.RequestInfo.ToLEDServer.JsonKey.ReserveSignInfo] = ReserveSign.Serialization();

            string url = PCLED.RequestInfo.ToLEDServer.ContorlURL(GlobalVariable.Instance().SysInfo.LEDServer_IP, GlobalVariable.Instance().SysInfo.LEDServer_Port);
            WebClientRequest.ResponseData Res = WebClientRequest.RequestPost(url, ReqJson);

            if (Res.IsSuccess)
            {
                {
                    string header = "확인";
                    string content = $"문구가 예약되었습니다.";
                    string okbuttoncontent = "닫기";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);
                }
            }
            else
            {
                {
                    string header = "경고";
                    string content = $"문구 예약을 실패하였습니다.";
                    string okbuttoncontent = "닫기";

                    IctSkCommon.Dialog.RadSimpleDialog.Alert(OwnerWin, header, content, okbuttoncontent);


                    return;
                }
            }
        }        

        #endregion

        void Init()
        {
            InitUI();
        }

        public SetDeviceWinViewModel(RadWindow owner, bool issingle = false)
        {
            OwnerWin = owner;
            IsSingleDevice = issingle;

            //for (int i = 1; i <= 10; i++)
            //{
            //    LEDSigns_PC.Add(new PCLEDSign(OwnerWin, this) { Index = i });
            //}

            //for (int i = 10; i >= 1; i--)
            //{
            //    LEDSigns_NonPC.Add(new NonPCLEDSign(OwnerWin, this) { Index = i });
            //}

            Init();
        }

    }
}
