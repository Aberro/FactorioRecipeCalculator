using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using Caliburn.Micro;

namespace RecipeCalculator.Utils
{
	public interface IReadOnlyObservableCollection<T> : IReadOnlyCollection<T>, INotifyCollectionChanged
	{

	}

	public class ReadOnlyObservableCollection<T> : IReadOnlyObservableCollection<T>
	{
		private readonly IObservableCollection<T> _source;

		public ReadOnlyObservableCollection(IObservableCollection<T> source)
		{
			_source = source;
		}
		public IEnumerator<T> GetEnumerator() => _source.GetEnumerator();
		IEnumerator IEnumerable.GetEnumerator() => _source.GetEnumerator();
		public int Count => _source.Count;
		public event NotifyCollectionChangedEventHandler? CollectionChanged
		{
			add => _source.CollectionChanged += value;
			remove => _source.CollectionChanged -= value;
		}
	}
}
