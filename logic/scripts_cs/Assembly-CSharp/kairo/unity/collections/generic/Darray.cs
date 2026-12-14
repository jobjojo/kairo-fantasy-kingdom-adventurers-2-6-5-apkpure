using System.Collections;
using System.Collections.Generic;

namespace kairo.unity.collections.generic;

public class Darray<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private int capacity_;

	private int size_;

	private T[] array_;

	private Stack<DarrayEnumerator<T>> enumerators_;

	public int Count => 0;

	public int Length => 0;

	public bool IsReadOnly => false;

	public T this[int index]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	public void Add(T item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public void Insert(int index, T item)
	{
	}

	public void RemoveAt(int index)
	{
	}

	public void OnDisposeEnumerator()
	{
	}
}
