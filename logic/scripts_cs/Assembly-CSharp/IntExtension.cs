public static class IntExtension
{
	public static bool IsAny(this int source, params int[] values)
	{
		return false;
	}

	public static bool IsNone(this int source, params int[] values)
	{
		return false;
	}

	public static int Clamp(this int source, int min, int max)
	{
		return 0;
	}

	public static int ClampMax(this int source, int max)
	{
		return 0;
	}

	public static int ClampMin(this int source, int min)
	{
		return 0;
	}
}
