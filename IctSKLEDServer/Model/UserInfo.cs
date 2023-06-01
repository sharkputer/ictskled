using IctSkCommon;
using IctSKLEDCommon.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDServer.Model
{
    public class UserInfo_Server : UserInfo
    {

        #region [ Prop ]

        //string _ID = "";
        //public string ID
        //{
        //    get { return _ID; }
        //    set { _ID = value; OnPropertyChanged("ID"); }
        //}

        //string _PWD = "";
        //public string PWD
        //{
        //    get { return _PWD; }
        //    set { _PWD = value; OnPropertyChanged("PWD"); }
        //}

        //string _Name = "";
        //public string Name
        //{
        //    get { return _Name; }
        //    set { _Name = value; OnPropertyChanged("Name"); }
        //}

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

        #region [ Func ]

        public bool RegInfo()
        {
            DateTime Now = DateTime.Now;

            //RegDateTime = Now;
            //ModDateTime = Now;

            string Query = QueryStr.LED_DB.RegAccount(this);

            bool IsSuccess = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(Query);

            return IsSuccess;
        }

        public bool ModInfo()
        {
            //ModDateTime = DateTime.Now;

            string Query = QueryStr.LED_DB.ModAccount(this);

            bool IsSuccess = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(Query);

            return IsSuccess;
        }

        public bool DelInfo()
        {

            string Query = QueryStr.LED_DB.DelAccount(this);

            bool IsSuccess = GlobalVariable.Instance().DBInfo_LED.ExcuteNonQuery(Query);

            return IsSuccess;
        }

        #endregion

        public UserInfo_Server()
        {

        }

    }
}
