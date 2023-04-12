using IctSKLEDCommon.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace IctSKLEDCommon.Converter
{
    public class ScheduleStatus2Message : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            ScheduleInfo.ScheduleStatus status = (ScheduleInfo.ScheduleStatus)value;

            string Message = "";

            switch(status)
            {
                case ScheduleInfo.ScheduleStatus.BeforeSchedule:
                    {
                        Message = "스케줄 일정 전";
                        break;
                    }
                case ScheduleInfo.ScheduleStatus.DoSchedule:
                    {
                        Message = "스케줄 수행 중";
                        break;
                    }
                case ScheduleInfo.ScheduleStatus.DoneSchedule:
                    {
                        Message = "스케줄 일정 지남, 더 이상 동작 안함";
                        break;
                    }
            }

            return Message;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
