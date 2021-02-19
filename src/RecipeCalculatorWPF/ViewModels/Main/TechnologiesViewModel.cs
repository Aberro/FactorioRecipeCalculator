using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Caliburn.Micro;
using FactorioModLoader;
using JetBrains.Annotations;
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
		private readonly TaskCompletionSource<bool> _loading = new TaskCompletionSource<bool>();
		private IEnumerable<IngredientViewModel> _ingredientTypes = null!;

		public Task Loading => _loading.Task;
		public TechnologiesViewModel()
		{
			// ReSharper disable once VirtualMemberCallInConstructor
			DisplayName = "Technologies";
			IoC.AwaitForService<FactorioEmulator>().ContinueWith(FactorioEmulatorRegistered);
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
		public IEnumerable<IngredientViewModel> IngredientTypes
		{
			get => _ingredientTypes;
			private set
			{
				_ingredientTypes = value;
				NotifyOfPropertyChange();
			}
		}

		private void FactorioEmulatorRegistered(Task task)
		{
			_emulator = IoC.Get<FactorioEmulator>();
			_emulator.Loading.ContinueWith((_) =>
			{
				IsEnabled = true;
				IsEnabled = true;
				if (_emulator.Data == null)
					throw new ApplicationException();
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
							.Select(TechnologyViewModel.Create));
					TechnologyNames = Technologies.Select(x => x.LocalizedName);
					IngredientTypes = Technologies.SelectMany(x => x.Ingredients).Distinct();
					_loading.SetResult(true);
					//Task.Run(() =>
					//{
					//	// Start caching icons in background
					//	foreach (var tech in Technologies)
					//		OnUIThread(() => _ = tech.Icon.Image);
					//});
				});
			});
		}
		public void Research(TechnologyViewModel technology)
		{
			if(!_researchedTechnologies.Contains(technology) && !technology.Prerequisites.Except(_researchedTechnologies).Any())
				_researchedTechnologies.Add(technology);
		}
		public void ForceResearch(TechnologyViewModel technology)
		{
			foreach (var tech in technology.Prerequisites)
				if (!tech.IsResearched)
					ForceResearch(tech);
			Research(technology);
		}
		public void Forget(TechnologyViewModel technology)
		{
			if (_researchedTechnologies.Contains(technology) && !_researchedTechnologies.Any(x => x.Prerequisites.Contains(technology)))
				_researchedTechnologies.Remove(technology);
		}
		public void ForceForget(TechnologyViewModel technology)
		{
			foreach (var tech in ResearchedTechnologies.ToArray())
				if (tech.Prerequisites.Contains(technology))
					ForceForget(tech);
			Forget(technology);
		}
		public void ForgetEverything()
		{
			ResearchedTechnologies.Clear();
		}
		[UsedImplicitly]
		public void ResearchAll(IngredientViewModel ingredient)
		{
			var query = Technologies
				.GroupBy(x => x.Ingredients.Count)
				.OrderBy(group=>group.Key)
				.FirstOrDefault(g => g.Any(x => x.Ingredients.Contains(ingredient)))
				.Where(x => x.Ingredients.Contains(ingredient));
			foreach(var tech in query)
				ForceResearch(tech);
		}
	}
}