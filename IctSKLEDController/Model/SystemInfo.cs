using IctSkCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDController.Model
{
    public class SystemInfo : Notifier
    {
        #region [ Prop ]

        string _LEDServer_IP = null;
        public string LEDServer_IP
        {
            get
            {
                if (_LEDServer_IP == null)
                {
                    _LEDServer_IP = AppConfiguration.GetAppConfig("LEDServerIP") ?? "127.0.0.1";
                }

                return _LEDServer_IP;
            }
            //set { _LEDServer_IP = value; OnPropertyChanged("LEDServer_IP"); }
        }

        int _LEDServer_Port = -1;
        public int LEDServer_Port
        {
            get
            {
                if (_LEDServer_Port == -1)
                {
                    _LEDServer_Port = int.Parse(AppConfiguration.GetAppConfig("LEDServerPort") ?? "8000");
                }

                return _LEDServer_Port;
            }
            //set { _LEDServer_Port = value; OnPropertyChanged("LEDServer_Port"); }
        }

        #endregion

        #region [ Func ]

        #endregion

        public SystemInfo()
        {

        }
    }
}
