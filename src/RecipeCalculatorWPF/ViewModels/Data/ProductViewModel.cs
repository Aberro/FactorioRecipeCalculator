using System;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;

namespace RecipeCalculator.ViewModels.Data
{
	public class ProductViewModel : PropertyChangedBase
	{
		private double _amount;
		private string _amountText;
		public virtual double Amount
		{
			get => _amount;
			set
			{
				_amount = value;
				NotifyOfPropertyChange();
				AmountText = Utils.Utils.HumanizeValue(Item, value);
			}
		}
		public string AmountText
		{
			get => _amountText;
			private set
			{
				_amountText = value;
				NotifyOfPropertyChange();
			}
		}
		public ItemViewModel Item { get; }
		public SubgroupViewModel Subgroup { get; }
		private ProductViewModel(IProduct product)
		{
			switch (product)
			{
				case IItemProduct item:
					Item = ItemViewModel.Create(item.Item);
					_amount = (item.Amount ?? (item.AmountMin!.Value + item.AmountMax!.Value) / 2.0) * item.Probability;
					break;
				case IFluidProduct fluid:
					Item = ItemViewModel.Create(fluid.Fluid);
					_amount = (fluid.Amount ?? (fluid.AmountMin!.Value + fluid.AmountMax!.Value) / 2.0) * fluid.Probability;
					break;
				default:
					throw new NotSupportedException("Unknown product type!");
			}
			_amountText = Utils.Utils.HumanizeValue(Item, _amount);
			Subgroup = Item.Subgroup;
		}

		protected ProductViewModel(ItemViewModel product, double amount)
		{
			Item = product;
			Subgroup = product.Subgroup;
			_amount = amount;
			_amountText = Utils.Utils.HumanizeValue(Item, amount);
		}
		protected ProductViewModel(ProductViewModel copyFrom)
		{
			Item = copyFrom.Item;
			Subgroup = copyFrom.Subgroup;
			_amount = copyFrom.Amount;
			_amountText = Utils.Utils.HumanizeValue(Item, copyFrom.Amount);
		}

		public static ProductViewModel Create(ItemViewModel product, double amount)
		{
			return new (product, amount);
		}
		public static ProductViewModel Create(IProduct product)
		{
			return new (product);
		}
		public static ProductViewModel Create(ProductViewModel copyFrom)
		{
			return new (copyFrom);
		}
	}
}
