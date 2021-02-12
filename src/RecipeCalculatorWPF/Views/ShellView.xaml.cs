using System.ComponentModel;
using System.Windows;
using Caliburn.Micro;
using ModernWpf;
using ModernWpf.Controls;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.Views
{
	/// <summary>
	/// Interaction logic for ShellView.xaml
	/// </summary>
	public partial class ShellView
	{
		public ShellView()
		{
			InitializeComponent();
			var settings = IoC.Get<AppSettings>();
			settings.PropertyChanged += SettingsOnMapChanged;
			SetValue(ThemeManager.RequestedThemeProperty, settings.Theme);
		}
		private void SettingsOnMapChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(AppSettings.Theme))
			{
				SetValue(ThemeManager.RequestedThemeProperty, IoC.Get<AppSettings>().Theme);
				//this.Background = ModernWpf.ThemeManager.Current.
			}
		}

		private void ShellView_OnLoaded(object sender, RoutedEventArgs e)
		{
			//var clone = Background.Clone();
			//clone.Opacity = 0.5;
			//Background = clone;
		}
	}
}
