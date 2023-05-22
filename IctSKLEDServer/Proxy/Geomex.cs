using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDServer.Proxy
{
    public static class Geomex
    {
        public enum WeatherTypes
        {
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
            Good,
            Normal,
            Bad,
            VeryBad,
        }

        public enum MicroFineDustTypes
        {
            Good,
            Normal,
            Bad,
            VeryBad,
        }

        public static async Task SendAllLED()
        {
            SendPCLED();
            SendNonPCLED();
        }

        public static async Task SendPCLED()
        {

        }

        public static async Task SendNonPCLED()
        {

        }
        
    }
}
