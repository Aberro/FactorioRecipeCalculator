using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using ModernWpf;
using RecipeCalculator.Utils;
using RecipeCalculator.ViewModels.Data;
using RecipeCalculator.ViewModels.Forms;

namespace RecipeCalculator.Views.Forms
{
	/// <summary>
	/// Interaction logic for ChooseRecipeView.xaml
	/// </summary>
	public partial class ChooseRecipeView : Window
	{
		public static readonly DependencyProperty FilterProperty = DependencyProperty.Register(
			"Filter", 
			typeof(Func<RecipeViewModel, bool>),
			typeof(ChooseRecipeView), 
			new PropertyMetadata(default(Func<GroupViewModel, bool>)));

		public Func<RecipeViewModel, bool> Filter
		{
			get { return (Func<RecipeViewModel, bool>) GetValue(FilterProperty); }
			set { SetValue(FilterProperty, value); }
		}

		public ChooseRecipeView()
		{
			InitializeComponent();
			var settings = IoC.Get<AppSettings>();
			settings.PropertyChanged += SettingsOnMapChanged;
			SetValue(ThemeManager.RequestedThemeProperty, (ElementTheme)(uint)settings.Theme);
		}
		private void SettingsOnMapChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(AppSettings.Theme))
			{
				SetValue(ThemeManager.RequestedThemeProperty, (ElementTheme)(uint)IoC.Get<AppSettings>().Theme);
			}
		}

		private void GroupsCollectionViewSource_Filter(object? sender, System.Windows.Data.FilterEventArgs e)
		{
			e.Accepted = false;
			if (e.Item is GroupViewModel group)
			{
				if (Filter != null
					? group.Subgroups.Any(x => x.Recipes.Any(Filter))
					: group.Subgroups.Any(x => x.Recipes.Any()))
					e.Accepted = true;
				else
					e.Accepted = false;
			}
		}

		private void SubgroupsCollectionViewSource_Filter(object? sender, System.Windows.Data.FilterEventArgs e)
		{
			e.Accepted = false;
			if (e.Item is SubgroupViewModel subgroup)
			{
				if (Filter != null
						? subgroup.Recipes.Any(Filter)
						: subgroup.Recipes.Any())
					e.Accepted = true;
				else
					e.Accepted = false;
			}
		}

		private void RecipesCollectionViewSource_Filter(object? sender, System.Windows.Data.FilterEventArgs e)
		{
			e.Accepted = false;
			if (e.Item is RecipeViewModel recipe)
			{
				e.Accepted = Filter?.Invoke(recipe) ?? true;
			}
		}

		private void Window_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (e.NewValue is ChooseRecipeViewModel vm)
			{
				Filter = vm.Filter;
			}
		}
	}
}
