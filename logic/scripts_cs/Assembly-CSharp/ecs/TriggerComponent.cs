using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class TriggerComponent : IComponent
{
	public Entity dependencyEntity;

	[Bytes(1, 4)]
	public int stayingEntitiesNum;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
