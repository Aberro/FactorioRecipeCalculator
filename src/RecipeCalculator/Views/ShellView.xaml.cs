using System.ComponentModel;
using Windows.UI.Xaml;
using Caliburn.Micro;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace RecipeCalculator.Views
{
	/// <summary>
	/// An empty page that can be used on its own or navigated to within a Frame.
	/// </summary>
	public sealed partial class ShellView
	{
		public ShellView()
		{
			this.InitializeComponent();
			var settings = IoC.Get<AppSettings>();
			settings.MapChanged += SettingsOnMapChanged;
			RequestedTheme = settings.Theme;
		}

		private void SettingsOnMapChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(AppSettings.Theme))
			{
				RequestedTheme = IoC.Get<AppSettings>().Theme;
			}
		}
	}
}
