using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Caliburn.Micro;
using FactorioModLoader;
using RecipeCalculator.ViewModels.Data;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Main
{
	public class TechnologiesViewModel : BaseMainViewModel
	{
		private FactorioEmulator _emulator = null!;
		private readonly IObservableCollection<TechnologyViewModel> _researchedTechnologies;
		private TechnologyViewModel? _selectedTechnology;
		private IObservableCollection<TechnologyViewModel> _technologies = null!;
		private IEnumerable<string> _technologyNames = null!;

		public TechnologiesViewModel()
		{
			// ReSharper disable once VirtualMemberCallInConstructor
			DisplayName = "Technologies";
			IoC.AwaitForService<FactorioEmulator>(FactorioEmulatorRegistered);
			_researchedTechnologies = new BindableCollection<TechnologyViewModel>();
		}

		public IObservableCollection<TechnologyViewModel> Technologies
		{
			get => _technologies;
			private set
			{
				_technologies = value; 
				NotifyOfPropertyChange();
			}
		}
		public IObservableCollection<TechnologyViewModel> ResearchedTechnologies => _researchedTechnologies;

		public TechnologyViewModel? SelectedTechnology
		{
			get => _selectedTechnology;
			set
			{
				_selectedTechnology = value;
				NotifyOfPropertyChange();
			}
		}

		public IEnumerable<string> TechnologyNames
		{
			get => _technologyNames;
			private set
			{
				_technologyNames = value; 
				NotifyOfPropertyChange();
			}
		}

		private void FactorioEmulatorRegistered()
		{
			_emulator = IoC.Get<FactorioEmulator>();
			IsEnabled = _emulator.Data != null;
			if (!IsEnabled) _emulator.LoadingCompleted += FactorioLoaded;
		}

		private void FactorioLoaded(object? sender, EventArgs args)
		{
			_emulator.LoadingCompleted -= FactorioLoaded;
			IsEnabled = true;
			if (_emulator.Data == null) throw new ApplicationException();
			Task.Run(() =>
			{
				var expensive = IoC.Get<AppSettings>().ExpensiveMode;
				Technologies = new BindableCollection<TechnologyViewModel>(
					_emulator.Data.Technology.Values
						// Filter
						.Where(x => 
							expensive
								? !x.Expensive.Hidden
								: !x.Normal.Hidden)
						// Convert to VM
						.Select(x => new TechnologyViewModel(this, _emulator, x)));
				TechnologyNames = Technologies.Select(x => x.LocalizedName);
				Task.Run(() =>
				{
					// Start caching icons in background
					foreach (var tech in Technologies)
						OnUIThread(() => _ = tech.Icon.Image);
				});
			});
		}
		public void Research(TechnologyViewModel technology)
		{
			if(!_researchedTechnologies.Contains(technology) && !technology.Prerequisites.Except(_researchedTechnologies).Any())
				_researchedTechnologies.Add(technology);
		}
		public void Forget(TechnologyViewModel technology)
		{
			if (_researchedTechnologies.Contains(technology) && !_researchedTechnologies.Any(x => x.Prerequisites.Contains(technology)))
				_researchedTechnologies.Remove(technology);
		}
	}
}