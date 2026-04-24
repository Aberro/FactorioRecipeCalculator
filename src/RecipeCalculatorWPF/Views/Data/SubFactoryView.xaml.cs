using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ModernWpf.Controls;
using RecipeCalculator.ViewModels.Data;
using ListView = System.Windows.Controls.ListView;

namespace RecipeCalculator.Views.Data
{
	/// <summary>
	/// Interaction logic for FactoryView.xaml
	/// </summary>
	public partial class SubFactoryView : UserControl
	{
		public SubFactoryView()
		{
			InitializeComponent();
		}

		private void FilteredIngredients_Filter(object? sender, FilterEventArgs e)
		{
			e.Accepted = false;
			if (e.Item is IngredientViewModel ingredient)
			{
				if (ingredient.Amount > 0)
					e.Accepted = true;
			}
		}

		private void FilteredProducts_Filter(object sender, FilterEventArgs e)
		{
			e.Accepted = false;
			if (e.Item is SubFactoryViewModel.TargetProductViewModel)
				e.Accepted = true;
			else if (e.Item is ProductViewModel product)
			{
				if (product.Amount > 0)
					e.Accepted = true;
			}
		}

		private void ToggleButton_CheckedChanged(object? sender, RoutedEventArgs e)
		{
			if (sender is ToggleButton toggle)
			{
				toggle.IsChecked = toggle.DataContext is SubFactoryViewModel.TargetProductViewModel;
			}
		}

		private void TextBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (sender is not TextBox tb)
				return;
			if (e.Key == Key.Enter)
			{
				tb.GetBindingExpression(TextBox.TextProperty).UpdateSource();
				Keyboard.ClearFocus();
			}
			if (e.Key == Key.Escape)
			{
				tb.GetBindingExpression(TextBox.TextProperty).UpdateTarget();
				Keyboard.ClearFocus();
			}
		}
	}
}
