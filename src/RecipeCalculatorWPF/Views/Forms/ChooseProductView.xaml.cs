using System.ComponentModel;
using System.Linq;
using System.Windows;
using ModernWpf;
using RecipeCalculator.Utils;
using RecipeCalculator.ViewModels.Data;

namespace RecipeCalculator.Views.Forms
{
	/// <summary>
	/// Interaction logic for ChooseProduct.xaml
	/// </summary>
	public partial class ChooseProductView : Window
	{
		public ChooseProductView()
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
				if(group.Subgroups.Any(x => x.Items.Any()))
					e.Accepted = true;
			}
		}

		private void ItemsCollectionViewSource_Filter(object? sender, System.Windows.Data.FilterEventArgs e)
		{
			e.Accepted = false;
			if (e.Item is ItemViewModel item)
			{
				e.Accepted = true;
				return;
			}
		}

		private void SubgroupsCollectionViewSource_Filter(object? sender, System.Windows.Data.FilterEventArgs e)
		{
			e.Accepted = false;
			if (e.Item is SubgroupViewModel subgroup)
			{
				if (subgroup.Items.Any())
					e.Accepted = true;
			}
		}
	}
}
