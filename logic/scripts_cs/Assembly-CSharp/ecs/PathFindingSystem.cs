using System.Collections.Generic;
using java.io;
using kairo.unity.ai.pathfinding;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

public class PathFindingSystem : BaseSystem, IInitSystem, ISystem
{
	private static NodeGraph graph_;

	private static NodeGraph attackGraph_;

	public PathFindingSystem(World world)
		: base(null)
	{
	}

	public static Node[] FindPath(int startXi, int startYi, int goalXi, int goalYi, bool abort = false)
	{
		return null;
	}

	public static Node[] FindPath(NodeGraph graph, int startXi, int startYi, int goalXi, int goalYi, bool abort = false)
	{
		return null;
	}

	public void Init(World world)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities, bool byAttack)
	{
	}

	private void OnDestructedMapChips(IEnumerable<Vector2D<int>> range)
	{
	}

	private void OnToTerritory(Entity e)
	{
	}

	private void OnChangeMapChip(object[] objs)
	{
	}

	private void OnChangeMapChips(object[] objs)
	{
	}

	private void OnChangeMapChip(Entity e)
	{
	}

	public void UpdateNodeCostAround(Entity e)
	{
	}

	public void UpdateNodeCost(int xi, int yi, int width, int height)
	{
	}

	public static NodeGraph GetNodeGraph()
	{
		return null;
	}

	public static NodeGraph GetAttackNodeGraph()
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
