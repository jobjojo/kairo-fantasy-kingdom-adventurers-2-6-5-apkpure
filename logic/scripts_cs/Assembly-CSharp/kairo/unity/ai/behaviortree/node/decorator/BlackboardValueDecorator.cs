using kairo.unity.ecs;

namespace kairo.unity.ai.behaviortree.node.decorator;

public class BlackboardValueDecorator : DecoratorNode
{
	public enum Query
	{
		IsEqual = 0,
		IsNotEqual = 1
	}

	public string BlackboardKey { get; set; }

	public object value { get; set; }

	public Query KeyQuery { get; set; }

	public BlackboardValueDecorator()
	{
	}

	public BlackboardValueDecorator(string subjectKey, Query query, object value, BehaviorNode child)
	{
	}

	public override BehaviorNodeStatus Update(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}

	private bool Compare(Blackboard bb)
	{
		return false;
	}
}
