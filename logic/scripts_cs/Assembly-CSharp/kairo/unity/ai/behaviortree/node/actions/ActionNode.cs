using kairo.unity.ecs;

namespace kairo.unity.ai.behaviortree.node.actions;

public abstract class ActionNode : BehaviorNode
{
	protected ActionNode()
		: base(null)
	{
	}

	protected ActionNode(string name)
		: base(null)
	{
	}

	public override BehaviorNodeStatus PreUpdate(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}

	public virtual BehaviorNodeStatus OnStart(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}

	public override BehaviorNodeStatus Update(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}

	public abstract BehaviorNodeStatus Execute(Entity entity);

	public override int GetNodeType()
	{
		return 0;
	}

	public override bool CanHaveChildren()
	{
		return false;
	}
}
