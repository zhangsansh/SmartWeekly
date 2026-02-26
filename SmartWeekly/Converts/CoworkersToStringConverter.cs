using SmartWeekly.Models.DTO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;

namespace SmartWeekly.Converts
{
    public class CoworkersToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "";
            List<UserDTO> users = value as List<UserDTO>;
            if (users == null || users.Count == 0) return "";
            string result = string.Empty;
            foreach (UserDTO user in users)
            {
                result += user.UserName + ",";
            }
            if(result.Contains(",")) result= result.Remove(result.Length-1);
            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
