using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Media;
using Caliburn.Micro;
using FactorioModLoader;
using JetBrains.Annotations;
using ModernWpf.Controls;
using RecipeCalculator.Models;
using RecipeCalculator.ViewModels.Main;
using IoC = RecipeCalculator.Utils.IoC;
using SimpleContainer = RecipeCalculator.Utils.SimpleContainer;

namespace RecipeCalculator.ViewModels
{
	public class ShellViewModel : Conductor<IScreen>.Collection.OneActive
	{
		public ObservableCollection<NavigationViewItem> MenuItems { get; } = new ObservableCollection<NavigationViewItem>();

		public ShellViewModel()
		{
			var container = IoC.Get<SimpleContainer>();
			container.RegisterSingleton(typeof(ModsViewModel), null, typeof(ModsViewModel));
			container.RegisterSingleton(typeof(TechnologiesViewModel), null, typeof(TechnologiesViewModel));
			container.RegisterSingleton(typeof(RecipesViewModel), null, typeof(RecipesViewModel));
			container.RegisterSingleton(typeof(SettingsViewModel), null, typeof(SettingsViewModel));
			container.RegisterInstance(typeof(AppSettings), null, new AppSettings());
			container.RegisterInstance(typeof(Project), null, new Project(IoC.Get<AppSettings>().CurrentProjectPath));

			MenuItems.Add(new MenuItemViewModel("Mods", new SymbolIcon((Symbol) 0xE74C), IoC.Get<ModsViewModel>()));
			MenuItems.Add(new MenuItemViewModel("Technologies",
				new SymbolIcon((Symbol) 0xE71C) {RenderTransform = new RotateTransform(180, 10, 10)},
				IoC.Get<TechnologiesViewModel>()));
			MenuItems.Add(new MenuItemViewModel("Recipes", new SymbolIcon((Symbol) 0xE9A1), IoC.Get<RecipesViewModel>()));
			var settingsVM = IoC.Get<SettingsViewModel>();
			var settings = IoC.Get<AppSettings>();
			settings.PropertyChanged += SettingsOnPropertyChanged;
			if (settingsVM.FactorioPathValid && settingsVM.ModsPathValid)
			{
				ActiveItem = IoC.Get<ModsViewModel>();
				RegisterFactorioEmulator();
			}
			else
				ActiveItem = settingsVM;

		}

		private static async void RegisterFactorioEmulator()
		{
			var container = IoC.Get<SimpleContainer>();
			var settings = IoC.Get<AppSettings>();
			var emulator = await FactorioEmulator.Create(settings.FactorioPath, settings.ModsPath,
				IoC.Get<AppSettings>().FactorioModLoaderCache);
			container.RegisterInstance(typeof(FactorioEmulator), null, emulator);
		}

		private async void SettingsOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if(e.PropertyName != nameof(AppSettings.FactorioPath) && e.PropertyName != nameof(AppSettings.ModsPath))
				return;
			var settingsVM = IoC.Get<SettingsViewModel>();
			if (settingsVM.FactorioPathValid && settingsVM.ModsPathValid)
			{
				var container = IoC.Get<SimpleContainer>();
				var settings = IoC.Get<AppSettings>();
				container.RegisterInstance(typeof(FactorioEmulator), null, await FactorioEmulator.Create(settings.FactorioPath, settings.ModsPath, IoC.Get<AppSettings>().FactorioModLoaderCache));
			}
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
