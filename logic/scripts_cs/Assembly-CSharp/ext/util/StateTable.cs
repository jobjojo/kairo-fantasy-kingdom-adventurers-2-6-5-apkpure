using kairo.unity.ecs;

namespace ext.util;

public static class StateTable
{
	public static readonly int[][] STATE_TABLE;

	public static bool CanChange(int srcState, int dstState)
	{
		return false;
	}

	public static bool CanChange(Entity e, int state)
	{
		return false;
	}
}
