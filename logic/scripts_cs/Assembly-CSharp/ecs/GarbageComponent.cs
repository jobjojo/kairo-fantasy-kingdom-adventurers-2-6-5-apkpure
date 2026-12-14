using java.io;
using kairo.unity.ecs;

namespace ecs;

public class GarbageComponent : IComponent
{
	public int frame;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
