using Caliburn.Micro;
using JetBrains.Annotations;
using RecipeCalculator.ViewModels.Forms;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Data
{
	public class FactoryViewModel : SubFactoryViewModel
	{
		public FactoryViewModel(ItemViewModel target) : base(target.LocalizedName, target.Icon)
		{
			ResultItems.Add(new ProductViewModel(target, target.IsFluid ? 10 : 1));
			IngredientItems.Add(new IngredientViewModel(target, target.IsFluid ? 10 : 1));
		}
	}
}
