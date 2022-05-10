using IctSkCommon;
using IctSkCommon.LED;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDCommon.Model
{
    public class ReserveSignInfo : Notifier
    {
        DateTime _ReserveDateTime = DateTime.Now;
        public DateTime ReserveDateTime
        {
            get { return _ReserveDateTime; }
            set { _ReserveDateTime = value; OnPropertyChanged("ReserveDateTime"); }
        }

        public SignTypeInfo SignType = SignTypeInfo.NonPCLED;

        public enum SignTypeInfo
        {
            PCLED,
            NonPCLED,
        }

        ObservableCollection<JObject> _Signs = new ObservableCollection<JObject>();
        public ObservableCollection<JObject> Signs
        {
            get { return _Signs; }
            set { _Signs = value; OnPropertyChanged("Signs"); }
        }

        public string SIgnsName
        {
            get
            {
                string Names = "";

                foreach (JObject json in Signs)
                {
                    Names += $"{json[PCLED.RequestInfo.ToLEDServer.JsonKey.SignName].ToString()} -> ";
                }

                Names = Names.Substring(0, Names.Length - 4);

                return Names;
            }
        }

        ObservableCollection<Device.DeviceInfo> _DeviceInfos = new ObservableCollection<Device.DeviceInfo>();
        public ObservableCollection<Device.DeviceInfo> DeviceInfos
        {
            get { return _DeviceInfos; }
            set { _DeviceInfos = value; OnPropertyChanged("DeviceInfos"); }
        }

        public void Refresh()
        {
            OnPropertyChanged("SignsName");
        }

        public JObject Serialization()
        {
            JObject info = new JObject();

            info["ReserveDateTime"] = ReserveDateTime.ToShortDateString();
            info["SignType"] = SignType.ToString();
            info["Signs"] = SerializationSigns();
            info["DeviceInfos"] = SerialzationDeviceInfos();

            return info;
        }

        JObject SerializationSigns()
        {
            JObject info = new JObject();

            info["count"] = Signs.Count.ToString();

            for (int i = 0; i < Signs.Count; i++)
            {
                info[i.ToString()] = Signs[i];
            }

            return info;
        }

        JArray SerialzationDeviceInfos()
        {
            JArray info = new JArray();

            foreach (Device.DeviceInfo dinfo in DeviceInfos)
            {
                info.Add(JsonConvert.SerializeObject(dinfo));
            }

            return info;
        }

        public void Deserialization(JObject info)
        {
            ReserveDateTime = DateTime.Parse(info["ReserveDateTime"].ToString());
            SignType = (SignTypeInfo)Enum.Parse(typeof(SignTypeInfo), info["SignType"].ToString());
            DeserializationSigns(info["Signs"] as JObject);
            DeserializationDeviceInfos(info["DeviceInfos"] as JObject);
        }

        void DeserializationSigns(JObject info)
        {
            int count = int.Parse(info["count"].ToString());

            for (int i = 0; i < count; i++)
            {
                Signs.Add(info[i.ToString()] as JObject);
            }
        }

        void DeserializationDeviceInfos(JObject info)
        {
            JArray array = JArray.Parse(info.ToString());

            foreach (JObject json in array)
            {
                Device.DeviceInfo dinfo = JsonConvert.DeserializeObject<Device.DeviceInfo>(json.ToString());
                DeviceInfos.Add(dinfo);
            }
        }
    }
}
