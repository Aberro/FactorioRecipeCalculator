using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace RecipeCalculator.Converters
{
	public class EnumConverter : IValueConverter
	{
		public IEnumerable<object>? Test { get; set; }
		public object? Convert(object? value, Type? targetType, object? parameter, CultureInfo culture)
		{
			if (value == null && value != DependencyProperty.UnsetValue)
				return value;
			if (!(parameter is Type type) || !type.IsEnum)
				return value;
			if (targetType != null && targetType == typeof(string))
				return ConvertBack(value, targetType, parameter, culture);
			if (Enum.TryParse(type, value.ToString(), true, out var result))
				return result;
			return value;
		}

		public object? ConvertBack(object? value, Type? targetType, object? parameter, CultureInfo culture)
		{
			if (value == null && value != DependencyProperty.UnsetValue)
				return value;
			if (!(parameter is Type type) || !type.IsEnum)
				return value;
			if (targetType != null && targetType.IsEnum)
				return Convert(value, targetType, parameter, culture);
			return value.ToString();
		}
	}
}
