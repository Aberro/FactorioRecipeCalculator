using FactorioModLoader;
using FactorioModLoader.Prototypes;

namespace Test
{
	class Program
	{
		private static readonly string factorioPath = "E:\\GAMES\\SteamLibrary\\common\\Factorio";
		private static readonly string mods = "C:\\Users\\Aberro\\AppData\\Roaming\\Factorio\\mods";
		static void Main(string[] args)
		{
			var emulatorTask = FactorioEmulator.Create(factorioPath, mods, "D:\\cache.json");
			emulatorTask.Wait();
			var emulator = emulatorTask.Result;
			emulator.LoadModList();
			dynamic? temp;
			if(!emulator.Cached)
				emulator.Start();
			if (emulator.Data == null)
				return;
			foreach(var tech in emulator.Data.Technology.Values)
				if (tech != null)
				{
					temp = tech.Name;
					temp = tech.LocalisedDescription;
					temp = tech.LocalisedName;
					temp = tech.Order;
					temp = tech.Type;
					foreach(var icon in tech.Icon.Icons)
					{
						temp = icon.Icon;
						temp = icon.IconSize;
						temp = icon.Mipmaps;
						temp = icon.Scale;
						temp = icon.Shift;
						temp = icon.Tint;
					}
					if(tech.Normal.Prerequisites != null)
						foreach (var item in tech.Normal.Prerequisites)
							temp = item.Name;
					if (tech.Expensive.Prerequisites != null)
						foreach (var item in tech.Expensive.Prerequisites)
							temp = item.Name;
					if (tech.Normal.Effects != null)
						foreach (var modifier in tech.Normal.Effects)
							temp = modifier;
					if (tech.Expensive.Effects != null)
						foreach (var modifier in tech.Expensive.Effects)
							temp = modifier;
				}

			foreach (var recipe in emulator.Data.Recipe.Values)
			{
				temp = recipe.Expensive.EmissionsMultiplier;
				temp = recipe.Expensive.Enabled;
				temp = recipe.Expensive.EnergyRequired;
				temp = recipe.Expensive.Hidden;
				temp = recipe.Expensive.HideFromStats;
				temp = recipe.Expensive.OverloadMultiplier;
				temp = recipe.Expensive.RequesterPasteMultiplier;

				temp = recipe.Normal.EmissionsMultiplier;
				temp = recipe.Normal.Enabled;
				temp = recipe.Normal.EnergyRequired;
				temp = recipe.Normal.Hidden;
				temp = recipe.Normal.HideFromStats;
				temp = recipe.Normal.OverloadMultiplier;
				temp = recipe.Normal.RequesterPasteMultiplier;

				foreach (var ingredient in recipe.Normal.Ingredients)
				{
					if (ingredient is IItemIngredient itemIngredient)
					{
						temp = itemIngredient.Amount;
						temp = itemIngredient.CatalystAmount;
						temp = itemIngredient.Item;
					}
					else if (ingredient is IFluidIngredient fluidIngredient)
					{
						temp = fluidIngredient.Fluid;
						temp = fluidIngredient.Amount;
						temp = fluidIngredient.Temperature;
						temp = fluidIngredient.MinimumTemperature;
						temp = fluidIngredient.MaximumTemperature;
						temp = fluidIngredient.CatalystAmount;
						temp = fluidIngredient.FluidboxIndex;
					}
				}

				foreach (var ingredient in recipe.Expensive.Ingredients)
				{
					if (ingredient is IItemIngredient itemIngredient)
					{
						temp = itemIngredient.Amount;
						temp = itemIngredient.CatalystAmount;
						temp = itemIngredient.Item;
					}
					else if (ingredient is IFluidIngredient fluidIngredient)
					{
						temp = fluidIngredient.Fluid;
						temp = fluidIngredient.Amount;
						temp = fluidIngredient.Temperature;
						temp = fluidIngredient.MinimumTemperature;
						temp = fluidIngredient.MaximumTemperature;
						temp = fluidIngredient.CatalystAmount;
						temp = fluidIngredient.FluidboxIndex;
					}
				}

				if(recipe.Normal.Results != null)
					foreach (var product in recipe.Normal.Results)
					{
						if (product is IItemProduct itemProduct)
						{
							temp = itemProduct.Amount;
							temp = itemProduct.CatalystAmount;
							temp = itemProduct.Item;
							temp = itemProduct.AmountMax;
							temp = itemProduct.AmountMin;
							temp = itemProduct.Probability;

						}
						else if (product is IFluidProduct fluidProduct)
						{
							temp = fluidProduct.Fluid;
							temp = fluidProduct.Amount;
							temp = fluidProduct.Temperature;
							temp = fluidProduct.CatalystAmount;
							temp = fluidProduct.FluidboxIndex;
							temp = fluidProduct.AmountMax;
							temp = fluidProduct.AmountMin;
							temp = fluidProduct.Probability;
						}
					}
				if(recipe.Expensive.Results != null)
					foreach (var product in recipe.Expensive.Results)
					{
						if (product is IItemProduct itemProduct)
						{
							temp = itemProduct.Amount;
							temp = itemProduct.CatalystAmount;
							temp = itemProduct.Item;
							temp = itemProduct.AmountMax;
							temp = itemProduct.AmountMin;
							temp = itemProduct.Probability;

						}
						else if (product is IFluidProduct fluidProduct)
						{
							temp = fluidProduct.Fluid;
							temp = fluidProduct.Amount;
							temp = fluidProduct.Temperature;
							temp = fluidProduct.CatalystAmount;
							temp = fluidProduct.FluidboxIndex;
							temp = fluidProduct.AmountMax;
							temp = fluidProduct.AmountMin;
							temp = fluidProduct.Probability;
						}
					}
			}
		}
	}
}
