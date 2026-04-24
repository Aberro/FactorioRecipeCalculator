using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Caliburn.Micro;
using FactorioModLoader;
using FactorioModLoader.Prototypes;
using RecipeCalculator.Utils;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Data
{
	[DebuggerDisplay("\\{{" + nameof(Name) + "}\\}")]
	public class ItemViewModel : PropertyChangedBase
	{
		private static readonly ConcurrentDictionary<string, ItemViewModel> ItemsMap =
			new();
		private static readonly BindableCollection<ItemViewModel> FuelItemsInternal = new();
		private static readonly BindableCollection<ItemViewModel> FuelFluidsInternal = new();
		private static readonly TaskCompletionSource LoadingTCS = new();
		private bool _available;
		private double _cost;
		//public static IEnumerable<ItemViewModel> KnownItems => ItemsMap.Values;
		public static IReadOnlyObservableCollection<ItemViewModel> FuelItems { get; }
		public static IReadOnlyObservableCollection<ItemViewModel> FuelFluids { get; }
		public static ItemViewModel Electricity { get; private set; } = null!;
		public static ItemViewModel Heat { get; private set; } = null!;
		public static ItemViewModel Void { get; private set; } = null!;
		public static Task Loading => LoadingTCS.Task;

		public bool IsFluid => Item == null;
		public FactorioIcon Icon { get; }
		public string LocalizedName { get; }
		public string Name { get; }
		public IItem? Item { get; }
		public IFluid? Fluid { get; }
		public SubgroupViewModel Subgroup { get; }
		public string Order { get; }
		public bool Available
		{
			get => _available;
			set
			{
				_available = value;
				NotifyOfPropertyChange();
			}
		}
		public double Cost
		{
			get => _cost;
			set
			{
				_cost = value;
				NotifyOfPropertyChange();
			}
		}

		public static ItemViewModel? Create(string name)
		{
			if (ItemsMap.TryGetValue(name, out var result))
				return result;
			return null;
		}
		public static ItemViewModel Create(IItem item)
		{
			if (!ItemsMap.TryGetValue(item.Name, out var result))
			{
				result = new ItemViewModel(item);
				while (!ItemsMap.TryAdd(item.Name, result))
				{
					if (ItemsMap.TryGetValue(item.Name, out var resultNew))
					{
						result = resultNew;
						break;
					}
				}
			}
			return result;
		}
		public static ItemViewModel Create(IFluid fluid)
		{
			if (!ItemsMap.TryGetValue(fluid.Name, out var result))
			{
				result = new ItemViewModel(fluid);
				while (!ItemsMap.TryAdd(fluid.Name, result))
				{
					if (ItemsMap.TryGetValue(fluid.Name, out var resultNew))
					{
						result = resultNew;
						break;
					}
				}
			}
			return result;
		}
		static ItemViewModel()
		{
			FuelItems = new ReadOnlyObservableCollection<ItemViewModel>(FuelItemsInternal);
			FuelFluids = new ReadOnlyObservableCollection<ItemViewModel>(FuelFluidsInternal);
			var emulator = IoC.Get<FactorioEmulator>();
			emulator.Loading.ContinueWith(_ =>
			{
				if (emulator.Data == null)
					throw new ApplicationException();
				emulator.Data.ItemGroup.Values.Apply(group => GroupViewModel.Create(group));
				emulator.Data.ItemSubgroup.Values.Apply(subgroup => SubgroupViewModel.Create(subgroup));
				var core = IoC.Get<FactorioEmulator>().ActiveModules.First(x => x.Name == "core");
				Electricity = new ItemViewModel("electricity", "Electricity",
					FactorioIcon.Create("__core__/graphics/icons/tooltips/tooltip-category-electricity.png", core, 36,
						40) ?? throw new ApplicationException("Resource not found!"));
				Heat = new ItemViewModel("heat", "Heat",
					FactorioIcon.Create("__core__/graphics/icons/tooltips/tooltip-category-heat.png", core, 36, 40) ??
					throw new ApplicationException("Resource not found!"));
				Void = new ItemViewModel("void", "Void",
					FactorioIcon.Empty);
				LoadingTCS.SetResult();
			});
		}
		private ItemViewModel(string name, string localizedName, FactorioIcon icon)
		{
			Name = name;
			LocalizedName = localizedName;
			Subgroup = GroupViewModel.GroupsMap["other"].Subgroups.First(x => x.Name == "other");
			Icon = icon;
			Order = "";
		}
		protected ItemViewModel(IItem item)
		{
			Item = item;
			Name = item.Name;
			var localizationEntry = Item.LocalisedName;
			if (localizationEntry == null)
			{
				if (Item.PlaceResult != null)
					localizationEntry = Item.PlaceResult.LocalisedName ??
					                new LocalisedString("entity-name." + Item.PlaceResult.Name);
				else if (Item.PlacedAsEquipmentResult != null)
					localizationEntry = Item.PlacedAsEquipmentResult.LocalisedName ??
					                    new LocalisedString("equipment-name." + Item.PlacedAsEquipmentResult.Name);
				else
					localizationEntry = new LocalisedString("item-name." + Item.Name);
			}
			IoC.Get<FactorioEmulator>()
				.TryLocalizeString(IoC.Get<AppSettings>().Locale, localizationEntry, out var localizedName);
			LocalizedName = localizedName;
			Order = item.Order ?? "";
			Icon = FactorioIcon.Create(item.Icon);

			Subgroup = SubgroupViewModel.Create(item.Subgroup);
			Subgroup.AddItem(this);
			if (item.FuelValue > 0)
				FuelItemsInternal.Add(this);
		}
		protected ItemViewModel(IFluid fluid)
		{
			Fluid = fluid;
			Name = fluid.Name;
			IoC.Get<FactorioEmulator>().TryLocalizeString(IoC.Get<AppSettings>().Locale,
				Fluid?.LocalisedName ?? new LocalisedString("fluid-name." + (Fluid?.Name ?? throw new ApplicationException())), out var localizedName);
			LocalizedName = localizedName;
			Order = fluid.Order ?? "";
			Icon = FactorioIcon.Create(fluid.Icon);

			Subgroup = SubgroupViewModel.Create(fluid.Subgroup);
			Subgroup.AddItem(this);
			if (fluid.FuelValue > 0)
				FuelFluidsInternal.Add(this);
		}
	}
}
