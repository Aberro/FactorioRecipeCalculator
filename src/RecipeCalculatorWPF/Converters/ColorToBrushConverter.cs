using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace RecipeCalculator.Converters
{
	public class ColorToBrushConverter : IValueConverter
	{

		public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
		{
			if (value == null || value == DependencyProperty.UnsetValue)
				return value;
			if (targetType.IsAssignableFrom(typeof(SolidColorBrush)) && value is Color color)
				return new SolidColorBrush(color);
			throw new NotSupportedException();
		}

		public object? ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
		{
			if (value == null || value == DependencyProperty.UnsetValue)
				return value;
			if (targetType.IsAssignableFrom(typeof(Color)) && value is SolidColorBrush brush)
				return brush.Color;
			throw new NotSupportedException();
		}
	}
}
