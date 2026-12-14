using System;
using java.util;
using kairo.unity.ui;

namespace ext.util;

public static class IntExtensions
{
	public static bool IsAny(this int source, params int[] values)
	{
		return false;
	}

	public static T Search<T>(this Vector<T> source, Func<T, bool> predicate) where T : class
	{
		return null;
	}

	public static Vector<T> Where<T>(this Vector<T> source, Func<T, bool> predicate)
	{
		return null;
	}

	public static Vector<TResult> Select<T, TResult>(this Vector<T> source, Func<T, TResult> selector)
	{
		return null;
	}

	public static int Sum(this Vector<int> source)
	{
		return 0;
	}

	public static void ForEach<T>(this Vector<T> source, Action<T> action)
	{
	}

	public static int IndexOf<T>(this Vector<T> source, Func<T, bool> predicate)
	{
		return 0;
	}

	public static T Random<T>(this Vector<T> source) where T : class
	{
		return null;
	}

	public static int Count<T>(this Vector source, Func<T, bool> predicate)
	{
		return 0;
	}

	public static int Count<T>(this Vector<T> source, Func<T, bool> predicate)
	{
		return 0;
	}

	public static Vector<T> Shuffle<T>(this Vector<T> source, Vector<T> v = null)
	{
		return null;
	}

	public static Vector<T> Concat<T>(this Vector<T> source, Vector<T> dst)
	{
		return null;
	}

	public static void DrawSebImg(this ResourceManager source, Graphics g, int x, int y, int seb, int img, int frame = 0, int lineNo = -1)
	{
	}

	public static void DrawSebScale(this ResourceManager source, Graphics g, int x, int y, int seb, int frame, int scale)
	{
	}

	public static void DrawSebScaleLine(this ResourceManager source, Graphics g, int x, int y, int seb, int frame, int layer, int scale)
	{
	}
}
