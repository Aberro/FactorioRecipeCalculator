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
using System.Threading.Tasks;
using JetBrains.Annotations;
using old = Caliburn.Micro.IoC;

namespace RecipeCalculator.Utils
{
	/// <summary>
	/// Used by the framework to pull instances from an IoC container and to inject dependencies into certain existing classes.
	/// </summary>
	public static class IoC
	{
		/// <summary>
		/// Gets an instance by type and key.
		/// </summary>
		[PublicAPI]
		public static Func<Type, string?, object> GetInstance = (service, key) => throw new InvalidOperationException("IoC is not initialized.");

		/// <summary>
		/// Gets all instances of a particular type.
		/// </summary>
		[PublicAPI]
		public static Func<Type, IEnumerable<object>> GetAllInstances = service => throw new InvalidOperationException("IoC is not initialized.");

		/// <summary>
		/// Passes an existing instance to the IoC container to enable dependencies to be injected.
		/// </summary>
		[PublicAPI]
		public static Action<object> BuildUp = instance => throw new InvalidOperationException("IoC is not initialized.");

		/// <summary>
		/// This field intended for bootstrapper only.
		/// </summary>
		[PublicAPI]
		public static Action<Action<Type>> RegisteredEventAdder = value => throw new InvalidOperationException("IoC is not initialized.");

		/// <summary>
		/// This field intended for bootstrapper only.
		/// </summary>
		[PublicAPI]
		public static Action<Action<Type>> RegisteredEventRemover = value => throw new InvalidOperationException("IoC is not initialized.");

		/// <summary>
		/// This field intended for bootstrapper only.
		/// </summary>
		[PublicAPI]
		public static Action<Action<Type>> UnregisteredEventAdder = value => throw new InvalidOperationException("IoC is not initialized.");

		/// <summary>
		/// This field intended for bootstrapper only.
		/// </summary>
		[PublicAPI]
		public static Action<Action<Type>> UnregisteredEventRemover = value => throw new InvalidOperationException("IoC is not initialized.");

		/// <summary>
		/// Raised when new service is registered.
		/// </summary>
		[PublicAPI]
		public static event Action<Type> Registered
		{
			add => RegisteredEventAdder(value);
			remove => RegisteredEventRemover(value);
		}

		/// <summary>
		/// Raised when service is unregistered.
		/// </summary>
		[PublicAPI]
		public static event Action<Type> Unregistered
		{
			add => UnregisteredEventAdder(value);
			remove => UnregisteredEventRemover(value);
		}

		/// <summary>
		/// Gets an instance from the container.
		/// </summary>
		/// <typeparam name="T">The type to resolve.</typeparam>
		/// <param name="key">The key to look up.</param>
		/// <returns>The resolved instance.</returns>
		[PublicAPI]
		public static T Get<T>(string? key = null)
		{
            var instance = GetInstance(typeof(T), key);
            if(instance is T)
                return (T)instance;
            else if(instance is Task<T> task)
            {
                if(!task.IsCompleted)
                    throw new ApplicationException("Instance is not ready!");
                else
                    return task.Result;
            }
            else
                throw new ApplicationException("Instance not found!");
		}

		/// <summary>
		/// Gets all instances of a particular type.
		/// </summary>
		/// <typeparam name="T">The type to resolve.</typeparam>
		/// <returns>The resolved instances.</returns>
		[PublicAPI]
		public static IEnumerable<T> GetAll<T>()
		{
			return GetAllInstances(typeof(T)).Cast<T>();
		}

		public static Task AwaitForService<T>()
		{
			var tcs = new TaskCompletionSource<bool>();
			Action<Type> handler = null!;
			handler = (service) =>
			{
				if (service != typeof(T))
					return;
				RegisteredEventRemover(handler);
				tcs.SetResult(false);
			};
			RegisteredEventAdder(handler);
			return tcs.Task;
		}
		[PublicAPI]
		public static void AwaitForService<T>(System.Action callback)
		{
			void Handler(Type service)
			{
				if (service != typeof(T))
                    return;
				RegisteredEventRemover(Handler);
				callback();
			}
			RegisteredEventAdder(Handler);
		}
	}
}
