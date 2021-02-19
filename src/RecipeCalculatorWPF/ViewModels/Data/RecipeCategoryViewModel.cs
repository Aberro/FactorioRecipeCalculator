using System;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;
using System.Collections.Concurrent;
using System.Diagnostics;
using FactorioModLoader;
using System.Linq;

namespace RecipeCalculator.ViewModels.Data
{
	[DebuggerDisplay("\\{{Name}\\}")]
	public class RecipeCategoryViewModel : PropertyChangedBase
	{
		private static readonly ConcurrentDictionary<string, RecipeCategoryViewModel> CategoriesMap =
			new ConcurrentDictionary<string, RecipeCategoryViewModel>();
		private IRecipeCategory _recipeCategory = null!;

		public string Name { get; }

		public IRecipeCategory RecipeCategory
		{
			get => _recipeCategory;
			private set
			{
				_recipeCategory = value;
				NotifyOfPropertyChange();
			}
		}
		public IObservableCollection<CraftingMachineViewModel> CraftingMachines { get; }

		public static RecipeCategoryViewModel Create(IRecipeCategory category)
		{
			if (!CategoriesMap.TryGetValue(category.Name, out var result))
			{
				result = new RecipeCategoryViewModel(category);

				while (!CategoriesMap.TryAdd(category.Name, result))
				{
					if (CategoriesMap.TryGetValue(category.Name, out var resultNew))
					{
						result = resultNew;
						break;
					}
				}
			}
			return result;
		}
		private RecipeCategoryViewModel(IRecipeCategory recipeCategory)
		{
			RecipeCategory = recipeCategory;
			Name = recipeCategory.Name;
			var data = IoC.Get<FactorioEmulator>().Data ?? throw new ApplicationException();
			var query = data.CraftingMachines.Values
				.Where(x => x.CraftingCategories.Contains(recipeCategory))
				.Select(CraftingMachineViewModel.Create);
			CraftingMachines = new BindableCollection<CraftingMachineViewModel>(query);
		}
	}
}
