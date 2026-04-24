using System;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;
using System.Collections.Concurrent;
using System.Diagnostics;
using FactorioModLoader;
using System.Linq;

namespace RecipeCalculator.ViewModels.Data
{
	[DebuggerDisplay("\\{{" + nameof(Name) + "}\\}")]
	public class RecipeCategoryViewModel : PropertyChangedBase
	{
		private static readonly ConcurrentDictionary<string, RecipeCategoryViewModel> CategoriesMap =
			new();

		public string Name { get; }

		public IRecipeCategory RecipeCategory { get; init; }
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
