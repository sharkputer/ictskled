using IctSkCommon;
using IctSkCommon.LED;
using IctSkCommon.Utils;
using IctSKLEDCommon.Model.Device;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static IctSkCommon.Client.WebClientRequest;
using static IctSkCommon.LED.Dabit;

namespace IctSKLEDCommon.Proxy
{
    public static class Geomex
    {
        public enum WeatherTypes
        {
            None,
            Sun,
            SomeCloud,
            ManyCloud,
            SunCloud,
            Rain,
            RainSnow,
            Snow,
        }

        public enum FineDustTypes
        {
            None,
            Good,
            Normal,
            Bad,
            VeryBad,
        }

        public enum MicroFineDustTypes
        {
            None,
            Good,
            Normal,
            Bad,
            VeryBad,
        }

        public static async Task SendAllLED(List<DeviceInfo> PCLED, List<DeviceInfo> NonPCLED, JObject json)
        {
            SendPCLEDAll(PCLED, json);
            SendNonPCLEDAll(NonPCLED, json);
        }

        public static async Task SendPCLEDAll(List<DeviceInfo> PCLED, JObject json)
        {
            WeatherTypes weather = GetReqWeather(json);
            FineDustTypes finedust = GetReqFineDust(json);
            MicroFineDustTypes microfinedust = GetReqMicroFineDust(json);
            int temp = GetReqTemp(json);

            foreach (var dev in PCLED)
                Task.Run(() => SendPCLED(dev, weather, finedust, microfinedust, temp));
        }

        public static async Task SendPCLED(DeviceInfo info, WeatherTypes weather, FineDustTypes finedust, MicroFineDustTypes microfinedust, int temp)
        {

            ResponseData ret = new ResponseData();

            JObject json = new JObject();

            json["event_code"] = "2000";
            json["weather_code"] = ((int)weather).ToString();
            json["weather_temp"] = ((int)temp).ToString();
            json["finedust_code"] = ((int)finedust).ToString();
            json["microfinedust_code"] = ((int)microfinedust).ToString();

            string url = $"http://{info.IP}:{info.Port}/"; ;

            try
            {
                ret = RequestPost(url, json);

                if (ret.IsSuccess)
                {
                    LogFile.WriteLog($"Success Send Geomex\nUrl : {url}\n(Req)\n{json}");
                }
                else
                {
                    LogFile.WriteLog($"Failed Send Geomex\nUrl : {url}\n(Req)\n{json}");
                }
            }
            catch(Exception ex)
            {
                LogFile.WriteLog($"Exception Send Geomex\nUrl : {url}\n(Req)\n{json}\n(Message)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}");

            }


        }

        public static async Task SendNonPCLEDAll(List<DeviceInfo> NonPCLED, JObject json)
        {
            WeatherTypes weather = GetReqWeather(json);
            FineDustTypes finedust = GetReqFineDust(json);
            MicroFineDustTypes microfinedust = GetReqMicroFineDust(json);
            int temp = GetReqTemp(json);

            foreach (var dev in NonPCLED)
                Task.Run(() => SendNonPCLED(dev, weather, finedust, microfinedust, temp));
        }

        public static async Task SendNonPCLED(DeviceInfo info, WeatherTypes weather, FineDustTypes finedust, MicroFineDustTypes microfinedust, int temp)
        {
            SendNonPCLED(info, temp);
            SendNonPCLED(info, finedust);
            SendNonPCLED(info, microfinedust);
        }

        public static void SendNonPCLED(DeviceInfo info, int temp)
        {
            string text = $"현재온도 {temp}    ";
            List<PropertyColor> textcolor = new List<PropertyColor>()
             { PropertyColor.White,
             PropertyColor.White,
             PropertyColor.White,
             PropertyColor.White,
             PropertyColor.Black };

            int templength = temp.ToString().Length;
            for (int i = 0; i < templength; i++)
                textcolor.Add(PropertyColor.Blue);

            textcolor.Add(PropertyColor.Black);
            textcolor.Add(PropertyColor.Black);
            textcolor.Add(PropertyColor.Black);
            textcolor.Add(PropertyColor.Black);

            List<PropertyColor> textbackcolor = new List<PropertyColor>();

            for (int i = 0; i < text.Length; i++)
                textbackcolor.Add(PropertyColor.Black);

            Dabit.SendMessage(info.IP, info.Port, Room.Room_1,
                text, textcolor, textbackcolor, StayTime.Sec_Non,
                Effect.MoveLeft, EffectSpeed.Speed_2);
        }

        public static void SendNonPCLED(DeviceInfo info, FineDustTypes finedust)
        {
            string fineduststr = "";
            List<PropertyColor> fineduststrclr = new List<PropertyColor>();

            switch(finedust)
            {
                case FineDustTypes.Good:
                    {
                        fineduststr = "좋음";
                        fineduststrclr.Add(PropertyColor.Green);
                        fineduststrclr.Add(PropertyColor.Green);
                        break;
                    }
                case FineDustTypes.Normal:
                    {
                        fineduststr = "보통";
                        fineduststrclr.Add(PropertyColor.Yellow);
                        fineduststrclr.Add(PropertyColor.Yellow);
                        break;
                    }
                case FineDustTypes.Bad:
                    {
                        fineduststr = "나쁨";
                        fineduststrclr.Add(PropertyColor.Blue);
                        fineduststrclr.Add(PropertyColor.Blue);
                        break;
                    }
                case FineDustTypes.VeryBad:
                    {
                        fineduststr = "매우나쁨";
                        fineduststrclr.Add(PropertyColor.Red);
                        fineduststrclr.Add(PropertyColor.Red);
                        fineduststrclr.Add(PropertyColor.Red);
                        fineduststrclr.Add(PropertyColor.Red);
                        break;
                    }
            }

            string text = $"미세먼지 {fineduststr}    ";
            List<PropertyColor> textcolor = new List<PropertyColor>()
             { PropertyColor.White,
             PropertyColor.White,
             PropertyColor.White,
             PropertyColor.White,
             PropertyColor.Black };

            foreach (var prop in fineduststrclr)
                textcolor.Add(prop);

            textcolor.Add(PropertyColor.Black);
            textcolor.Add(PropertyColor.Black);
            textcolor.Add(PropertyColor.Black);
            textcolor.Add(PropertyColor.Black);

            List<PropertyColor> textbackcolor = new List<PropertyColor>();

            for (int i = 0; i < text.Length; i++)
                textbackcolor.Add(PropertyColor.Black);

            Dabit.SendMessage(info.IP, info.Port, Room.Room_2,
                text, textcolor, textbackcolor, StayTime.Sec_Non,
                Effect.MoveLeft, EffectSpeed.Speed_2);
        }

        public static void SendNonPCLED(DeviceInfo info, MicroFineDustTypes microfinedust)
        {
            string fineduststr = "";
            List<PropertyColor> fineduststrclr = new List<PropertyColor>();

            switch (microfinedust)
            {
                case MicroFineDustTypes.Good:
                    {
                        fineduststr = "좋음";
                        fineduststrclr.Add(PropertyColor.Green);
                        fineduststrclr.Add(PropertyColor.Green);
                        break;
                    }
                case MicroFineDustTypes.Normal:
                    {
                        fineduststr = "보통";
                        fineduststrclr.Add(PropertyColor.Yellow);
                        fineduststrclr.Add(PropertyColor.Yellow);
                        break;
                    }
                case MicroFineDustTypes.Bad:
                    {
                        fineduststr = "나쁨";
                        fineduststrclr.Add(PropertyColor.Blue);
                        fineduststrclr.Add(PropertyColor.Blue);
                        break;
                    }
                case MicroFineDustTypes.VeryBad:
                    {
                        fineduststr = "매우나쁨";
                        fineduststrclr.Add(PropertyColor.Red);
                        fineduststrclr.Add(PropertyColor.Red);
                        fineduststrclr.Add(PropertyColor.Red);
                        fineduststrclr.Add(PropertyColor.Red);
                        break;
                    }
            }

            string text = $"초미세먼지 {fineduststr}    ";
            List<PropertyColor> textcolor = new List<PropertyColor>()
             { PropertyColor.White,
             PropertyColor.White,
             PropertyColor.White,
             PropertyColor.White,
             PropertyColor.White,
             PropertyColor.Black };

            foreach (var prop in fineduststrclr)
                textcolor.Add(prop);

            textcolor.Add(PropertyColor.Black);
            textcolor.Add(PropertyColor.Black);
            textcolor.Add(PropertyColor.Black);
            textcolor.Add(PropertyColor.Black);

            List<PropertyColor> textbackcolor = new List<PropertyColor>();

            for (int i = 0; i < text.Length; i++)
                textbackcolor.Add(PropertyColor.Black);

            Dabit.SendMessage(info.IP, info.Port, Room.Room_2,
                text, textcolor, textbackcolor, StayTime.Sec_Non,
                Effect.MoveLeft, EffectSpeed.Speed_2);
        }

        

        #region [ Util ]

        static WeatherTypes GetReqWeather(JObject json)
        {
            WeatherTypes ret = WeatherTypes.None;

            string retstr = json["weatherSky"].ToString();

            switch(retstr)
            {
                // 맑음
                case "01":
                    {
                        ret = WeatherTypes.Sun;
                        break;
                    }
                // 구름조금
                case "02":
                    {
                        ret = WeatherTypes.SomeCloud;
                        break;
                    }
                // 구름많음
                case "03":
                    {
                        ret = WeatherTypes.ManyCloud;
                        break;
                    }
                // 흐림
                case "04":
                    {
                        ret = WeatherTypes.SunCloud;
                        break;
                    }
                // 비
                case "08":
                    {
                        ret = WeatherTypes.Rain;
                        break;
                    }
                // 비/눈
                case "12":
                    {
                        ret = WeatherTypes.RainSnow;
                        break;
                    }
                // 눈
                case "11":
                    {
                        ret = WeatherTypes.Snow;
                        break;
                    }
            }

            return ret;
        }

        static FineDustTypes GetReqFineDust(JObject json)
        {
            FineDustTypes ret = FineDustTypes.None;

            string retstr = json["pm10"].ToString();

            switch (retstr)
            {
                // 좋음
                case "1":
                    {
                        ret = FineDustTypes.Good;
                        break;
                    }
                // 보통
                case "2":
                    {
                        ret = FineDustTypes.Normal;
                        break;
                    }
                // 나쁨
                case "3":
                    {
                        ret = FineDustTypes.Bad;
                        break;
                    }
                // 매우나쁨
                case "4":
                    {
                        ret = FineDustTypes.VeryBad;
                        break;
                    }
            }


            return ret;
        }

        static MicroFineDustTypes GetReqMicroFineDust(JObject json)
        {
            MicroFineDustTypes ret = MicroFineDustTypes.None;

            string retstr = json["pm25"].ToString();

            switch (retstr)
            {
                // 좋음
                case "1":
                    {
                        ret = MicroFineDustTypes.Good;
                        break;
                    }
                // 보통
                case "2":
                    {
                        ret = MicroFineDustTypes.Normal;
                        break;
                    }
                // 나쁨
                case "3":
                    {
                        ret = MicroFineDustTypes.Bad;
                        break;
                    }
                // 매우나쁨
                case "4":
                    {
                        ret = MicroFineDustTypes.VeryBad;
                        break;
                    }
            }

            return ret;
        }

        static int GetReqTemp(JObject json)
        {
            int ret = int.Parse(json["temp"].ToString());

            return ret;
        }

        #endregion

    }
}
