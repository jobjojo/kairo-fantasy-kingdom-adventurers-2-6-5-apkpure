using System.Collections.Generic;

namespace kairo.unity.ai.behaviortree;

public class BehaviorTreeManager
{
	private static readonly BehaviorTreeManager instance_;

	private Dictionary<string, BehaviorTree> behaviorTrees_;

	public static BehaviorTreeManager instance => null;

	static BehaviorTreeManager()
	{
	}

	private BehaviorTreeManager()
	{
	}

	public bool Add(BehaviorTree behaviorTree)
	{
		return false;
	}

	public BehaviorTree Get(string name)
	{
		return null;
	}
}
