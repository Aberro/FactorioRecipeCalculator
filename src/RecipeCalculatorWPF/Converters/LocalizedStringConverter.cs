using FactorioModLoader.Prototypes;
using System;
using System.Globalization;
using System.Windows.Data;

namespace RecipeCalculator.Converters
{
	public class LocalizedStringConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if(value is LocalisedString ls)
			{

			}
			return value;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
