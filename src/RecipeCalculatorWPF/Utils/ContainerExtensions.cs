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
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using JetBrains.Annotations;
using RecipeCalculator.Utils;

#pragma warning disable CS0436 // Type conflicts with imported type
// ReSharper disable once CheckNamespace
namespace Caliburn.Micro
{
	/// <summary>
	/// Extension methods for the <see cref="RecipeCalculator.Utils.SimpleContainer"/>.
	/// </summary>
	[PublicAPI]
	public static class ContainerExtensions
	{
		/// <summary>
		/// Registers a singleton.
		/// </summary>
		/// <typeparam name="TImplementation">The type of the implementation.</typeparam>
		/// <param name="container">The container.</param>
		/// <param name="key">The key.</param>
		/// <returns>The container.</returns>
		[PublicAPI]
		public static RecipeCalculator.Utils.SimpleContainer Singleton<TImplementation>(this RecipeCalculator.Utils.SimpleContainer container, string? key = null)
			where TImplementation : notnull
		{
			return Singleton<TImplementation, TImplementation>(container, key);
		}

		/// <summary>
		/// Registers a singleton.
		/// </summary>
		/// <typeparam name="TService">The type of the service.</typeparam>
		/// <typeparam name="TImplementation">The type of the implementation.</typeparam>
		/// <param name="container">The container.</param>
		/// <param name="key">The key.</param>
		/// <returns>The container.</returns>
		[PublicAPI]
		public static RecipeCalculator.Utils.SimpleContainer Singleton<TService, TImplementation>(this RecipeCalculator.Utils.SimpleContainer container, string? key = null)
			where TImplementation : TService
			where TService : notnull
		{
			container.RegisterSingleton(typeof(TService), key, typeof(TImplementation));
			return container;
		}

		/// <summary>
		/// Registers an service to be created on each request.
		/// </summary>
		/// <typeparam name="TImplementation">The type of the implementation.</typeparam>
		/// <param name="container">The container.</param>
		/// <param name="key">The key.</param>
		/// <returns>The container.</returns>
		[PublicAPI]
		public static RecipeCalculator.Utils.SimpleContainer PerRequest<TImplementation>(this RecipeCalculator.Utils.SimpleContainer container, string? key = null)
			where TImplementation : notnull

		{
			return PerRequest<TImplementation, TImplementation>(container, key);
		}

		/// <summary>
		/// Registers an service to be created on each request.
		/// </summary>
		/// <typeparam name="TService">The type of the service.</typeparam>
		/// <typeparam name="TImplementation">The type of the implementation.</typeparam>
		/// <param name="container">The container.</param>
		/// <param name="key">The key.</param>
		/// <returns>The container.</returns>
		[PublicAPI]
		public static RecipeCalculator.Utils.SimpleContainer PerRequest<TService, TImplementation>(this RecipeCalculator.Utils.SimpleContainer container, string? key = null)
			where TImplementation : TService
			where TService : notnull
		{
			container.RegisterPerRequest(typeof(TService), key, typeof(TImplementation));
			return container;
		}

		/// <summary>
		/// Registers an instance with the container.
		/// </summary>
		/// <typeparam name="TService">The type of the service.</typeparam>
		/// <param name="container">The container.</param>
		/// <param name="instance">The instance.</param>
		/// <returns>The container.</returns>
		[PublicAPI]
		public static RecipeCalculator.Utils.SimpleContainer Instance<TService>(this RecipeCalculator.Utils.SimpleContainer container, TService instance) 
			where TService : notnull
		{
			container.RegisterInstance(typeof(TService), null, instance);
			return container;
		}

		/// <summary>
		/// Registers a custom service handler with the container.
		/// </summary>
		/// <typeparam name="TService">The type of the service.</typeparam>
		/// <param name="container">The container.</param>
		/// <param name="handler">The handler.</param>
		/// <returns>The container.</returns>
		[PublicAPI]
		public static RecipeCalculator.Utils.SimpleContainer Handler<TService>(this RecipeCalculator.Utils.SimpleContainer container,
														Func<RecipeCalculator.Utils.SimpleContainer, object> handler)
			where TService : notnull
		{
			container.RegisterHandler(typeof(TService), null, handler);
			return container;
		}

		/// <summary>
		/// Registers all specified types in an assembly as singleton in the container.
		/// </summary>
		/// <typeparam name="TService">The type of the service.</typeparam>
		/// <param name="container">The container.</param>
		/// <param name="assembly">The assembly.</param>
		/// <param name="filter">The type filter.</param>
		/// <returns>The container.</returns>
		[PublicAPI]
		public static RecipeCalculator.Utils.SimpleContainer AllTypesOf<TService>(this RecipeCalculator.Utils.SimpleContainer container, Assembly assembly,
														   Func<Type, bool>? filter = null)
			where TService : notnull
		{
			filter ??= type => true;

			var serviceType = typeof(TService);
			var types = from type in assembly.DefinedTypes
						where serviceType.GetTypeInfo().IsAssignableFrom(type)
							  && !type.IsAbstract
							  && !type.IsInterface
							  && filter(type.AsType())
						select type;

			foreach (var type in types)
			{
				container.RegisterSingleton(typeof(TService), null, type.AsType());
			}

			return container;
		}

		/// <summary>
		/// Requests an instance.
		/// </summary>
		/// <typeparam name="TService">The type of the service.</typeparam>
		/// <param name="container">The container.</param>
		/// <param name="key">The key.</param>
		/// <returns>The instance.</returns>
		[PublicAPI]
		public static TService GetInstance<TService>(this RecipeCalculator.Utils.SimpleContainer container, string? key = null)
			where TService : notnull
		{
			return (TService)container.GetInstance(typeof(TService), key);
		}

		/// <summary>
		/// Gets all instances of a particular type and the given key (default null).
		/// </summary>
		/// <typeparam name="TService">The type to resolve.</typeparam>
		/// <param name="container">The container.</param>
		/// <param name = "key">The key shared by those instances</param>
		/// <returns>The resolved instances.</returns>
		[PublicAPI]
		public static IEnumerable<TService> GetAllInstances<TService>(this RecipeCalculator.Utils.SimpleContainer container, string? key = null)
			where TService : notnull
		{
			return container.GetAllInstances(typeof(TService), key).Cast<TService>();
		}

		/// <summary>
		/// Determines if a handler for the service/key has previously been registered.
		/// </summary>
		/// <typeparam name="TService">The service type.</typeparam>
		/// <param name="container">The container.</param>
		/// <param name="key">The key.</param>
		/// <returns>True if a handler is registered; false otherwise.</returns>
		[PublicAPI]
		public static bool HasHandler<TService>(this RecipeCalculator.Utils.SimpleContainer container, string? key = null)
			where TService : notnull
		{
			return container.HasHandler(typeof(TService), key);
		}

		/// <summary>
		///   Unregisters any handlers for the service/key that have previously been registered.
		/// </summary>
		/// <typeparam name="TService">The service type.</typeparam>
		/// <param name="container">The container.</param>
		/// <param name = "key">The key.</param>
		[PublicAPI]
		public static void UnregisterHandler<TService>(this RecipeCalculator.Utils.SimpleContainer container, string? key = null)
			where TService : notnull
		{
			container.UnregisterHandler(typeof(TService), key);
		}
	}
}
