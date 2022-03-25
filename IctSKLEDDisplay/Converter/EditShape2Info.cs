using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;

namespace IctSKLEDDisplay.Converter
{
    public class EditShape2Info : IValueConverter
    {
        Point Position = new Point(0, 0);

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            object returnval = new object();

            switch(parameter)
            {
                case "X":
                    {
                        Position = new Point(((Point)value).X, Position.Y);
                        returnval = ((Point)value).X;
                        break;
                    }
                case "Y":
                    {
                        Position = new Point(Position.X, ((Point)value).Y);
                        returnval = ((Point)value).Y;
                        break;
                    }
            }

            return returnval;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            object returnval = new object();

            switch (parameter)
            {
                case "X":
                    {
                        Position = new Point((double)value, Position.Y);
                        returnval = Position;
                        break;
                    }
                case "Y":
                    {
                        Position = new Point(Position.X, (double)value);
                        returnval = Position;
                        break;
                    }
            }

            return returnval;
        }
    }
}
