using System.Collections.Generic;

public static class IListExtension
{
	public static bool IsNullOrEmpty<T>(this IList<T> source)
	{
		return false;
	}

	public static T Random<T>(this IList<T> source)
	{
		return default;
	}

	public static T RandomOrDefault<T>(this IList<T> source, T defaultValue = default(T))
	{
		return default;
	}

	public static bool IsEmpty<T>(this IList<T> source)
	{
		return false;
	}

	public static bool IsNotEmpty<T>(this IList<T> source)
	{
		return false;
	}

	public static int IndexOf<T>(this IList<T> source, T element)
	{
		return 0;
	}

	public static bool AddIfNotContains<T>(this IList<T> source, T item)
	{
		return false;
	}

	public static void MoveForward<T>(this IList<T> source, T item)
	{
	}

	public static void MoveBackward<T>(this IList<T> source, T item)
	{
	}

	public static void MoveFirst<T>(this IList<T> source, T item)
	{
	}

	public static void MoveLast<T>(this IList<T> source, T item)
	{
	}

	public static void Move<T>(this IList<T> source, int index, T item)
	{
	}
}
