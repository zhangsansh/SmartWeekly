using System;
using System.Globalization;
using System.Windows.Data;

namespace SmartWeekly.Converts
{
    public class StatusToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return false;

            bool success = int.TryParse(value.ToString(), out int status);
            if (!success) return false;

            return status == 0;  // 数据状态为0表示正常，1表示删除
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
