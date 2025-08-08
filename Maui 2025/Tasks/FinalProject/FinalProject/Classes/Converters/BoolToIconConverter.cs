using FinalProject.Classes.Helpers;
using System.Globalization;

namespace FinalProject.Classes.Converters;

/// <summary>
/// 
/// </summary>
/// <seealso cref="Microsoft.Maui.Controls.IValueConverter" />
internal class boolToIconConverter : IValueConverter
{
    /// <summary>
    /// Converts the specified value.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="targetType">Type of the target.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="culture">The culture.</param>
    /// <returns></returns>
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value != null)
		{
			bool isTrue = (bool)value;
			return isTrue ? FontHelper.CLOSED_EYE_ICON : FontHelper.OPEN_EYE_ICON;  // Return the appropriate icon based on the boolean value
		}
		return FontHelper.CLOSED_EYE_ICON;
	}

    /// <summary>
    /// Converts the back.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="targetType">Type of the target.</param>
    /// <param name="parameter">The parameter.</param>
    /// <param name="culture">The culture.</param>
    /// <returns></returns>
    /// <exception cref="System.NotImplementedException"></exception>
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
