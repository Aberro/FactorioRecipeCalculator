using System.Windows;

namespace RecipeCalculator.Views.Data
{
	/// <summary>
	/// Interaction logic for ItemIcon.xaml
	/// </summary>
	public partial class IngredientIcon
	{
		public static readonly DependencyProperty ShowAmountProperty = DependencyProperty.Register(
			"ShowAmount", typeof(bool), typeof(FactorioIcon), new PropertyMetadata(true));

		public bool ShowAmount
		{
			get { return (bool)GetValue(ShowAmountProperty); }
			set { SetValue(ShowAmountProperty, value); }
		}
		public IngredientIcon()
		{
			InitializeComponent();
		}
	}
}
