using System;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;

namespace RecipeCalculator.ViewModels.Data
{
	public class IngredientViewModel : PropertyChangedBase
	{
		private IIngredient _ingredient;
		public FactorioIcon Icon { get; }
		public float Amount { get; }
		public IngredientViewModel(IIngredient ingredient)
		{
			_ingredient = ingredient;
			if (_ingredient is IItemIngredient item)
			{
				Icon = new FactorioIcon(item.Item.Icon);
				Amount = item.Amount;
			}
			else if (_ingredient is IFluidIngredient fluid)
			{
				Icon = new FactorioIcon(fluid.Fluid.Icon);
				Amount = (float)fluid.Amount;
			}
			else if (_ingredient is IToolIngredient tool)
			{
				Icon = new FactorioIcon(tool.Item.Icon);
				Amount = tool.Amount;
			}
			else
				throw new ApplicationException();
		}
	}
}
