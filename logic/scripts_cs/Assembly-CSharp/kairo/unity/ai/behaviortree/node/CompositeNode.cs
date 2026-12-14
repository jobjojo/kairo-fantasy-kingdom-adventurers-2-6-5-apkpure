using System.Collections.Generic;
using kairo.unity.ecs;

namespace kairo.unity.ai.behaviortree.node;

public abstract class CompositeNode : BehaviorNode
{
	protected List<BehaviorNode> children_;

	public IList<BehaviorNode> children => null;

	public abstract int capacity { get; }

	protected CompositeNode(string name = "", params BehaviorNode[] children)
		: base(null)
	{
	}

	public override void Reset(Entity entity)
	{
	}

	public override BehaviorNodeStatus PreUpdate(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}

	public bool AddChild(BehaviorNode node)
	{
		return false;
	}

	public bool RemoveChild(BehaviorNode node)
	{
		return false;
	}

	public void RemoveAllChildren()
	{
	}

	public override bool CanHaveChildren()
	{
		return false;
	}
}
