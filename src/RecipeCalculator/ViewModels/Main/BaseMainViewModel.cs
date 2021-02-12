using System.ComponentModel;
using Caliburn.Micro;

namespace RecipeCalculator.ViewModels.Main
{
	public abstract class BaseMainViewModel : Screen
	{
		private bool _isEnabled;

		public bool IsEnabled
		{
			get => _isEnabled;
			private set
			{
				_isEnabled = value;
				NotifyOfPropertyChange();
			}
		}

		protected BaseMainViewModel()
		{
			var settings = IoC.Get<AppSettings>();
			settings.MapChanged += Settings_OnMapChanged;
			UpdateIsEnabled();
		}

		private void Settings_OnMapChanged(object sender, PropertyChangedEventArgs e)
		{
			if(e.PropertyName == nameof(AppSettings.ModsPath) || e.PropertyName == nameof(AppSettings.FactorioPath))
				UpdateIsEnabled();
		}

		private void UpdateIsEnabled()
		{
			var settings = IoC.Get<AppSettings>();
			IsEnabled = Utils.IsFileSystemAccessEnabled()
			            && Utils.IsDirectoryExists(settings.FactorioPath)
			            && Utils.IsDirectoryExists(settings.ModsPath);
		}
	}
}
