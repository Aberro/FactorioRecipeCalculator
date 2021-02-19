using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Caliburn.Micro;
using FactorioModLoader;
using RecipeCalculator.ViewModels.Data;
using RecipeCalculator.ViewModels.Forms;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Main
{
	public class RecipesViewModel : BaseMainViewModel
	{
		private readonly TaskCompletionSource<bool> _loading = new TaskCompletionSource<bool>();
		private IObservableCollection<RecipeViewModel> _recipes = null!;
		private FactorioEmulator _emulator = null!;
		private SubFactoryViewModel? _selectedFactory;

		public override bool IsEnabled => base.IsEnabled && IoC.Get<FactorioEmulator>()?.Data != null;
		public Task Loading => _loading.Task;
		public IObservableCollection<RecipeViewModel> Recipes
		{
			get => _recipes;
			set
			{
				_recipes = value;
				NotifyOfPropertyChange();
			}
		}
		public IObservableCollection<FactoryViewModel> Factories { get; } = new BindableCollection<FactoryViewModel>();
		public SubFactoryViewModel? SelectedFactory
		{
			get => _selectedFactory;
			set
			{
				_selectedFactory = value;
				NotifyOfPropertyChange();
			}
		}

		public RecipesViewModel()
		{
			// ReSharper disable once VirtualMemberCallInConstructor
			DisplayName = "Recipes";
			IoC.AwaitForService<FactorioEmulator>().ContinueWith(FactorioEmulatorRegistered);
		}
		public async void AddFactory()
		{
			var model = new ChooseProductViewModel();
			var dialog = await IoC.Get<IWindowManager>().ShowDialogAsync(model);
			if (dialog ?? false)
			{
				if (model.Selected != null)
				{
					var factory = new FactoryViewModel(model.Selected);
					Factories.Add(factory);
					SelectedFactory = factory;
				}
			}
		}
		public void DeleteFactory()
		{

		}
		public void SelectedItemChanged(RoutedPropertyChangedEventArgs<object> eventArgs)
		{
			SelectedFactory = eventArgs.NewValue as SubFactoryViewModel;
		}
		private void FactorioEmulatorRegistered(Task task)
		{

			_emulator = IoC.Get<FactorioEmulator>();
			_emulator.Loading.ContinueWith((_) =>
			{
				if (_emulator.Data == null)
					throw new ApplicationException();
				var expensive = IoC.Get<AppSettings>().ExpensiveMode;
				_emulator.Data.ItemGroup.Values.Apply(group => GroupViewModel.Create(group));
				_emulator.Data.ItemSubgroup.Values.Apply(subgroup => SubgroupViewModel.Create(subgroup));
				Recipes = new BindableCollection<RecipeViewModel>(
					_emulator.Data.Recipe.Values
						.Where(x =>
							expensive
								? !x.Expensive.Hidden
								: !x.Normal.Hidden)
						.Select(RecipeViewModel.Create));

				IsEnabled = true;
				_loading.SetResult(true);
			});
		}
	}
}
