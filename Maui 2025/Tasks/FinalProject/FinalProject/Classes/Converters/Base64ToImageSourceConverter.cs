using System.Globalization;

namespace FinalProject.Classes.Converters;
public class Base64ToImageSourceConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not string base64 || string.IsNullOrWhiteSpace(base64))
            return string.Empty;
        try
        {
            if (base64.Contains(","))
                base64 = base64.Split(',')[1];
            byte[] imageBytes = System.Convert.FromBase64String(base64);
            return ImageSource.FromStream(() => new MemoryStream(imageBytes));
        }
        catch
        {
            return string.Empty;
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}
