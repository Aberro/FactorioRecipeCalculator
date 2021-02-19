using Caliburn.Micro;
using JetBrains.Annotations;
using System.Linq;
using RecipeCalculator.ViewModels.Forms;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Data
{
	public class SubFactoryViewModel : PropertyChangedBase
	{
		public IObservableCollection<ProductViewModel> ResultItems { get; } = new BindableCollection<ProductViewModel>();
		public IObservableCollection<IngredientViewModel> IngredientItems { get; } = new BindableCollection<IngredientViewModel>();
		public IObservableCollection<RecipeViewModel> Recipes { get; } = new BindableCollection<RecipeViewModel>();
		public FactorioIcon Icon { get; }
		public string Name { get; }
		public IObservableCollection<SubFactoryViewModel> SubFactories { get; } = new BindableCollection<SubFactoryViewModel>();

		public SubFactoryViewModel(string localizedName, FactorioIcon icon)
		{
			Name = localizedName;
			Icon = icon;
		}
		[UsedImplicitly]
		public async void AddRecipeByIngredient(IngredientViewModel ingredient)
		{
			var model = new ChooseRecipeViewModel(ingredient);
			var dialog = await Utils.IoC.Get<IWindowManager>().ShowDialogAsync(model);
			if (dialog ?? false)
			{
				if (model.Selected != null)
				{
					var recipe = model.Selected;
					Recipes.Add(recipe);
				}
			}
		}
		[UsedImplicitly]
		public async void AddRecipeByProduct(ProductViewModel product)
		{
			var model = new ChooseRecipeViewModel(product);
			var dialog = await IoC.Get<IWindowManager>().ShowDialogAsync(model);
			if (dialog ?? false)
			{
				if (model.Selected != null)
				{
					var recipe = model.Selected;
					Recipes.Add(recipe);
				}
			}
		}
	}
}
