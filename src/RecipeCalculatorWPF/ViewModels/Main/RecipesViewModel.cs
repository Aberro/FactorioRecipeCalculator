using System;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Caliburn.Micro;
using FactorioModLoader;
using FactorioModLoader.Prototypes;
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
		private readonly TaskCompletionSource _loading = new();
		private IObservableCollection<RecipeViewModel> _recipes = null!;
		private FactorioEmulator _emulator = null!;
		private SubFactoryViewModel? _selectedFactory;

		public override bool IsEnabled => base.IsEnabled && IoC.Get<FactorioEmulator>().Data != null;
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
		public IObservableCollection<SubFactoryViewModel> Factories { get; } = new BindableCollection<SubFactoryViewModel>();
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
				project.Model.Factories.AddRange(e.NewItems.Cast<SubFactoryViewModel>().Select(x => x.Model));
			}
			else if ((e.Action == NotifyCollectionChangedAction.Remove
			     || e.Action == NotifyCollectionChangedAction.Replace)
			    && e.OldItems != null)
			{
				project.Model.Factories.RemoveAll(x =>
					e.OldItems.Cast<SubFactoryViewModel>().Select(y => y.Model).Contains(x));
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
					ItemViewModel target = choose.Selected;
					var factory = SubFactoryViewModel.Create(target.LocalizedName, target.Icon);
					factory.ResultItems.Add(SubFactoryViewModel.TargetProductViewModel.Create(target, 1, 1));
					factory.Solve();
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
				if (Factories.Contains(subFactory))
					Factories.Remove(subFactory);
				else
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
			Task.WhenAll(_emulator.Loading, IoC.Get<TechnologiesViewModel>().Loading, ItemViewModel.Loading)
				.ContinueWith(async (_) =>
			{
				if (_emulator.Data == null)
					throw new ApplicationException();
				var expensive = IoC.Get<AppSettings>().ExpensiveMode;
				Recipes = new BindableCollection<RecipeViewModel>(
					_emulator.Data.Recipe.Values
						.Where(recipe =>
							expensive
								? !recipe.Expensive.Hidden
								: !recipe.Normal.Hidden)
						.Select(RecipeViewModel.Create));
				CalculateAvailability();
				await project.Loading;
				Factories.AddRange(
					// ReSharper nullability bug_
					// ReSharper disable once RedundantEnumerableCastCall
					project.Model.Factories
						.Select(subFactoryModel => CreateSubFactoryFromModel(subFactoryModel, true))
						.Where(subFactoryViewModel => subFactoryViewModel != null)
						.Cast<SubFactoryViewModel>());
				IsEnabled = true;
				_loading.SetResult();
			});
		}
		private void CalculateAvailability()
		{
			// First, collect all mineable resources:
			_emulator.Data!.Resources
				.Where(pair => pair.Value.Minable != null && pair.Value.Minable.RequiredFluid == null)
				.Apply(pair => pair.Value.Minable!.Results
					.Apply(product =>
					{
						var itemVM = product switch
						{
							IFluidProduct fluid =>
								ItemViewModel.Create(fluid.Fluid),
							IItemProduct item =>
								ItemViewModel.Create(item.Item),
							_ => throw new ArgumentOutOfRangeException(nameof(product))
						};
						itemVM.Available = true;
						itemVM.Cost = pair.Value.Minable.MiningTime;
					}));
			// Then, search recipes available without technologies
			Recipes
				.Where(recipe => recipe.Enabled && !recipe.Hidden)
				.Apply(recipe => recipe.Results
					.Apply(product =>
					{
						product.Item.Available = true;
					}));

			IoC.Get<TechnologiesViewModel>().ResearchedTechnologies.Apply(x => x.Effects.Apply(y =>
			{
				switch (y.Modifier)
				{
					case UnlockRecipeModifier recipe:
						var recipeVM = RecipeViewModel.Create(recipe.Recipe);
						recipeVM.Results.Apply(product => product.Item.Available = true);
						break;
				}
			}));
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
				result = SubFactoryViewModel.Create(model.Name ?? "", model.Icon != null ? FactorioIcon.Create(model.Icon) ?? FactorioIcon.Empty : FactorioIcon.Empty);
			}
			else if (!string.IsNullOrEmpty(model.RecipeName) && !string.IsNullOrEmpty(model.CraftingMachine) && !model.SubFactories.Any())
			{
				var recipe = RecipeViewModel.Create(model.RecipeName);
				if (recipe == null)
					return null;
				var craftingMachine = CraftingMachineViewModel.Create(model.CraftingMachine);
				var fuel = model.Fuel != null ? ItemViewModel.Create(model.Fuel) : null;
				result = new RecipeSubFactoryViewModel(recipe, craftingMachine, fuel);
			}
			else
			{
				result = SubFactoryViewModel.Create(model.Name ?? "", model.Icon != null ? FactorioIcon.Create(model.Icon) ?? FactorioIcon.Empty : FactorioIcon.Empty);
			}
			if (!(result is RecipeSubFactoryViewModel))
			{
				foreach (var (itemName, amount, target) in model.Products)
				{
					var itemVM = ItemViewModel.Create(itemName);
					if (itemVM == null)
						continue;
					ProductViewModel productVM = target != null
						? SubFactoryViewModel.TargetProductViewModel.Create(itemVM, amount, target.Value)
						: ProductViewModel.Create(itemVM, amount);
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
