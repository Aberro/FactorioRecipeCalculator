using System;
using Caliburn.Micro;
using JetBrains.Annotations;
using ModernWpf.Controls;
using RecipeCalculator.ViewModels.Main;

namespace RecipeCalculator.ViewModels
{
	public class MenuItemViewModel : NavigationViewItem
	{
		public BaseMainViewModel ViewModel { get; }
		public string Text { get; }

		[UsedImplicitly]
		public MenuItemViewModel()
		{
			if(!Execute.InDesignMode) throw new InvalidOperationException("This constructor is only for design mode!");
			Content = "Menu item text";
			Text = Content?.ToString() ?? "";
			Icon = new SymbolIcon() { Symbol = Symbol.Bullets };
			ViewModel = null!;
		}
		public MenuItemViewModel(string text, IconElement icon, BaseMainViewModel viewModel)
		{
			Content = text;
			Text = text;
			Icon = icon;
			ViewModel = viewModel;
			IsEnabled = viewModel.IsEnabled;
			ViewModel.PropertyChanged += ViewModel_PropertyChanged;
		}

		private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(BaseMainViewModel.IsEnabled))
				IsEnabled = ViewModel.IsEnabled;
		}
	}
}
