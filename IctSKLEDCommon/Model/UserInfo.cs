using IctSkCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDCommon.Model
{
    public class UserInfo : Notifier
    {
        #region [ Prop ]

        string _ID = "";
        public string ID
        {
            get { return _ID; }
            set { _ID = value; OnPropertyChanged("ID"); }
        }

        string _PWD = "";
        public string PWD
        {
            get { return _PWD; }
            set { _PWD = value; OnPropertyChanged("PWD"); }
        }

        string _Name = "";
        public string Name
        {
            get { return _Name; }
            set { _Name = value; OnPropertyChanged("Name"); }
        }

        //DateTime _RegDateTime = DateTime.Now;
        //public DateTime RegDateTime
        //{
        //    get { return _RegDateTime; }
        //    set { _RegDateTime = value; OnPropertyChanged("RegDateTime"); }
        //}

        //DateTime _ModDateTime = DateTime.Now;
        //public DateTime ModDateTime
        //{
        //    get { return _ModDateTime; }
        //    set { _ModDateTime = value; OnPropertyChanged("ModDateTime"); }
        //}

        #endregion

        public UserInfo()
        {

        }
    }
}
