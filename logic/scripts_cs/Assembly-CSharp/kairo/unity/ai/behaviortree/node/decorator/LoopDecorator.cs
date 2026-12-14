using kairo.unity.ecs;

namespace kairo.unity.ai.behaviortree.node.decorator;

public class LoopDecorator : DecoratorNode
{
	public int loopsNum { get; set; }

	public bool infinite { get; set; }

	private string loopsCountKey => null;

	public LoopDecorator()
	{
	}

	public LoopDecorator(BehaviorNode child)
	{
	}

	public LoopDecorator(int loopsNum, BehaviorNode child)
	{
	}

	public override BehaviorNodeStatus Update(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}

	private void ResetLoopsCount(Blackboard bb)
	{
	}

	private bool IncreaseLoopsCount(Blackboard bb)
	{
		return false;
	}

	public override string GetPropertiesText()
	{
		return null;
	}
}
