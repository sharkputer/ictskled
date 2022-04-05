using IctSkCommon;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDController.Model
{
    namespace Device
    {
        public enum PingState
        {
            None,
            Success,
            Fail,
        }

        public enum ProgramState
        {
            None,
            Success,
            Fail
        }

        public class DeviceInfo : Notifier
        {

            #region [ Prop ]

            GroupInfo _Group = null;
            [JsonIgnore]
            public GroupInfo Group
            {
                get { return _Group; }
                set { _Group = value; OnPropertyChanged("Group"); }
            }

            SiteInfo _Site = null;
            [JsonIgnore]
            public SiteInfo Site
            {
                get { return Site; }
                set { _Site = value; OnPropertyChanged("Site"); }
            }

            string _ID = "";
            public string ID
            {
                get { return _ID; }
                set { _ID = value; OnPropertyChanged("ID"); }
            }

            public string SiteID = "";

            string _Name = "";
            public string Name
            {
                get { return _Name; }
                set { _Name = value; OnPropertyChanged("Name"); }
            }

            string _IP = "";
            public string IP
            {
                get { return _IP; }
                set { _IP = value; OnPropertyChanged("IP"); }
            }

            int _Port = 0;
            public int Port
            {
                get { return _Port; }
                set { _Port = value; OnPropertyChanged("Port"); }
            }

            DateTime _RegDate = DateTime.Now;
            public DateTime RegDate
            {
                get { return _RegDate; }
                set { _RegDate = value; OnPropertyChanged("RegDate"); }
            }

            DateTime _ModDate = DateTime.Now;
            public DateTime ModDate
            {
                get { return _ModDate; }
                set { _ModDate = value; OnPropertyChanged("ModDate"); }
            }

            public DBType DType = DBType.None;

            PingState _PingSt = PingState.None;
            [JsonIgnore]
            public PingState PingSt
            {
                get { return _PingSt; }
                set { _PingSt = value; OnPropertyChanged("PingSt"); }
            }

            ProgramState _ProgramSt = ProgramState.None;
            [JsonIgnore]
            public ProgramState ProgramSt
            {
                get { return _ProgramSt; }
                set { _ProgramSt = value; OnPropertyChanged("ProgramSt"); }
            }

            #endregion

            #region [ Func ]

            #endregion

            public DeviceInfo()
            {

            }

        }
    }
}
