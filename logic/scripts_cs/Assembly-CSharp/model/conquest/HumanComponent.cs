using data;
using java.io;
using kairo.unity.ecs;
using kairo.unity.util;

namespace model.conquest;

public class HumanComponent : IComponent, ISerializable
{
	public long entityId { get; set; }

	public int jobId { get; set; }

	public int gender { get; set; }

	public int ownerFriendId { get; set; }

	public ComponentType type => ComponentType.Battler;

	public Entity entity => null;

	public JobData job => null;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
