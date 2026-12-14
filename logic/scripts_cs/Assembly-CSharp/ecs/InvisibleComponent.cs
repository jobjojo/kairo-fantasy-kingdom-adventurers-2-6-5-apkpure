using java.io;
using kairo.unity.ecs;

namespace ecs;

public class InvisibleComponent : IComponent
{
	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
