using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Media;
using RecipeCalculator.Utils;

namespace RecipeCalculator.Converters
{
	public class ColorHSLConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo asdf)
		{
			if (value is SolidColorBrush brush && parameter is string values && typeof(Brush).IsAssignableFrom(targetType))
			{
				var color = brush.Color;
				var hsl = ColorTransforms.RGBToHSL(color);
				var modifiers = values.Replace(" ", "").Split(',').Select(x => float.TryParse(x, out var r) ? r : 0).ToArray();
				if (modifiers.Length == 3)
					return new SolidColorBrush(ColorTransforms.HSLToRGB(hsl[0] * modifiers[0],
						hsl[1] * modifiers[1], hsl[2] * modifiers[2]));
			}

			return value;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo asdf)
		{
			throw new NotImplementedException();
		}
	}
}
