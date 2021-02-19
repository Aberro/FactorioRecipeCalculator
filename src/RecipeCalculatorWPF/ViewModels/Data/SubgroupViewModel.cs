using System.Collections.Concurrent;
using System.Diagnostics;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;

namespace RecipeCalculator.ViewModels.Data
{
	[DebuggerDisplay("\\{{Name}\\}")]
	public class SubgroupViewModel
	{
		private static readonly ConcurrentDictionary<string, SubgroupViewModel> SubgroupsMap = new ConcurrentDictionary<string, SubgroupViewModel>();
		public IItemSubgroup Subgroup { get; }
		public string Order { get; }
		public IObservableCollection<ItemViewModel> Items { get; } = new BindableCollection<ItemViewModel>();
		public IObservableCollection<RecipeViewModel> Recipes { get; } = new BindableCollection<RecipeViewModel>();
		public string Name { get; }
		
		public static SubgroupViewModel Create(IItemSubgroup subgroup)
		{
			if (!SubgroupsMap.TryGetValue(subgroup.Name, out var result))
			{
				result = new SubgroupViewModel(subgroup);

				while (!SubgroupsMap.TryAdd(subgroup.Name, result))
				{
					if (SubgroupsMap.TryGetValue(subgroup.Name, out var resultNew))
					{
						result = resultNew;
						break;
					}
				}
			}
			return result;
		}
		private SubgroupViewModel(IItemSubgroup subgroup)
		{
			Subgroup = subgroup;
			Order = subgroup.Order ?? "";
			Name = subgroup.Name;
			var group = GroupViewModel.Create(subgroup.Group);
			group.AddSubgroup(this);
		}

		private readonly object _addItemSynchronizationObject = new object();
		public void AddItem(ItemViewModel item)
		{
			lock (_addItemSynchronizationObject)
				if (!Items.Contains(item))
					Items.Add(item);
		}
		private readonly object _addRecipeSynchronizationObject = new object();
		public void AddRecipe(RecipeViewModel recipe)
		{
			lock(_addRecipeSynchronizationObject)
				if (!Recipes.Contains(recipe))
					Recipes.Add(recipe);
		}
	}
}