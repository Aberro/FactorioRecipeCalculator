using System;
using System.Collections.Concurrent;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;
using System.Collections.Generic;
using System.Linq;
using FactorioModLoader;
using IoC = Caliburn.Micro.IoC;

namespace RecipeCalculator.ViewModels.Data
{
	public class RecipeViewModel : PropertyChangedBase
	{
		private static readonly ConcurrentDictionary<string, RecipeViewModel> RecipesMap = new ConcurrentDictionary<string, RecipeViewModel>();
		public IRecipe Recipe { get; }
		public FactorioIcon Icon { get; }
		//public ItemViewModel Producer { get; }
		public IEnumerable<ProductViewModel> Results { get; }
		public IEnumerable<IngredientViewModel> Ingredients { get; }
		public RecipeCategoryViewModel Category { get; }
		public SubgroupViewModel Subgroup { get; }
		public string Order { get; }
		public string Name => Recipe.Name;
		public string LocalizedName { get; }
		public string LocalizedDescription { get; }
		public IEnumerable<CraftingMachineViewModel> CraftingMachines => Category.CraftingMachines;
		public static RecipeViewModel Create(IRecipe recipe)
		{
			if (!RecipesMap.TryGetValue(recipe.Name, out var result))
			{
				result = new RecipeViewModel(recipe);

				while (!RecipesMap.TryAdd(recipe.Name, result))
				{
					if (RecipesMap.TryGetValue(recipe.Name, out var resultNew))
					{
						result = resultNew;
						break;
					}
				}
			}
			return result;
		}
		public static RecipeViewModel? Create(string name)
		{
			if (RecipesMap.TryGetValue(name, out var result))
				return result;
			return null;
		}
		private RecipeViewModel(IRecipe recipe)
		{
			Recipe = recipe;
			var settings = IoC.Get<AppSettings>();
			var emulator = IoC.Get<FactorioEmulator>();
			var expensive = settings.ExpensiveMode;
			var mainProduct = expensive
				? recipe.Expensive.MainProduct ?? recipe.Expensive.Results?.FirstOrDefault()
				: recipe.Normal.MainProduct ?? recipe.Normal.Results?.FirstOrDefault();
			var icon = recipe.Icon ?? (mainProduct switch
			{
				IFluidProduct fluid => fluid.Fluid.Icon,
				IItemProduct item => item.Item.Icon,
				_ => throw new ArgumentOutOfRangeException(nameof(mainProduct))
			});
			Icon = icon != null
				? FactorioIcon.Create(icon)
				: FactorioIcon.Empty;
			var product = expensive
				? recipe.Expensive.MainProduct ?? recipe.Expensive.Results?.FirstOrDefault()
				: recipe.Normal.MainProduct ?? recipe.Normal.Results?.FirstOrDefault();
			var productVM = product != null ? ProductViewModel.Create(product) : null;
			Category = RecipeCategoryViewModel.Create(recipe.Category);
			Subgroup = recipe.Subgroup != null ? SubgroupViewModel.Create(recipe.Subgroup) : productVM?.Subgroup ?? throw new ApplicationException();

			Ingredients = (expensive ? recipe.Expensive.Ingredients : recipe.Normal.Ingredients).Select(IngredientViewModel.Create).ToArray();
			Results = (expensive ? recipe.Expensive.Results : recipe.Normal.Results)?.Select(ProductViewModel.Create)
				.ToArray() ?? Array.Empty<ProductViewModel>();
			Order = recipe.Order ?? "";
			Subgroup.AddRecipe(this);
			LocalizedName = recipe.LocalisedName != null ? emulator.LocalizeString(settings.Locale, recipe.LocalisedName) : "";
			LocalizedDescription = recipe.LocalisedDescription != null ? emulator.LocalizeString(settings.Locale, recipe.LocalisedDescription) : "";
		}
	}
}
