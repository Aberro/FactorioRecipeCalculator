using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace RecipeCalculator.Converters
{
	public class LazyValueConverter : IValueConverter
	{
		private Dictionary<Type, MethodInfo> Getters { get; } = new Dictionary<Type, MethodInfo>();
		public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			if (value == null || value == DependencyProperty.UnsetValue)
				return value;
			var type = value.GetType();
			if (value.GetType().GetGenericTypeDefinition() == typeof(Lazy<>))
			{
				var genericParameter = type.GetGenericArguments()[0];
				if (Getters.TryGetValue(genericParameter, out var getter))
					return getter.Invoke(value, new object[0]);
				getter = typeof(Lazy<>).MakeGenericType(genericParameter).GetProperty("Value")?.GetMethod ?? throw new ApplicationException();
				Getters.Add(genericParameter, getter);
				return getter.Invoke(value, new object[0]);
			}

			return value;
		}

		public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			throw new NotSupportedException();
		}
	}
}
