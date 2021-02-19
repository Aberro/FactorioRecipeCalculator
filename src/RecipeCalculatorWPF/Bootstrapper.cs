using System;
using System.Collections.Generic;
using System.Windows;
using Caliburn.Micro;
using RecipeCalculator.ViewModels;
using IoC = RecipeCalculator.Utils.IoC;
using SimpleContainer = RecipeCalculator.Utils.SimpleContainer;

namespace RecipeCalculator
{
	public class Bootstrapper : BootstrapperBase
	{
		private SimpleContainer _container = null!;

		public Bootstrapper()
		{
			//FactorioIcon.Init();
			Initialize();
		}

		protected override void Configure()
		{
			_container = new SimpleContainer();
			_container.Singleton<IWindowManager, WindowManager>();
			_container.Singleton<ShellViewModel>();
			_container.RegisterInstance(typeof(SimpleContainer), null, _container);
			//ViewModelLocator.AddNamespaceMapping("RecipeCalculator.Views", "RecipeCalculatorCore.ViewModels");
			//ViewModelLocator.AddNamespaceMapping("RecipeCalculator.Views.Main", "RecipeCalculator.ViewModels.Main");
			//ViewModelLocator.AddNamespaceMapping("RecipeCalculator.Views.Data", "RecipeCalculator.ViewModels.Data");
			//ViewModelLocator.AddNamespaceMapping("RecipeCalculator.Views.Forms", "RecipeCalculator.ViewModels.Forms");
			//ViewLocator.AddSubNamespaceMapping("RecipeCalculatorCore.ViewModels.*", "RecipeCalculator.Views");
			//ViewLocator.AddNamespaceMapping("RecipeCalculatorCore.ViewModels", "RecipeCalculator.Views");
			//ViewLocator.AddNamespaceMapping("RecipeCalculatorCore.ViewModels.Main", "RecipeCalculator.Views.Main");
			//ViewLocator.AddNamespaceMapping("RecipeCalculatorCore.ViewModels.Data", "RecipeCalculator.Views.Data");
			//ViewLocator.AddNamespaceMapping("RecipeCalculatorCore.ViewModels.Forms", "RecipeCalculator.Views.Forms");
		}

		protected override void OnStartup(object sender, StartupEventArgs e)
		{
			DisplayRootViewFor<ShellViewModel>();
		}

		protected override object GetInstance(Type service, string? key)
		{
			return _container.GetInstance(service, key);
		}

		protected override IEnumerable<object> GetAllInstances(Type service)
		{
			return _container.GetAllInstances(service);
		}

		protected override void BuildUp(object instance)
		{
			_container.BuildUp(instance);
		}
		protected override void StartRuntime()
		{
			base.StartRuntime();
			IoC.GetInstance = GetInstance;
			IoC.GetAllInstances = GetAllInstances;
			IoC.BuildUp = BuildUp;
			IoC.RegisteredEventAdder = AddRegisteredEventHandler;
			IoC.RegisteredEventRemover = RemoveRegisteredEventHandler;
			IoC.UnregisteredEventAdder = AddUnregisteredEventHandler;
			IoC.UnregisteredEventRemover = RemoveUnregisteredEventHandler;
		}
		protected override void StartDesignTime()
		{
			base.StartDesignTime();
			IoC.GetInstance = GetInstance;
			IoC.GetAllInstances = GetAllInstances;
			IoC.BuildUp = BuildUp;
			IoC.RegisteredEventAdder = AddRegisteredEventHandler;
			IoC.RegisteredEventRemover = RemoveRegisteredEventHandler;
			IoC.UnregisteredEventAdder = AddUnregisteredEventHandler;
			IoC.UnregisteredEventRemover = RemoveUnregisteredEventHandler;
		}

		protected virtual void AddRegisteredEventHandler(Action<Type> handler)
		{
			_container.Registered += handler;
		}

		protected virtual void AddUnregisteredEventHandler(Action<Type> handler)
		{
			_container.Unregistered += handler;
		}

		protected virtual void RemoveRegisteredEventHandler(Action<Type> handler)
		{
			_container.Registered -= handler;
		}

		protected virtual void RemoveUnregisteredEventHandler(Action<Type> handler)
		{
			_container.Unregistered -= handler;
		}
		/// <summary>
		/// Locates the view model, locates the associate view, binds them and shows it as the root view.
		/// </summary>
		/// <param name="viewModelType">The view model type.</param>
		/// <param name="settings">The optional window settings.</param>
		//protected new async Task DisplayRootViewForAsync(Type viewModelType, IDictionary<string, object>? settings = null)
		//{
		//	var windowManager = Caliburn.Micro.IoC.Get<IWindowManager>();
		//	await windowManager.ShowWindowAsync(Caliburn.Micro.IoC.GetInstance(viewModelType, null), null, settings);
		//}

		/// <summary>
		/// Locates the view model, locates the associate view, binds them and shows it as the root view.
		/// </summary>
		/// <typeparam name="TViewModel">The view model type.</typeparam>
		/// <param name="settings">The optional window settings.</param>
		//protected new Task DisplayRootViewFor<TViewModel>(IDictionary<string, object>? settings = null)
		//{
		//	return DisplayRootViewForAsync(typeof(TViewModel), settings);
		//}
	}
}