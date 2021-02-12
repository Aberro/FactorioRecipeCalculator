using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Caliburn.Micro;
using RecipeCalculator.ViewModels.Main;

namespace RecipeCalculator.ViewModels.Main
{
	public class RecipesViewModel : BaseMainViewModel
	{
		public RecipesViewModel()
		{
			DisplayName = "Recipes";
		}
	}
}
