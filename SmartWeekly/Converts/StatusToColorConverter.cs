using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SmartWeekly.Converts
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return new SolidColorBrush(Colors.Black);

            bool success = int.TryParse(value.ToString(), out int status);
            if (!success) return new SolidColorBrush(Colors.Black);

            return status == 1 ? new SolidColorBrush(Colors.Red) : new SolidColorBrush(Colors.Black);  // 数据状态为0表示正常，1表示删除，删除的数据标记红色
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
