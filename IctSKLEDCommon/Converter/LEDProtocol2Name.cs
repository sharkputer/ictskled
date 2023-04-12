using IctSKLEDCommon.Model.Device;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace IctSKLEDCommon.Converter
{
    public class LEDProtocol2Name : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Protocol protocol = (Protocol)value;

            string Name = "";

            switch(protocol)
            {
                case Protocol.PCLED:
                    {
                        Name = "PC 전광판 기본 문구";
                        break;
                    }
                case Protocol.PCLEDStopLine:
                    {
                        Name = "PC 전광판 차량 정지 신호 문구";
                        break;
                    }
                case Protocol.Adtronic:
                    {
                        Name = "애드트로닉스";
                        break;
                    }
                case Protocol.Dabit:
                    {
                        Name = "다빛체";
                        break;
                    }
                case Protocol.Dreamtech:
                    {
                        Name = "드림테크";
                        break;
                    }
                case Protocol.CFS:
                    {
                        Name = "씨에프시스템 LED";
                        break;
                    }
            }

            return Name;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
