using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using Caliburn.Micro;
using FactorioModLoader;
using FactorioModLoader.Prototypes;

namespace RecipeCalculator.ViewModels.Data
{
	[DebuggerDisplay("\\{{Name}\\}")]
	public class ItemViewModel : PropertyChangedBase
	{
		private static readonly ConcurrentDictionary<string, ItemViewModel> ItemsMap =
			new ConcurrentDictionary<string, ItemViewModel>();

		public bool IsFluid => Item == null;
		public FactorioIcon Icon { get; }
		public string LocalizedName { get; }
		public string Name => Item?.Name ?? Fluid?.Name ?? throw new ApplicationException();
		public IItem? Item { get; }
		public IFluid? Fluid { get; }
		public SubgroupViewModel Subgroup { get; }
		public string Order { get; }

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
		protected ItemViewModel(IItem item)
		{
			Item = item;
			var localizationEntry = Item.LocalisedName;
			if (localizationEntry == null)
			{
				if (Item.PlaceResult != null)
					localizationEntry = Item.PlaceResult.LocalisedName ??
					                new LocalizedString("entity-name." + Item.PlaceResult.Name);
				else if (Item.PlacedAsEquipmentResult != null)
					localizationEntry = Item.PlacedAsEquipmentResult.LocalisedName ??
					                    new LocalizedString("equipment-name." + Item.PlacedAsEquipmentResult.Name);
				else
					localizationEntry = new LocalizedString("item-name." + Item.Name);
			}
			IoC.Get<FactorioEmulator>()
				.TryLocalizeString(IoC.Get<AppSettings>().Locale, localizationEntry, out var localizedName);
			LocalizedName = localizedName;
			Order = item.Order ?? "";
			Icon = FactorioIcon.Create(item.Icon);
			Subgroup = SubgroupViewModel.Create(item.Subgroup);
			Subgroup.AddItem(this);
		}
		private ItemViewModel(IFluid fluid)
		{
			Fluid = fluid;
			IoC.Get<FactorioEmulator>().TryLocalizeString(IoC.Get<AppSettings>().Locale,
				Fluid?.LocalisedName ?? new LocalizedString("fluid-name." + (Fluid?.Name ?? throw new ApplicationException())), out var localizedName);
			LocalizedName = localizedName;
			Order = fluid.Order ?? "";
			Icon = FactorioIcon.Create(fluid.Icon);
			Subgroup = SubgroupViewModel.Create(fluid.Subgroup);
			Subgroup.AddItem(this);
		}
	}
}
