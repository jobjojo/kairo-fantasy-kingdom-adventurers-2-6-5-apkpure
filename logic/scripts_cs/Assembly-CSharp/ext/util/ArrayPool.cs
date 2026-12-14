using System.Collections.Generic;

namespace ext.util;

public class ArrayPool<T>
{
	private readonly Dictionary<int, Stack<T[]>> pools_;

	public T[] Rent(int size, bool inits = true)
	{
		return null;
	}

	public void Return(T[] array)
	{
	}
}
