using System;
using System.Globalization;
using System.Windows.Data;

namespace RecipeCalculator.Converters
{
	public class IsTypeConverter : IValueConverter
	{
		public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			if (value == null)
				return null;
			if (parameter is not Type type)
				throw new ArgumentException("Parameter should have value of type System.Type!", nameof(parameter));
			return value.GetType().IsAssignableTo(type);
		}
		public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			throw new NotSupportedException();
		}
	}
}
