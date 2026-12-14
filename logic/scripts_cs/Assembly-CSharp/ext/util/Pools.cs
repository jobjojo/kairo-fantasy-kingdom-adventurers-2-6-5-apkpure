namespace ext.util;

public static class Pools
{
	private static readonly ArrayPool<int> intArrayPool_;

	public static int rentalsCount { get; private set; }

	public static int returnsCount { get; private set; }

	public static int rentalIntArraysCount { get; private set; }

	public static ArrayPool<int> intArrayPool => null;

	static Pools()
	{
	}

	public static int[] RentIntArrayWith(int e0)
	{
		return null;
	}

	public static int[] RentIntArrayWith(int e0, int e1)
	{
		return null;
	}

	public static int[] RentIntArrayWith(int e0, int e1, int e2)
	{
		return null;
	}

	public static int[] RentIntArrayWith(int e0, int e1, int e2, int e3)
	{
		return null;
	}

	public static int[] RentIntArrayWith(int e0, int e1, int e2, int e3, int e4)
	{
		return null;
	}

	public static int[] RentIntArrayWith(int e0, int e1, int e2, int e3, int e4, int e5)
	{
		return null;
	}

	public static int[] RentIntArrayWith(int e0, int e1, int e2, int e3, int e4, int e5, int e6)
	{
		return null;
	}

	public static int[] RentIntArrayWith(int e0, int e1, int e2, int e3, int e4, int e5, int e6, int e7)
	{
		return null;
	}

	public static int[] RentIntArray(int size, bool inits = true)
	{
		return null;
	}

	public static void Return(int[] array)
	{
	}
}
