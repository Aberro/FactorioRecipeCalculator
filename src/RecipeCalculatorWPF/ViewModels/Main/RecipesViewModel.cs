using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Caliburn.Micro;
using FactorioModLoader;
using RecipeCalculator.ViewModels.Main;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Main
{
	public class RecipesViewModel : BaseMainViewModel
	{
		public override bool IsEnabled => base.IsEnabled && IoC.Get<FactorioEmulator>()?.Data != null;

		public RecipesViewModel()
		{
			DisplayName = "Recipes";
			IoC.AwaitForService<FactorioEmulator>(FactorioEmulatorRegistered);
		}

		private void FactorioEmulatorRegistered()
		{
			var emulator = IoC.Get<FactorioEmulator>();
			IsEnabled = emulator.Data != null;
			if (!IsEnabled)
			{
				EventHandler loadingHandler = null!;
				loadingHandler = (sender, args) =>
				{
					emulator.LoadingCompleted -= loadingHandler;
					IsEnabled = true;
				};
				emulator.LoadingCompleted += loadingHandler;
			}
		}
	}
}
