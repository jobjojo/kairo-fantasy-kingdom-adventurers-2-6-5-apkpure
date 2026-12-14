using System.Collections.Generic;

namespace kairo.unity.ai.pathfinding;

public abstract class NodeGraph
{
	protected static readonly int[][] CONNECT_DIRECTIONS;

	private Node[][] nodes_;

	private List<Node>[][] neighbors_;

	public int width { get; private set; }

	public int height { get; private set; }

	protected NodeGraph(int width, int height)
	{
	}

	protected void Init()
	{
	}

	private void ConnectAllNodes()
	{
	}

	protected void UpdateNeighborsConnection(Node node)
	{
	}

	private void UpdateNeighborsConnection(int xi, int yi, int w, int h)
	{
	}

	protected void ConnectNeighbors(Node node)
	{
	}

	protected abstract bool CanConnectNode(Node node, int dir = -1);

	private void UpdateAllNodesCost()
	{
	}

	public abstract void UpdateNodeCost(int xi, int yi, bool updateConnection = true);

	public Node GetNode(int xi, int yi)
	{
		return null;
	}

	public List<Node> GetNeighbors(Node node)
	{
		return null;
	}
}
