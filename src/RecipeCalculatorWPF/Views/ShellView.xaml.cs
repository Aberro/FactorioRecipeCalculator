using System.ComponentModel;
using ModernWpf;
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
			SetValue(ThemeManager.RequestedThemeProperty, (ElementTheme)(uint)settings.Theme);
		}
		private void SettingsOnMapChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(AppSettings.Theme))
			{
				SetValue(ThemeManager.RequestedThemeProperty, (ElementTheme)(uint)IoC.Get<AppSettings>().Theme);
			}
		}
	}
}
