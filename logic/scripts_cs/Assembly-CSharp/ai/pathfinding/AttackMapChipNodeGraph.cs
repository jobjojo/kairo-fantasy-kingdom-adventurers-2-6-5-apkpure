using data;
using kairo.unity.ecs;

namespace ai.pathfinding;

public class AttackMapChipNodeGraph : MapChipNodeGraph
{
	public AttackMapChipNodeGraph(int width, int height, World world)
		: base(0, 0, null)
	{
	}

	protected override int GetMapChipCost(MapChipData data)
	{
		return 0;
	}
}
