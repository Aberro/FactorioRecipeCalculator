using System.Linq;
using Caliburn.Micro;
using JetBrains.Annotations;
using RecipeCalculator.ViewModels.Data;

namespace RecipeCalculator.ViewModels.Forms
{
	public class ChooseRecipeViewModel : Screen
	{
		private RecipeViewModel? _selected;
		private ProductViewModel? _productFilter;
		private IngredientViewModel? _ingredientFilter;
		public IObservableCollection<GroupViewModel> Groups { get; }
		public RecipeViewModel? Selected
		{
			get => _selected;
			private set
			{
				_selected = value;
				NotifyOfPropertyChange();
			}
		}
		private ChooseRecipeViewModel()
		{
			Groups = new BindableCollection<GroupViewModel>(GroupViewModel.GroupsMap.Values);
		}
		public ChooseRecipeViewModel(ProductViewModel product) : this()
		{
			_productFilter = product;
		}

		public ChooseRecipeViewModel(IngredientViewModel ingredient) : this()
		{
			_ingredientFilter = ingredient;
		}

		public void Select(RecipeViewModel context)
		{
			Selected = context;
			TryCloseAsync(true);
		}
		public bool Filter(RecipeViewModel recipe)
		{
			return _productFilter != null
				? recipe.Ingredients.Any(x => x.Item == _productFilter.Item)
				: _ingredientFilter == null || recipe.Results.Any(x => x.Item == _ingredientFilter.Item);
		}
	}
}
