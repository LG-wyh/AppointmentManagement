using System;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI;

namespace AppointmentManagement.Converters
{
    public class FollowUpDaysToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is int days)
            {
                if (days <= 0)
                    return new SolidColorBrush(Colors.Red);
                else if (days > 0 && days <= 3)
                    return new SolidColorBrush(Colors.Yellow);
                else
                    return new SolidColorBrush(Colors.Green);
            }
            // 默认返回绿色（例如数据无效时）
            return new SolidColorBrush(Colors.Green);
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}