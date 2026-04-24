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
		public string LocalisedName { get; }
		public string LocalizedDescription { get; }
		public double ProductionTime { get; }
		public bool Enabled { get; }
		public bool Hidden { get; }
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
			var data = settings.ExpensiveMode ? recipe.Expensive : recipe.Normal;
			var mainProduct = data.MainProduct ?? data.Results?.FirstOrDefault();
			var icon = recipe.Icon ?? (mainProduct switch
			{
				IFluidProduct fluid => fluid.Fluid.Icon,
				IItemProduct item => item.Item.Icon,
				_ => throw new ApplicationException("Unknown product type!")
			});
			// ReSharper disable once ConditionIsAlwaysTrueOrFalse
			Icon = icon != null
				? FactorioIcon.Create(icon)
				: FactorioIcon.Empty;
			Enabled = data.Enabled;
			Hidden = data.Hidden;
			var product = data.MainProduct ?? data.Results?.FirstOrDefault();
			var productVM = product != null ? ProductViewModel.Create(product) : null;
			Category = RecipeCategoryViewModel.Create(recipe.Category);
			Subgroup = recipe.Subgroup != null ? SubgroupViewModel.Create(recipe.Subgroup) : productVM?.Subgroup ?? throw new ApplicationException();

			Ingredients = data.Ingredients.Select(IngredientViewModel.Create).ToArray();
			Results = data.Results?.Select(ProductViewModel.Create)
				.ToArray() ?? Array.Empty<ProductViewModel>();
			Results.Apply(x => x.PropertyChanged += Results_PropertyChanged);
			Ingredients.Apply(x => x.PropertyChanged += Ingredients_PropertyChanged);
			Order = recipe.Order ?? "";
			Subgroup.AddRecipe(this);
			if (recipe.LocalisedName != null)
			{
				if (emulator.TryLocalizeString(settings.Locale, recipe.LocalisedName, out var localisedName))
					LocalisedName = localisedName;
			}
			if(LocalisedName == null)
			{
				if (emulator.TryLocalizeString(settings.Locale, new LocalisedString("recipe-name." + Name), out var localisedName))
					LocalisedName = localisedName;
				else if (data.MainProduct != null || data.Results?.Count() == 1)
				{
					var mainItemVM = (mainProduct is IItemProduct itemProduct)
						? ItemViewModel.Create(itemProduct.Item)
						: mainProduct is IFluidProduct fluidProduct
							? ItemViewModel.Create(fluidProduct.Fluid)
							: throw new ApplicationException();
					LocalisedName = mainItemVM.LocalizedName;
				}
				else
					LocalisedName = emulator.LocalizeString(settings.Locale, new LocalisedString(Name));
			}
			LocalizedDescription = recipe.LocalisedDescription != null ? emulator.LocalizeString(settings.Locale, recipe.LocalisedDescription) : "";
			ProductionTime = data.EnergyRequired;
		}

		private void Results_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			throw new InvalidOperationException($"Properties of {nameof(ProductViewModel)} belonging to {nameof(RecipeViewModel)} should never be modified!");
		}

		private void Ingredients_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			throw new InvalidOperationException($"Properties of {nameof(IngredientViewModel)} belonging to {nameof(RecipeViewModel)} should never be modified!");
		}
	}
}
