using System;

public static class ArrayExtension
{
	public static bool EqualElements(this int[] source, int[] dist)
	{
		return false;
	}

	public static T Random<T>(this T[] array)
	{
		return default;
	}

	public static T[] Alloc1<T>(this T[] source, Action<int, T> predicate = null) where T : class, new()
	{
		return null;
	}

	public static T[][] Alloc<T>(this T[][] source, Action<int, int, T> predicate = null) where T : class, new()
	{
		return null;
	}

	public static T[] Init<T>(this T[] source)
	{
		return null;
	}
}
