using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using JetBrains.Annotations;

namespace RecipeCalculator.Extensions
{
	[ContentProperty(nameof(Binding))]
	public class BindableBinding : MarkupExtension
	{
		[PublicAPI] public Binding Binding { get; set; } = null!;
		[PublicAPI]
		public BindingMode Mode { get; set; }
		[PublicAPI]
		public PropertyPath Path { get; set; } = null!;
		[PublicAPI]
		public IValueConverter? Converter { get; set; }
		[PublicAPI]
		public Binding? BindConverterParameter { get; set; }

		public BindableBinding()
		{ }

		public BindableBinding(string path)
		{
			Binding = new Binding(path);
		}

		public BindableBinding(Binding binding)
		{
			Binding = binding;
		}

		public override object ProvideValue(IServiceProvider serviceProvider)
		{
			var multiBinding = new MultiBinding();
			Binding.Mode = Mode;
			Binding.Path = Path;
			multiBinding.Bindings.Add(Binding);
			if (BindConverterParameter != null)
			{
				BindConverterParameter.Mode = BindingMode.OneWay;
				multiBinding.Bindings.Add(BindConverterParameter);
			}

			var adapter = new MultiValueConverterAdapter();
			if (Converter != null)
				adapter.Converter = Converter;
			multiBinding.Converter = adapter;
			return multiBinding.ProvideValue(serviceProvider);
		}

		[ContentProperty(nameof(Converter))]
		private class MultiValueConverterAdapter : IMultiValueConverter
		{
			public IValueConverter? Converter { get; set; }

			private object? _lastParameter;

			public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
			{
				if (Converter == null) return values[0]; // Required for VS design-time
				if (values.Length > 1) _lastParameter = values[1];
				return Converter.Convert(values[0], targetType, _lastParameter, culture);
			}

			public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
			{
				if (Converter == null) return new [] { value }; // Required for VS design-time

				return new [] { Converter.ConvertBack(value, targetTypes[0], _lastParameter, culture) };
			}
		}
	}
}
