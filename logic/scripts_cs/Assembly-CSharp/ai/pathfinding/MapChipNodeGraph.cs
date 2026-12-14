using data;
using kairo.unity.ai.pathfinding;
using kairo.unity.ecs;

namespace ai.pathfinding;

public class MapChipNodeGraph : NodeGraph
{
	protected World world_;

	public MapChipNodeGraph(int width, int height, World world)
		: base(0, 0)
	{
	}

	protected override bool CanConnectNode(Node node, int dir = -1)
	{
		return false;
	}

	public override void UpdateNodeCost(int xi, int yi, bool updateConnection = true)
	{
	}

	private Entity GetMapChipEntity(int xi, int yi, bool building = true)
	{
		return null;
	}

	protected virtual int GetMapChipCost(MapChipData data)
	{
		return 0;
	}
}
