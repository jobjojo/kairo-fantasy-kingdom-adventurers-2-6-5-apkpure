using System.Collections.Generic;
using ext.util;

namespace kairo.unity.ai.pathfinding;

public class Astar
{
	private class NodeComparer : IComparer<Node>
	{
		public int Compare(Node x, Node y)
		{
			return 0;
		}
	}

	public static int HeuristicCoefficient;

	private static readonly PriorityQueue<Node> openList_;

	private static readonly List<Node> modifyList_;

	private static long oldTimeMillis_;

	public static bool visualize { get; set; }

	public static long waitMillis { get; set; }

	public static List<Node> historyList { get; private set; }

	public static Node[] lastPath { get; private set; }

	static Astar()
	{
	}

	public static Node[] FindPath(NodeGraph graph, int startXi, int startYi, int goalXi, int goalYi, bool through)
	{
		return null;
	}

	public static Node[] FindPath(NodeGraph graph, Node start, Node goal, bool through)
	{
		return null;
	}

	private static int CountRouteNodes(Node goal)
	{
		return 0;
	}

	private static void ResetAllModifiedNodes()
	{
	}
}
