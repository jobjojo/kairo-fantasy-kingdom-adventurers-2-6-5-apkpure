using kairo.unity.ecs;

namespace kairo.unity.ai.behaviortree.node;

public abstract class BehaviorNode
{
	private static int createdNodesNum_;

	public static int createdNodesNum => 0;

	public string name { get; set; }

	public string comment { get; set; }

	public string key { get; private set; }

	static BehaviorNode()
	{
	}

	protected BehaviorNode(string name = "")
	{
	}

	public virtual void Reset(Entity entity)
	{
	}

	public abstract BehaviorNodeStatus PreUpdate(Entity entity);

	public abstract BehaviorNodeStatus Update(Entity entity);

	public abstract int GetNodeType();

	public abstract bool CanHaveChildren();

	public virtual string GetPropertiesText()
	{
		return null;
	}
}
