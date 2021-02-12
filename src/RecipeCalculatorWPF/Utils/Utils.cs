using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

namespace RecipeCalculator
{
	[PublicAPI]
	public class WeakEvents<THandler, TEventArgs>
		where TEventArgs : EventArgs
	{
		private class WeakHandler
		{
			private readonly MethodInfo _method;
			private readonly WeakReference? _target;
			public MethodInfo Method => _method;
			public object? Target => _target?.Target;

			public WeakHandler(THandler handler)
			{
				var @delegate = (handler as Delegate);
				if (@delegate == null)
					throw new ArgumentException(@"Value is not delegate!", nameof(handler));
				var target = @delegate.Target;
				if (target != null)
				{
#if DEBUG
					System.Diagnostics.Debug.WriteIf(
						Attribute.GetCustomAttribute(target.GetType(), typeof(CompilerGeneratedAttribute)) != null,
						"Compiler-generated instance's method as weak-event handler could lead be destructed by garbage collector!");
#endif
					_target = new WeakReference(target);
				}

				_method = @delegate.Method;
			}
			public bool Invoke(object sender, TEventArgs e)
			{
				if (_target != null && !_target.IsAlive)
					return false;
				_method.Invoke(Target, new[] { sender, e });
				return true;
			}
		}

		private readonly List<WeakHandler> _handlers = new List<WeakHandler>();
		private void MakeWeak(THandler handler)
		{
			_handlers.Add(new WeakHandler(handler));
		}
		public static WeakEvents<THandler, TEventArgs> operator +(
			WeakEvents<THandler, TEventArgs> weakEvent,
			THandler handler)
		{
			if (weakEvent == null)
				throw new ArgumentNullException(nameof(weakEvent));
			if (handler == null)
				throw new ArgumentNullException(nameof(handler));
			weakEvent.MakeWeak(handler);
			return weakEvent;
		}
		[PublicAPI]
		public static WeakEvents<THandler, TEventArgs> operator -(
			WeakEvents<THandler, TEventArgs> weakEvent,
			THandler handler)
		{
			if (weakEvent == null)
				throw new ArgumentNullException(nameof(weakEvent));
			if (handler == null)
				throw new ArgumentNullException(nameof(handler));
			var @delegate = (Delegate)(object)handler;
			var method = @delegate.Method;
			var target = @delegate.Target;
			for (var i = 0; i < weakEvent._handlers.Count; i++)
			{
				var we = weakEvent._handlers[i];
				if (we.Method == method && we.Target == target)
					weakEvent._handlers.RemoveAt(i--);
			}

			return weakEvent;
		}
		[PublicAPI]
		public virtual void Invoke(object sender, TEventArgs e)
		{
			for (var i = 0; i < _handlers.Count; i++)
			{
				var handler = _handlers[i];
				if (handler.Invoke(sender, e)) continue;
				_handlers.Remove(handler);
				i--;
			}
		}
		[PublicAPI]
		public void ClearAll() { _handlers.Clear(); }
	}
}
