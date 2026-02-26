using System;
using System.Globalization;
using System.Windows.Data;

namespace SmartWeekly.Converts
{
    public class TodoStatusToIsPlanConverter : IMultiValueConverter
    {
        // 任务状态=【未开始】时，并且数据状态=【正常】的任务，才能执行任务计划。
        // TodoStatus = 0 AND Status = 0
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null) return false;
            if (values.Length != 2) return false;

            if (!int.TryParse(values[0].ToString(), out int todoStatus)) return false;
            if (!int.TryParse(values[1].ToString(), out int status)) return false;

            //任务状态 =【未开始】  并且  数据状态=【正常】
            if (todoStatus == 0 && status == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
