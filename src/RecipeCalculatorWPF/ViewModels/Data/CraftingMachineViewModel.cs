using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using Caliburn.Micro;
using FactorioModLoader;
using FactorioModLoader.Prototypes;
using RecipeCalculator.Utils;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Data
{
	public class CraftingMachineViewModel : ItemViewModel
	{
		private static readonly ConcurrentDictionary<string, CraftingMachineViewModel> CraftingMachinesMap =
			new ConcurrentDictionary<string, CraftingMachineViewModel>();
		public ICraftingMachine CraftingMachine { get; }
		public EnergyViewModel EnergyRequired { get; }
		public double CraftingSpeed { get; }
		public double Productivity { get; }
		public static CraftingMachineViewModel Create(ICraftingMachine craftingMachine)
		{
			if (!CraftingMachinesMap.TryGetValue(craftingMachine.Name, out var result))
			{
				var item = IoC.Get<FactorioEmulator>().Data?.Items
					.FirstOrDefault(x => x.Value.PlaceResult == craftingMachine).Value;
				if (item == null)
					throw new ApplicationException("Crafting machine item not found!");
				result = new CraftingMachineViewModel(craftingMachine, item);
				while (!CraftingMachinesMap.TryAdd(craftingMachine.Name, result))
				{
					if (!CraftingMachinesMap.TryGetValue(craftingMachine.Name, out var resultNew)) continue;
					result = resultNew;
					break;
				}
			}
			return result;
		}
		private CraftingMachineViewModel(ICraftingMachine craftingMachine, IItem item) : base(item ?? throw new ApplicationException())
		{
			CraftingMachine = craftingMachine;
			CraftingSpeed = craftingMachine.CraftingSpeed;
			Productivity = craftingMachine.BaseProductivity;
			EnergyRequired = EnergyViewModel.Create(craftingMachine.EnergySource, craftingMachine.EnergyUsage);
		}
		public new static CraftingMachineViewModel? Create(string craftingMachine)
		{
			if (CraftingMachinesMap.TryGetValue(craftingMachine, out var result))
				return result;
			return null;
		}
	}
}
