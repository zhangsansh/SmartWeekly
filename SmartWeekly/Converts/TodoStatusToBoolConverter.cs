using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SmartWeekly.Converts
{
    public class TodoStatusToBoolConverter : IMultiValueConverter
    {
        // 任务状态=【正常进行中】或【超期未完成】时，并且数据状态=【正常】的任务，才能催办，反馈，验收，转交操作。
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null) return false;
            if (values.Length != 2) return false;

            if (!int.TryParse(values[0].ToString(), out int todoStatus)) return false;
            if (!int.TryParse(values[1].ToString(), out int status)) return false;

            if ((todoStatus == 1 || todoStatus == 3) && status==0)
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
