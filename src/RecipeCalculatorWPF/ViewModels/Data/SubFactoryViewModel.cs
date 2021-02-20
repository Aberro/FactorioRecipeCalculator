using System;
using System.Collections.Specialized;
using Caliburn.Micro;
using JetBrains.Annotations;
using System.Linq;
using System.Windows;
using Google.OrTools.LinearSolver;
using RecipeCalculator.Models;
using RecipeCalculator.Utils;
using RecipeCalculator.ViewModels.Forms;
using MessageBox = ModernWpf.MessageBox;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Data
{
	public class SubFactoryViewModel : PropertyChangedBase
	{
		private string _name;
		private FactorioIcon _icon;
		private double _amount;
		Solver _solver;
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
		public double Amount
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

		public SubFactoryViewModel(string localizedName, FactorioIcon icon)
		{
			_name = localizedName;
			_icon = icon;
			_amount = 1;
			Model = new Project.SubFactoryModel(Amount, null, _name, _icon.Path);
			SubFactories.CollectionChanged += SubFactories_CollectionChanged;
			ResultItems.CollectionChanged += ResultItems_CollectionChanged;
			IngredientItems.CollectionChanged += IngredientItems_CollectionChanged;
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
		}

		private void ResultItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
		{
			if ((e.Action == NotifyCollectionChangedAction.Add
			     || e.Action == NotifyCollectionChangedAction.Replace)
			    && e.NewItems != null)
			{
				Model.Products.AddRange(e.NewItems.Cast<ProductViewModel>().Select(x => (x.Item.Name, x.Amount)));
			}
			else if ((e.Action == NotifyCollectionChangedAction.Remove
			          || e.Action == NotifyCollectionChangedAction.Replace)
			         && e.OldItems != null)
			{
				Model.Products.RemoveAll(x =>
					e.OldItems.Cast<ProductViewModel>().Any(y => y.Item.Name == x.ItemName));
			}
			else if (e.Action == NotifyCollectionChangedAction.Reset)
			{
				Model.Products.Clear();
				Model.Products.AddRange(ResultItems.Select(x => (x.Item.Name, x.Amount)));
			}
			else
				throw new ApplicationException("Unknown change");
		}

		private void SubFactories_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
		{
			if ((e.Action == NotifyCollectionChangedAction.Add
			     || e.Action == NotifyCollectionChangedAction.Replace)
			    && e.NewItems != null)
			{
				Model.SubFactories.AddRange(e.NewItems.Cast<SubFactoryViewModel>().Select(x => x.Model));
			}
			else if ((e.Action == NotifyCollectionChangedAction.Remove
			     || e.Action == NotifyCollectionChangedAction.Replace)
			    && e.OldItems != null)
			{
				Model.SubFactories.RemoveAll(x =>
					e.OldItems.Cast<SubFactoryViewModel>().Any(y => y.Model == x));
			}
			else if (e.Action == NotifyCollectionChangedAction.Reset)
			{
				Model.SubFactories.Clear();
				Model.SubFactories.AddRange(SubFactories.Select(x => x.Model));
			}
			else
				throw new ApplicationException("Unknown change");
		}

		[UsedImplicitly]
		public async void AddRecipeByIngredient(IngredientViewModel ingredient)
		{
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
		public async void Delete(SubFactoryViewModel subFactory)
		{
			try
			{
				if (MessageBox.Show($"Are you sure you want to delete {subFactory.Name}?", "Are you sure?",
					MessageBoxButton.YesNo) == MessageBoxResult.Yes)
				{
					SubFactories.Remove(subFactory);
					IoC.Get<Project>().Save();
				}

			}
			catch
			{

			}
		}
		public void Solve()
		{
			if (this is RecipeSubFactoryViewModel)
				return;
			if (SubFactories.Count == 0)
				return;
			_solver.Clear();
			SubFactories.Apply(x => x.Amount = 1);
			// Variables:
			var variables = _solver.MakeVarArray(SubFactories.Count, 0.0, double.PositiveInfinity, false)
				.Select((x, index) => (Factory: SubFactories[index], Var: x))
				.ToDictionary(x => x.Factory, x => x.Var);

			// Constraints:
			var items = SubFactories.SelectMany(x =>
					x.ResultItems.Select(y => (y.Item, Var: (Var: variables[x], y.Amount))).Union(
						x.IngredientItems.Select(y => (y.Item, Var: (Var: variables[x], Amount: -y.Amount)))))
				.GroupBy(x => x.Item, x => x.Var)
				.ToDictionary(x => x.Key, x => x.ToArray());
			foreach (var kvp in items)
			{
				if (kvp.Value.Length <= 0)
					continue;
				if (kvp.Value.All(x => x.Amount < 0))
					continue;
				var expression = kvp.Value.Aggregate(new LinearExpr(), (expr, x) => expr + x.Var * x.Amount);
				var targetItem = ResultItems.FirstOrDefault(x => x.Item == kvp.Key);
				if (targetItem != null)
					_solver.Add(expression == targetItem.Amount);
				else
					_solver.Add(expression == 0);
			}
			foreach (var kvp in variables)
			{
				_solver.Add(kvp.Value >= 0);
			}
			_solver.Minimize(variables.Aggregate(new LinearExpr(), (expr, x) => x.Value * 1.0));

			var status = _solver.Solve();
			switch (status)
			{
				case Solver.ResultStatus.OPTIMAL:
				case Solver.ResultStatus.FEASIBLE:
				case Solver.ResultStatus.UNBOUNDED:
					foreach (var kvp in variables)
					{
						kvp.Key.Amount = kvp.Value.SolutionValue();
					}
					break;
				case Solver.ResultStatus.ABNORMAL:
				case Solver.ResultStatus.INFEASIBLE:
				case Solver.ResultStatus.NOT_SOLVED:
					throw new ApplicationException();
				default:
					throw new ArgumentOutOfRangeException();
			}

		}
	}

	public class RecipeSubFactoryViewModel : SubFactoryViewModel
	{
		private class SubFactoryIngredient : IngredientViewModel
		{
			private readonly RecipeSubFactoryViewModel _owner;
			public override double Amount => base.Amount * _owner.Amount;
			protected SubFactoryIngredient(IngredientViewModel copyFrom, RecipeSubFactoryViewModel owner) : base(copyFrom)
			{
				_owner = owner;
				_owner.PropertyChanged += Owner_PropertyChanged;
			}
			public static SubFactoryIngredient Create(IngredientViewModel copyFrom, RecipeSubFactoryViewModel owner)
			{
				return new SubFactoryIngredient(copyFrom, owner);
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
			public override double Amount => base.Amount * _owner.Amount;
			protected SubFactoryProduct(ProductViewModel copyFrom, RecipeSubFactoryViewModel owner) : base(copyFrom)
			{
				_owner = owner;
				_owner.PropertyChanged += Owner_PropertyChanged;
			}

			public static SubFactoryProduct Create(ProductViewModel copyFrom, RecipeSubFactoryViewModel owner)
			{
				return new SubFactoryProduct(copyFrom, owner);
			}

			private void Owner_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
			{
				if (e.PropertyName == nameof(RecipeSubFactoryViewModel.Amount))
					NotifyOfPropertyChange(nameof(Amount));
			}
		}
		private readonly IObservableCollection<RecipeViewModel> _ingredientRecipes = new BindableCollection<RecipeViewModel>();
		private readonly IObservableCollection<RecipeViewModel> _resultRecipes = new BindableCollection<RecipeViewModel>();
		private CraftingMachineViewModel _craftingMachine;
		public IReadOnlyObservableCollection<RecipeViewModel> IngredientRecipes =>
			new ReadOnlyObservableCollection<RecipeViewModel>(_ingredientRecipes);
		public IReadOnlyObservableCollection<RecipeViewModel> ResultRecipes =>
			new ReadOnlyObservableCollection<RecipeViewModel>(_resultRecipes);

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
		public CraftingMachineViewModel CraftingMachine
		{
			get => _craftingMachine;
			set
			{
				_craftingMachine = value;
				Model.CraftingMachine = value.Name;
				NotifyOfPropertyChange();
			}
		}
		public RecipeSubFactoryViewModel(RecipeViewModel recipe, CraftingMachineViewModel? craftingMachine = null) : base(recipe.LocalizedName, recipe.Icon)
		{
			if (craftingMachine == null || !recipe.CraftingMachines.Contains(craftingMachine))
				_craftingMachine = recipe.CraftingMachines.First();
			else
				_craftingMachine = craftingMachine;
			Model.RecipeName = recipe.Name;
			IngredientItems.AddRange(recipe.Ingredients.Select(model => SubFactoryIngredient.Create(model, this)));
			ResultItems.AddRange(recipe.Results.Select(model => SubFactoryProduct.Create(model, this)));

			Model.CraftingMachine = _craftingMachine.Name;
		}
	}
}
