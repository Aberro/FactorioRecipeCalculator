using System;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;

namespace RecipeCalculator.ViewModels.Data
{
	public class ProductViewModel : PropertyChangedBase
	{
		public virtual double Amount { get; }
		public ItemViewModel Item { get; }
		public SubgroupViewModel Subgroup { get; }
		private ProductViewModel(IProduct product)
		{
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

		protected ProductViewModel(ItemViewModel product, double amount)
		{
			Item = product;
			Subgroup = product.Subgroup;
			Amount = amount;
		}
		protected ProductViewModel(ProductViewModel copyFrom)
		{
			Item = copyFrom.Item;
			Subgroup = copyFrom.Subgroup;
			Amount = copyFrom.Amount;
		}

		public static ProductViewModel Create(ItemViewModel product, double amount)
		{
			return new ProductViewModel(product, amount);
		}
		public static ProductViewModel Create(IProduct product)
		{
			return new ProductViewModel(product);
		}
		public static ProductViewModel Create(ProductViewModel copyFrom)
		{
			return new ProductViewModel(copyFrom);
		}
	}
}
