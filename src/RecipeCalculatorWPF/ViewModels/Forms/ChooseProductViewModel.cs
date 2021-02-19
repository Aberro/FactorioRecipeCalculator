using System;
using Caliburn.Micro;
using RecipeCalculator.ViewModels.Data;

namespace RecipeCalculator.ViewModels.Forms
{
	public class ChooseProductViewModel : Screen
	{
		private ItemViewModel? _selected;
		public IObservableCollection<GroupViewModel> Groups { get; }
		public ItemViewModel? Selected
		{
			get => _selected;
			private set
			{
				_selected = value;
				NotifyOfPropertyChange();
			}
		}
		public ChooseProductViewModel()
		{
			Groups = new BindableCollection<GroupViewModel>(GroupViewModel.GroupsMap.Values);
		}
		public void Select(ItemViewModel context)
		{
			Selected = context;
			TryCloseAsync(true);
		}
	}
}
