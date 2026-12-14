using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class DirectionComponent : IComponent
{
	[Bytes(1, 4)]
	public int dir;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
