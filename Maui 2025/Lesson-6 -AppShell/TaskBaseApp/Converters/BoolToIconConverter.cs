using System.Globalization;
using TaskBaseApp.Helper;

namespace TaskBaseApp.Converters
{
    public class BoolToIconConverter: IValueConverter
    {
        public object? Convert(object? value, Type targetType, object parameter, CultureInfo culture)
        {
            string iconName = string.Empty;
            Boolean isTrue = value is bool boolValue && boolValue;
            return isTrue ?  FontHelper.OPEN_EYE_ICON : FontHelper.CLOSED_EYE_ICON;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
   
}
