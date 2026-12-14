namespace kairo.unity.math;

public static class Coordinate
{
	private static Vector2D<int> cacheIsometricToCellLocation_;

	private static Vector2D<int> cacheCellLocationToIsometric_;

	private static Vector2D<int> cacheTopViewToCellLocation_;

	static Coordinate()
	{
	}

	public static Vector2D<int> IsometricToCellLocation(float x, float y, int topStepX, int topStepY)
	{
		return null;
	}

	public static Vector2D<int> CellLocationToIsometric(int xi, int yi, int stepX, int stepY)
	{
		return null;
	}

	public static Vector2D<int> TopViewToCellLocation(float x, float y, int stepX, int stepY)
	{
		return null;
	}

	public static int IsometricToTopViewX(int isoX, int isoY)
	{
		return 0;
	}

	public static int IsometricToTopViewY(int isoX, int isoY)
	{
		return 0;
	}

	public static int TopViewToIsometricX(int topX, int topY)
	{
		return 0;
	}

	public static int TopViewToIsometricY(int topX, int topY)
	{
		return 0;
	}
}
