using System;
using System.Collections.Concurrent;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;

namespace RecipeCalculator.ViewModels.Data
{
	public class IngredientViewModel : PropertyChangedBase
	{
		public class IngredientStub : IIngredient
		{
		}
		private static readonly ConcurrentDictionary<string, IngredientViewModel> IngredientsMap = new ConcurrentDictionary<string, IngredientViewModel>();
		private readonly IIngredient _ingredient;
		public IIngredient Ingredient => _ingredient;
		public FactorioIcon Icon { get; }
		public ItemViewModel Item { get; }
		public double Amount { get; }
		private IngredientViewModel(IIngredient ingredient)
		{
			_ingredient = ingredient;
			if (_ingredient is IItemIngredient item)
			{
				Icon = FactorioIcon.Create(item.Item.Icon);
				Item = ItemViewModel.Create(item.Item);
				Amount = item.Amount;
			}
			else if (_ingredient is IFluidIngredient fluid)
			{
				Icon = FactorioIcon.Create(fluid.Fluid.Icon);
				Item = ItemViewModel.Create(fluid.Fluid);
				Amount = (float)fluid.Amount;
			}
			else if (_ingredient is IToolIngredient tool)
			{
				Icon = FactorioIcon.Create(tool.Item.Icon);
				Item = ItemViewModel.Create(tool.Item);
				Amount = tool.Amount;
			}
			else
				throw new ApplicationException();
		}

		public IngredientViewModel(ItemViewModel ingredient, double amount)
		{
			_ingredient = new IngredientStub();
			Icon = ingredient.Icon;
			Item = ingredient;
			Amount = amount;
		}

		public static IngredientViewModel Create(IIngredient ingredient)
		{
			var name = ingredient switch
			{
				IItemIngredient item => item.Item.Name,
				IFluidIngredient fluid => fluid.Fluid.Name,
				IToolIngredient tool => tool.Item.Name,
				_ => throw new NotSupportedException("Unknown ingredient type!")
			};
			if (!IngredientsMap.TryGetValue(name, out var result))
			{
				result = new IngredientViewModel(ingredient);
				while (!IngredientsMap.TryAdd(name, result))
				{
					if (IngredientsMap.TryGetValue(name, out var resultNew))
					{
						result = resultNew;
						break;
					}
				}
			}
			return result;
		}
	}
}
