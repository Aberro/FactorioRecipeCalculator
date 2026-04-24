using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;

namespace RecipeCalculator.ViewModels.Data
{
	[DebuggerDisplay("\\{{" + nameof(Name) + "}\\}")]
	public class GroupViewModel : PropertyChangedBase
	{
		private static readonly ConcurrentDictionary<string, GroupViewModel> GroupsMapInternal =
			new();
		public static IReadOnlyDictionary<string, GroupViewModel> GroupsMap => GroupsMapInternal;

		public IItemGroup Group { get; }
		public string Order => Group.Order ?? "";
		public string Name { get; }
		public IObservableCollection<SubgroupViewModel> Subgroups { get; } =
			new BindableCollection<SubgroupViewModel>();
		public FactorioIcon Icon { get; }

		public static GroupViewModel Create(IItemGroup group)
		{
			if (!GroupsMapInternal.TryGetValue(group.Name, out var result))
			{
				result = new GroupViewModel(group);
				while (!GroupsMapInternal.TryAdd(group.Name, result))
				{
					if (GroupsMapInternal.TryGetValue(group.Name, out var resultNew))
					{
						result = resultNew;
						break;
					}
				}
			}
			return result;
		}
		private readonly object _addSubgroupSynchronizationObject = new object();
		public void AddSubgroup(SubgroupViewModel subgroup)
		{
			lock(_addSubgroupSynchronizationObject)
				if (!Subgroups.Contains(subgroup))
					Subgroups.Add(subgroup);
		}
		private GroupViewModel(IItemGroup group)
		{
			Group = group;
			Icon = FactorioIcon.Create(group.Icon);
			Name = group.Name;
		}
	}
}
