using System;
using Microsoft.UI.Xaml.Data;

namespace AppointmentManagement.Converters
{
    public class DateTimeToStringConverter : IValueConverter
    {
        // 必须是这4个参数！
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is DateTime dt)
            {
                return dt.ToString("yyyy-MM-dd HH:mm");
            }
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}