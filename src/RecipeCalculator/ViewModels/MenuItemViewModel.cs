using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml.Controls;
using Caliburn.Micro;
using RecipeCalculator.ViewModels.Main;

namespace RecipeCalculator.ViewModels
{
	public class MenuItemViewModel : NavigationViewItem
	{
		public BaseMainViewModel ViewModel { get; }

		public MenuItemViewModel()
		{
			if(!Execute.InDesignMode) throw new InvalidOperationException("This constructor is only for design mode!");
			Content = "Menu item text";
			Icon = new SymbolIcon() { Symbol = Symbol.Bullets };
			ViewModel = null!;
		}
		public MenuItemViewModel(string text, IconElement icon, BaseMainViewModel viewModel)
		{
			Content = text;
			Icon = icon;
			ViewModel = viewModel;
			IsEnabled = viewModel.IsEnabled;
			ViewModel.PropertyChanged += ViewModel_PropertyChanged;
		}

		private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(BaseMainViewModel.IsEnabled))
				IsEnabled = ViewModel.IsEnabled;
		}
	}
}
