using IctSkCommon;
using IctSkCommon.LED;
using IctSkCommon.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDCommon.Model
{
    public class ScheduleInfo : Notifier
    {
        #region [ Enum ]

        public enum ScheduleStatus
        {
            /// <summary>
            /// 스케줄 일정 전
            /// </summary>
            BeforeSchedule = 0,
            /// <summary>
            /// 스케줄 수행 중
            /// </summary>
            DoSchedule = 1,
            /// <summary>
            /// 스케줄 일정 지남, 더 이상 동작 안함
            /// </summary>
            DoneSchedule = 2,
        }



        #endregion

        #region [ Binding Prop ]

        private string _ScheduleName = "";
        /// <summary>
        /// 스케줄 이름
        /// </summary>
        public string ScheduleName
        {
            get { return _ScheduleName; }
            set { _ScheduleName = value; OnPropertyChanged("ScheduleName"); }
        }

        private DateTime _ScheduleRegDate = DateTime.Now;
        /// <summary>
        /// 스케줄 등록일
        /// </summary>
        public DateTime ScheduleRegDate
        {
            get { return _ScheduleRegDate; }
            set { _ScheduleRegDate = value; OnPropertyChanged("ScheduleRegDate"); }
        }

        public string ScheduleInterval
        {
            get
            {
                string IntervalStr = "";

                if ((ScheduleIntervalWeek == null) &&
                    (ScheduleIntervalTime == null))
                    IntervalStr = "예약 문구";

                else if (ScheduleIntervalWeek == null)
                    IntervalStr = $"반복 문구 (매일, {ScheduleIntervalTime.Value.Hours}:{ScheduleIntervalTime.Value.Minutes})";

                else
                    IntervalStr = $"반복 문구 ({GlobalVariable.Instance().CurrentCulture.DateTimeFormat.GetDayName(ScheduleIntervalWeek.Value)}, {ScheduleIntervalTime.Value.Hours}:{ScheduleIntervalTime.Value.Minutes})";

                return IntervalStr;
            }
        }

        private DateTime _ScheduleStartDate = DateTime.Now;
        /// <summary>
        /// 스케줄 시작일
        /// </summary>
        public DateTime ScheduleStartDate
        {
            get { return _ScheduleStartDate; }
            set { _ScheduleStartDate = value; OnPropertyChanged("ScheduleStartDate"); }
        }

        private DateTime _ScheduleEndDate = DateTime.Now;
        /// <summary>
        /// 스케줄 종료일
        /// </summary>
        public DateTime ScheduleEndDate
        {
            get { return _ScheduleEndDate; }
            set { _ScheduleEndDate = value; OnPropertyChanged("ScheduleEndDate"); }
        }

        private string _UserName = "";
        /// <summary>
        /// 등록 계정
        /// </summary>
        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; OnPropertyChanged("UserName"); }
        }

        private ScheduleStatus _ScheduleState = ScheduleStatus.BeforeSchedule;
        /// <summary>
        /// 현재 스케줄 상태
        /// </summary>
        public ScheduleStatus ScheduleState
        {
            get { return _ScheduleState; }
            set { _ScheduleState = value; OnPropertyChanged("ScheduleState"); }
        }

        private Device.Protocol _SendProtocol = Device.Protocol.PCLED;
        /// <summary>
        /// 전송 프로토콜
        /// </summary>
        public Device.Protocol SendProtocol
        {
            get { return _SendProtocol; }
            set { _SendProtocol = value; OnPropertyChanged("SendProtocol"); }
        }

        private ObservableCollection<Device.DeviceInfo> _SendDevices = new ObservableCollection<Device.DeviceInfo>();
        /// <summary>
        /// 전송 장비
        /// </summary>
        public ObservableCollection<Device.DeviceInfo> SendDevices
        {
            get { return _SendDevices; }
        }

        private ObservableCollection<NonPCLED.LEDCommon.SignInfo> _SendNonPCSigns = new ObservableCollection<NonPCLED.LEDCommon.SignInfo>();
        /// <summary>
        /// PC 전광판 문구
        /// </summary>
        public ObservableCollection<NonPCLED.LEDCommon.SignInfo> SendNonPCSigns
        {
            get { return _SendNonPCSigns; }
        }

        private ObservableCollection<PCLED.SignInfo> _SendPCSigns = new ObservableCollection<PCLED.SignInfo>();
        /// <summary>
        /// 문자열 전광판 문구
        /// </summary>
        public ObservableCollection<PCLED.SignInfo> SendPCSigns
        {
            get { return _SendPCSigns; }
        }

        private ObservableCollection<LogFile.LogInfo> _Logs = new ObservableCollection<LogFile.LogInfo>();
        /// <summary>
        /// 스케줄 진행 로그
        /// </summary>
        public ObservableCollection<LogFile.LogInfo> Logs
        {
            get { return _Logs; }
        }

        #endregion

        #region [ Public Prop ]

        /// <summary>
        /// 스케줄 고유 ID
        /// </summary>
        public string ScheduleID = "";

        /// <summary>
        /// 전송 장비의 사이트 리스트
        /// </summary>
        public ObservableCollection<SiteInfo> SendSites { get; set; } = new ObservableCollection<SiteInfo>();

        /// <summary>
        /// 전송 장비의 그룹 리스트
        /// </summary>
        public ObservableCollection<GroupInfo> SendGroups { get; set; } = new ObservableCollection<GroupInfo>();
        
        private DayOfWeek? _ScheduleIntervalWeek = null;
        /// <summary>
        /// 반복 스케줄 (요일)
        /// </summary>
        public DayOfWeek? ScheduleIntervalWeek
        {
            get { return _ScheduleIntervalWeek; }
            set { _ScheduleIntervalWeek = value; OnPropertyChanged("ScheduleInterval"); }
        }

        private TimeSpan? _ScheduleIntervalTime = null;
        /// <summary>
        /// 반복 스케줄 (시간)
        /// </summary>
        public TimeSpan? ScheduleIntervalTime
        {
            get { return _ScheduleIntervalTime; }
            set { _ScheduleIntervalTime = value; OnPropertyChanged("ScheduleInterval"); }
        }

        /// <summary>
        /// 총 전송 횟수
        /// </summary>
        public int SendCountTotal = 0;

        /// <summary>
        /// 총 전송 성공 횟수
        /// </summary>
        public int SendSuccessCountTotal = 0;

        #endregion

        #region [ public Func ]

        public JObject SerializeJsonPCSign()
        {
            JObject json = new JObject();

            JArray SendPCSignsJArray = new JArray();
            foreach (PCLED.SignInfo sinfo in SendPCSigns)
            {
                JObject sjson = new JObject();
                sjson["filename"] = sinfo.SignFile.Name;
                sjson["filebase64"] = Convert.ToBase64String(File.ReadAllBytes(sinfo.SignFile.FullName));
                SendPCSignsJArray.Add(sjson);
            }
            json[nameof(SendPCSigns)] = SendPCSignsJArray;

            return json;
        }

        public void DeserializeJsonPCSign(JObject json, string savefolderpath)
        {
            foreach (JObject sjson in JArray.Parse(json[nameof(SendPCSigns)].ToString()))
            {
                string filename = sjson["filename"].ToString();
                string base64 = sjson["filebase64"].ToString();

                string fullname = $@"{savefolderpath}\{filename}";
                byte[] file = Convert.FromBase64String(base64);
                File.WriteAllBytes(fullname, file);
            }
        }

        public JObject SerializeJson()
        {
            JObject json = new JObject();

            json[nameof(ScheduleName)] = ScheduleName.ToString();
            json[nameof(ScheduleRegDate)] = ScheduleRegDate.ToString();
            json[nameof(ScheduleStartDate)] = ScheduleStartDate.ToString();
            json[nameof(ScheduleEndDate)] = ScheduleEndDate.ToString();
            json[nameof(UserName)] = UserName.ToString();
            json[nameof(ScheduleState)] = ScheduleState.ToString();
            json[nameof(SendProtocol)] = SendProtocol.ToString();

            JArray SendDeviceJArray = new JArray();
            foreach (Device.DeviceInfo dinfo in SendDevices)
            {
                JObject djson = JObject.Parse(JsonConvert.SerializeObject(dinfo));
                SendDeviceJArray.Add(djson);
            }
            json[nameof(SendDevices)] = SendDeviceJArray;

            JArray SendNonPCSignsJArray = new JArray();
            foreach (NonPCLED.LEDCommon.SignInfo sinfo in SendNonPCSigns)
            {
                JObject sjson = JObject.Parse(JsonConvert.SerializeObject(sinfo));
                SendNonPCSignsJArray.Add(sjson);
            }
            json[nameof(SendNonPCSigns)] = SendNonPCSignsJArray;

            JArray SendPCSignsJArray = new JArray();
            foreach (PCLED.SignInfo sinfo in SendPCSigns)
            {
                JObject sjson = sinfo.SerializeJson();
                sjson["filename"] = sinfo.SignFile.Name;
                SendPCSignsJArray.Add(sjson);
            }
            json[nameof(SendPCSigns)] = SendPCSignsJArray;

            JArray LogsArray = new JArray();
            foreach (LogFile.LogInfo linfo in Logs)
            {
                JObject ljson = JObject.Parse(JsonConvert.SerializeObject(linfo));
                LogsArray.Add(ljson);
            }
            json[nameof(Logs)] = LogsArray;

            json[nameof(ScheduleID)] = ScheduleID.ToString();

            JArray SendSitesJArray = new JArray();
            foreach (SiteInfo sinfo in SendSites)
            {
                JObject sjson = JObject.Parse(JsonConvert.SerializeObject(sinfo));
                SendSitesJArray.Add(sjson);
            }
            json[nameof(SendSites)] = SendSitesJArray;

            JArray SendGroupsJArray = new JArray();
            foreach (GroupInfo ginfo in SendGroups)
            {
                JObject gjson = JObject.Parse(JsonConvert.SerializeObject(ginfo));
                SendGroupsJArray.Add(gjson);
            }
            json[nameof(SendGroups)] = SendGroupsJArray;

            json[nameof(ScheduleIntervalWeek)] = ScheduleIntervalWeek.ToString();
            json[nameof(ScheduleIntervalTime)] = ScheduleIntervalTime.ToString();
            json[nameof(SendCountTotal)] = SendCountTotal.ToString();
            json[nameof(SendSuccessCountTotal)] = SendSuccessCountTotal.ToString();

            return null;
        }

        public void DeserializeJson(JObject json)
        {
            ScheduleName = json[nameof(ScheduleName)].ToString();
            ScheduleRegDate = DateTime.Parse(json[nameof(ScheduleRegDate)].ToString());
            ScheduleStartDate = DateTime.Parse(json[nameof(ScheduleStartDate)].ToString());
            ScheduleEndDate = DateTime.Parse(json[nameof(ScheduleEndDate)].ToString());
            UserName = json[nameof(UserName)].ToString();
            ScheduleState = (ScheduleStatus)Enum.Parse(typeof(ScheduleStatus), json[nameof(ScheduleState)].ToString());
            SendProtocol = (Device.Protocol)Enum.Parse(typeof(Device.Protocol), json[nameof(SendProtocol)].ToString());

            foreach (JObject djson in JArray.Parse(json[nameof(SendDevices)].ToString()))
            {
                Device.DeviceInfo dinfo = (Device.DeviceInfo)JsonConvert.DeserializeObject(djson.ToString());
                SendDevices.Add(dinfo);
            }

            foreach (JObject sjson in JArray.Parse(json[nameof(SendNonPCSigns)].ToString()))
            {
                NonPCLED.LEDCommon.SignInfo sinfo = (NonPCLED.LEDCommon.SignInfo)JsonConvert.DeserializeObject(sjson.ToString());
                SendNonPCSigns.Add(sinfo);
            }

            foreach (JObject sjson in JArray.Parse(json[nameof(SendPCSigns)].ToString()))
            {
                PCLED.SignInfo sinfo = new PCLED.SignInfo(sjson["filename"].ToString(), sjson);
                SendPCSigns.Add(sinfo);
            }

            foreach (JObject ljson in JArray.Parse(json[nameof(Logs)].ToString()))
            {
                LogFile.LogInfo linfo = (LogFile.LogInfo)JsonConvert.DeserializeObject(ljson.ToString());
                Logs.Add(linfo);
            }

            ScheduleID = json[nameof(ScheduleID)].ToString();

            foreach (JObject sjson in JArray.Parse(json[nameof(SendSites)].ToString()))
            {
                SiteInfo sinfo = (SiteInfo)JsonConvert.DeserializeObject(sjson.ToString());
                SendSites.Add(sinfo);
            }

            foreach (JObject gjson in JArray.Parse(json[nameof(SendGroups)].ToString()))
            {
                GroupInfo ginfo = (GroupInfo)JsonConvert.DeserializeObject(gjson.ToString());
                SendGroups.Add(ginfo);
            }

            ScheduleIntervalWeek = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), json[nameof(ScheduleIntervalWeek)].ToString());
            ScheduleIntervalTime = TimeSpan.Parse(json[nameof(ScheduleIntervalTime)].ToString());
            SendCountTotal = int.Parse(json[nameof(SendCountTotal)].ToString());
            SendSuccessCountTotal = int.Parse(json[nameof(SendSuccessCountTotal)].ToString());

        }

        #endregion
    }
}
