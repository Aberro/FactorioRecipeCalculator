using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Interop;
using JetBrains.Annotations;
using ModernWpf;
using Application = System.Windows.Application;
using DateTime = System.DateTime;
using IoC = RecipeCalculator.Utils.IoC;
using Screen = Caliburn.Micro.Screen;

namespace RecipeCalculator.ViewModels
{
	public class SettingsViewModel : Screen
	{
		private bool _factorioPathValid;
		private bool _modsPathValid;
		private bool _closing;
		private AppSettings _settings;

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
			get => (uint)_settings.Theme == (uint)ElementTheme.Light;
			// ReSharper disable once ValueParameterNotUsed
			set => _settings.Theme = ElementTheme.Light;
		}

		public bool DarkThemeIsChecked
		{
			get => (uint)_settings.Theme == (uint)ElementTheme.Dark;
			// ReSharper disable once ValueParameterNotUsed
			set => _settings.Theme = ElementTheme.Dark;
		}

		public bool SystemThemeIsChecked
		{
			get => (uint)_settings.Theme == (uint)ElementTheme.Default;
			// ReSharper disable once ValueParameterNotUsed
			set => _settings.Theme = (uint)ElementTheme.Default;
		}

		public bool ExpensiveMode
		{
			get => _settings.ExpensiveMode;
			set => _settings.ExpensiveMode = value;
		}


		public SettingsViewModel()
		{
			// ReSharper disable once VirtualMemberCallInConstructor
			DisplayName = "Settings";
			_settings = IoC.Get<AppSettings>();
			_settings.PropertyChanged += SettingsOnPropertyChanged;

			// Run checks synchronously to initialize values
			FactorioPathValid = Directory.Exists(FactorioPath);
			ModsPathValid = Directory.Exists(ModsPath);

			BackgroundUpdate();
		}

		private void SettingsOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
		{
			switch (e.PropertyName)
			{
				case nameof(AppSettings.Theme):
					NotifyOfPropertyChange(nameof(LightThemeIsChecked));
					NotifyOfPropertyChange(nameof(DarkThemeIsChecked));
					NotifyOfPropertyChange(nameof(SystemThemeIsChecked));
					break;
			}
		}

		~SettingsViewModel()
		{
			_closing = true;
		}

		[UsedImplicitly]
		public void PickFactorioPath()
		{
			FactorioPath = PickFolder(nameof(FactorioPath));
		}

		[UsedImplicitly]
		public void PickModsPath()
		{
			ModsPath = PickFolder(nameof(ModsPath));
		}

		[UsedImplicitly]
		public async void OpenPrivacySettings()
		{
			await Windows.System.Launcher.LaunchUriAsync(new Uri("ms-settings:privacy-broadfilesystemaccess"));
		}

		private string PickFolder(string settingsIdentifier)
		{
			var currentSetting = (string)(_settings[settingsIdentifier] ?? "");
			var picker = new FolderBrowserDialog
			{
				AutoUpgradeEnabled = true,
				SelectedPath = currentSetting,
				ShowNewFolderButton = false,
				RootFolder = string.IsNullOrWhiteSpace(currentSetting) ? 0 : Environment.SpecialFolder.MyComputer
			};
			//if (_settings[settingsIdentifier] != null)
			//	picker.SelectedPath = (string)_settings[settingsIdentifier];
			//else
			//	picker.RootFolder = Environment.SpecialFolder.MyComputer;
			//picker.ShowNewFolderButton = false;
			try
			{
				NativeWindow win32Parent = new NativeWindow();
				win32Parent.AssignHandle(new WindowInteropHelper(Application.Current.MainWindow).Handle);
				if (picker.ShowDialog(win32Parent) == DialogResult.OK)
					return picker.SelectedPath;
			}
			catch{ /**/ }

			return currentSetting;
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

				FactorioPathValid = Directory.Exists(FactorioPath);
				ModsPathValid = Directory.Exists(ModsPath);

				lastUpdate = DateTime.Now;
			}
		}

		private void AutoPickModsFolder()
		{
			if (!string.IsNullOrWhiteSpace(ModsPath))
				return;
			try
			{
				if (Directory.Exists(FactorioPath))
				{
					if (FactorioPath.Contains("steam") &&
					    Windows.System.Profile.AnalyticsInfo.VersionInfo.DeviceFamily == "Windows.Desktop")
						ModsPath = Path.Combine(
							Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
							"Factorio", "mods");
					else
						ModsPath = Path.Combine(FactorioPath, "mods");
				}
			}
			catch (FileNotFoundException) { /**/ }
		}
	}
}
