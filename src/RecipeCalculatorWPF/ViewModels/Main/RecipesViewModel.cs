using System;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Caliburn.Micro;
using FactorioModLoader;
using JetBrains.Annotations;
using RecipeCalculator.Models;
using RecipeCalculator.ViewModels.Data;
using RecipeCalculator.ViewModels.Forms;
using IoC = RecipeCalculator.Utils.IoC;
using MessageBox = ModernWpf.MessageBox;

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
				NotifyOfPropertyChange(nameof(CanDeleteFactory));
			}
		}

		public RecipesViewModel()
		{
			// ReSharper disable once VirtualMemberCallInConstructor
			DisplayName = "Recipes";
			IoC.AwaitForService<FactorioEmulator>().ContinueWith(FactorioEmulatorRegistered);
			Factories.CollectionChanged += Factories_CollectionChanged;
		}

		private void Factories_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
		{
			var project = IoC.Get<Project>();
			if ((e.Action == NotifyCollectionChangedAction.Add 
			     || e.Action == NotifyCollectionChangedAction.Replace)
				&& e.NewItems != null)
			{
				project.Model.Factories.AddRange(e.NewItems.Cast<FactoryViewModel>().Select(x => x.Model));
			}
			else if ((e.Action == NotifyCollectionChangedAction.Remove
			     || e.Action == NotifyCollectionChangedAction.Replace)
			    && e.OldItems != null)
			{
				project.Model.Factories.RemoveAll(x =>
					e.OldItems.Cast<FactoryViewModel>().Select(y => y.Model).Contains(x));
			}
			else if (e.Action == NotifyCollectionChangedAction.Reset)
			{
				project.Model.Factories.Clear();
				project.Model.Factories.AddRange(Factories.Select(x => x.Model));
			}
			else
				throw new ApplicationException("Unknown change");
		}
		[UsedImplicitly]
		public async void AddFactory()
		{
			var choose = new ChooseProductViewModel();
			var dialog = await IoC.Get<IWindowManager>().ShowDialogAsync(choose);
			if (dialog ?? false)
			{
				if (choose.Selected != null)
				{
					var factory = new FactoryViewModel(choose.Selected);
					Factories.Add(factory);
					SelectedFactory = factory;
				}
			}
			IoC.Get<Project>().Save();
		}
		[UsedImplicitly]
		public bool CanDeleteFactory => SelectedFactory != null;
		[UsedImplicitly]
		public async void DeleteFactory()
		{
			SubFactoryViewModel? FindParent(SubFactoryViewModel parent, SubFactoryViewModel child)
			{
				return parent.SubFactories
					.Select(x => x == child ? x : FindParent(x, child))
					.FirstOrDefault(x => x != null);
			}
			var subFactory = SelectedFactory;
			if (subFactory == null)
				return;
			if (await MessageBox.ShowAsync($"Are you sure you want to delete {subFactory.Name}?", "Are you sure?",
				MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				Factories
					.Select(x => FindParent(x, subFactory))
					.First(x => x != null)?
					.SubFactories.Remove(subFactory);
				IoC.Get<Project>().Save();
			}
		}
		[UsedImplicitly]
		public void SelectedItemChanged(RoutedPropertyChangedEventArgs<object> eventArgs)
		{
			SelectedFactory = eventArgs.NewValue as SubFactoryViewModel;
		}
		private void FactorioEmulatorRegistered(Task task)
		{
			_emulator = IoC.Get<FactorioEmulator>();
			var project = IoC.Get<Project>();
			_emulator.Loading.ContinueWith(async (_) =>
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
				await project.Loading;
				Factories.AddRange(
					project.Model.Factories.Select(x => CreateSubFactoryFromModel(x, true)).Where(x => x != null).Cast<FactoryViewModel>());
				IsEnabled = true;
				_loading.SetResult(true);
			});
		}
		private SubFactoryViewModel? CreateSubFactoryFromModel(Project.SubFactoryModel model)
		{
			return CreateSubFactoryFromModel(model, false);
		}
		private SubFactoryViewModel? CreateSubFactoryFromModel(Project.SubFactoryModel model, bool isRootFactory)
		{
			SubFactoryViewModel result;
			if (isRootFactory)
			{
				result = new FactoryViewModel(model.Name ?? "", model.Icon != null ? FactorioIcon.Create(model.Icon) ?? FactorioIcon.Empty : FactorioIcon.Empty);
			}
			else if (!string.IsNullOrEmpty(model.RecipeName) && !string.IsNullOrEmpty(model.CraftingMachine) && !(model.SubFactories?.Any() ?? false))
			{
				var recipe = RecipeViewModel.Create(model.RecipeName);
				if (recipe == null)
					return null;
				var craftingMachine = CraftingMachineViewModel.Create(model.CraftingMachine);
				result = new RecipeSubFactoryViewModel(recipe, craftingMachine);
			}
			else
			{
				result = new SubFactoryViewModel(model.Name ?? "", model.Icon != null ? FactorioIcon.Create(model.Icon) ?? FactorioIcon.Empty : FactorioIcon.Empty);
			}
			if (!(result is RecipeSubFactoryViewModel))
			{
				foreach (var (itemName, amount) in model.Products)
				{
					var itemVM = ItemViewModel.Create(itemName);
					if (itemVM == null)
						continue;
					var productVM = ProductViewModel.Create(itemVM, amount);
					result.ResultItems.Add(productVM);
				}
				foreach (var (itemName, amount) in model.Ingredients)
				{
					var itemVM = ItemViewModel.Create(itemName);
					if (itemVM == null)
						continue;
					var ingredientVM = IngredientViewModel.Create(itemVM, amount);
					result.IngredientItems.Add(ingredientVM);
				}
			}
			// ReSharper nullability bug_
			// ReSharper disable once RedundantEnumerableCastCall
			result.SubFactories.AddRange(model.SubFactories!.Select(CreateSubFactoryFromModel).Where(x => x != null).Cast<SubFactoryViewModel>());
			result.Amount = model.Amount;
			result.Solve();
			return result;
		}
	}
}
