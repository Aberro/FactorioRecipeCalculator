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
		private TaskCompletionSource<bool> _loading = new TaskCompletionSource<bool>();

		public override bool IsEnabled => base.IsEnabled && IoC.Get<FactorioEmulator>()?.Data != null;
		public Task Loading => _loading.Task;

		public RecipesViewModel()
		{
			DisplayName = "Recipes";
			IoC.AwaitForService<FactorioEmulator>().ContinueWith(FactorioEmulatorRegistered);
		}

		private void FactorioEmulatorRegistered(Task task)
		{
			var emulator = IoC.Get<FactorioEmulator>();
			emulator.Loading.ContinueWith((_) =>
			{
				IsEnabled = true;
				_loading.SetResult(true);
			});
		}
	}
}
