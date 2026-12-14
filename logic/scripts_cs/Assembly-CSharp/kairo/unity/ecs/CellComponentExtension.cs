using ecs;

namespace kairo.unity.ecs;

public static class CellComponentExtension
{
	public static bool HasChildren(this CellComponent cell)
	{
		return false;
	}

	public static bool HasParent(this CellComponent cell)
	{
		return false;
	}

	public static Entity SearchChildHasMapChipOf(this CellComponent cell, int dataId)
	{
		return null;
	}

	public static Entity GetTopChild(this CellComponent cell)
	{
		return null;
	}

	public static Entity SearchChildHasMapChipTypeOf(this CellComponent cell, int type)
	{
		return null;
	}

	public static Entity SearchChildHasMapChipTypeAndCategoryOf(this CellComponent cell, int type, int category)
	{
		return null;
	}

	public static Entity SearchChildHasMapChipTypeOf(this CellComponent cell, params int[] types)
	{
		return null;
	}

	public static Entity SearchChildHasMapChipTypeOf(this CellComponent cell, int type1, int type2, int type3, int type4, int type5)
	{
		return null;
	}
}
