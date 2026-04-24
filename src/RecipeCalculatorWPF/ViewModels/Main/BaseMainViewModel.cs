using System.ComponentModel;
using Caliburn.Micro;
using RecipeCalculator.Utils;

namespace RecipeCalculator.ViewModels.Main
{
	public abstract class BaseMainViewModel : Screen
	{
		private bool _isEnabled;
		private WeakEvents<PropertyChangedEventHandler, PropertyChangedEventArgs> _propertyChanged = new WeakEvents<PropertyChangedEventHandler, PropertyChangedEventArgs>();

		public virtual bool IsEnabled
		{
			get => _isEnabled;
			protected set
			{
                if(value == _isEnabled)
                    return;
				_isEnabled = value;
				NotifyOfPropertyChange();
			}
		}

		public override event PropertyChangedEventHandler PropertyChanged
		{
			add => _propertyChanged += value;
			remove => _propertyChanged -= value;
		}

		protected BaseMainViewModel()
		{
			base.PropertyChanged += RedefinePropertyChanged;
		}
		private void RedefinePropertyChanged(object? sender, PropertyChangedEventArgs e)
		{
			_propertyChanged?.Invoke(this, e);
		}
	}
}
