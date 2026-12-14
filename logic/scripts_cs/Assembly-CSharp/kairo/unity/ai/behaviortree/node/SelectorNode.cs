using kairo.unity.ecs;

namespace kairo.unity.ai.behaviortree.node;

public class SelectorNode : CompositeNode
{
	public override int capacity => 0;

	public SelectorNode()
		: base((string)null, (BehaviorNode[])null)
	{
	}

	public SelectorNode(params BehaviorNode[] children)
		: base((string)null, (BehaviorNode[])null)
	{
	}

	public SelectorNode(string name, params BehaviorNode[] children)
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

	public override string GetPropertiesText()
	{
		return null;
	}
}
