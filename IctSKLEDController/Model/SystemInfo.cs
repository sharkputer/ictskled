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

        string _LEDServer_IP = "192.168.219.40";
        public string LEDServer_IP
        {
            get { return _LEDServer_IP; }
            set { _LEDServer_IP = value; OnPropertyChanged("LEDServer_IP"); }
        }

        int _LEDServer_Port = 8000;
        public int LEDServer_Port
        {
            get { return _LEDServer_Port; }
            set { _LEDServer_Port = value; OnPropertyChanged("LEDServer_Port"); }
        }

        #endregion

        #region [ Func ]

        #endregion

        public SystemInfo()
        {

        }
    }
}
