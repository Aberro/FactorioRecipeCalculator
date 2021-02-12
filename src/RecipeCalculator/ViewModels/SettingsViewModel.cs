using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.AccessCache;
using Windows.Storage.Pickers;
using Windows.UI.Xaml;
using Caliburn.Micro;
using JetBrains.Annotations;
using DateTime = System.DateTime;

namespace RecipeCalculator.ViewModels
{
	public class SettingsViewModel : Screen
	{
		private bool _filesystemAccess;
		private bool _factorioPathValid;
		private bool _modsPathValid;
		private bool _closing;
		private AppSettings _settings;
		private bool _lightTheme;
		private bool _darkTheme;
		private bool _systemTheme;

		public string FactorioPath
		{
			get => _settings.FactorioPath;
			set
			{
				_settings.FactorioPath = value;
				NotifyOfPropertyChange();
				AutoPickModsFolder();
			}
		}

		public string ModsPath
		{
			get => _settings.ModsPath;
			set
			{
				_settings.ModsPath = value;
				NotifyOfPropertyChange();
			}
		}

		public bool FilesystemAccess
		{
			get { return _filesystemAccess; }
			private set
			{
				if (value == _filesystemAccess) return;
				_filesystemAccess = value;
				NotifyOfPropertyChange();
			}
		}

		public bool FactorioPathValid
		{
			get => _factorioPathValid;
			set
			{
				if (value == _factorioPathValid) return;
				_factorioPathValid = value;
				NotifyOfPropertyChange();
			}
		}

		public bool ModsPathValid
		{
			get => _modsPathValid;
			set
			{
				if (value == _modsPathValid) return;
				_modsPathValid = value;
				NotifyOfPropertyChange();
			}
		}

		public bool LightThemeIsChecked
		{
			get => _lightTheme;
			set
			{
				_lightTheme = value; 
				NotifyOfPropertyChange();
			}
		}

		public bool DarkThemeIsChecked
		{
			get => _darkTheme;
			set
			{
				_darkTheme = value;
				NotifyOfPropertyChange();
			}
		}

		public bool SystemThemeIsChecked
		{
			get => _systemTheme;
			set
			{
				_systemTheme = value;
				NotifyOfPropertyChange();
			}
		}

		public void LightThemeChecked()
		{
			LightThemeIsChecked = true;
			DarkThemeIsChecked = false;
			SystemThemeIsChecked = false;
			_settings.Theme = ElementTheme.Light;
		}
		public void DarkThemeChecked()
		{
			LightThemeIsChecked = false;
			DarkThemeIsChecked = true;
			SystemThemeIsChecked = false;
			_settings.Theme = ElementTheme.Dark;
		}
		public void SystemThemeChecked()
		{
			LightThemeIsChecked = false;
			DarkThemeIsChecked = false;
			SystemThemeIsChecked = true;
			_settings.Theme = ElementTheme.Default;

			//var defaultTheme = new Windows.UI.ViewManagement.UISettings();
			//var uiTheme = defaultTheme.GetColorValue(Windows.UI.ViewManagement.UIColorType.Background).ToString();
			//var systemColor = (Color) new ColorConverter().ConvertFromString(uiTheme);
			//if (CompareColors(systemColor, Color.Black) > CompareColors(systemColor, Color.White))
			//{
			//}
			//else if(uiTheme == "#FFFFFFFF")
			//{
			//}
		}
		//private static int CompareColors(Color a, Color b)
		//{
		//	return 100 * (int)(
		//		1.0 - ((double)(
		//			Math.Abs(a.R - b.R) +
		//			Math.Abs(a.G - b.G) +
		//			Math.Abs(a.B - b.B)
		//		) / (256.0 * 3))
		//	);
		//}


		public SettingsViewModel()
		{
			// ReSharper disable once VirtualMemberCallInConstructor
			DisplayName = "Settings";
			_settings = IoC.Get<AppSettings>();

			// Run checks synchronously to initialize values
			FilesystemAccess = Utils.IsFileSystemAccessEnabled();
			FactorioPathValid = FilesystemAccess && Utils.IsDirectoryExists(FactorioPath);
			ModsPathValid = FilesystemAccess && Utils.IsDirectoryExists(ModsPath);

			BackgroundUpdate();
		}
		~SettingsViewModel()
		{
			_closing = true;
		}

		[UsedImplicitly]
		public async void PickFactorioPath()
		{
			FactorioPath = await PickFolder(nameof(FactorioPath));
		}

		[UsedImplicitly]
		public async void PickModsPath()
		{
			ModsPath = await PickFolder(nameof(ModsPath));
		}

		[UsedImplicitly]
		public async void OpenPrivacySettings()
		{
			await Windows.System.Launcher.LaunchUriAsync(new Uri("ms-settings:privacy-broadfilesystemaccess"));
		}

		private async Task<string> PickFolder(string settingsIdentifier)
		{
			var picker = new FolderPicker();
			picker.ViewMode = PickerViewMode.List;
			picker.SuggestedStartLocation = PickerLocationId.ComputerFolder;
			picker.FileTypeFilter.Add("*");
			picker.SettingsIdentifier = settingsIdentifier;
			var folder = await picker.PickSingleFolderAsync();
			StorageApplicationPermissions.FutureAccessList.Add(folder);
			return folder != null ? folder.Path : "";
		}

		private async void BackgroundUpdate()
		{
			var lastUpdate = DateTime.Now;
			while (!_closing)
			{
				await Task.Delay(TimeSpan.FromSeconds(0.05));
				if (!this.IsActive)
				{
					if (DateTime.Now - lastUpdate < TimeSpan.FromSeconds(60))
						continue;
				}
				else
				{
					if (DateTime.Now - lastUpdate < TimeSpan.FromSeconds(0.3))
						continue;
				}

				FilesystemAccess = await Utils.IsFileSystemAccessEnabledAsync();
				FactorioPathValid = await Utils.IsDirectoryExistsAsync(FactorioPath);
				ModsPathValid = await Utils.IsDirectoryExistsAsync(ModsPath);

				lastUpdate = DateTime.Now;
			}
		}

		private async void AutoPickModsFolder()
		{
			if (!string.IsNullOrWhiteSpace(ModsPath) || !FilesystemAccess || !FactorioPathValid)
				return;
			try
			{
				var folder = await StorageFolder.GetFolderFromPathAsync(FactorioPath);

				if (folder == null)
					return;
				if (FactorioPath.Contains("steam") &&
				    Windows.System.Profile.AnalyticsInfo.VersionInfo.DeviceFamily == "Windows.Desktop")
					ModsPath = Path.Combine(
						Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
						"Factorio", "mods");
				else
					ModsPath = Path.Combine(FactorioPath, "mods");
			}
			catch (FileNotFoundException) { /**/ }
		}
	}
}
