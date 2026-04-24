using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Caliburn.Micro;
using FactorioModLoader;
using JetBrains.Annotations;
using RecipeCalculator.ViewModels.Data;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Main
{
	/// <summary>
	/// Value is loading percentage at the beginning of each stage (rough estimate)
	/// </summary>
	public enum LoadingStage
	{
		None = -1,
		LoadingCache = -2,
		Error = -3,
		Settings = 0,
		SettingsUpdate = 5,
		SettingsFinalFixes = 10,
		Data = 15,
		DataUpdate = 60,
		DataFinalFixes = 100 - 10,
		Completed = 100,
	}
	public sealed class ModsViewModel : BaseMainViewModel
	{

		private static readonly LoadingStage[] Stages = Enum.GetValues(typeof(LoadingStage)).OfType<LoadingStage>().ToArray();
		private FactorioEmulator _emulator;
		private ModuleViewModel? _selectedMod;
		private string? _loadingFile;
		private int _loadingProgress;
		private LoadingStage _currentStage;
		private bool _loadingFromCache;
		private bool _isError;
		private bool _cacheAvailable = true;
		private TaskCompletionSource<bool> _loading = new TaskCompletionSource<bool>();

		public BindableCollection<ModuleViewModel> Modules { get; }

		public ModuleViewModel? SelectedMod
		{
			get => _selectedMod;
			set
			{
				_selectedMod = value; 
				NotifyOfPropertyChange();
			}
		}

		public string? LoadingFile
		{
			get => _loadingFile;
			set
			{
				_loadingFile = value; 
				NotifyOfPropertyChange();
			}
		}

		public int LoadingProgress
		{
			get => _loadingProgress;
			set
			{
				_loadingProgress = value; 
				NotifyOfPropertyChange();
			}
		}

		public LoadingStage CurrentStage
		{
			get => _currentStage;
			set
			{
				_currentStage = value; 
				NotifyOfPropertyChange();
			}
		}

		public bool LoadingFromCache
		{
			get => _loadingFromCache;
			set
			{
				_loadingFromCache = value; 
				NotifyOfPropertyChange();
			}
		}

		public bool IsError
		{
			get => _isError;
			set
			{
				_isError = value; 
				NotifyOfPropertyChange();
			}
		}

		public bool CacheAvailable
		{
			get => _cacheAvailable;
			set
			{
				_cacheAvailable = value; 
				NotifyOfPropertyChange();
			}
		}
		public Task Loading => _loading.Task;

		public IObservableCollection<string> MissingMods { get; } = new BindableCollection<string>();

		public ModsViewModel()
		{
			_currentStage = LoadingStage.None;
			_emulator = null!;
			Modules = new BindableCollection<ModuleViewModel>();
			DisplayName = "Mods";
			if (Execute.InDesignMode)
			{
				var sb = new StringBuilder("... and ");
				var _ = Enumerable.Repeat("very ", 50).Count(x =>
				{
					sb.Append(x);
					return true;
				});
				sb.Append("long description.");
				Modules.AddRange(new []
				{
					new ModuleViewModel("Mod 1", "Author 1", new Version(1, 2, 3, 4), "Description for mod 1"), 
					new ModuleViewModel("Mod 2", "Author 2", new Version(0,0,0,1), "Multiline description\n\n\n\ntest" ), 
					new ModuleViewModel(
						"Mod 3 with very very very very very very very very very very very long name",
						"Louis George Maurice Adolphe Roche Albert Abel Antonio Alexandre NoÃ« Jean Lucien Daniel EugÃ¨ne Joseph-le-brun Joseph-BarÃªme Thomas Thomas Thomas-Thomas Pierre Arbon Pierre-Maurel BarthÃ©lemi Artus Alphonse Bertrand DieudonnÃ© Emanuel JosuÃ© Vincent Luc Michel Jules-de-la-plane Jules-Bazin Julio CÃ©sar Jullien",
						new Version(65535, 65535,65535,65535), 
						sb.ToString()), 
				});
			}
			else
			{
				IoC.AwaitForService<FactorioEmulator>(FactorioEmulatorRegistered);
			}
		}
		[UsedImplicitly]
		public async Task LoadModList()
		{
			await Task.Run(() => _emulator.LoadModList());
		}
		[UsedImplicitly]
		public void Start()
        {
            LoadingFromCache = false;
            IsError = false;
            IsEnabled = false;
            _emulator.Start();
		}
		[UsedImplicitly]
		public void LoadFromCache()
		{
			if (!CacheAvailable || MissingMods.Any())
				return;
			IsEnabled = false;
			var modsInCache = IoC.Get<AppSettings>().GetCachedModList();
			foreach (var mod in _emulator.ActiveModules.Except(_emulator.AvailableModules.Where(x => modsInCache.Any(y => x.Name == y.Name && x.Version == y.Version))).ToArray())
				_emulator.DeactivateModule(mod);
			foreach (var mod in _emulator.AvailableModules.Where(x =>
				modsInCache.Any(y => x.Name == y.Name && x.Version == y.Version)))
				_emulator.ActivateModule(mod);
			_ = _emulator.LoadCached();
			LoadingFile = "";
			CurrentStage = LoadingStage.LoadingCache;
			LoadingFromCache = true;
		}

		private void FactorioEmulatorRegistered()
		{
			IsEnabled = true;
            _emulator = IoC.Get<FactorioEmulator>();
			var modules = _emulator.AvailableModules.Select(x => new ModuleViewModel(_emulator, x));
			_emulator.SettingsStage += EmulatorOnSettingsStage;
			_emulator.SettingsUpdatesStage += EmulatorOnSettingsUpdatesStage;
			_emulator.SettingsFinalFixesStage += EmulatorOnSettingsFinalFixesStage;
			_emulator.DataStage += EmulatorOnDataStage;
			_emulator.DataUpdatesStage += EmulatorOnDataUpdatesStage;
			_emulator.DataFinalFixesStage += EmulatorOnDataFinalFixesStage;
			_emulator.ModuleFileLoading += EmulatorOnModuleFileLoading;
			_emulator.LoadingCompleted += EmulatorOnLoadingCompleted;
			_emulator.LoadingError += EmulatorOnLoadingError;
			Modules.AddRange(modules);
			var modList = IoC.Get<AppSettings>().GetCachedModList();
			foreach (var (name, version) in modList)
			{
				var foundMod = _emulator.AvailableModules
					.FirstOrDefault(x => x.Name == name && x.Version == version);
				if (foundMod != null)
					_emulator.ActivateModule(foundMod);
				else
				{
					MissingMods.Add($"{name} ({version})");
					CacheAvailable = false;
				}
			}
		}

		private void EmulatorOnLoadingError(object? sender, LoadingErrorEventArgs e)
		{
			IsEnabled = true;
			CurrentStage = LoadingStage.Error;
			LoadingFile = e.Error;
			LoadingFromCache = false;
			LoadingProgress = 100;
			IsError = true;
		}

		private void EmulatorOnLoadingCompleted(object? sender, EventArgs e)
		{
			if(!LoadingFromCache)
				IoC.Get<AppSettings>().SetCachedModList(_emulator.ActiveModules.Select(x => (x.Name, x.Version)));
			LoadingFile = "";
			CurrentStage = LoadingStage.Completed;
			LoadingFromCache = false;
			LoadingProgress = 100;
			IsEnabled = false;
			IsError = false;
			_loading.SetResult(true);
		}

		private void EmulatorOnModuleFileLoading(object sender, ModuleFileEventArgs args)
		{
			var mods = _emulator.ActiveModules.Count;
			var idx = _emulator.ActiveModules.IndexOf(args.Module);
			var ratio = (double)idx/mods;
			var currentStage = (double) CurrentStage;
			var nextStage = (double) Stages.SkipWhile(x => x != CurrentStage).Skip(1).First();
			LoadingProgress = (int) (currentStage + (nextStage - currentStage) * ratio);
			LoadingFile = args.Module.Title ?? args.Module.Name;
		}

		private void EmulatorOnSettingsStage(object sender, StageEventArgs args)
		{
			CurrentStage = LoadingStage.Settings;
			LoadingProgress = (int)CurrentStage;
		}

		private void EmulatorOnSettingsUpdatesStage(object sender, StageEventArgs args)
		{
			CurrentStage = LoadingStage.SettingsUpdate;
			LoadingProgress = (int)CurrentStage;
		}

		private void EmulatorOnSettingsFinalFixesStage(object sender, StageEventArgs args)
		{
			CurrentStage = LoadingStage.SettingsFinalFixes;
			LoadingProgress = (int)CurrentStage;
		}

		private void EmulatorOnDataStage(object sender, StageEventArgs args)
		{
			CurrentStage = LoadingStage.Data;
			LoadingProgress = (int)CurrentStage;
		}

		private void EmulatorOnDataUpdatesStage(object sender, StageEventArgs args)
		{
			CurrentStage = LoadingStage.DataUpdate;
			LoadingProgress = (int)CurrentStage;
		}

		private void EmulatorOnDataFinalFixesStage(object sender, StageEventArgs args)
		{
			CurrentStage = LoadingStage.DataFinalFixes;
			LoadingProgress = (int)CurrentStage;
		}
	}
}
