using System;
using System.Linq;
using Caliburn.Micro;
using FactorioModLoader.Prototypes;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Data
{
	public class ModifierViewModel : PropertyChangedBase
	{
		private Modifier _modifier;
		private FactorioIcon? _icon;

		public FactorioIcon? Icon
		{
			get => _icon;
			set
			{
				_icon = value;
				NotifyOfPropertyChange();
			}
		}
		public Modifier Modifier => _modifier;

		public ModifierViewModel(Modifier modifier)
		{
			_modifier = modifier;
			var settings = IoC.Get<AppSettings>();
			switch (_modifier)
			{
				case GunSpeedModifier gunSpeed:
					break;
				case GiveItemModifier giveItem:
					break;
				case TurretAttackModifier turretAttack:
					break;
				case UnlockRecipeModifier unlockRecipe:
					var product = (settings.ExpensiveMode
						? unlockRecipe.Recipe.Expensive.Results
						: unlockRecipe.Recipe.Normal.Results)?.First();
					if(product != null)
						Icon = FactorioIcon.Create(product switch
						{
							IItemProduct item => item.Item.Icon,
							IFluidProduct fluid => fluid.Fluid.Icon,
							_ => throw new ApplicationException()
						});
					break;
				case NothingModifier nothing:
					break;
				case ValueModifier value:
					break;
			}
		}
	}
}
