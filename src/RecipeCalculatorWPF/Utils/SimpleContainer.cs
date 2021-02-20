/*
   Source: https://github.com/Caliburn-Micro/Caliburn.Micro

   The MIT License
   
   Copyright (c) 2010 Blue Spire Consulting, Inc.
   
   Permission is hereby granted, free of charge, to any person obtaining a copy
   of this software and associated documentation files (the "Software"), to deal
   in the Software without restriction, including without limitation the rights
   to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
   copies of the Software, and to permit persons to whom the Software is
   furnished to do so, subject to the following conditions:
   
   The above copyright notice and this permission notice shall be included in
   all copies or substantial portions of the Software.
   
   THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
   IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
   FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
   AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
   LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
   OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
   THE SOFTWARE.
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using JetBrains.Annotations;

namespace RecipeCalculator.Utils
{
	/// <summary>
	///   A simple IoC container.
	/// </summary>
	[PublicAPI]
	public class SimpleContainer
	{
		private static readonly Type DelegateType = typeof(Delegate);
		private static readonly Type EnumerableType = typeof(IEnumerable);
		private readonly List<ContainerEntry> _entries;

		/// <summary>
		///   Initializes a new instance of the <see cref = "SimpleContainer" /> class.
		/// </summary>
		[PublicAPI]
		public SimpleContainer()
		{
			_entries = new List<ContainerEntry>();
		}

		private SimpleContainer(IEnumerable<ContainerEntry> entries)
		{
			this._entries = new List<ContainerEntry>(entries);
		}

		/// <summary>
		/// Whether to enable recursive property injection for all resolutions.
		/// </summary>
		[PublicAPI]
		public bool EnablePropertyInjection { get; set; }

		/// <summary>
		///   Registers the instance.
		/// </summary>
		/// <param name = "service">The service.</param>
		/// <param name = "key">The key.</param>
		/// <param name = "implementation">The implementation.</param>
		[PublicAPI]
		public void RegisterInstance(Type service, string? key, object implementation)
		{
			RegisterHandler(service, key, container => implementation);
		}

		/// <summary>
		///   Registers the class so that a new instance is created on every request.
		/// </summary>
		/// <param name = "service">The service.</param>
		/// <param name = "key">The key.</param>
		/// <param name = "implementation">The implementation.</param>
		[PublicAPI]
		public void RegisterPerRequest(Type service, string? key, Type implementation)
		{
			RegisterHandler(service, key, container => container.BuildInstance(implementation));
		}

		/// <summary>
		///   Registers the class so that it is created once, on first request, and the same instance is returned to all requesters thereafter.
		/// </summary>
		/// <param name = "service">The service.</param>
		/// <param name = "key">The key.</param>
		/// <param name = "implementation">The implementation.</param>
		[PublicAPI]
		public void RegisterSingleton(Type service, string? key, Type implementation)
		{
			object singleton = null!;
			RegisterHandler(service, key, container => singleton ??= container.BuildInstance(implementation));
		}

		/// <summary>
		///   Registers a custom handler for serving requests from the container.
		/// </summary>
		/// <param name = "service">The service.</param>
		/// <param name = "key">The key.</param>
		/// <param name = "handler">The handler.</param>
		[PublicAPI]
		public void RegisterHandler(Type service, string? key, Func<SimpleContainer, object> handler)
		{
			GetOrCreateEntry(service, key).Add(handler);
			Registered(service);
		}

		/// <summary>
		///   Unregisters any handlers for the service/key that have previously been registered.
		/// </summary>
		/// <param name = "service">The service.</param>
		/// <param name = "key">The key.</param>
		[PublicAPI]
		public void UnregisterHandler(Type service, string? key)
		{
			var entry = GetEntry(service, key);
			if (entry != null)
			{
				_entries.Remove(entry);
				Unregistered(service);
			}
		}

		/// <summary>
		///   Requests an instance.
		/// </summary>
		/// <param name = "service">The service.</param>
		/// <param name = "key">The key.</param>
		/// <returns>The instance, or null if a handler is not found.</returns>
		[PublicAPI]
		public object GetInstance(Type service, string? key)
		{
			if (service == null)
			{
				throw new ArgumentNullException(nameof(service));
			}
			var entry = GetEntry(service, key);
			if (entry != null)
			{
				object instance = entry.Single()(this) ?? throw new InvalidOperationException();

				if (EnablePropertyInjection)
				{
					BuildUp(instance);
				}

				return instance;
			}


			if (DelegateType.GetTypeInfo().IsAssignableFrom(service.GetTypeInfo()))
			{
				var typeToCreate = service.GetTypeInfo().GenericTypeArguments[0];
				var factoryFactoryType = typeof(FactoryFactory<>).MakeGenericType(typeToCreate);
				var factoryFactoryHost = Activator.CreateInstance(factoryFactoryType);
				var factoryFactoryMethod = factoryFactoryType.GetRuntimeMethod("Create", new[] { typeof(SimpleContainer) });
				return factoryFactoryMethod?.Invoke(factoryFactoryHost, new object[] { this }) ?? throw new InvalidOperationException("Factory returned null value!");
			}

			if (EnumerableType.GetTypeInfo().IsAssignableFrom(service.GetTypeInfo()) && service.GetTypeInfo().IsGenericType)
			{
				var listType = service.GetTypeInfo().GenericTypeArguments[0];
				var instances = GetAllInstances(listType).ToList();
				var array = Array.CreateInstance(listType, instances.Count);

				for (var i = 0; i < array.Length; i++)
				{
					if (EnablePropertyInjection)
					{
						BuildUp(instances[i]);
					}

					array.SetValue(instances[i], i);
				}

				return array;
			}

			throw new ApplicationException("Can't find service provider for given service type!");
		}

		/// <summary>
		/// Determines if a handler for the service/key has previously been registered.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="key">The key.</param>
		/// <returns>True if a handler is registered; false otherwise.</returns>
		[PublicAPI]
		public bool HasHandler(Type service, string? key)
		{
			return GetEntry(service, key) != null;
		}

		/// <summary>
		///   Requests all instances of a given type and the given key (default null).
		/// </summary>
		/// <param name = "service">The service.</param>
		/// <param name = "key">The key shared by those instances</param>
		/// <returns>All the instances or an empty enumerable if none are found.</returns>
		[PublicAPI]
		public IEnumerable<object> GetAllInstances(Type service, string? key = null)
		{
			var entries = GetEntry(service, key);

			if (entries == null)
			{
				return new object[0];
			}

			var instances = entries.Select(e => e(this)).ToArray();

			foreach(var instance in instances)
			{
				if (EnablePropertyInjection && instance != null)
				{
					BuildUp(instance);
				}
			}

			return instances;
		}

		/// <summary>
		///   Pushes dependencies into an existing instance based on interface properties with setters.
		/// </summary>
		/// <param name = "instance">The instance.</param>
		[PublicAPI]
		public void BuildUp(object instance)
		{
			var properties = instance
				.GetType()
				.GetRuntimeProperties()
				.Where(p => p.CanRead && p.CanWrite && p.PropertyType.GetTypeInfo().IsInterface);

			foreach (var property in properties)
			{
				var value = GetInstance(property.PropertyType, null);

				if (value != null)
				{
					property.SetValue(instance, value, null);
				}
			}
		}

		/// <summary>
		/// Creates a child container.
		/// </summary>
		/// <returns>A new container.</returns>
		[PublicAPI]
		public SimpleContainer CreateChildContainer()
		{
			return new SimpleContainer(_entries);
		}

		private ContainerEntry GetOrCreateEntry(Type service, string? key)
		{
			var entry = GetEntry(service, key);
			if (entry == null)
			{
				entry = new ContainerEntry(service, key);
				_entries.Add(entry);
			}

			return entry;
		}

		private ContainerEntry? GetEntry(Type service, string? key)
		{
			if (service == null)
			{
				return _entries.FirstOrDefault(x => x.Key == key);
			}

			if (key == null)
			{
				return _entries.FirstOrDefault(x => x.Service == service && x.Key == null)
					   ?? _entries.FirstOrDefault(x => x.Service == service);
			}

			return _entries.FirstOrDefault(x => x.Service == service && x.Key == key);
		}

		/// <summary>
		///   Actually does the work of creating the instance and satisfying it's constructor dependencies.
		/// </summary>
		/// <param name = "type">The type.</param>
		/// <returns></returns>
		protected object BuildInstance(Type type)
		{
			var args = DetermineConstructorArgs(type);
			return ActivateInstance(type, args);
		}

		/// <summary>
		///   Creates an instance of the type with the specified constructor arguments.
		/// </summary>
		/// <param name = "type">The type.</param>
		/// <param name = "args">The constructor args.</param>
		/// <returns>The created instance.</returns>
		protected virtual object ActivateInstance(Type type, object[] args)
		{
			var instance = (args.Length > 0 ? Activator.CreateInstance(type, args) : Activator.CreateInstance(type))
			                                                                        ?? throw new ApplicationException("Instance can't be created!");
			Activated(instance);
			return instance;
		}

		/// <summary>
		///   Occurs when a new instance is created.
		/// </summary>
		[PublicAPI]
		public event Action<object> Activated = delegate { };

		/// <summary>
		///   Occurs when a new service is registered.
		/// </summary>
		[PublicAPI]
		public event Action<Type> Registered = delegate { };

		/// <summary>
		///   Occurs when a service is unregistered.
		/// </summary>
		[PublicAPI]
		public event Action<Type> Unregistered = delegate { };

		private object[] DetermineConstructorArgs(Type implementation)
		{
			var args = new List<object>();
			var constructor = SelectEligibleConstructor(implementation);

			if (constructor != null)
			{
				args.AddRange(constructor.GetParameters().Select(info => GetInstance(info.ParameterType, null)));
			}

			return args.ToArray();
		}

		private ConstructorInfo? SelectEligibleConstructor(Type type)
		{
			return type.GetTypeInfo().DeclaredConstructors
				.Where(c => c.IsPublic)
				.Select(c => new
				{
					Constructor = c,
					HandledParamters = c.GetParameters().Count(p => HasHandler(p.ParameterType, null))
				})
				.OrderByDescending(c => c.HandledParamters)
				.Select(c => c.Constructor)
				.FirstOrDefault();
		}

		private class ContainerEntry : List<Func<SimpleContainer, object>>
		{
			public readonly string? Key;
			public readonly Type Service;
			public ContainerEntry(Type service, string? key)
			{
				Key = key;
				Service = service;
			}
		}

		private class FactoryFactory<T>
		{
			[UsedImplicitly]
			public Func<T> Create(SimpleContainer container)
			{
				return () => (T)container.GetInstance(typeof(T), null);
			}
		}
	}
}
