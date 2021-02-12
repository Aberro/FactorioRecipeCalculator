using System.Numerics;
using Windows.Storage;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Caliburn.Micro;
using FactorioModLoader;
using JetBrains.Annotations;
using RecipeCalculator.ViewModels.Main;

namespace RecipeCalculator.ViewModels
{
	public class ShellViewModel : Conductor<IScreen>.Collection.OneActive
	{
		public BindableCollection<NavigationViewItem> MenuItems { get; } = new BindableCollection<NavigationViewItem>();

		public ShellViewModel()
		{
			var container = IoC.Get<SimpleContainer>();
			container.RegisterSingleton(typeof(ModsViewModel), null, typeof(ModsViewModel));
			container.RegisterSingleton(typeof(TechnologiesViewModel), null, typeof(TechnologiesViewModel));
			container.RegisterSingleton(typeof(RecipesViewModel), null, typeof(RecipesViewModel));
			container.RegisterSingleton(typeof(SettingsViewModel), null, typeof(SettingsViewModel));

			container.RegisterInstance(typeof(AppSettings), null, new AppSettings());
			var settings = IoC.Get<AppSettings>();

			MenuItems.AddRange(new[]
			{
				new MenuItemViewModel("Mods", new SymbolIcon((Symbol) 0xE74C), IoC.Get<ModsViewModel>()),
				new MenuItemViewModel("Technologies",
					new SymbolIcon((Symbol) 0xE71C) {Rotation = 180, Translation = new Vector3(20, 20, 0)},
					IoC.Get<TechnologiesViewModel>()),
				new MenuItemViewModel("Recipes", new SymbolIcon((Symbol) 0xE9A1), IoC.Get<RecipesViewModel>())
			});
			var settingsVM = IoC.Get<SettingsViewModel>();
			if (settingsVM.FactorioPathValid && settingsVM.ModsPathValid)
			{
				ActiveItem = IoC.Get<RecipesViewModel>();
				//Windows.Storage.StorageFolder.GetFolderFromPathAsync(settings.FactorioPath).GetResults().
				container.RegisterInstance(typeof(FactorioEmulator), null, new FactorioEmulator(settings.FactorioPath, settings.ModsPath, settings.CachePath));
			}
			else
				ActiveItem = settingsVM;

			ConventionManager.AddElementConvention<RadioButton>(ToggleButton.IsCheckedProperty, "IsChecked", "Checked");
		}

		[UsedImplicitly]
		public void MenuItemSelected(NavigationViewItemInvokedEventArgs args)
		{
			ActiveItem = args.IsSettingsInvoked
				? (IScreen)IoC.Get<SettingsViewModel>()
				: ((MenuItemViewModel)args.InvokedItemContainer).ViewModel;
		}
	}
}
