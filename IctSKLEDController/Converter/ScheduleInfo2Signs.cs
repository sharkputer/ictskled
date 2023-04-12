using IctSkCommon.LED;
using IctSKLEDCommon.Model;
using IctSKLEDController.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace IctSKLEDController.Converter
{
    public class ScheduleInfo2Signs : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return null;

            ScheduleInfo schedule = (ScheduleInfo)value;

            if (schedule.SendNonPCSigns != null)
            {
                ObservableCollection<ScheduleSignWinViewModel.NonPCSigns> Signs = new ObservableCollection<ScheduleSignWinViewModel.NonPCSigns>();

                foreach (NonPCLED.LEDCommon.SignInfo sign in schedule.SendNonPCSigns)
                {
                    Signs.Add((ScheduleSignWinViewModel.NonPCSigns)sign);
                }

                return Signs;
            }
            else if (schedule.SendPCSigns != null)
            {
                ObservableCollection<ScheduleSignWinViewModel.PCSigns> Signs = new ObservableCollection<ScheduleSignWinViewModel.PCSigns>();

                foreach (PCLED.SignInfo sign in schedule.SendPCSigns)
                {
                    Signs.Add((ScheduleSignWinViewModel.PCSigns)sign);
                }

                return Signs;
            }
            else
            {
                ObservableCollection<ScheduleSignWinViewModel.NonPCSigns> Signs = new ObservableCollection<ScheduleSignWinViewModel.NonPCSigns>();
                return Signs;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
