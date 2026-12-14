using kairo.unity.ecs;

namespace kairo.unity.ai.behaviortree.node.decorator;

public class BlackboardDecorator : DecoratorNode
{
	public enum Query
	{
		IsSet = 0,
		IsNotSet = 1
	}

	public string subjectKey { get; set; }

	public Query KeyQuery { get; set; }

	public BlackboardDecorator()
	{
	}

	public BlackboardDecorator(string subjectKey, Query query, BehaviorNode child)
	{
	}

	public override BehaviorNodeStatus Update(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}

	private bool Check(Blackboard bb)
	{
		return false;
	}

	public override string GetPropertiesText()
	{
		return null;
	}
}
