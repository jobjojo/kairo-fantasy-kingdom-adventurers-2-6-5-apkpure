using System.Collections.Generic;
using java.io;
using kairo.unity.util;

namespace ext.util;

public static class StreamUtil2
{
	public static void WriteIntArrayAsByteArray(OutputStream stream, int[] array, int arrayLengthBytes = 4)
	{
	}

	public static int[] ReadIntArrayFromByteArray(InputStream stream, int arrayLengthBytes = 4)
	{
		return null;
	}

	public static void WriteIntArrayAsShortArray(OutputStream stream, int[] array, int arrayLengthBytes = 4)
	{
	}

	public static int[] ReadIntArrayFromShortArray(InputStream stream, int arrayLengthBytes = 4)
	{
		return null;
	}

	public static void WriteIntArray(OutputStream stream, int[] array, int arrayLengthBytes = 4)
	{
	}

	public static int[] ReadIntArray(InputStream stream, int arrayLengthBytes = 4)
	{
		return null;
	}

	public static void WriteDoubleIntArray(OutputStream stream, int[][] array)
	{
	}

	public static int[][] ReadDoubleIntArray(InputStream stream)
	{
		return null;
	}

	public static void WriteTripleIntArray(OutputStream stream, int[][][] array)
	{
	}

	public static int[][][] ReadTripleIntArray(InputStream stream)
	{
		return null;
	}

	public static void WriteLongArray(OutputStream stream, long[] array)
	{
	}

	public static long[] ReadLongArray(InputStream stream)
	{
		return null;
	}

	public static void WriteIntList(OutputStream os, List<int> list)
	{
	}

	public static List<int> ReadIntList(InputStream stream)
	{
		return null;
	}

	public static void WriteLongList(OutputStream os, List<long> list)
	{
	}

	public static List<long> ReadLongList(InputStream stream)
	{
		return null;
	}

	public static void WriteList<T>(OutputStream os, List<T> list) where T : ISerializable
	{
	}

	public static List<T> ReadList<T>(InputStream stream) where T : ISerializable, new()
	{
		return null;
	}

	public static List<T> ReadArrayList<T>(InputStream stream)
	{
		return null;
	}

	public static void WriteList(OutputStream os, List<int[]> list)
	{
	}

	public static List<int[]> ReadIntArrayList(InputStream stream)
	{
		return null;
	}

	public static void WriteQueue<T>(OutputStream os, Queue<T> queue) where T : ISerializable, new()
	{
	}

	public static Queue<T> ReadQueue<T>(InputStream stream) where T : ISerializable, new()
	{
		return null;
	}

	public static void WritePriorityQueue<T>(OutputStream os, PriorityQueue<T> queue) where T : ISerializable, new()
	{
	}

	public static PriorityQueue<T> ReadPriorityQueue<T>(InputStream stream, IComparer<T> comparer = null) where T : ISerializable, new()
	{
		return null;
	}

	public static void WriteQueue(OutputStream os, Queue<int> queue)
	{
	}

	public static Queue<int> ReadQueue(InputStream stream)
	{
		return null;
	}
}
