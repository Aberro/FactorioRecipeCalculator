using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace RecipeCalculator.Converters
{
	public class StringFormatConverter : DependencyObject, IMultiValueConverter, IValueConverter
	{
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			if (parameter is string s)
			{
				s = s.Replace("\\{", "{").Replace("\\}", "}");
				if (targetType == typeof(string) || targetType == typeof(Object))
					return string.Format(s, values);
				if (targetType == typeof(Uri))
					return new Uri(string.Format(s, values));
				throw new NotSupportedException($"Conversion to {targetType.FullName} not supported!");
			}
			throw new NotSupportedException("Parameter should be template of string type!");
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotSupportedException();
		}

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (parameter is string s)
			{
				if (targetType == typeof(string) || targetType == typeof(Object))
					return string.Format(s, value);
				if (targetType == typeof(Uri))
					return new Uri(string.Format(s, value));
				throw new NotSupportedException($"Conversion to {targetType.FullName} not supported!");
			}
			throw new NotSupportedException("Parameter should be template of string type!");
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotSupportedException();
		}
	}
}
