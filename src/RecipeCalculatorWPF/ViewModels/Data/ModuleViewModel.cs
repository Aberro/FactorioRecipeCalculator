using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Caliburn.Micro;
using FactorioModLoader;
using JetBrains.Annotations;
using RecipeCalculator.ViewModels.Main;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Data
{
	public class ModuleViewModel : PropertyChangedBase
	{
		private class ModuleStub : IModule
		{
			// ReSharper disable UnassignedGetOnlyAutoProperty
			public string? Settings { get; }
			public string? SettingsUpdates { get; }
			public string? SettingsFinalFixes { get; }
			public string? Data { get; }
			public string? DataUpdates { get; }
			public string? DataFinalFixes { get; }
			public string Name { get; }
			public string Title { get; }
			public string? Author { get; }
			public string? Homepage { get; }
			public Version Version { get; }
			public Version? FactorioVersion { get; }

			public string? Thumbnail { get; }
			public string? Description { get; }
			public IEnumerable<Dependency> Dependencies { get; }
			// ReSharper restore UnassignedGetOnlyAutoProperty

			public ModuleStub(string name, string author, Version version, string description)
			{
				Name = name;
				Title = name;
				Author = author;
				Version = version;
				Description = description;
				Dependencies = new Dependency[0];
			}
			public string? ResolveModuleName(string? moduleName)
			{
				throw new NotImplementedException();
			}

			public string? ResolveFileName(string? moduleName)
			{
				throw new NotImplementedException();
			}

			public Stream? Load(string fileName)
			{
				throw new NotImplementedException();
			}
			public Task<Stream?> LoadAsync(string fileName)
			{
				throw new NotImplementedException();
			}

			public Task LoadLocalizations(IDictionary<string, IDictionary<string, IDictionary<string, string>>> localizations)
			{
				throw new NotImplementedException();
			}
		}

		private readonly FactorioEmulator _emulator;
		public IModule Module { get; }

		public bool IsEnabled
		{
			get => Execute.InDesignMode || _emulator.ActiveModules.Contains(Module);
			// ReSharper disable once ValueParameterNotUsed
			set
			{
				if (!_emulator.IsLoading && !Execute.InDesignMode)
					if (IsEnabled)
						_emulator.DeactivateModule(Module);
					else
						_emulator.ActivateModule(Module);
			}
		}

		public bool IsDependedOnSelected
		{
			get
			{
				var selectedMod = IoC.Get<ModsViewModel>().SelectedMod;
				var result = selectedMod != null &&
				       selectedMod.Module.Dependencies.Any(x => x.ActuallyDependsOn(this.Module));
				return result;
			}
		}
		public bool IsConflictedWithSelected
		{
			get
			{
				var selectedMod = IoC.Get<ModsViewModel>().SelectedMod;
				var result = selectedMod != null &&
				             (selectedMod.Module.Name.Equals(Module.Name) ||
				             Module.Dependencies.Any(x => x.IncompatibleWith(selectedMod.Module)) ||
				             selectedMod.Module.Dependencies.Any(x => x.IncompatibleWith(Module)));
				return result;
			}
		}

		public FactorioIcon Thumbnail { get; } = null!;

		[UsedImplicitly]
		public ModuleViewModel()
		{
			if(!Execute.InDesignMode)
				throw new InvalidOperationException("This constructor is only for design mode!");
			Module = new ModuleStub("Factorio mod", "an author", new Version(1,2,3,4), "Mod description\n\n\n\nMultiline");
			IoC.Get<ModsViewModel>().PropertyChanged += (sender, args) => NotifyOfPropertyChange(nameof(IsDependedOnSelected));
			_emulator = null!;
		}

		public ModuleViewModel(string name, string author, Version version, string description)
		{
			if (!Execute.InDesignMode)
				throw new InvalidOperationException("This constructor is only for design mode!");
			Module = new ModuleStub(name, author, version, description);
			IoC.Get<ModsViewModel>().PropertyChanged += (sender, args) => NotifyOfPropertyChange(nameof(IsDependedOnSelected));
			_emulator = null!;
		}
		public ModuleViewModel(FactorioEmulator emulator, IModule module)
		{
			_emulator = emulator;
			_emulator.ModuleActivated += EmulatorOnModuleActivated;
			_emulator.ModuleDeactivated += EmulatorOnModuleDeactivated;
			IoC.Get<ModsViewModel>().PropertyChanged += (sender, args) => NotifyOfPropertyChange(nameof(IsDependedOnSelected));
			Module = module;
			Thumbnail = new FactorioIcon(module.Thumbnail, module);
		}

		private void EmulatorOnModuleActivated(object sender, ModuleEventArgs args)
		{
			if (args.Module == Module)
				NotifyOfPropertyChange(() => IsEnabled);
		}
		private void EmulatorOnModuleDeactivated(object sender, ModuleEventArgs args)
		{
			if (args.Module == Module)
				NotifyOfPropertyChange(() => IsEnabled);
		}
	}
}
