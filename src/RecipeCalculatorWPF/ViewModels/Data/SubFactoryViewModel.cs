using System;
using System.Collections.Specialized;
using Caliburn.Micro;
using JetBrains.Annotations;
using System.Linq;
using System.Windows;
using Google.OrTools.LinearSolver;
using RecipeCalculator.Models;
using RecipeCalculator.ViewModels.Forms;
using MessageBox = ModernWpf.MessageBox;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Data
{
	public class SubFactoryViewModel : PropertyChangedBase
	{
		public class TargetProductViewModel : ProductViewModel
		{
			private double _targetAmount;
			public double TargetAmount
			{
				get => _targetAmount;
				set
				{
					_targetAmount = value;

					NotifyOfPropertyChange();
					IoC.Get<Project>().Save();
				}
			}
			protected TargetProductViewModel(ItemViewModel item, double amount, double target) : base(item, amount)
			{
				TargetAmount = target;
			}
			public static TargetProductViewModel Create(ItemViewModel item, double amount, double target)
			{
				return new(item, amount, target);
			}
		}
		public SubFactoryViewModel? Parent { get; private set; }
		private string _name;
		private FactorioIcon _icon;
		private double _amount;
		readonly Solver _solver;
		public Project.SubFactoryModel Model { get; }
		public IObservableCollection<ProductViewModel> ResultItems { get; } = new BindableCollection<ProductViewModel>();
		public IObservableCollection<IngredientViewModel> IngredientItems { get; } = new BindableCollection<IngredientViewModel>();
		public virtual FactorioIcon Icon
		{
			get => _icon;
			set
			{
				_icon = value;
				Model.Icon = value.Path; 
				NotifyOfPropertyChange();
			}
		}
		public virtual string Name
		{
			get => _name;
			set
			{
				_name = value;
				Model.Name = value;
				NotifyOfPropertyChange();
			}
		}
		public virtual double Amount
		{
			get => _amount;
			set
			{
				_amount = value;
				Model.Amount = value;
				NotifyOfPropertyChange();
			}
		}
		public IObservableCollection<SubFactoryViewModel> SubFactories { get; } = new BindableCollection<SubFactoryViewModel>();

		public static SubFactoryViewModel Create(string localizedName, FactorioIcon icon)
		{
			return new(localizedName, icon);
		}
		protected SubFactoryViewModel(string localizedName, FactorioIcon icon)
		{
			_name = localizedName;
			_icon = icon;
			_amount = 1;
			SubFactories.CollectionChanged += SubFactories_CollectionChanged;
			ResultItems.CollectionChanged += ResultItems_CollectionChanged;
			IngredientItems.CollectionChanged += IngredientItems_CollectionChanged;
			Model = new Project.SubFactoryModel(_amount, null, null, _name, _icon.Path);
			_solver = Solver.CreateSolver("GLOP");
			if (_solver == null)
				throw new ApplicationException("Can't create solver!");
		}

		private void IngredientItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
		{
			if ((e.Action == NotifyCollectionChangedAction.Add
			     || e.Action == NotifyCollectionChangedAction.Replace)
			    && e.NewItems != null)
			{
				Model.Ingredients.AddRange(e.NewItems.Cast<IngredientViewModel>().Select(x => (x.Item.Name, x.Amount)));
			}
			else if ((e.Action == NotifyCollectionChangedAction.Remove
			          || e.Action == NotifyCollectionChangedAction.Replace)
			         && e.OldItems != null)
			{
				Model.Ingredients.RemoveAll(x =>
					e.OldItems.Cast<IngredientViewModel>().Any(y => y.Item.Name == x.ItemName));
			}
			else if (e.Action == NotifyCollectionChangedAction.Reset)
			{
				Model.Ingredients.Clear();
				Model.Ingredients.AddRange(IngredientItems.Select(x => (x.Item.Name, x.Amount)));
			}
			else
				throw new ApplicationException("Unknown change");
			NotifyOfPropertyChange(nameof(IngredientItems));
		}

		private void ResultItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
		{
			if ((e.Action == NotifyCollectionChangedAction.Add
			     || e.Action == NotifyCollectionChangedAction.Replace)
			    && e.NewItems != null)
			{
				Model.Products.AddRange(e.NewItems
					.Cast<ProductViewModel>()
					.Select(x =>
					{
						switch (x)
						{
							case TargetProductViewModel targetVM:
								targetVM.PropertyChanged += TargetProduct_PropertyChanged;
								return (x.Item.Name, x.Amount, targetVM.TargetAmount);
							default:
								return (x.Item.Name, x.Amount, (double?)null);
						}
					}));
			}
			else if ((e.Action == NotifyCollectionChangedAction.Remove
			          || e.Action == NotifyCollectionChangedAction.Replace)
			         && e.OldItems != null)
			{
				e.OldItems.OfType<TargetProductViewModel>()
					.Apply(x => x.PropertyChanged -= TargetProduct_PropertyChanged);
				Model.Products.RemoveAll(x =>
					e.OldItems.Cast<ProductViewModel>().Any(y => y.Item.Name == x.ItemName));
			}
			else if (e.Action == NotifyCollectionChangedAction.Reset)
			{
				ResultItems.OfType<TargetProductViewModel>()
					.Apply(x => x.PropertyChanged -= TargetProduct_PropertyChanged);
				Model.Products.Clear();
				Model.Products.AddRange(ResultItems
					.Select(x =>
					{
						switch (x)
						{
							case TargetProductViewModel targetVM:
								targetVM.PropertyChanged += TargetProduct_PropertyChanged;
								return (x.Item.Name, x.Amount, targetVM.TargetAmount);
							default:
								return (x.Item.Name, x.Amount, (double?)null);
						}
					}));
			}
			else
				throw new ApplicationException("Unknown change");
			NotifyOfPropertyChange(nameof(ResultItems));
		}

		private void TargetProduct_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			if(e.PropertyName == nameof(TargetProductViewModel.TargetAmount))
				Solve();
		}

		private void SubFactories_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
		{
			if ((e.Action == NotifyCollectionChangedAction.Add
			     || e.Action == NotifyCollectionChangedAction.Replace)
			    && e.NewItems != null)
			{
				Model.SubFactories.AddRange(e.NewItems.Cast<SubFactoryViewModel>().Select(x => x.Model));
				e.NewItems.Cast<SubFactoryViewModel>().Apply(x => x.Parent = this);
			}
			else if ((e.Action == NotifyCollectionChangedAction.Remove
			     || e.Action == NotifyCollectionChangedAction.Replace)
			    && e.OldItems != null)
			{
				Model.SubFactories.RemoveAll(x =>
					e.OldItems.Cast<SubFactoryViewModel>().Any(y => y.Model == x));
				e.OldItems.Cast<SubFactoryViewModel>().Apply(x =>
				{
					if (x.Parent == this)
						x.Parent = null;
				});
			}
			else if (e.Action == NotifyCollectionChangedAction.Reset)
			{
				
				Model.SubFactories.Clear();
				Model.SubFactories.AddRange(SubFactories.Select(x => x.Model));
				SubFactories.Apply(x => x.Parent = this);
			}
			else
				throw new ApplicationException("Unknown change");
		}

		[UsedImplicitly]
		public void RemoveTargetProduct(ProductViewModel product)
		{
			if (product is not TargetProductViewModel target)
				return;
			var item = target.Item;
			var amount = target.Amount;
			ResultItems.Remove(target);
			ResultItems.Add(ProductViewModel.Create(item, amount));
			Solve();
		}
		[UsedImplicitly]
		public async void AddRecipeByIngredient(IngredientViewModel ingredient)
		{
			if (this is RecipeSubFactoryViewModel)
				return;
			var model = new ChooseRecipeViewModel(ingredient);
			var dialog = await IoC.Get<IWindowManager>().ShowDialogAsync(model);
			if (dialog ?? false)
			{
				if (model.Selected != null)
				{
					var recipe = new RecipeSubFactoryViewModel(model.Selected);
					SubFactories.Add(recipe);
				}
			}
			Solve();
			IoC.Get<Project>().Save();
		}
		[UsedImplicitly]
		public async void AddRecipeByProduct(ProductViewModel product)
		{
			if (this is RecipeSubFactoryViewModel)
				return;
			var model = new ChooseRecipeViewModel(product);
			var dialog = await IoC.Get<IWindowManager>().ShowDialogAsync(model);
			if (dialog ?? false)
			{
				if (model.Selected != null)
				{
					var recipe = new RecipeSubFactoryViewModel(model.Selected);
					SubFactories.Add(recipe);
				}
			}
			Solve();
			IoC.Get<Project>().Save();
		}
		[UsedImplicitly]
		public async void Delete(SubFactoryViewModel? subFactory)
		{
			if (subFactory == null)
				return;
			if (await MessageBox.ShowAsync($"Are you sure you want to delete {subFactory.Name}?", "Are you sure?",
				MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				SubFactories.Remove(subFactory);
				Solve();
				IoC.Get<Project>().Save();
			}
		}
		[UsedImplicitly]
		public async void AddTarget()
		{
			var choose = new ChooseProductViewModel();
			var dialog = await IoC.Get<IWindowManager>().ShowDialogAsync(choose);
			if (dialog ?? false)
			{
				if (choose.Selected != null)
				{
					ItemViewModel target = choose.Selected;
					var targetVM = TargetProductViewModel.Create(target, target.IsFluid ? 10 : 1, target.IsFluid ? 10 : 1);
					ResultItems.Add(targetVM);
					Solve();
					IoC.Get<Project>().Save();
				}
			}
		}
		public void Solve()
		{
			if (this is RecipeSubFactoryViewModel)
				return;
			if (SubFactories.Count == 0)
			{
				ResultItems
					.Where(x => x is TargetProductViewModel)
					.Cast<TargetProductViewModel>()
					.Apply(x => x.Amount = x.TargetAmount);
				UpdateIngredientsProducts();
				return;
			}
			_solver.Clear();
			SubFactories.Apply(x => x.Amount = 1);
			// Variables:
			var variables = _solver.MakeVarArray(SubFactories.Count, 0.0, double.PositiveInfinity, false)
				.Select((x, index) => (Factory: SubFactories[index], Var: x))
				.ToDictionary(x => x.Factory, x => x.Var);

			// Constraints:
			var items = SubFactories.SelectMany(x =>
					x.ResultItems.Select(y => (y.Item, Var: (Var: variables[x], y.Amount))).Union(
						x.IngredientItems
							.Concat(x is RecipeSubFactoryViewModel recipe ? new[] { recipe.EnergyRequired.Ingredient } : Array.Empty<IngredientViewModel>())
							.Select(y => (y.Item, Var: (Var: variables[x], Amount: -y.Amount)))))
				.GroupBy(x => x.Item, x => x.Var)
				.ToDictionary(x => x.Key, x => x.ToArray());
			foreach (var kvp in items)
			{
				if (kvp.Value.Length <= 0)
					continue;
				if (kvp.Value.All(x => x.Amount < 0))
					continue;
				var expression = kvp.Value.Aggregate(new LinearExpr(), (expr, x) => expr + x.Var * x.Amount);
				var targetItem = (TargetProductViewModel?)ResultItems.Where(x => x is TargetProductViewModel).FirstOrDefault(x => x.Item == kvp.Key);
				if (targetItem != null)
					_solver.Add(expression == targetItem.TargetAmount);
				else
					_solver.Add(expression == 0);
			}
			foreach (var kvp in variables)
			{
				_solver.Add(kvp.Value >= 0);
			}
			_solver.Minimize(variables.Aggregate(new LinearExpr(), (_, x) => x.Value * 1.0));

			var status = _solver.Solve();
			//switch (status)
			//{
			//	case Solver.ResultStatus.OPTIMAL:
			//	case Solver.ResultStatus.FEASIBLE:
			//	case Solver.ResultStatus.UNBOUNDED:
			//		break;
			//}
			foreach (var (factory, variable) in variables)
			{
				factory.Amount = variable.SolutionValue();
			}
			UpdateIngredientsProducts();
			Parent?.Solve();
		}
		private void UpdateIngredientsProducts()
		{
			// Clear everything that is not a target product
			ResultItems.RemoveRange(ResultItems.Where(x => x is not TargetProductViewModel).ToArray());
			IngredientItems.Clear();
			// Sum all sub-factories inputs/outputs
			var summary = SubFactories
					// results are positive
				.SelectMany(x => x.ResultItems.Select(y => (y.Item, y.Amount))
						// ingredients are negative
					.Concat(x.IngredientItems.Select(y => (y.Item, Amount: -y.Amount)))
						// Also, add energy sources if needed
					.Concat(x is RecipeSubFactoryViewModel recipe
							? new[] { (recipe.EnergyRequired.Ingredient.Item, Amount: -recipe.EnergyRequired.Ingredient.Amount) }
							: Array.Empty<(ItemViewModel Item, double Amount)>()))
					
				.GroupBy(x => x.Item)
				.Select(group => (group.Key, Summ: group.Aggregate(0.0, (acc, val) => acc + val.Amount)))
				.ToDictionary(group => group.Key, group => group.Summ);
			// Modify value of target product
			ResultItems.Apply(x =>
			{
				if (summary.TryGetValue(x.Item, out var amount))
					x.Amount = amount;
			});
			ResultItems.Where(x => !summary.ContainsKey(x.Item)).Apply(x => x.Amount = 0);
			// Then add values for all byproducts (do not forget to exclude target products) (also, include zero summary products)
			ResultItems.AddRange(summary.Where(kvp => kvp.Value >= 0 && ResultItems.All(x => x.Item != kvp.Key))
				.Select(x => ProductViewModel.Create(x.Key, x.Value)));
			// Add values for all ingredients (do not forget to inverse value to positive range)
			IngredientItems.AddRange(summary.Where(kvp => kvp.Value < 0)
				.Select(x => IngredientViewModel.Create(x.Key, -x.Value)));
			// If target is not satisfied, add it's as input
			IngredientItems.AddRange(ResultItems
					.OfType<TargetProductViewModel>()
					.Where(x=>x.Amount - x.TargetAmount < 0.001)
					.Select(x => IngredientViewModel.Create(x.Item, x.TargetAmount - x.Amount)));
		}
	}

	public sealed class RecipeSubFactoryViewModel : SubFactoryViewModel
	{
		private class SubFactoryIngredient : IngredientViewModel
		{
			private readonly RecipeSubFactoryViewModel _owner;
			public override double Amount => base.Amount * _owner.Amount * _owner.CraftingSpeed * (_owner.Productivity+1)/_owner.Recipe.ProductionTime;
			protected SubFactoryIngredient(IngredientViewModel copyFrom, RecipeSubFactoryViewModel owner) : base(copyFrom)
			{
				_owner = owner;
				_owner.PropertyChanged += Owner_PropertyChanged;
			}
			public static SubFactoryIngredient Create(IngredientViewModel copyFrom, RecipeSubFactoryViewModel owner)
			{
				return new(copyFrom, owner);
			}

			private void Owner_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
			{
				if (e.PropertyName == nameof(RecipeSubFactoryViewModel.Amount))
					NotifyOfPropertyChange(nameof(Amount));
			}
		}
		private class SubFactoryProduct : ProductViewModel
		{
			private readonly RecipeSubFactoryViewModel _owner;
			public override double Amount => base.Amount * _owner.Amount * _owner.CraftingSpeed * (_owner.Productivity+1)/_owner.Recipe.ProductionTime;
			protected SubFactoryProduct(ProductViewModel copyFrom, RecipeSubFactoryViewModel owner) : base(copyFrom)
			{
				_owner = owner;
				_owner.PropertyChanged += Owner_PropertyChanged;
			}

			public static SubFactoryProduct Create(ProductViewModel copyFrom, RecipeSubFactoryViewModel owner)
			{
				return new(copyFrom, owner);
			}

			private void Owner_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
			{
				if (e.PropertyName == nameof(RecipeSubFactoryViewModel.Amount))
					NotifyOfPropertyChange(nameof(Amount));
			}
		}
		private CraftingMachineViewModel _craftingMachine = null!;
		private EnergyViewModel _energyRequired = null!;

		public override string Name
		{
			get => base.Name;
			set => throw new InvalidOperationException("Recipe name can't be changed!");
		}
		public override FactorioIcon Icon
		{
			get => base.Icon;
			set => throw new InvalidOperationException("Recipe icon can't be changed!");
		}
		public double Productivity => CraftingMachine.Productivity;
		public double CraftingSpeed => CraftingMachine.CraftingSpeed;
		public override double Amount
		{
			get => base.Amount;
			set
			{
				base.Amount = value;
				EnergyRequired.Usage = CraftingMachine.CraftingMachine.EnergyUsage * Amount;
			}
		}
		public CraftingMachineViewModel CraftingMachine
		{
			get => _craftingMachine;
			set
			{
				_craftingMachine = value;
				Model.CraftingMachine = value.Name;
				EnergyRequired = EnergyViewModel.Create(CraftingMachine.EnergyRequired);
				EnergyRequired.Usage = CraftingMachine.CraftingMachine.EnergyUsage * Amount;
				Model.Fuel = EnergyRequired.Fuel?.Name;
				NotifyOfPropertyChange();
				NotifyOfPropertyChange(nameof(Productivity));
				NotifyOfPropertyChange(nameof(CraftingSpeed));
				Parent?.Solve();
				IoC.Get<Project>().Save();
			}
		}

		public EnergyViewModel EnergyRequired
		{
			get => _energyRequired;
			private set
			{
				_energyRequired = value;
				value.PropertyChanged += EnergyRequired_PropertyChanged;
				NotifyOfPropertyChange();
			}
		}

		private void EnergyRequired_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(EnergyViewModel.Fuel))
			{
				Model.Fuel = EnergyRequired.Fuel?.Name;
				IoC.Get<Project>().Save();
			}
		}

		public RecipeViewModel Recipe { get; }
		public RecipeSubFactoryViewModel(RecipeViewModel recipe, CraftingMachineViewModel? craftingMachine = null, ItemViewModel? fuel = null) : base(recipe.LocalisedName, recipe.Icon)
		{
			Recipe = recipe;
			if (craftingMachine == null || !recipe.Category.CraftingMachines.Contains(craftingMachine))
				CraftingMachine = recipe.Category.CraftingMachines.First();
			else
				CraftingMachine = craftingMachine;
			EnergyRequired = EnergyViewModel.Create(CraftingMachine.EnergyRequired);
			EnergyRequired.Usage = CraftingMachine.CraftingMachine.EnergyUsage *
			                       (Recipe.ProductionTime / CraftingMachine.CraftingMachine.CraftingSpeed) * Amount;
			Model.RecipeName = recipe.Name;
			IngredientItems.AddRange(recipe.Ingredients.Select(model => SubFactoryIngredient.Create(model, this)));
			ResultItems.AddRange(recipe.Results.Select(model => SubFactoryProduct.Create(model, this)));

			Model.CraftingMachine = _craftingMachine.Name;
			if (fuel != null)
				EnergyRequired.Fuel = fuel;
			Model.Fuel = EnergyRequired.Fuel?.Name;
		}
	}
}
