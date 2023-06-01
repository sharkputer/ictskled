using IctSkCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDCommon.Model
{
    public class GroupInfo : Notifier
    {
        #region [ Prop ]

        string _ID = "";
        public string ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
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

        public GroupInfo()
        {

        }

    }
}
