using IctSkCommon.LED;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSKLEDCommon.Model
{
    public class SignInfo
    {

        #region [ Prop ]

        public double ViewHoldingTimeSec { get; set; }
        public PCLED.SlideTime ViewSlideSpeed = PCLED.SlideTime.Speed1;
        public PCLED.VideoSpeedRatio VideoSpeed = PCLED.VideoSpeedRatio.Ratio100;
        public PCLED.ImageType Itype = PCLED.ImageType.Stop;
        public int Position { get; set; }
        public string Base64Datas = "";

        #endregion

        #region [ Func ]

        #endregion
        

         public SignInfo()
        {

        }

    }
}
