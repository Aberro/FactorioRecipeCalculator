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
		public string AmountText
		{
			get;
		}

		protected IngredientViewModel(IIngredient ingredient)
		{
			double amount;
			if (ingredient is IItemIngredient item)
			{
				Icon = FactorioIcon.Create(item.Item.Icon);
				Item = ItemViewModel.Create(item.Item);
				amount = item.Amount;
			}
			else if (ingredient is IFluidIngredient fluid)
			{
				Icon = FactorioIcon.Create(fluid.Fluid.Icon);
				Item = ItemViewModel.Create(fluid.Fluid);
				amount = (float)fluid.Amount;
			}
			else if (ingredient is IToolIngredient tool)
			{
				Icon = FactorioIcon.Create(tool.Item.Icon);
				Item = ItemViewModel.Create(tool.Item);
				amount = tool.Amount;
			}
			else
				throw new ApplicationException();
			// ReSharper disable once VirtualMemberCallInConstructor
			Amount = amount;
			AmountText = Utils.Utils.HumanizeValue(Item, amount);
		}

		protected IngredientViewModel(ItemViewModel ingredient, double amount)
		{
			Icon = ingredient.Icon;
			Item = ingredient;
			Amount = amount;
			AmountText = Utils.Utils.HumanizeValue(Item, amount);
		}

		protected IngredientViewModel(IngredientViewModel copyFrom)
		{
			Icon = copyFrom.Icon;
			Item = copyFrom.Item;
			Amount = copyFrom.Amount;
			AmountText = Utils.Utils.HumanizeValue(copyFrom.Item, copyFrom.Amount);
		}

		public static IngredientViewModel Create(IIngredient ingredient)
		{
			return new (ingredient);
		}
		public static IngredientViewModel Create(ItemViewModel ingredient, double amount)
		{
			return new (ingredient, amount);
		}
		public static IngredientViewModel Create(IngredientViewModel copyFrom)
		{
			return new (copyFrom);
		}
	}
}
