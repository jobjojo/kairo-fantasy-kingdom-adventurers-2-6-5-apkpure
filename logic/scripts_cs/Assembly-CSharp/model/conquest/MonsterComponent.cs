using data;
using java.io;
using kairo.unity.ecs;
using kairo.unity.util;

namespace model.conquest;

public class MonsterComponent : IComponent, ISerializable
{
	public const int FLAG_BOSS = 1;

	public int dataId { get; set; }

	public long entityId { get; set; }

	public int level { get; set; }

	public int distanceRate { get; set; }

	public int flag { get; set; }

	public int state { get; set; }

	public ComponentType type => ComponentType.Battler;

	public Entity entity => null;

	public MonsterData data => null;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
