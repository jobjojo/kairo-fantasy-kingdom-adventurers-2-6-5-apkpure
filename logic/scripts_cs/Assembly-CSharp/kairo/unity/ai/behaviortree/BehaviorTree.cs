using kairo.unity.ai.behaviortree.node;
using kairo.unity.ecs;

namespace kairo.unity.ai.behaviortree;

public class BehaviorTree
{
	public string name { get; set; }

	public BehaviorNode rootNode { get; set; }

	public BehaviorTree(string name = "", BehaviorNode rootNode = null)
	{
	}

	public BehaviorNodeStatus Update(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}
}
