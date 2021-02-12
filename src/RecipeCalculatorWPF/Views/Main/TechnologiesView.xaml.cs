using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using JetBrains.Annotations;
using RecipeCalculator.ViewModels.Data;

namespace RecipeCalculator.Views.Main
{
	/// <summary>
	/// Interaction logic for TechnologiesView.xaml
	/// </summary>
	[UsedImplicitly]
	public partial class TechnologiesView
	{
		public TechnologiesView()
		{
			InitializeComponent();
			Loaded += OnLoaded;
		}

		private void OnLoaded(object sender, RoutedEventArgs e)
		{
			var source = (CollectionViewSource)(this.Resources["TechnologiesViewSource"]);
			if (source.Source != null)
			{
				var view = (ListCollectionView)source.View;
				view.CustomSort = new TechnologySort();
				view.Filter = (x) => !((TechnologyViewModel)x).IsHidden;
				view.IsLiveSorting = true;
				view.LiveSortingProperties.Add(nameof(TechnologyViewModel.CanResearch));
				view.LiveSortingProperties.Add(nameof(TechnologyViewModel.IsResearched));
			}
			else
			{
				((INotifyPropertyChanged)DataContext).PropertyChanged += (o, args) =>
				{
					if (args.PropertyName == "Technologies")
					{
						var view = (ListCollectionView) source.View;
						view.CustomSort = new TechnologySort();
						view.Filter = (x) => !((TechnologyViewModel) x).IsHidden;
					}
				};
			}
		}

		private class TechnologySort : IComparer
		{
			public int Compare(object? x, object? y)
			{
				if (x is TechnologyViewModel xTech && y is TechnologyViewModel yTech)
				{
					return CompareTech(xTech, yTech);
				}

				return x is TechnologyViewModel ? -1 : y is TechnologyViewModel ? 1 : 0;
			}
			private int CompareTech(TechnologyViewModel xTech, TechnologyViewModel yTech)
			{
				// First, sort out technologies we can research
				// Minus - because (false).CompareTo(true) == -1,
				// and we need to show techs with CanResearch == true first.
				var result = -xTech.CanResearch.CompareTo(yTech.CanResearch);
				if (result != 0) return result;
				// Then, sort out techs which are researched - we need to show them last.
				result = xTech.IsResearched.CompareTo(yTech.IsResearched);
				if(result != 0) return result;
				// Then, sort technologies by their ingredients, to separate research milestones.
				result = xTech.Ingredients.Count.CompareTo(yTech.Ingredients.Count);
				if (result != 0) return result;
				// Then sort by multiplier, again, to show simplest technologies first
				result = 
					(xTech.Ingredients.Sum(x => x.Amount)*xTech.IngredientsMultiplier)
					.CompareTo
						(yTech.Ingredients.Sum(x => x.Amount)*yTech.IngredientsMultiplier);
				if (result != 0) return result;
				// Then try to sort by order
				result = string.CompareOrdinal(xTech.Technology.Order ?? "", yTech.Technology.Order ?? "");
				if (result != 0) return result;
				// Finally, sort by name.
				return string.CompareOrdinal(xTech.LocalizedName, yTech.LocalizedName);
			}
		}

	}
}
