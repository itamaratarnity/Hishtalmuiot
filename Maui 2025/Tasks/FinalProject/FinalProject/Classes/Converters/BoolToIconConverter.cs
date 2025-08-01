using FinalProject.Classes.Helpers;
using System.Globalization;

namespace FinalProject.Classes.Converters;

internal class boolToIconConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value != null)
		{
			bool isTrue = (bool)value;
			return isTrue ? FontHelper.CLOSED_EYE_ICON : FontHelper.OPEN_EYE_ICON;  // Return the appropriate icon based on the boolean value
		}
		return FontHelper.CLOSED_EYE_ICON;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
