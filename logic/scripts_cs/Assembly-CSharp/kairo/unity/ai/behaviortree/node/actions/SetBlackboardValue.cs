using kairo.unity.ecs;

namespace kairo.unity.ai.behaviortree.node.actions;

public class SetBlackboardValue : ActionNode
{
	public string subjectKey { get; set; }

	public object value { get; set; }

	public SetBlackboardValue()
	{
	}

	public SetBlackboardValue(string subjectKey, object value)
	{
	}

	public override BehaviorNodeStatus Execute(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}
}
