#nullable enable
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using Windows.Foundation.Collections;
using Windows.Storage;
using Windows.UI.Xaml;

namespace RecipeCalculator
{
	internal class AppSettings
	{
		private readonly ApplicationDataContainerSettings _settings;

		public string FactorioPath
		{
			get => (string) _settings[nameof(FactorioPath)];
			set
			{
				_settings[nameof(FactorioPath)] = value;
				OnPropertyChanged();
			}
		}

		public string ModsPath
		{
			get => (string)_settings[nameof(ModsPath)];
			set
			{
				_settings[nameof(ModsPath)] = value;
				OnPropertyChanged();
			}
		}

		public ElementTheme Theme
		{
			get => (ElementTheme) (int) _settings[nameof(Theme)];
			set
			{
				_settings[nameof(Theme)] = (int) value;
				OnPropertyChanged();
			}
		}

		public string CachePath => Path.Combine(ApplicationData.Current.LocalCacheFolder.Path, "cache.json");

		public event PropertyChangedEventHandler? MapChanged;

		public AppSettings()
		{
			_settings = (ApplicationDataContainerSettings)ApplicationData.Current.LocalSettings.Values;
			if (!_settings.ContainsKey(nameof(FactorioPath)))
				_settings.Add(nameof(FactorioPath), "");
			if (!_settings.ContainsKey(nameof(ModsPath)))
				_settings.Add(nameof(ModsPath), "");
			if(!_settings.ContainsKey(nameof(Theme)))
				_settings.Add(nameof(Theme), (int)ElementTheme.Default);
			_settings.MapChanged += SettingsOnMapChanged;
		}

		private void SettingsOnMapChanged(IObservableMap<string, object> sender, IMapChangedEventArgs<string> @event)
		{
			MapChanged?.Invoke(this, new PropertyChangedEventArgs(""));
		}

		private void OnPropertyChanged([CallerMemberName]string? propertyName = null)
		{
			MapChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName ?? ""));
		}
	}
}
