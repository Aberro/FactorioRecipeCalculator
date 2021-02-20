using RecipeCalculator.Models;

namespace RecipeCalculator.ViewModels.Data
{
	public class FactoryViewModel : SubFactoryViewModel
	{
		public FactoryViewModel(string name, FactorioIcon icon) : base(name, icon)
		{
		}
		public FactoryViewModel(ItemViewModel target) : base(target.LocalizedName, target.Icon)
		{
			ResultItems.Add(ProductViewModel.Create(target, target.IsFluid ? 10 : 1));
			IngredientItems.Add(IngredientViewModel.Create(target, target.IsFluid ? 10 : 1));
		}
	}
}
