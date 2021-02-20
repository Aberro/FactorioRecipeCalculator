using System;
using System.Globalization;
using System.Windows.Data;

namespace RecipeCalculator.Converters
{
	public class CollectionViewConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			var viewSource = parameter as CollectionViewSource;
			if (viewSource == null)
				throw new ArgumentNullException(
					"This converter expects CollectionViewSource template as parameter value!", nameof(parameter));
			viewSource.Source = value;
			return viewSource.View;
		}
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			var viewSource = parameter as CollectionViewSource;
			if (viewSource == null)
				throw new ArgumentNullException(
					"This converter expects CollectionViewSource template as parameter value!", nameof(parameter));
			return viewSource.Source;
		}
	}
}
