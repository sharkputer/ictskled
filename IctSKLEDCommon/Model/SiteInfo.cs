using IctSkCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDCommon.Model
{
    public enum DBType
    {
        None,
        IlligalParking,
        SmartPlatform,
    }

    public class SiteInfo : Notifier
    {
        #region [ Prop ]

        public DBType DType = DBType.None;

        string _ID = "";
        public string ID
        {
            get { return _ID; }
            set { _ID = value; OnPropertyChanged("ID"); }
        }

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        string _Addr = "";
        public string Addr
        {
            get { return _Addr; }
            set { _Addr = value; OnPropertyChanged("Addr"); }
        }

        string _AddrOld = "";
        public string AddrOld
        {
            get { return _AddrOld; }
            set { _AddrOld = value; OnPropertyChanged("AddrOld"); }
        }

        //DateTime _RegDate = DateTime.Now;
        //public DateTime RegDate
        //{
        //    get { return _RegDate; }
        //    set { _RegDate = value; OnPropertyChanged("RegDate"); }
        //}

        //DateTime _ModDate = DateTime.Now;
        //public DateTime ModDate
        //{
        //    get { return _ModDate; }
        //    set { _ModDate = value; OnPropertyChanged("ModDate"); }
        //}

        #endregion

        #region [ Func ]

        #endregion

        public SiteInfo()
        {

        }
    }
}
