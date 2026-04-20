using System;
using Microsoft.UI.Xaml.Data;

namespace AppointmentManagement.Converters
{
    public class BoolToStringConverter : IValueConverter
    {
        // 必须是这4个参数！
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is bool isFollowed)
            {
                return isFollowed ? "已回访" : "未回访";
            }
            return "未回访";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}