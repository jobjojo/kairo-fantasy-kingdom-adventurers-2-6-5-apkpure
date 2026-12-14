using kairo.unity.ecs;

namespace kairo.unity.ai.behaviortree.node.decorator;

public class ForceSuccessDecorator : DecoratorNode
{
	public ForceSuccessDecorator()
	{
	}

	public ForceSuccessDecorator(BehaviorNode child)
	{
	}

	public override BehaviorNodeStatus Update(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}
}
