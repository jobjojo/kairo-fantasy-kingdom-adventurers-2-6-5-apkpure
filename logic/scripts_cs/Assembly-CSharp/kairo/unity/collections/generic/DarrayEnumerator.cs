using System;
using System.Collections;
using System.Collections.Generic;

namespace kairo.unity.collections.generic;

public class DarrayEnumerator<T> : IEnumerator<T>, IEnumerator, IDisposable
{
	private int index_;

	private Darray<T> myList_;

	object IEnumerator.Current => null;

	public T Current => default;

	public DarrayEnumerator(Darray<T> myList)
	{
	}

	public void Dispose()
	{
	}

	public bool MoveNext()
	{
		return false;
	}

	public void MovePrev()
	{
	}

	public void Reset()
	{
	}
}
