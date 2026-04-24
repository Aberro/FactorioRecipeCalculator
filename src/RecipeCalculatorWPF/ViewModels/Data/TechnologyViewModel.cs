#nullable enable
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using Caliburn.Micro;
using FactorioModLoader;
using FactorioModLoader.Prototypes;
using JetBrains.Annotations;
using RecipeCalculator.Models;
using RecipeCalculator.ViewModels.Main;
using RecipeCalculator.Views.Graph;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Data
{
	public class TechnologyViewModel : PropertyChangedBase
	{
		private static readonly ConcurrentDictionary<string, TechnologyViewModel> TechnologiesMap = new ConcurrentDictionary<string, TechnologyViewModel>();
		private readonly bool _expensive;
		private readonly TechnologiesViewModel _owner;
		private readonly ITechnology _technology;
		private bool _isResearched;
		private bool _isSelected;
		private IEnumerable<TechnologyViewModel> _prerequisites = null!;
		private int? _level;
		private bool _isHidden;
		private bool _isEnabled;
		private IObservableCollection<IngredientViewModel> _ingredients;
		private IObservableCollection<ModifierViewModel> _effects;
		private TechnologiesGraph? _dependencyGraph;
		private int _ingredientsMultiplier;
		private int _researchTime;
		public ITechnology Technology => _technology;
		public string Name => _technology.Name;
		public string LocalizedName { get; }
		public string Description { get; }

		public bool IsResearched
		{
			get => _isResearched;
			private set
			{
				_isResearched = value; 
				NotifyOfPropertyChange();
				NotifyOfPropertyChange(nameof(CanResearch));
				NotifyOfPropertyChange(nameof(CanForget));
			}
		}

		public FactorioIcon Icon { get; }

		public bool IsSelected
		{
			get => _isSelected;
			set
			{
				if (value == _isSelected)
					return;
				_isSelected = value; 
				NotifyOfPropertyChange();
			}
		}

		public bool IsHidden
		{
			get => _isHidden;
			private set
			{
				if (value == _isHidden) return;
				_isHidden = value;
				NotifyOfPropertyChange();
			}
		}

		public bool IsEnabled
		{
			get => _isEnabled;
			private set
			{
				if (value == _isEnabled) return;
				_isEnabled = value;
				NotifyOfPropertyChange();
			}
		}

		public IEnumerable<TechnologyViewModel> Prerequisites
		{
			get => _prerequisites;
			private set
			{
				_prerequisites = value;
				NotifyOfPropertyChange();
				NotifyOfPropertyChange(nameof(CanResearch));
			}
		}

		public int? Level
		{
			get => _level;
			set
			{
				_level = value;
				NotifyOfPropertyChange();
			}
		}

		public IObservableCollection<IngredientViewModel> Ingredients
		{
			get => _ingredients;
			set
			{
				_ingredients = value; 
				NotifyOfPropertyChange();
			}
		}
		public int IngredientsMultiplier
		{
			get => _ingredientsMultiplier;
			set
			{
				_ingredientsMultiplier = value;
				NotifyOfPropertyChange();
			}
		}
		public int ResearchTime
		{
			get => _researchTime;
			set
			{
				_researchTime = value;
				NotifyOfPropertyChange();
			}
		}

		public IObservableCollection<ModifierViewModel> Effects
		{
			get => _effects;
			set
			{
				_effects = value;
				NotifyOfPropertyChange();
			}
		}

		public TechnologiesGraph DependencyGraph
		{
			get
			{
				if (_dependencyGraph != null)
					return _dependencyGraph;
				_dependencyGraph = CreateDependencyGraph();
				return _dependencyGraph;
			}

		}
		[UsedImplicitly]
		public bool CanResearch => !IsResearched && !Prerequisites.Except(_owner.ResearchedTechnologies).Any();
		[UsedImplicitly]
		public bool CanForget => IsResearched && !_owner.ResearchedTechnologies.Any(x => x.Prerequisites.Contains(this));
		[UsedImplicitly]
		public bool CanForceResearch => !IsResearched;
		[UsedImplicitly]
		public bool CanForceForget => IsResearched;

		public static TechnologyViewModel Create(ITechnology technology)
		{
			var name = technology.Name;
			if (!TechnologiesMap.TryGetValue(name, out var result))
			{
				result = new TechnologyViewModel(IoC.Get<TechnologiesViewModel>(), technology);

				while (!TechnologiesMap.TryAdd(name, result))
				{
					if (TechnologiesMap.TryGetValue(name, out var resultNew))
					{
						result = resultNew;
						break;
					}
				}
			}
			return result;
		}
		private TechnologyViewModel(TechnologiesViewModel owner, ITechnology technology)
		{
			var emulator = IoC.Get<FactorioEmulator>();
			_technology = technology;
			Icon = FactorioIcon.Create(_technology.Icon);
			_owner = owner;
			_owner.PropertyChanged += TechnologiesViewModelOnPropertyChanged;
			_owner.ResearchedTechnologies.CollectionChanged += ResearchedTechnologies_CollectionChanged;

			int i;
			for (i = _technology.Name.Length - 1; i >= 0 && char.IsDigit(_technology.Name[i]); i--) { }

			i++;
			if (i < _technology.Name.Length)
				Level = int.Parse(_technology.Name.Substring(i));
			if (_technology.LocalisedName != null)
				LocalizedName = emulator.LocalizeString(IoC.Get<AppSettings>().Locale, _technology.LocalisedName);
			else
			{
				var name = "technology-name." + _technology.Name;
				if (!emulator.TryLocalizeString(IoC.Get<AppSettings>().Locale, new LocalisedString(name), out var localized))
				{
					if (i < _technology.Name.Length)
					{
						name = "technology-name." + _technology.Name.Substring(0, i-1);
						LocalizedName = emulator.LocalizeString(IoC.Get<AppSettings>().Locale, new LocalisedString(name));
					}
					else
					{
						name = $"technology-name.{_technology.Name}_{Level}";
						LocalizedName = localized;
					}
				}
				else
					LocalizedName = localized;
			}

			Description = _technology.LocalisedDescription != null
				? emulator.LocalizeString(IoC.Get<AppSettings>().Locale, _technology.LocalisedDescription)
				: "";


			var settings = IoC.Get<AppSettings>();
			settings.PropertyChanged += (sender, args) =>
			{
				if (args.PropertyName == nameof(AppSettings.ExpensiveMode))
				{
					IsHidden = _expensive ? _technology.Expensive.Hidden : _technology.Normal.Hidden;
					IsEnabled = _expensive ? _technology.Expensive.Enabled : _technology.Normal.Enabled;
					LoadPrerequisites();
					Ingredients = new BindableCollection<IngredientViewModel>(_expensive
						? _technology.Expensive.Unit.Ingredients.Select(IngredientViewModel.Create)
						: _technology.Normal.Unit.Ingredients.Select(IngredientViewModel.Create));
				}
			};
			_expensive = settings.ExpensiveMode;
			_isHidden = _expensive ? _technology.Expensive.Hidden : _technology.Normal.Hidden;
			_isEnabled = _expensive ? _technology.Expensive.Enabled : _technology.Normal.Enabled;
			_ingredients = new BindableCollection<IngredientViewModel>((_expensive
					? _technology.Expensive.Unit.Ingredients
					: _technology.Normal.Unit.Ingredients)
				.Select(IngredientViewModel.Create));
			var countFormula = _expensive
				? _technology.Expensive.Unit.CountFormula
				: _technology.Normal.Unit.CountFormula;
			if (countFormula == null)
				_ingredientsMultiplier = _expensive
					? (int) _technology.Expensive.Unit.Count
					: (int) _technology.Normal.Unit.Count;
			else
			{
				countFormula = $@"return {countFormula
					.Replace("l", (_level ?? 1).ToString())
					.Replace("L", (_level ?? 1).ToString())}";
				var idx = 0;
				do
				{
					idx = countFormula.IndexOf('(', idx);
					if (idx < 0)
						break;
					if (idx > 0 && (char.IsDigit(countFormula[idx - 1]) || countFormula[idx - 1] == ')'))
						countFormula = countFormula.Insert(idx, "*");
					idx++;
				} while (true);
				var value = IoC.Get<FactorioEmulator>().Lua.DoString(countFormula);
				_ingredientsMultiplier = (int)value.Number;
			}
			_researchTime = _expensive ? (int)_technology.Expensive.Unit.Time : (int)_technology.Normal.Unit.Time;
			_effects = new BindableCollection<ModifierViewModel>((_expensive
				                                                     ? _technology.Expensive.Effects
				                                                     : _technology.Normal.Effects)?
			                                                     .Select(x => new ModifierViewModel(x)) ??
			                                                     new ModifierViewModel[0]);
		}

		private void ResearchedTechnologies_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
		{
			if (e.Action == NotifyCollectionChangedAction.Reset)
			{
				IsResearched = _owner.ResearchedTechnologies.Contains(this);
				NotifyOfPropertyChange(nameof(CanForget));
				NotifyOfPropertyChange(nameof(CanForceResearch));
				NotifyOfPropertyChange(nameof(CanForceForget));
				if(_owner.ResearchedTechnologies.Intersect(Prerequisites).Any())
					NotifyOfPropertyChange(nameof(CanResearch));
				if (_owner.ResearchedTechnologies.Any(x => x.Prerequisites.Contains(this)))
					NotifyOfPropertyChange(nameof(CanForget));
				return;
			}
			if ((e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Replace)
			    && (e.NewItems?.Contains(this) ?? false))
			{
				IsResearched = true;
				NotifyOfPropertyChange(nameof(CanForget));
				NotifyOfPropertyChange(nameof(CanForceResearch));
				NotifyOfPropertyChange(nameof(CanForceForget));
			}
			if ((e.Action == NotifyCollectionChangedAction.Remove || e.Action == NotifyCollectionChangedAction.Replace)
			    && (e.OldItems?.Contains(this) ?? false))
			{
				IsResearched = false;
				NotifyOfPropertyChange(nameof(CanForget));
				NotifyOfPropertyChange(nameof(CanForceResearch));
				NotifyOfPropertyChange(nameof(CanForceForget));
			}
			if (e.NewItems?.Cast<TechnologyViewModel>().Intersect(Prerequisites).Any() ?? false)
				NotifyOfPropertyChange(nameof(CanResearch));
			if (e.OldItems?.Cast<TechnologyViewModel>().Intersect(Prerequisites).Any() ?? false)
				NotifyOfPropertyChange(nameof(CanResearch));
			if (e.NewItems?.Cast<TechnologyViewModel>().Any(x => x.Prerequisites.Contains(this)) ?? false)
				NotifyOfPropertyChange(nameof(CanForget));
			if (e.OldItems?.Cast<TechnologyViewModel>().Any(x => x.Prerequisites.Contains(this)) ?? false)
				NotifyOfPropertyChange(nameof(CanForget));
		}

		[UsedImplicitly]
		public void Research()
		{
			_owner.Research(this);
			IoC.Get<Project>().Save();
		}
		[UsedImplicitly]
		public void ForceResearch()
		{
			_owner.ForceResearch(this);
			IoC.Get<Project>().Save();
		}
		[UsedImplicitly]
		public void Forget()
		{
			_owner.Forget(this);
			IoC.Get<Project>().Save();
		}
		[UsedImplicitly]
		public void ForceForget()
		{
			_owner.ForceForget(this);
			IoC.Get<Project>().Save();
		}
		private void TechnologiesViewModelOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(TechnologiesViewModel.Technologies))
			{
				LoadPrerequisites();
			}
			else if (e.PropertyName == nameof(TechnologiesViewModel.SelectedTechnology))
				IsSelected = this == _owner.SelectedTechnology;
		}

		private void LoadPrerequisites()
		{
			Prerequisites = _owner.Technologies.Where(x =>
				_expensive
					? _technology.Expensive.Prerequisites?.Contains(x.Technology) ?? false
					: _technology.Normal.Prerequisites?.Contains(x.Technology) ?? false);
			foreach (var tech in Prerequisites)
				tech.PropertyChanged += PrerequisitesOnPropertyChanged;
		}

		private void PrerequisitesOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
		{
			if(e.PropertyName == nameof(IsResearched))
				NotifyOfPropertyChange(nameof(IsResearched));
		}

		private TechnologiesGraph CreateDependencyGraph()
		{
			var result = new TechnologiesGraph();
			result.Nodes.Add(new TechnologyGraphNode(this));
			return result;
		}
	}
}
