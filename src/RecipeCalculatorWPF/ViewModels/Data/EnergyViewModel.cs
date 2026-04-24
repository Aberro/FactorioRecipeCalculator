using System;
using System.Collections.Generic;
using System.Linq;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;

namespace RecipeCalculator.ViewModels.Data
{
	public class EnergyViewModel : PropertyChangedBase
	{
		private Energy _usage;
		private ItemViewModel? _fuel;
		private readonly double _pollution;
		private IngredientViewModel _ingredient;

		public EnergyType Type { get; }
		/// <summary>
		/// Pollution per second.
		/// </summary>
		public double Pollution => _pollution * (Type switch {
			EnergyType.Burner => Fuel?.Item?.FuelEmissionsMultiplier ?? 1.0,
			EnergyType.Fluid => Fuel?.Fluid?.EmissionMultiplier ?? 1.0,
			_ => 1.0
		});
		public Energy Usage
		{
			get => _usage;
			set
			{
				_usage = value;
				Ingredient = Fuel != null
					? IngredientViewModel.Create(Ingredient.Item, value / Fuel.Item!.FuelValue)
					: IngredientViewModel.Create(Ingredient.Item, value.Units);
				NotifyOfPropertyChange();
			}
		}
		public IEnergySource Source { get; }
		public FactorioIcon Icon => _ingredient.Icon;
		public ItemViewModel? Fuel
		{
			get => _fuel;
			set
			{
				if (Type != EnergyType.Burner && Type != EnergyType.Fluid)
					throw new InvalidOperationException("Can't set Fuel when current EnergyType doesn't accept any fuel!");
				_fuel = value ?? throw new ArgumentNullException(nameof(value), @"Can't set Fuel value to null when current EnergyType accept fuel!");
				Ingredient = IngredientViewModel.Create(Fuel!, Usage / Fuel!.Item!.FuelValue);
				NotifyOfPropertyChange();
				NotifyOfPropertyChange(nameof(Icon));
				NotifyOfPropertyChange(nameof(Pollution));
			}
		}
		public IEnumerable<ItemViewModel> AcceptableFuel
		{
			get
			{
				if (Type == EnergyType.Burner)
					return ItemViewModel.FuelItems.Where(x => x.Item != null && ((IBurnerEnergySource)Source).FuelCategories.Contains(x.Item.FuelCategory));
				else if (Type == EnergyType.Fluid)
					return ItemViewModel.FuelFluids;
				return Array.Empty<ItemViewModel>();
			}
		}
		public IngredientViewModel Ingredient
		{
			get => _ingredient;
			private set
			{
				_ingredient = value;
				NotifyOfPropertyChange();
			}
		}

		public static EnergyViewModel Create(IEnergySource source, Energy usage)
		{
			return new (source, usage);
		}
		private EnergyViewModel(IEnergySource source, Energy usage)
		{
			_pollution = source.EmissionsPerMinute / 60;
			_usage = new Energy(usage);
			Type = source.Type;
			switch (source)
			{
				case IBurnerEnergySource burner:
					Fuel = ItemViewModel.FuelItems.First();
					Usage = usage / burner.Effectivity;
					_pollution *= Fuel.Item?.FuelEmissionsMultiplier ?? 1;
					_ingredient = IngredientViewModel.Create(Fuel, Usage / Fuel!.Item!.FuelValue);
					break;
				case IElectricEnergySource:
					_ingredient = IngredientViewModel.Create(ItemViewModel.Electricity, Usage.Units);
					break;
				case IFluidEnergySource fluid:
					Fuel = fluid.FluidBox.Filter != null
						? ItemViewModel.Create(fluid.FluidBox.Filter)
						: ItemViewModel.FuelFluids.First();
					Usage = usage / fluid.Effectivity;
					_ingredient = IngredientViewModel.Create(Fuel, Usage / Fuel!.Item!.FuelValue);
					_pollution *= Fuel.Fluid?.EmissionMultiplier ?? 1;
					break;
				case IHeatEnergySource:
					_ingredient = IngredientViewModel.Create(ItemViewModel.Heat, Usage.Units);
					break;
				case IVoidEnergySource:
					_ingredient = IngredientViewModel.Create(ItemViewModel.Void, 0);
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(source));
			}

			Source = source;
		}

		public EnergyViewModel(EnergyViewModel copyFrom)
		{
			Type = copyFrom.Type;
			_pollution = copyFrom.Pollution;
			_usage = copyFrom.Usage;
			Source = copyFrom.Source;
			_fuel = copyFrom.Fuel;
			_ingredient = IngredientViewModel.Create(copyFrom._ingredient.Item, copyFrom._ingredient.Amount);
		}

		internal static EnergyViewModel Create(EnergyViewModel copyFrom)
		{
			return new (copyFrom);
		}
	}
}
