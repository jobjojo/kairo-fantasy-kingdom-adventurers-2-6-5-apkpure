namespace kairo.unity.math;

public static class Direction
{
	public const int UP = 0;

	public const int RIGHT = 1;

	public const int DOWN = 2;

	public const int LEFT = 3;

	public const int END = 4;

	public static readonly int[] DIRECTIONS;

	public static readonly string[] NAMES;

	public static readonly Vector2D<int>[] OFFSETS;

	public static readonly Vector2D<int>[] DIAGONAL_OFFSETS;

	public static readonly Vector2D<int>[] OCTAGONAL_OFFSETS;

	public static int Invert(int dir)
	{
		return 0;
	}

	public static int Look(int xi1, int yi1, int xi2, int yi2)
	{
		return 0;
	}

	public static bool IsRightOrLeft(int dir)
	{
		return false;
	}

	public static bool IsUpOrDown(int dir)
	{
		return false;
	}
}
