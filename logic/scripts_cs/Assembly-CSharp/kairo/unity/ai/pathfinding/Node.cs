using System.Collections.Generic;

namespace kairo.unity.ai.pathfinding;

public class Node
{
	public class EqualityComparer : IEqualityComparer<Node>
	{
		public static EqualityComparer instance;

		static EqualityComparer()
		{
		}

		public bool Equals(Node x, Node y)
		{
			return false;
		}

		public int GetHashCode(Node obj)
		{
			return 0;
		}
	}

	public int xi_;

	public int yi_;

	public int cost_;

	public int g_;

	public int h_;

	public int f_;

	public bool opened_;

	public bool closed_;

	public Node parent_;

	public Node()
	{
	}

	public Node(int xi, int yi)
	{
	}

	public void Init()
	{
	}

	public void CalculateCost(Node goal)
	{
	}

	public void SetCellLocation(int xi, int yi)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
