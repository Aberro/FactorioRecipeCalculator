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
			Initialize();
		}

		protected override void Configure()
		{
			_container = new SimpleContainer();
			_container.Singleton<IWindowManager, WindowManager>();
			_container.Singleton<ShellViewModel>();
			_container.RegisterInstance(typeof(SimpleContainer), null, _container);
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
	}
}