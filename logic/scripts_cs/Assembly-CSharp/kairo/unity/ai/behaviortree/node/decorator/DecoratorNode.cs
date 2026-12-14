using System;
using kairo.unity.ecs;

namespace kairo.unity.ai.behaviortree.node.decorator;

public class DecoratorNode : CompositeNode
{
	protected Func<Entity, bool> func;

	public override int capacity => 0;

	public DecoratorNode()
		: base((string)null, (BehaviorNode[])null)
	{
	}

	public DecoratorNode(Func<Entity, bool> func)
		: base((string)null, (BehaviorNode[])null)
	{
	}

	public DecoratorNode(Func<Entity, bool> func, BehaviorNode child)
		: base((string)null, (BehaviorNode[])null)
	{
	}

	public DecoratorNode(string name, Func<Entity, bool> func, BehaviorNode child)
		: base((string)null, (BehaviorNode[])null)
	{
	}

	public override BehaviorNodeStatus Update(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}

	public override int GetNodeType()
	{
		return 0;
	}
}
