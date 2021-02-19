using System;
using System.Collections.Concurrent;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;

namespace RecipeCalculator.ViewModels.Data
{
	public class ProductViewModel : PropertyChangedBase
	{
		private class ProductStub : IProduct
		{
			public bool ShowDetailsInRecipeTooltip { get; } = false;
		}

		private static readonly ConcurrentDictionary<string, ProductViewModel> ProductsMap =
			new ConcurrentDictionary<string, ProductViewModel>();

		public IProduct Product { get; }
		public double Amount { get; }
		public ItemViewModel Item { get; }
		public SubgroupViewModel Subgroup { get; }
		private ProductViewModel(IProduct product)
		{
			Product = product;
			switch (product)
			{
				case IItemProduct item:
					Item = ItemViewModel.Create(item.Item);
					Amount = (item.Amount ?? (item.AmountMin!.Value + item.AmountMax!.Value) / 2.0) * item.Probability;
					break;
				case IFluidProduct fluid:
					Item = ItemViewModel.Create(fluid.Fluid);
					Amount = (fluid.Amount ?? (fluid.AmountMin!.Value + fluid.AmountMax!.Value) / 2.0) * fluid.Probability;
					break;
				default:
					throw new NotSupportedException("Unknown product type!");
			}
			Subgroup = Item.Subgroup;
		}

		public ProductViewModel(ItemViewModel product, double amount)
		{
			Item = product;
			Subgroup = product.Subgroup;
			Amount = amount;
			Product = new ProductStub();
		}

		public static ProductViewModel Create(IProduct product)
		{
			var name = product switch
			{
				IItemProduct item => item.Item.Name,
				IFluidProduct fluid => fluid.Fluid.Name,
				_ => throw new NotSupportedException("Unknown product type!")
			};
			if (!ProductsMap.TryGetValue(name, out var result))
			{
				result = new ProductViewModel(product);
				while (!ProductsMap.TryAdd(name, result))
				{
					if (ProductsMap.TryGetValue(name, out var resultNew))
					{
						result = resultNew;
						break;
					}
				}
			}
			return result;
		}
	}
}
