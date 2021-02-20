using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using RecipeCalculator.ViewModels.Data;

namespace RecipeCalculator.Views.Main
{
	/// <summary>
	/// Interaction logic for RecipesView.xaml
	/// </summary>
	public partial class RecipesView : UserControl
	{
		public RecipesView()
		{
			InitializeComponent();
		}

		// For some fucking reason neither binding to elementname nor findancessor is working, so fuck this shit, do in code-behind
		private void AppBarToggleButton_CheckedChanged(object sender, RoutedEventArgs e)
		{
			FactoriesSplitView.IsPaneOpen = OpenCloseFactories.IsChecked ?? false;
		}

		private void FactoriesSplitView_PaneChanged(ModernWpf.Controls.SplitView sender, object args)
		{
			if(OpenCloseFactories != null)
				OpenCloseFactories.IsChecked = FactoriesSplitView.IsPaneOpen;
		}

		private void FilteredSubFactories_Filter(object sender, FilterEventArgs e)
		{
			e.Accepted = !(e.Item is RecipeSubFactoryViewModel);
		}
	}
}
