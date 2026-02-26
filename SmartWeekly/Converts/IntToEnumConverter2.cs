using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SmartWeekly.Converts
{
    public class IntToEnumConverter2 : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int slideWidth = int.Parse(value.ToString());
            if (slideWidth == 260) return Visibility.Visible;
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
