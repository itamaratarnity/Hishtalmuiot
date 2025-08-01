using System.Globalization;

namespace FinalProject.Classes.Converters;
class InverseBoolConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		 if (value is bool)
			return !(bool)value; // Invert the boolean value
		return false;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
