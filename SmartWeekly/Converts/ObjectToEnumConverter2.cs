using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SmartWeekly.Converts
{
    public class ObjectToEnumConverter2 : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Hidden和Collapsed都可以让元素隐藏，但Hidden隐藏之后，控件所占空间保留，Collapsed隐藏之后，空间不保留
            if (value == null) return Visibility.Collapsed;
            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
