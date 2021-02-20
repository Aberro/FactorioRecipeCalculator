using System;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;

namespace RecipeCalculator.ViewModels.Data
{
	public class IngredientViewModel : PropertyChangedBase
	{
		public FactorioIcon Icon { get; }
		public ItemViewModel Item { get; }
		public virtual double Amount { get; }
		protected IngredientViewModel(IIngredient ingredient)
		{
			if (ingredient is IItemIngredient item)
			{
				Icon = FactorioIcon.Create(item.Item.Icon);
				Item = ItemViewModel.Create(item.Item);
				Amount = item.Amount;
			}
			else if (ingredient is IFluidIngredient fluid)
			{
				Icon = FactorioIcon.Create(fluid.Fluid.Icon);
				Item = ItemViewModel.Create(fluid.Fluid);
				Amount = (float)fluid.Amount;
			}
			else if (ingredient is IToolIngredient tool)
			{
				Icon = FactorioIcon.Create(tool.Item.Icon);
				Item = ItemViewModel.Create(tool.Item);
				Amount = tool.Amount;
			}
			else
				throw new ApplicationException();
		}

		protected IngredientViewModel(ItemViewModel ingredient, double amount)
		{
			Icon = ingredient.Icon;
			Item = ingredient;
			Amount = amount;
		}

		protected IngredientViewModel(IngredientViewModel copyFrom)
		{
			Icon = copyFrom.Icon;
			Item = copyFrom.Item;
			Amount = copyFrom.Amount;
		}

		public static IngredientViewModel Create(IIngredient ingredient)
		{
			return new IngredientViewModel(ingredient);
		}
		public static IngredientViewModel Create(ItemViewModel ingredient, double amount)
		{
			return new IngredientViewModel(ingredient, amount);
		}
		public static IngredientViewModel Create(IngredientViewModel copyFrom)
		{
			return new IngredientViewModel(copyFrom);
		}
	}
}
